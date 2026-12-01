"""Mount Battle29 and Map0 into a fresh successor of the selected Tristan package."""

import argparse
import json
import os
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_battles import compile_routes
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
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.texture_extract import md_palette_color, palette_index_rgba

BOUNDARY_TEXT = 60005
BOUNDARY_PROGRAM = "mitula-interior-chapter-boundary"
BOUNDARY_EN = (
    "Mitula Shrine's inner halls are not available{N}in this chapter. You can return south.{W1}"
)
BOUNDARY_ZH = "密图拉神殿内部尚未在本章节开放。{N}你可以向南返回。{W1}"


def shrine_animation(visual, library, canonical):
    """Apply the pinned two-phase Map0 tile substitution to Original and nearest HD."""
    index = load_json(relative_file(library, "index.json"))
    _require(
        index["upstream"] == canonical["upstream"]["commit"]
        and index["rom"].upper() == canonical["romSha256"].upper(),
        "map bank provenance",
    )
    row = next(row for row in index["records"]["maps"] if row["id"] == 0)
    animation = row["animations"]
    _require(
        row["palette"] == 0
        and row["tilesets"] == [5, 255, 40, 41, 42]
        and visual["blocks"] == load_json(relative_file(library, row["blocks"])),
        "Map0 visual identity",
    )
    _require(
        animation["tileset"] == 46
        and animation["cachedTileCount"] == 32
        and [
            (
                entry["replacementStartTile"],
                entry["tileCount"],
                entry["targetStartTile"],
                entry["counter"],
            )
            for entry in animation["entries"]
        ]
        == [(0, 16, 368, 20), (16, 16, 368, 20)],
        "Map0 animation shape",
    )
    stream = relative_file(library, "tileset-46.4bpp").read_bytes()
    _require(len(stream) == 4096, "animation cache length")
    stream = stream[: 32 * 32]
    palette = [md_palette_color(word) for word in index["records"]["palettes"]["0"]]
    palette[0] = (0, 0, 0)
    colors = [bytes(palette_index_rgba(palette, index)) for index in range(16)]
    originals = list(block_images(visual))
    phases = []
    for entry in animation["entries"]:
        pieces, changed = phase_blocks(originals, visual["blocks"], entry, stream, colors)
        phases.append(
            {
                "source": entry["replacementStartTile"],
                "ticks": entry["counter"],
                "contexts": [],
                "blocks": [
                    {
                        "block": block,
                        "original": encode(pieces[block]),
                        "hd": encode(pieces[block].resize((96, 96), resample=0)),
                    }
                    for block in sorted(changed)
                ],
            }
        )
    visual["tileAnimation"] = {"target": 368, "count": 16, "capacity": 32, "phases": phases}


