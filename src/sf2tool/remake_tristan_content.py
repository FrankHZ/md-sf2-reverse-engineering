"""Build a private Tristan/caves successor from the selected Battle28 package.

Unchanged files are read-only hardlinks. Only the world and paired display catalog
are newly written; neither the selected input nor player state is modified.
"""

import argparse
import json
import os
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_content import (
    checked_canonical,
    map_compiler,
    selected_map_palette_bindings,
)
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_visuals import prepare_visuals
from sf2tool.remake_hd_actors import encode
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_map3_hd import block_images
from sf2tool.remake_pre_voyage_terrain import phase_blocks
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.texture_extract import md_palette_color, palette_index_rgba

BOUNDARY_TEXT = 60004
BOUNDARY_PROGRAM = "tristan-shrine-chapter-boundary"
BOUNDARY_EN = (
    "Beyond these caves lies Mitula Shrine.{N}"
    "The next encounter is not available{N}in this chapter. You can return to town.{W1}"
)
BOUNDARY_ZH = "洞窟前方通往密图拉神殿。{N}本章节尚未开放接下来的战斗。{N}你可以返回镇上。{W1}"


def town_animation(visual, library, canonical):
    """Reuse the existing tile substitution with Original fallback, not an HD rebuild."""
    index = load_json(relative_file(library, "index.json"))
    _require(
        index["upstream"] == canonical["upstream"]["commit"]
        and index["rom"].upper() == canonical["romSha256"].upper(),
        "map bank provenance",
    )
    row = next(row for row in index["records"]["maps"] if row["id"] == 15)
    animation = row["animations"]
    _require(
        visual["blocks"] == load_json(relative_file(library, row["blocks"])),
        "map bank block identity",
    )
    _require(
        animation["tileset"] == 76
        and animation["cachedTileCount"] == 64
        and [
            (e["replacementStartTile"], e["tileCount"], e["targetStartTile"], e["counter"])
            for e in animation["entries"]
        ]
        == [(0, 32, 768, 20), (32, 32, 768, 20)],
        "town animation shape",
    )
    stream = relative_file(library, "tileset-76.4bpp").read_bytes()
    _require(len(stream) == 4096, "animation cache length")
    stream = stream[: 64 * 32]
    palette = [md_palette_color(word) for word in index["records"]["palettes"][str(row["palette"])]]
    palette[0] = (0, 0, 0)
    colors = [bytes(palette_index_rgba(palette, i)) for i in range(16)]
    originals = list(block_images(visual))
    phases = []
    for entry in animation["entries"]:
        pieces, changed = phase_blocks(originals, visual["blocks"], entry, stream, colors)
        phases.append(
            dict(
                source=entry["replacementStartTile"],
                ticks=entry["counter"],
                contexts=[],
                blocks=[
                    dict(
                        block=block,
                        original=encode(pieces[block]),
                        hd=encode(pieces[block].resize((96, 96), resample=0)),
                    )
                    for block in sorted(changed)
                ],
            )
        )
    visual["tileAnimation"] = dict(target=768, count=32, capacity=64, phases=phases)


