"""Prepare the Geshp encounter and its southern road, aftermath and field return."""

import argparse
import json
import shutil
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded, mount_scene, prepared_family
from sf2tool.remake_battle34_content import (
    extend_catalog,
    fresh_output,
    include_approach_programs,
    prepare_battlefield,
    prepared_map_indices,
)
from sf2tool.remake_battle35_content import mount_actors
from sf2tool.remake_battle36_content import open_warps
from sf2tool.remake_battle_scene_content import battle_scene_backdrops
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    retail = args.rom.read_bytes()
    transport = prepare_encounter(args.upstream, retail, 38, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    _, backgrounds = battle_scene_backdrops(lambda addr, size: retail[addr:addr + size], 38)
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256),
        battle=38, terrain_backgrounds=backgrounds,
    )
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle38 scene reader budget exceeded")
    scenes = output / "scenes/battle-scenes.json"
    scenes.parent.mkdir()
    scenes.write_bytes(data)
    start = output / "start/controlled-start.json"
    start.parent.mkdir()
    shutil.copyfile(args.controlled_start, start)
    field = prepare_battlefield(
        argparse.Namespace(upstream=args.upstream, library=args.library, encounter=encounter,
                           battle_scenes=scenes, canonical=args.canonical, controlled_start=start,
                           output=output / "field"),
        battle=38, code="VERSUS_GESHP", map_id=66,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def southern_road_routes(upstream, canonical, *, outcome=False):
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[77, 66], battles=[38], eventMaps=[], searchMaps=[],
                     unavailableBattles=[], unavailablePrograms=[],
                     outcomeBattles=[38] if outcome else [])
    if outcome:
        selection.update(outcomeEgressMap={"38": 38}, paidRetreatBattles=[38])
    compiler = map_compiler(canonical, upstream, selection, [])
    compiler.register_file("disasm/data/battles/entries/battle38/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    if outcome:
        compiler.register_file("disasm/data/battles/entries/battle38/cs_afterbattle.asm")
    return compiler, selection, compile_routes(compiler, selection, upstream)


def open_southern_road(upstream, canonical, world, field):
    maps = {row["id"]: row for row in world["maps"]}
    west, south = maps["map-77"], maps["map-66"]
    _require(west["battle"]["encounter"] == "battle-37" and west["battle"].get("outcome")
             and field["encounter"] == "battle-38"
             and all(south[key] == value for key, value in field["map"].items())
             and [row["encounter"] for row in south["battles"]]
             == ["battle-2", "battle-3", "battle-4", "battle-6"],
             "expected Battle37 return and original Map66 battle scan")

    compiler, selection, routes = southern_road_routes(upstream, canonical)
    north_rows, south_rows = compile_maps(compiler, canonical, selection, routes)
    _require(open_warps(west, north_rows, "map-66") == 1, "expected Map77 south scroll")
    # Map66's earlier flag-switched exit occupies two runtime rows. The frontier
    # still names the original source row, independent of its runtime index.
    [(index, previous)] = [(i, event) for i, event in enumerate(south["events"])
                           if event.get("program", {}).get("program") == "map-66-warp-9"]
    [north_scroll] = [event for event in south_rows["events"] if event.get("map") == "map-77"]
    _require(previous["kind"] == "warp-frontier" and all(previous[key] == north_scroll[key]
             for key in ("x", "y", "marker", "requiredFlag", "requiredValue")),
             "expected Map66 north scroll frontier")
    south["events"][index] = north_scroll
    (route,) = routes[66]
    south["battles"].append(route)
    return compiler, include_approach_programs(compiler, world, [route], set())


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output = fresh_output(args.output, base, bundle, args.upstream.resolve(),
                          args.library.resolve(), args.canonical.resolve().parent,
                          args.corpus.resolve().parent, args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    prior = package["encounters"][-1]
    _require(pin["repository"] == ACCEPTED_UPSTREAM_REPOSITORY
             and pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and prior["placement"] == "inputs/battle37/placement.json", "expected Battle37 world")
    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    scene = read_json(inputs["battleScenes"])
    _require(placement["battle"] == transport["battle"] == dict(id=38, code="VERSUS_GESHP")
             and transport["map"]["id"] == 66 and scene["encounter"] == "battle-38"
             and all(doc["provenance"][key] == pin[key] for doc in (placement, transport)
                     for key in ("repository", "commit")), "expected admitted Battle38 transport")
    world = package["world"]
    field = read_json(relative_file(bundle, "field/battlefield.json"))
    compiler, programs = open_southern_road(args.upstream, canonical, world, field)
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"].get(group, [])}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    enemies = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3003, 3012), enemies))
    _require(len(catalog) <= 512 * 1024, "Battle38 catalog reader budget")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle38/{source.name}" for key, source in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle38"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=38, **receipt)


def prepare_outcome(args):
    base = args.outcome.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(pin["repository"] == ACCEPTED_UPSTREAM_REPOSITORY
             and pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and package["encounters"][-1]["placement"] == "inputs/battle38/placement.json",
             "expected pinned Battle38 world-entry candidate")
    world = package["world"]
    (field,) = [row for row in world["maps"] if row["id"] == "map-66"]
    compiler, _, routes = southern_road_routes(args.upstream, canonical, outcome=True)
    (route,) = routes[66]
    (entry,) = [row for row in field["battles"] if row["encounter"] == route["encounter"]]
    outcome = route.pop("outcome")
    _require(entry == route, "expected unchanged Battle38 entry without outcome")
    entry["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    sprites = {actor["sprite"] for program in programs for op in program["instructions"]
               if op["op"] == "scene-entities" for actor in op["entities"]}
    # tintMap and flickerOnce use the prepared indexed terrain and palette for Map66.
    maps = prepared_family(args.library, "maps", pin)
    terrain = next(row for row in maps["maps"] if row["id"] == 66)
    visual = next(row for row in world["presentation"]["maps"] if row["map"] == field["id"])
    visual["scenePalette"] = prepared_map_indices(
        args.library / "maps", terrain["tilesets"], maps["palettes"][str(terrain["palette"])]
    )
    # Geshp swaps sprites during the ring attack and the eas_Die action.
    sprites.update(compiler.number(name) for name in ("MAPSPRITE_OBJECT3", "MAPSPRITE_EFFECT1"))
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3012, 3029), {("name.ally", 0)}))
    _require(len(catalog) <= 512 * 1024, "Battle38 catalog reader budget")
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=2 * 1024**2)
    return dict(battle=38, **receipt)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--rom", type=Path, help="prepare the standalone encounter")
    mode.add_argument("--world-entry", type=Path, help="mount the retained standalone encounter")
    mode.add_argument("--outcome", type=Path, help="extend the retained world-entry candidate")
    for name in ("donor", "controlled-start", "base", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    standalone_inputs = (args.donor, args.controlled_start)
    entry_inputs = (args.base, args.corpus, args.names)
    if args.world_entry:
        if not all(entry_inputs) or any(standalone_inputs):
            parser.error("--world-entry requires --base, --corpus and --names")
        result = prepare_entry(args)
    elif args.outcome:
        if not args.corpus or not args.names or any((*standalone_inputs, args.base)):
            parser.error("--outcome requires --corpus and --names")
        result = prepare_outcome(args)
    else:
        if not all(standalone_inputs) or any(entry_inputs):
            parser.error("--rom requires --donor and --controlled-start")
        result = prepare(args)
    print(json.dumps(result, indent=2))
