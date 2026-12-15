"""Prepare the Ancient Tower visit, Battle41, its outcome or the connected stairway."""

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
from sf2tool.remake_battle33_content import encoded, mount_scene
from sf2tool.remake_battle34_content import (
    extend_catalog,
    fresh_output,
    include_approach_programs,
    mount_field_maps,
    prepare_battlefield,
)
from sf2tool.remake_battle35_content import mount_actors
from sf2tool.remake_battle36_content import open_warps
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    base = args.base.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    field = maps["map-54"]
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and field["battle"]["encounter"] == "battle-40" and field["battle"].get("outcome")
             and "map-56" not in maps, "expected the pinned Odd Eye outcome predecessor")

    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[54, 56], eventMaps=[56], searchMaps=[56], itemEventMaps=[56],
                     churchSavepointMaps=[56], battles=[], unavailableBattles=[41],
                     unavailablePrograms=[])
    compiler = map_compiler(canonical, args.upstream, selection, [56])
    routes = compile_routes(compiler, selection, args.upstream)
    approach, tower = compile_maps(compiler, canonical, selection, routes, only_maps=[54, 56])
    _require(open_warps(field, approach, "map-56") == 1, "expected the Map54 northern exit")
    frontier = "map-54-warp-1"
    (obsolete,) = [p for p in world["programs"] if p["id"] == frontier]
    _require(obsolete["instructions"] == [compiler.native(frontier, obsolete["source"])],
             "expected the unopened tower entrance")
    world["programs"].remove(obsolete)
    programs = include_approach_programs(compiler, world, [tower], {"map-56-warp-1"})
    world["maps"].append(tower)
    mount_field_maps(args.library, canonical, world, [tower], pin)
    mount_actors(args.library, world, {e["sprite"] for e in tower["entities"]}, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3604, 3613), {("name.ally", 0), ("name.ally", 7)}))
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=1024**2)
    return dict(battle=41, **receipt, map=56)


def prepare_standalone(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    transport = prepare_encounter(args.upstream, args.rom.read_bytes(), 41, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256), battle=41,
    )
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle41 scene reader budget exceeded")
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
        battle=41, code="OUTSIDE_ANCIENT_TOWER", map_id=56,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def tower_route(canonical, upstream, *, outcome=False):
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[56], battles=[41], unavailableBattles=[], unavailablePrograms=[],
                     outcomeBattles=[])
    if outcome:
        selection.update(outcomeBattles=[41], outcomeEgressMap={"41": 56}, paidRetreatBattles=[41])
    compiler = map_compiler(canonical, upstream, selection, [])
    compiler.register_file("disasm/data/battles/entries/battle41/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    (route,) = compile_routes(compiler, selection, upstream)[56]
    return compiler, route


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output = fresh_output(args.output, base, bundle, args.upstream.resolve(),
                          args.library.resolve(), args.canonical.resolve().parent,
                          args.corpus.resolve().parent, args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    world = package["world"]
    (tower,) = [row for row in world["maps"] if row["id"] == "map-56"]
    prior = package["encounters"][-1]
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and prior["placement"] == "inputs/battle40/placement.json"
             and tower["battle"] == dict(encounter="battle-41", triggerY=24, unlockedFlag=441,
                                         completedFlag=541, unavailable=True),
             "expected the Ancient Tower visit with its unopened Y24 encounter")

    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    scene = read_json(inputs["battleScenes"])
    field = read_json(relative_file(bundle, "field/battlefield.json"))
    _require(placement["battle"] == transport["battle"] == dict(id=41, code="OUTSIDE_ANCIENT_TOWER")
             and transport["map"]["id"] == 56 and scene["encounter"] == field["encounter"]
             == "battle-41" and all(tower[key] == value for key, value in field["map"].items())
             and all(doc["provenance"][key] == pin[key] for doc in (placement, transport)
                     for key in ("repository", "commit")), "expected paired tower battlefield")

    compiler, route = tower_route(canonical, args.upstream)
    tower["battle"] = route
    programs = include_approach_programs(compiler, world, [route], set())
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"].get(group, [])}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    enemies = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3083, 3088), enemies))
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle41/{path.name}" for key, path in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle41"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=41, **receipt, map=56)