def compose(args):
    canonical = checked_canonical(args.canonical, args.upstream)
    package = load_json(relative_file(args.base, "world.json"))
    world = package["world"]
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(
        pin["commit"] == canonical["upstream"]["commit"]
        and pin["romSha256"] == canonical["romSha256"],
        "canonical/gameplay mismatch",
    )
    maps = {row["id"]: row for row in world["maps"]}
    _require(
        len(maps) == 59
        and "map-35" in maps
        and "map-0" not in maps
        and len(package["encounters"]) == 28,
        "expected selected Tristan predecessor",
    )
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [0],
        battles=[29],
        unavailableBattles=[],
        outcomeBattles=[29],
        paidRetreatBattles=[29],
        outcomeEgressMap={"29": 15},
    )
    selection["eventMaps"] = [*selection["eventMaps"], 0]
    selection["searchMaps"] = [*selection["searchMaps"], 0]
    compiler = map_compiler(canonical, args.upstream, selection, [0, 35])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = {
            "id": source["symbol"],
            "path": source["path"],
            "operations": compiler.source_operations("disasm/" + source["path"], source["symbol"]),
        }
    compiler.register_file("disasm/data/battles/entries/battle29/cs_beforebattle.asm")
    routes = compile_routes(compiler, selection, args.upstream)
    compiled = compile_maps(compiler, canonical, selection, routes, only_maps=[0, 35])
    field, caves = (
        next(row for row in compiled if row["id"] == identity) for identity in ("map-0", "map-35")
    )
    existing_caves = maps["map-35"]["events"]
    _require(
        len(existing_caves) == len(caves["events"]) == 12
        and existing_caves[:10] == caves["events"][:10],
        "unrelated Map35 event changed",
    )
    for ordinal, x in ((10, 15), (11, 16)):
        old, new = existing_caves[ordinal], caves["events"][ordinal]
        _require(
            old["kind"] == "step"
            and old["program"]["program"] == "tristan-shrine-chapter-boundary"
            and (old["x"], old["y"]) == (x, 22)
            and new["kind"] == "warp"
            and new["map"] == "map-0",
            "Map35 exterior admission row mismatch",
        )
        existing_caves[ordinal] = new
    boundary = {"program": BOUNDARY_PROGRAM, "instruction": 0}
    for ordinal, x in ((0, 14), (1, 15)):
        event = field["events"][ordinal]
        _require(
            event["kind"] == "warp-frontier" and (event["x"], event["y"]) == (x, 11),
            "Map0 northern boundary row mismatch",
        )
        field["events"][ordinal] = {**event, "kind": "step", "program": boundary}
    field["basePalette"] = selected_map_palette_bindings(compiler, [0], args.rom)[0]["base"]
    world["maps"].append(field)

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

    references([field, routes])
    programs = [
        row
        for identity, row in compiled_programs.items()
        if identity in reached and identity not in existing
    ]
    _require(
        not any(
            operation["op"] == "native-call"
            for row in programs
            for operation in row["instructions"]
        ),
        "unimplemented reached program",
    )
    _require(
        BOUNDARY_PROGRAM not in existing
        and all(row["id"] != BOUNDARY_TEXT for row in world["texts"]),
        "authored identity collision",
    )
    programs.append(
        {
            "id": BOUNDARY_PROGRAM,
            "source": "authored/mitula-interior-chapter-boundary",
            "entitiesRunning": False,
            "instructions": [
                {
                    "op": "show-text",
                    "mode": "single",
                    "speaker": None,
                    "text": BOUNDARY_TEXT,
                    "explicitWindows": True,
                    "waitForAcknowledgement": False,
                },
                {"op": "close-text"},
                {"op": "end"},
            ],
        }
    )
    world["programs"].extend(programs)
    world["texts"].append({"id": BOUNDARY_TEXT, "text": BOUNDARY_EN})
    visuals = prepare_visuals(
        compiler,
        canonical,
        [field],
        args.rom,
        args.asset_root,
        args.asset_manifest,
        {},
        audio_candidates=(args.audio_root / "music" / "40" / "candidate.json",),
        battles=(29,),
        audio_cues=("MUSIC_MITULA_SHRINE",),
    )
    shrine_animation(visuals["maps"][0], args.map_library, canonical)
    world["presentation"]["maps"].extend(visuals["maps"])
    for kind, identity in (("sprites", "sprite"), ("portraits", "portrait")):
        known = {row[identity] for row in world["presentation"][kind]}
        world["presentation"][kind].extend(
            row for row in visuals[kind] if row[identity] not in known
        )
    include_sources(package, args.upstream, compiler.sources)

    prior = next(
        row
        for row in package["encounters"]
        if load_json(relative_file(args.base, row["placement"]))["battle"]["id"] == 28
    )
    donor = load_json(relative_file(args.base, prior["battleScenes"]))
    scene = load_json(args.scene)
    _require(scene["encounter"] == "battle-29" and "fieldDeath" in scene, "expected Battle29 scene")
    donor["actors"] = [row for row in donor["actors"] if row["side"] == "ally"] + [
        row for row in scene["actors"] if row["side"] == "enemy"
    ]
    for key, value in scene["rasters"].items():
        donor["rasters"].setdefault(key, value)
    donor.pop("terrainScenes", None)
    for key in ("background", "ground", "encounter"):
        donor[key] = scene[key]
    donor["fieldDeath"]["enemies"] = scene["fieldDeath"]["enemies"]
    donor["fieldDeath"].pop("neutrals", None)
    encoded_scene = json.dumps(donor, ensure_ascii=False, separators=(",", ":")).encode()
    _require(len(encoded_scene) < 8 * 1024**2, "scene exceeds reader budget")

    placement = load_json(args.encounter / "placement.json")
    _require(
        placement["battle"] == {"id": 29, "code": "OUTSIDE_MITULA_SHRINE"}
        and placement["counts"] == {"allies": 12, "enemies": 15, "aiRegions": 4, "aiPoints": 2},
        "expected complete Battle29 encounter",
    )
    package["encounters"].append(
        {
            **{key: prior[key] for key in ("static", "enemies", "gold")},
            **{
                key: "inputs/battle29/" + leaf
                for key, leaf in (
                    ("placement", "placement.json"),
                    ("scene", "scene.json"),
                    ("terrain", "terrain.bin"),
                    ("battleScenes", "battle-scenes.json"),
                )
            },
        }
    )
    catalog = load_json(args.catalog)
    _require(
        catalog["package"] == package["package"]
        and catalog["source"] == pin
        and catalog["locale"] == "zh-CN"
        and len(catalog["texts"]) == 2466
        and len(catalog["names"]) == 209,
        "paired Tristan catalog mismatch",
    )
    originals = {row["id"]: row["text"] for row in world["texts"]}
    corpus = _jsonl(args.corpus, lambda row: row["id"])
    known = {row["id"] for row in catalog["texts"]}
    for text in range(2718, 2760):
        _require(
            text not in known and corpus[text]["source"] == originals[text],
            "new dialogue/source mismatch",
        )
        catalog["texts"].append(_world_row(corpus, text))
    catalog["texts"].append({"namespace": "world.text", "id": BOUNDARY_TEXT, "text": BOUNDARY_ZH})
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    current_names = {(row["namespace"], row["index"]) for row in catalog["names"]}
    for index in (21, 22):
        key = ("name.enemy", index)
        _require(key not in current_names, "unexpected existing display name")
        target = names[key]["translation"]
        _require(
            isinstance(target, str) and target.strip() and len(target) <= 128,
            "name authority",
        )
        catalog["names"].append({"namespace": key[0], "index": key[1], "text": target})
    return package, catalog, len(programs), encoded_scene


