"""Mount Battle28 and Map47 into a fresh, private successor of selected gameplay.

Prepared encounter and scene inputs come from the existing pinned-source producers.
Only the successor world, added scene and paired catalog are written independently.
"""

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
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file


def prepare(
    base,
    upstream,
    canonical_path,
    rom_path,
    encounter,
    scene_path,
    catalog_path,
    corpus_path,
    names_path,
    output,
    asset_root,
    asset_manifest,
    audio_root,
):
    base = base.resolve(strict=True)
    output = output.resolve()
    if not output.is_relative_to(repo_path("local")) or output.exists():
        raise ValueError("use a fresh candidate in this checkout's local/")
    if output.is_relative_to(base):
        raise ValueError("candidate must be independent of the selected input")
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
    _require("map-74" in maps and "map-47" not in maps, "expected Battle27 predecessor")
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [47],
        battles=[28],
        unavailableBattles=[27, 32],
        outcomeBattles=[28],
        paidRetreatBattles=[28],
        outcomeEgressMap=2,
    )
    selection["eventMaps"] = [*selection["eventMaps"], 47, 74]
    selection["searchMaps"] = [*selection["searchMaps"], 74]
    compiler = map_compiler(canonical, upstream, selection, [47, 74])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = {
            "id": source["symbol"],
            "path": source["path"],
            "operations": compiler.source_operations("disasm/" + source["path"], source["symbol"]),
        }
    for leaf in ("cs_beforebattle.asm", "cs_afterbattle.asm"):
        compiler.register_file("disasm/data/battles/entries/battle28/" + leaf)
    routes = compile_routes(compiler, selection, upstream)
    compiled = compile_maps(compiler, canonical, selection, routes, only_maps=[47, 74])
    field, overworld = (
        next(row for row in compiled if row["id"] == name) for name in ("map-47", "map-74")
    )
    old_events = maps["map-74"]["events"]
    changes = []
    for index, (old, new) in enumerate(zip(old_events, overworld["events"], strict=True)):
        if old != new:
            _require(
                old["kind"] == "warp-frontier" and new.get("map") == "map-47",
                "unrelated Map74 event changed",
            )
            changes.append(index)
            old_events[index] = new
    _require(len(changes) == 2, "expected both bridge entrances")
    field["basePalette"] = selected_map_palette_bindings(compiler, [47], rom_path)[0]["base"]
    world["maps"].append(field)
    programs = {row["id"]: row for row in world["programs"]}
    additions = [row for row in compiler.programs.values() if row["id"] not in programs]
    world["programs"].extend(additions)
    visuals = prepare_visuals(
        compiler,
        canonical,
        [field],
        rom_path,
        asset_root,
        asset_manifest,
        {},
        battles=(28,),
        audio_cues=("MUSIC_TOWN",),
    )
    world["presentation"]["maps"].extend(visuals["maps"])
    for kind, identity in (("sprites", "sprite"), ("portraits", "portrait")):
        existing = {row[identity] for row in world["presentation"][kind]}
        world["presentation"][kind].extend(
            row for row in visuals[kind] if row[identity] not in existing
        )
    include_sources(package, upstream, compiler.sources)

    prior = next(
        row
        for row in package["encounters"]
        if load_json(relative_file(base, row["placement"]))["battle"]["id"] == 27
    )
    donor = load_json(relative_file(base, prior["battleScenes"]))
    scene = load_json(scene_path)
    _require(scene["encounter"] == "battle-28", "expected Battle28 scene")
    # Retain the accepted complete party and its equipment/effect resources.
    donor["actors"] = [row for row in donor["actors"] if row["side"] == "ally"] + [
        row for row in scene["actors"] if row["side"] == "enemy"
    ]
    for key, value in scene["rasters"].items():
        donor["rasters"].setdefault(key, value)
    donor.pop("terrainScenes", None)
    for key in ("background", "ground", "encounter"):
        donor[key] = scene[key]
    donor["fieldDeath"]["enemies"] = scene["fieldDeath"]["enemies"]
    donor["fieldDeath"]["neutrals"] = scene["fieldDeath"]["neutrals"]
    encoded_scene = json.dumps(donor, ensure_ascii=False, separators=(",", ":")).encode()
    _require(len(encoded_scene) < 8 * 1024**2, "scene exceeds reader budget")

    placement = load_json(encounter / "placement.json")
    _require(
        placement["battle"] == {"id": 28, "code": "PANGOAT_VALLEY_BRIDGE"}
        and placement["counts"] == {"allies": 12, "enemies": 16, "aiRegions": 3, "aiPoints": 1},
        "expected complete Battle28 encounter",
    )
    package["encounters"].append(
        {
            **{key: prior[key] for key in ("static", "enemies", "gold")},
            **{
                key: "inputs/battle28/" + leaf
                for key, leaf in (
                    ("placement", "placement.json"),
                    ("scene", "scene.json"),
                    ("terrain", "terrain.bin"),
                    ("battleScenes", "battle-scenes.json"),
                )
            },
        }
    )
    catalog = load_json(catalog_path)
    _require(
        catalog["package"] == package["package"]
        and catalog["source"] == pin
        and catalog["locale"] == "zh-CN",
        "paired catalog identity mismatch",
    )
    originals = {row["id"]: row["text"] for row in world["texts"]}
    corpus = _jsonl(corpus_path, lambda row: row["id"])
    current_ids = {row["id"] for row in catalog["texts"]}
    for text in range(2661, 2718):
        _require(
            text not in current_ids and corpus[text]["source"] == originals[text],
            "new dialogue/source mismatch",
        )
        catalog["texts"].append(_world_row(corpus, text))
    names = _jsonl(names_path, lambda row: (row["namespace"], row["index"]))
    current_names = {(row["namespace"], row["index"]) for row in catalog["names"]}
    for space, index in (("name.enemy", 20),):
        _require((space, index) not in current_names, "unexpected existing display name")
        target = names[space, index]["translation"]
        _require(
            isinstance(target, str) and target.strip() and len(target) <= 128,
            "missing display-name authority",
        )
        catalog["names"].append({"namespace": space, "index": index, "text": target})
    encoded_catalog = json.dumps(catalog, ensure_ascii=False, separators=(",", ":")).encode()
    _require(len(encoded_catalog) <= 256 * 1024, "catalog exceeds reader budget")

    output.mkdir(parents=True)
    for original in base.rglob("*"):
        if not original.is_file() or original in (base / "world.json", base / "world.zh-CN.json"):
            continue
        relative = original.relative_to(base)
        original = relative_file(base, relative.as_posix())
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        os.link(original, target)
    for command in (71, 94):
        mount_prepared_audio(
            audio_root / "sfx" / str(command), command, output, world["presentation"]
        )
    target = output / "inputs/battle28"
    target.mkdir()
    for leaf in ("placement.json", "scene.json", "terrain.bin"):
        os.link(relative_file(encounter, leaf), target / leaf)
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
        "sceneBytes": len(encoded_scene),
        "candidateBytes": total,
        "newPrograms": len(additions),
        "additionalEncounters": len(package["encounters"]),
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
    ):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--asset-manifest", required=True)
    args = parser.parse_args()
    print(
        json.dumps(
            prepare(
                args.base,
                args.upstream,
                args.canonical,
                args.rom,
                args.encounter,
                args.scene,
                args.catalog,
                args.corpus,
                args.names,
                args.output,
                args.asset_root,
                args.asset_manifest,
                args.audio_root,
            )
        )
    )


if __name__ == "__main__":
    main()