def compose(
    base,
    upstream,
    canonical_path,
    rom,
    catalog_path,
    corpus_path,
    names_path,
    assets,
    asset_manifest,
    map_library,
):
    canonical = checked_canonical(canonical_path, upstream)
    package = load_json(relative_file(base, "world.json"))
    world = package["world"]
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(
        pin["commit"] == canonical["upstream"]["commit"]
        and pin["romSha256"] == canonical["romSha256"],
        "canonical/gameplay mismatch",
    )
    maps = {row["id"]: row for row in world["maps"]}
    _require(
        len(maps) == 57
        and "map-47" in maps
        and not {"map-15", "map-35", "map-0"}.intersection(maps)
        and len(package["encounters"]) == 28,
        "expected selected Battle28 predecessor",
    )
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [15, 35],
        battles=[],
        eventMaps=[15],
        searchMaps=[15, 35],
        itemEventMaps=[15],
        churchSavepointMaps=[15],
        outcomeEgressMap=2,
    )
    compiler = map_compiler(canonical, upstream, selection, [15, 35, 74])
    additions = compile_maps(compiler, canonical, selection, {}, only_maps=[15, 35, 74])
    town, caves, outer = (
        next(row for row in additions if row["id"] == name)
        for name in ("map-15", "map-35", "map-74")
    )
    old = maps["map-74"]["events"][2]
    new = outer["events"][2]
    _require(
        old["kind"] == "warp-frontier"
        and (old["x"], old["y"]) == (52, 20)
        and new["kind"] == "warp"
        and new["map"] == "map-15",
        "doorstep row mismatch",
    )
    maps["map-74"]["events"][2] = new
    for event in town["events"]:
        if event["kind"] in ("interact", "source-zone"):
            _require(event["requiredFlag"] is None, "unexpected existing setup guard")
            event.update(requiredFlag=530, requiredValue=False)
    boundary = {"program": BOUNDARY_PROGRAM, "instruction": 0}
    for ordinal, x in ((10, 15), (11, 16)):
        event = caves["events"][ordinal]
        _require(
            event["kind"] == "warp-frontier" and (event["x"], event["y"]) == (x, 22),
            "cave boundary row mismatch",
        )
        caves["events"][ordinal] = {**event, "kind": "step", "program": boundary}
    for row, palette in zip(
        (town, caves), selected_map_palette_bindings(compiler, [15, 35], rom), strict=True
    ):
        row["basePalette"] = palette["base"]
    world["maps"].extend((town, caves))
    existing = {row["id"] for row in world["programs"]}
    compiled_programs = {row["id"]: row for row in compiler.programs.values()}
    reached = set()

    def references(value):
        if isinstance(value, dict):
            program = value.get("program")
            if isinstance(program, str) and program not in reached and program != BOUNDARY_PROGRAM:
                reached.add(program)
                if program not in existing:
                    references(compiled_programs[program])
            for child in value.values():
                references(child)
        elif isinstance(value, list):
            for child in value:
                references(child)

    references([town, caves])
    new_programs = [
        row for key, row in compiled_programs.items() if key in reached and key not in existing
    ]
    # RunMapSetupEntityEvent installs this NPC's speech before its raw txt calls.
    # These nine no-portrait bodies need the existing live event-speaker binding;
    # raw DisplayText elsewhere (descriptions and the authored stop) stays speakerless.
    for ordinal in range(9):
        program = next(row for row in new_programs if row["id"] == f"map15-entityevent{ordinal}")
        texts = [op for op in program["instructions"] if op["op"] == "show-text"]
        _require(
            len(texts) == 2 and all(op["speaker"] is None for op in texts), "town speech shape"
        )
        for operation in texts:
            operation["useEventSpeaker"] = True
    compiler.sources.add("disasm/code/common/scripting/map/mapsetupsfunctions_1.asm")
    _require(
        not any(i["op"] == "native-call" for row in new_programs for i in row["instructions"]),
        "unimplemented reached program",
    )
    _require(
        BOUNDARY_PROGRAM not in existing
        and all(row["id"] != BOUNDARY_TEXT for row in world["texts"]),
        "authored identity collision",
    )
    new_programs.append(
        dict(
            id=BOUNDARY_PROGRAM,
            source="authored/tristan-chapter-boundary",
            entitiesRunning=False,
            instructions=[
                dict(
                    op="show-text",
                    mode="single",
                    speaker=None,
                    text=BOUNDARY_TEXT,
                    explicitWindows=True,
                    waitForAcknowledgement=False,
                ),
                {"op": "close-text"},
                {"op": "end"},
            ],
        )
    )
    world["programs"].extend(new_programs)
    world["texts"].append({"id": BOUNDARY_TEXT, "text": BOUNDARY_EN})
    visuals = prepare_visuals(
        compiler,
        canonical,
        [town, caves],
        rom,
        assets,
        asset_manifest,
        {},
        audio_cues=("MUSIC_TOWN",),
    )
    town_animation(
        next(row for row in visuals["maps"] if row["map"] == "map-15"), map_library, canonical
    )
    world["presentation"]["maps"].extend(visuals["maps"])
    for kind, identity in (("sprites", "sprite"), ("portraits", "portrait")):
        known = {row[identity] for row in world["presentation"][kind]}
        world["presentation"][kind].extend(
            row for row in visuals[kind] if row[identity] not in known
        )
    include_sources(package, upstream, compiler.sources)

    catalog = load_json(catalog_path)
    _require(
        catalog["package"] == package["package"]
        and catalog["source"] == pin
        and catalog["locale"] == "zh-CN"
        and len(catalog["texts"]) == 2444
        and len(catalog["names"]) == 207,
        "paired predecessor catalog mismatch",
    )
    originals = {row["id"]: row["text"] for row in world["texts"]}
    corpus = _jsonl(corpus_path, lambda row: row["id"])
    known = {row["id"] for row in catalog["texts"]}
    for text in [*range(1979, 1997), *range(4161, 4164)]:
        _require(
            text not in known and corpus[text]["source"] == originals[text],
            "source/catalog row mismatch",
        )
        catalog["texts"].append(_world_row(corpus, text))
    catalog["texts"].append(dict(namespace="world.text", id=BOUNDARY_TEXT, text=BOUNDARY_ZH))
    names = _jsonl(names_path, lambda row: (row["namespace"], row["index"]))
    known_names = {(row["namespace"], row["index"]) for row in catalog["names"]}
    for item in (39, 79):
        key = ("name.item", item)
        _require(key not in known_names, "unexpected existing name")
        target = names[key]["translation"]
        _require(
            isinstance(target, str) and target.strip() and len(target) <= 128, "item name authority"
        )
        catalog["names"].append(dict(namespace="name.item", index=item, text=target))
    return package, catalog