def prepare_outcome(args):
    base = args.outcome.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle41/placement.json",
             "expected the pinned Battle41 world entry")
    world = package["world"]
    (tower,) = [row for row in world["maps"] if row["id"] == "map-56"]
    compiler, route = tower_route(canonical, args.upstream, outcome=True)
    outcome = route.pop("outcome")
    _require(tower["battle"] == route, "expected unchanged Battle41 entry without outcome")
    tower["battle"]["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     (), {("name.item", 97)}))
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=1024**2)
    return dict(battle=41, **receipt, map=56)


def prepare_stairway(args):
    base = args.stairway.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(),
                          args.canonical.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    tower, stairway = maps["map-56"], maps["map-60"]
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle41/placement.json"
             and tower["battle"]["encounter"] == "battle-41" and tower["battle"].get("outcome"),
             "expected the pinned Battle41 outcome")

    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[56, 60], unavailablePrograms=[])
    compiler = map_compiler(canonical, args.upstream, selection, [])
    exterior, interior = compile_maps(compiler, canonical, selection, {})
    _require(open_warps(tower, exterior, "map-60") == 1, "expected the tower's north stair")

    # The inherited flag-switched Map58 exit expands one source row before the return.
    (return_index,) = [i for i, row in enumerate(stairway["events"])
                       if row.get("program") == dict(program="map-60-warp-22", instruction=0)]
    previous = stairway["events"][return_index]
    (landing,) = [row for row in interior["events"] if row.get("map") == "map-56"]
    trigger_fields = ("x", "y", "marker", "requiredFlag", "requiredValue")
    _require(previous["kind"] == "warp-frontier"
             and all(previous[key] == landing[key] for key in trigger_fields),
             "expected the matching stairway return frontier")
    stairway["events"][return_index] = landing

    for number, index in ((56, 1), (60, 22)):
        symbol = f"map-{number}-warp-{index}"
        source = f"Map{number}s6_WarpEvents[{index}]"
        (obsolete,) = [p for p in world["programs"] if p["id"] == symbol]
        _require(obsolete["source"] == source
                 and obsolete["instructions"] == [compiler.native(symbol, source)],
                 "expected a single native frontier for " + source)
        world["programs"].remove(obsolete)
        compiler.sources.add(f"disasm/data/maps/entries/map{number}/6-warp-events.asm")
    include_sources(package, args.upstream, compiler.sources)
    catalog = relative_file(base, "world.zh-CN.json").read_bytes()
    size = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, [], size,
                              growth_budget=1024**2)
    return dict(battle=41, **receipt, map=60)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--base", type=Path, help="extend the Odd Eye outcome or Ancient Tower visit")
    mode.add_argument("--rom", type=Path, help="prepare standalone Battle41")
    mode.add_argument("--outcome", type=Path, help="extend the retained Battle41 world entry")
    mode.add_argument("--stairway", type=Path, help="open the stairs from the Battle41 outcome")
    for name in ("library", "donor", "controlled-start", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    parser.add_argument("--world-entry", type=Path, help="admit standalone Battle41 into --base")
    args = parser.parse_args()
    if args.stairway:
        if any((args.library, args.donor, args.controlled_start, args.world_entry,
                args.corpus, args.names)):
            parser.error("--stairway takes only the upstream, canonical and output paths")
        result = prepare_stairway(args)
    elif args.outcome:
        if not (args.corpus and args.names) or any(
            (args.library, args.donor, args.controlled_start, args.world_entry)
        ):
            parser.error("--outcome takes --corpus and --names")
        result = prepare_outcome(args)
    elif not args.library:
        parser.error("--rom and --base require --library")
    elif args.rom:
        if not (args.donor and args.controlled_start) or any(
            (args.corpus, args.names, args.world_entry)
        ):
            parser.error("--rom takes --donor and --controlled-start")
        result = prepare_standalone(args)
    else:
        if not (args.corpus and args.names) or args.donor or args.controlled_start:
            parser.error("--base takes --corpus and --names")
        result = prepare_entry(args) if args.world_entry else prepare(args)
    print(json.dumps(result, indent=2))
