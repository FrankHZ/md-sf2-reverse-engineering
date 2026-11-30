"""Mount Battle27 and Map74 into a fresh, private successor of selected gameplay.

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
from sf2tool.remake_exploration_visuals import source_map_atlas
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_opening_scene import effect, raster
from sf2tool.remake_private_package import include_sources, relative_file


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
    _require("map-71" in maps and "map-74" not in maps, "expected Pacalon predecessor")
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [74],
        battles=[27],
        unavailableBattles=[32],
        outcomeBattles=[27],
        paidRetreatBattles=[27],
        outcomeEgressMap=2,
    )
    selection["eventMaps"] = [*selection["eventMaps"], 74]
    selection["searchMaps"] = [*selection["searchMaps"], 74]
    compiler = map_compiler(canonical, upstream, selection, [71, 74])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = {
            "id": source["symbol"],
            "path": source["path"],
            "operations": compiler.source_operations("disasm/" + source["path"], source["symbol"]),
        }
    compiler.register_file("disasm/data/battles/entries/battle27/cs_battlestart.asm")
    routes = compile_routes(compiler, selection, upstream)
    north, field = compile_maps(compiler, canonical, selection, routes, only_maps=[71, 74])
    old_events = maps["map-71"]["events"]
    _require(
        old_events[2]["kind"] == "warp-frontier"
        and all(
            old == new
            for i, (old, new) in enumerate(zip(old_events, north["events"], strict=True))
            if i != 2
        ),
        "Map71 unrelated warp changed",
    )
    old_events[2] = north["events"][2]
    field["basePalette"] = selected_map_palette_bindings(compiler, [74], rom_path)[0]["base"]
    world["maps"].append(field)
    programs = {row["id"]: row for row in world["programs"]}
    # Existing shared programs are accepted consumers, including their audio selections.
    # Do not recompile another chapter or replace its programs from the older source recipe.
    additions = [row for row in compiler.programs.values() if row["id"] not in programs]
    world["programs"].extend(additions)
    rom = rom_path.read_bytes()
    definition = next(row for row in canonical["maps"] if row["id"] == 74)
    resources = {
        key: {row["id"]: row for row in rows} for key, rows in canonical["resources"].items()
    }
    references = definition["references"]
    areas = resources["areaTables"][references["areaTable"]]["records"]
    _require(all(area["defaultMusic"] == 1 for area in areas), "Map74 music changed")
    world["presentation"]["maps"].append(
        {
            "map": "map-74",
            "music": [{"field": 1, "battle": 1} for _ in areas],
            "atlas": raster(128, 320, source_map_atlas(rom, definition)),
            "scale": 1,
            "blocks": resources["blocksets"][references["blockset"]]["blocks"],
        }
    )
    sprites = world["presentation"]["sprites"]
    _require(not any(row["sprite"] == 110 for row in sprites), "unexpected existing Wyvern sprite")
    wyvern = effect(rom, 110)
    wyvern["speech"] = compiler.equates["SFX_DIALOG_BLEEP_6"]
    sprites.append(wyvern)
    compiler.sources.update(
        (
            "disasm/data/graphics/mapsprites/entries.asm",
            "disasm/data/stats/enemies/enemymapsprites.asm",
            "disasm/code/common/scripting/entity/getentityportaitandspeechsfx.asm",
        )
    )
    include_sources(package, upstream, compiler.sources)

    prior = next(
        row
        for row in package["encounters"]
        if load_json(relative_file(base, row["placement"]))["battle"]["id"] == 26
    )
    donor = load_json(relative_file(base, prior["battleScenes"]))
    scene = load_json(scene_path)
    _require(scene["encounter"] == "battle-27", "expected Battle27 scene")
    _require(
        all(scene[key] == donor[key] for key in ("background", "ground", "terrainScenes")),
        "overworld scenery differs from accepted donor",
    )
    # Keep accepted party/equipment/effect resources. Only Wyvern needs a new body.
    bodies = {(row["side"], row["sprite"], row["palette"], row["item"]) for row in donor["actors"]}
    donor["actors"].extend(
        row
        for row in scene["actors"]
        if row["side"] == "enemy"
        and (row["side"], row["sprite"], row["palette"], row["item"]) not in bodies
    )
    for key, value in scene["rasters"].items():
        donor["rasters"].setdefault(key, value)
    donor["encounter"] = scene["encounter"]
    donor["fieldDeath"]["enemies"] = scene["fieldDeath"]["enemies"]
    donor["texts"]["278"] = scene["texts"]["278"]
    _require(
        all(f"kiwi-flame/frame-{i}" in donor["rasters"] for i in range(6)),
        "missing Original breath group",
    )
    encoded_scene = json.dumps(donor, ensure_ascii=False, separators=(",", ":")).encode()
    _require(len(encoded_scene) < 8 * 1024**2, "scene exceeds reader budget")

    placement = load_json(encounter / "placement.json")
    _require(
        placement["battle"] == {"id": 27, "code": "TO_TRISTAN"}
        and placement["counts"] == {"allies": 12, "enemies": 16, "aiRegions": 4, "aiPoints": 1},
        "expected complete Battle27 encounter",
    )
    package["encounters"].append(
        {
            **{key: prior[key] for key in ("static", "enemies", "gold")},
            **{
                key: "inputs/battle27/" + leaf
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
    for text in (278, 2658, 2659, 2660):
        _require(
            text not in current_ids and corpus[text]["source"] == originals[text],
            "new dialogue/source mismatch",
        )
        catalog["texts"].append(_world_row(corpus, text))
    names = _jsonl(names_path, lambda row: (row["namespace"], row["index"]))
    current_names = {(row["namespace"], row["index"]) for row in catalog["names"]}
    for space, index in (("name.enemy", 46), ("name.spell", 17)):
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
    target = output / "inputs/battle27"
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
    _require(size <= 122 * 1024**2 and total <= 420_000_000, "candidate budget exceeded")
    return {
        "worldBytes": size,
        "sceneBytes": len(encoded_scene),
        "candidateBytes": total,
        "newPrograms": len(additions),
        "encounters": len(package["encounters"]) + 1,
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
    ):
        parser.add_argument("--" + name, type=Path, required=True)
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
            )
        )
    )


if __name__ == "__main__":
    main()