def prepare(args):
    base = args.base.resolve(strict=True)
    output = args.output.resolve()
    _require(
        output.is_relative_to(repo_path("local"))
        and not output.exists()
        and not output.is_relative_to(base),
        "use a fresh independent candidate in this checkout's local/",
    )
    package, catalog = compose(
        base,
        args.upstream,
        args.canonical,
        args.rom,
        args.catalog,
        args.corpus,
        args.names,
        args.asset_root,
        args.asset_manifest,
        args.map_library,
    )
    encoded_catalog = json.dumps(catalog, ensure_ascii=False, separators=(",", ":")).encode("utf-8")
    _require(
        len(encoded_catalog) <= 250 * 1024
        and len(encoded_catalog) - args.catalog.stat().st_size <= 4096,
        "catalog pilot exceeds budget",
    )
    output.mkdir(parents=True)
    for source in base.rglob("*"):
        if (
            not source.is_file()
            or source.name == "world.zh-CN.json"
            and source.parent == base
            or source == base / "world.json"
        ):
            continue
        relative = source.relative_to(base)
        source = relative_file(base, relative.as_posix())
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        os.link(source, target)
    (output / "world.zh-CN.json").write_bytes(encoded_catalog)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
    size = (output / "world.json").stat().st_size
    total = sum(path.stat().st_size for path in output.rglob("*") if path.is_file())
    _require(
        size <= 122 * 1024**2
        and size - (base / "world.json").stat().st_size <= 6 * 1024**2
        and total <= 425 * 1024**2,
        "candidate exceeds measured budget",
    )
    return dict(
        worldBytes=size,
        catalogBytes=len(encoded_catalog),
        candidateBytes=total,
        maps=len(package["world"]["maps"]),
        programs=len(package["world"]["programs"]),
        catalogTexts=len(catalog["texts"]),
        catalogNames=len(catalog["names"]),
    )


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in (
        "base",
        "upstream",
        "canonical",
        "rom",
        "catalog",
        "corpus",
        "names",
        "output",
        "asset-root",
        "map-library",
    ):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--asset-manifest", required=True)
    print(json.dumps(prepare(parser.parse_args())))


if __name__ == "__main__":
    main()
