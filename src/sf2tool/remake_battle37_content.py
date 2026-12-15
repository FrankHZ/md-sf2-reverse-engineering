"""Prepare the Red Baron encounter, its western Galam entry and Lemon aftermath."""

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
    prepare_battlefield,
)
from sf2tool.remake_battle35_content import mount_actors
from sf2tool.remake_battle_scene_content import battle_scene_backdrops
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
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
    transport = prepare_encounter(args.upstream, retail, 37, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    _, backgrounds = battle_scene_backdrops(lambda addr, size: retail[addr:addr + size], 37)
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256),
        battle=37, terrain_backgrounds=backgrounds,
    )
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle37 scene reader budget exceeded")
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
        battle=37, code="VERSUS_RED_BARON", map_id=77,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def western_road_route(upstream, canonical, *, outcome=False):
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[77], battles=[37], unavailableBattles=[], unavailablePrograms=[],
                     outcomeBattles=[37] if outcome else [])
    if outcome:
        selection.update(outcomeEgressMap={"37": 45}, paidRetreatBattles=[37])
    compiler = map_compiler(canonical, upstream, selection, [])
    compiler.register_file("disasm/data/battles/entries/battle37/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    if outcome:
        compiler.register_file("disasm/data/battles/entries/battle37/cs_afterbattle.asm")
    (route,) = compile_routes(compiler, selection, upstream)[77]
    return compiler, route


def open_western_road(upstream, canonical, world, field):
    maps = {row["id"]: row for row in world["maps"]}
    west = maps["map-77"]
    visual = next(row for row in world["presentation"]["maps"] if row["map"] == west["id"])
    (standalone_visual,) = field["presentation"]["maps"]
    _require(maps["map-53"]["battle"].get("outcome") and field["encounter"] == "battle-37"
             and all(west[key] == value for key, value in field["map"].items())
             and all(visual[key] == value for key, value in standalone_visual.items()),
             "expected Battle36 return and admitted Map77 battlefield")
    compiler, route = western_road_route(upstream, canonical)
    frontier = {key: route[key] for key in ("encounter", "unlockedFlag", "completedFlag")}
    _require(west["battle"] == dict(frontier, unavailable=True),
             "expected unopened Red Baron route")
    west["battle"] = route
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
             and prior["placement"] == "inputs/battle36/placement.json", "expected Battle36 world")
    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    scene = read_json(inputs["battleScenes"])
    _require(placement["battle"] == transport["battle"] == dict(id=37, code="VERSUS_RED_BARON")
             and transport["map"]["id"] == 77 and scene["encounter"] == "battle-37"
             and all(doc["provenance"][key] == pin[key] for doc in (placement, transport)
                     for key in ("repository", "commit")), "expected admitted Battle37 transport")
    world = package["world"]
    field = read_json(relative_file(bundle, "field/battlefield.json"))
    compiler, programs = open_western_road(args.upstream, canonical, world, field)
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"].get(group, [])}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    enemies = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(2956, 2972), enemies))
    _require(len(catalog) <= 512 * 1024, "Battle37 catalog reader budget")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle37/{source.name}" for key, source in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle37"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=37, **receipt)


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
             and package["encounters"][-1]["placement"] == "inputs/battle37/placement.json",
             "expected pinned Battle37 world-entry candidate")
    world = package["world"]
    (field,) = [row for row in world["maps"] if row["id"] == "map-77"]
    compiler, route = western_road_route(args.upstream, canonical, outcome=True)
    outcome = route.pop("outcome")
    _require(field["battle"] == route, "expected unchanged Battle37 entry without outcome")
    field["battle"]["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    # The scene declares an ally selector. Its walking sprite and portrait come from
    # the ally appearance table, just as they do when the session allocates Lemon.
    lemon = compiler.number("ALLY_LEMON")
    lemon_sprite = next(row["sprite"] for row in compiler.initial_ally_sprites()
                        if row["character"] == lemon)
    mount_actors(args.library, world, {lemon_sprite}, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(2972, 3003), {("name.ally", lemon), ("name.ally", 0)}))
    _require(len(catalog) <= 512 * 1024, "Battle37 catalog reader budget")
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=37, **receipt)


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