def prepare(args):
    args.base = args.base.resolve(strict=True)
    output = args.output.resolve()
    _require(
        output.is_relative_to(repo_path("local"))
        and not output.exists()
        and not output.is_relative_to(args.base),
        "use a fresh independent candidate in this checkout's local/",
    )
    package, catalog, program_count, encoded_scene = compose(args)
    encoded_catalog = json.dumps(catalog, ensure_ascii=False, separators=(",", ":")).encode()
    _require(len(encoded_catalog) < 256 * 1024, "catalog exceeds reader budget")
    output.mkdir(parents=True)
    for source in args.base.rglob("*"):
        if not source.is_file() or source in (
            args.base / "world.json",
            args.base / "world.zh-CN.json",
        ):
            continue
        relative = source.relative_to(args.base)
        source = relative_file(args.base, relative.as_posix())
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        os.link(source, target)
    mount_prepared_audio(
        args.audio_root / "music" / "40", 40, output, package["world"]["presentation"]
    )
    target = output / "inputs/battle29"
    target.mkdir()
    for leaf in ("placement.json", "scene.json", "terrain.bin"):
        os.link(relative_file(args.encounter, leaf), target / leaf)
    (target / "battle-scenes.json").write_bytes(encoded_scene)
    (output / "world.zh-CN.json").write_bytes(encoded_catalog)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
    size = (output / "world.json").stat().st_size
    total = sum(path.stat().st_size for path in output.rglob("*") if path.is_file())
    _require(size <= 122 * 1024**2 and total <= 450 * 1024**2, "candidate budget exceeded")
    return {
        "worldBytes": size,
        "catalogBytes": len(encoded_catalog),
        "sceneBytes": len(encoded_scene),
        "candidateBytes": total,
        "newPrograms": program_count,
        "maps": len(package["world"]["maps"]),
        "encounters": len(package["encounters"]),
        "catalogTexts": len(catalog["texts"]),
        "catalogNames": len(catalog["names"]),
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in (
        "base",
        "upstream",
        "canonical",
        "rom",
        "encounter",
        "scene",
        "catalog",
        "corpus",
        "names",
        "output",
        "asset-root",
        "audio-root",
        "map-library",
    ):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--asset-manifest", required=True)
    print(json.dumps(prepare(parser.parse_args())))


if __name__ == "__main__":
    main()
