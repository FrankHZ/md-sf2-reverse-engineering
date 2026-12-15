"""Prepare the Odd Eye encounter, labyrinth entry, region scenes and field return."""

import argparse
import filecmp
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
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    transport = prepare_encounter(args.upstream, args.rom.read_bytes(), 40, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256), battle=40,
    )
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle40 scene reader budget exceeded")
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
        battle=40, code="VERSUS_ODD_EYE", map_id=54,
    )
    canonical = checked_canonical(args.canonical, args.upstream)
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[54], eventMaps=[54], searchMaps=[])
    compiler = map_compiler(canonical, args.upstream, selection, [])
    (map_row,) = compile_maps(compiler, canonical, selection, {}, only_maps=[54])
    field["battlefieldBytes"] = bind_battlefield(output, region_programs(compiler), map_row)
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def battle_routes(canonical, upstream, *, outcome=False):
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[28, 41, 54], eventMaps=[54], searchMaps=[], battles=[40],
                     unavailableBattles=[], unavailablePrograms=[], outcomeBattles=[])
    compiler = map_compiler(canonical, upstream, selection, [])
    folder = "disasm/data/battles/entries/battle40"
    compiler.register_file(folder + "/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    if outcome:
        selection.update(outcomeBattles=[40], outcomeEgressMap={"40": 38}, paidRetreatBattles=[40])
        compiler.register_file(folder + "/cs_afterbattle.asm")
    return compiler, selection, compile_routes(compiler, selection, upstream)


def opening_route(canonical, upstream, world):
    (maze,) = [m for m in world["maps"] if m["id"] == "map-28"]
    compiler, selection, routes = battle_routes(canonical, upstream)
    approach, field = compile_maps(compiler, canonical, selection, routes, only_maps=[28, 54])
    _require(open_warps(maze, approach, "map-54") == 1, "expected the labyrinth's north door")
    (obsolete,) = [p for p in world["programs"] if p["id"] == "map-28-warp-0"]
    _require(obsolete["instructions"] == [compiler.native(obsolete["id"], obsolete["source"])],
             "expected the unopened Map54 frontier")
    world["programs"].remove(obsolete)
    world["maps"].append(field)

    regions = [{"program": row["id"]} for row in region_programs(compiler)]
    programs = include_approach_programs(compiler, world, [field, *regions], {"map-54-warp-1"})
    return compiler, field, programs


def region_programs(compiler):
    compiler.sources.add("disasm/data/battles/cutscenes/regionactivatedcutscenes.asm")
    paths = [f"disasm/data/battles/entries/battle40/cs_regiontriggered_{i}.asm" for i in (1, 2)]
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", *paths],
                   cwd=compiler.upstream, check=True)
    programs = []
    for index, path in enumerate(paths, 1):
        symbol = f"rbcs_battle40_{index}"
        compiler.register_file(path)
        row = compiler.programs[compiler.compile(symbol)]
        _require(row["source"] == f"{path}:{symbol}"
                 and all(op["op"] != "native-call" for op in row["instructions"]),
                 "incomplete Odd Eye region program")
        programs.append(row)
    return programs


def bind_battlefield(bundle, programs, map_row):
    path = relative_file(bundle, "field/battlefield.json")
    field = read_json(path)
    _require(field["encounter"] == "battle-40" and field["map"]["id"] == map_row["id"] == "map-54"
             and field["map"]["layout"] == map_row["layout"],
             "expected the paired Odd Eye battlefield")
    field["map"]["layoutEvents"] = map_row["layoutEvents"]
    field["battleStory"] = dict(programs=programs, texts=[])
    data = encoded(field)
    _require(len(data) <= 2 * 1024**2, "battlefield reader budget exceeded")
    path.write_bytes(data)
    return len(data)


def prepare_regions(args):
    world_root = args.regions.resolve(strict=True)
    standalone = args.base.resolve(strict=True)
    output = fresh_output(args.output, world_root, standalone, args.upstream.resolve(),
                          args.canonical.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    compiler = OriginalPrograms(canonical, args.upstream)
    programs = region_programs(compiler)
    package = read_json(relative_file(world_root, "world.json"))
    _require(package["provenance"]["commit"] == ACCEPTED_UPSTREAM_COMMIT and
             package["encounters"][-1]["placement"] == "inputs/battle40/placement.json",
             "expected the accepted Odd Eye opening")
    for source in ("encounter/placement.json", "encounter/scene.json", "encounter/terrain.bin",
                   "scenes/battle-scenes.json"):
        member = relative_file(world_root, "inputs/battle40/" + Path(source).name)
        _require(filecmp.cmp(member, relative_file(standalone, source), shallow=False),
                 "mismatched predecessor pair")
    world = package["world"]
    for row in programs:
        (prior,) = [p for p in world["programs"] if p["id"] == row["id"]]
        symbol = row["source"].rsplit(":", 1)[1]
        _require(prior["source"] == row["source"] and
                 prior["instructions"] == [compiler.native(symbol, row["source"])],
                 "expected source-labelled region frontier")
        prior.update(row)
    include_sources(package, args.upstream, compiler.sources)
    (field,) = [m for m in world["maps"] if m["id"] == "map-54"]
    candidate = output / "candidate"
    previous = copy_candidate(world_root, candidate)
    catalog = relative_file(world_root, "world.zh-CN.json").read_bytes()
    receipt = write_candidate(candidate, package, catalog, programs, previous)
    receipt["replacedPrograms"] = receipt.pop("newPrograms")
    bundle = output / "standalone"
    shutil.copytree(standalone, bundle)
    size = bind_battlefield(bundle, programs, field)
    total = sum(p.stat().st_size for p in bundle.rglob("*") if p.is_file())
    return dict(battle=40, **receipt, battlefieldBytes=size, standaloneBytes=total)


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output = fresh_output(
        args.output, base, bundle, args.upstream.resolve(), args.library.resolve(),
        args.canonical.resolve().parent, args.corpus.resolve().parent, args.names.resolve().parent,
    )
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    prior = package["encounters"][-1]
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and prior["placement"] == "inputs/battle39/placement.json", "expected Battle39 world")
    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    scene = read_json(inputs["battleScenes"])
    _require(placement["battle"] == transport["battle"] == dict(id=40, code="VERSUS_ODD_EYE")
             and transport["map"]["id"] == 54 and scene["encounter"] == "battle-40"
             and all(doc["provenance"][key] == pin[key] for doc in (placement, transport)
                     for key in ("repository", "commit")), "expected admitted Odd Eye encounter")
    world = package["world"]
    compiler, field, programs = opening_route(canonical, args.upstream, world)
    mount_field_maps(args.library, canonical, world, [field], pin)
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"].get(group, [])}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    enemies = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3036, 3065), enemies))
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle40/{source.name}" for key, source in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle40"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=40, **receipt)


def prepare_outcome(args):
    base = args.outcome.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle40/placement.json",
             "expected the pinned Odd Eye world")
    world = package["world"]
    (field,) = [row for row in world["maps"] if row["id"] == "map-54"]
    compiler, _, routes = battle_routes(canonical, args.upstream, outcome=True)
    (route,) = routes[54]
    outcome = route.pop("outcome")
    _require(field["battle"] == route, "expected unchanged Odd Eye entry without outcome")
    field["battle"]["outcome"] = outcome
    regions = [{"program": f"rbcs-battle40-{i}"} for i in (1, 2)]
    programs = include_approach_programs(compiler, world, [outcome, *regions], set())
    sprites = {actor["sprite"] for row in programs for op in row["instructions"]
               if op["op"] == "scene-entities" for actor in op["entities"]}
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3065, 3083), {("name.ally", 0), ("name.ally", 7),
                                                         ("name.item", 7), ("name.item", 68)}))
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=1024**2)
    return dict(battle=40, **receipt)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--regions", type=Path, help="update the retained Battle40 pair")
    mode.add_argument("--outcome", type=Path, help="extend the retained region-enabled world")
    mode.add_argument("--rom", type=Path, help="prepare the standalone encounter")
    mode.add_argument("--world-entry", type=Path, help="mount the retained encounter")
    for name in ("donor", "controlled-start", "base", "corpus", "names", "library"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    standalone = (args.donor, args.controlled_start)
    entry = (args.base, args.corpus, args.names)
    if args.regions:
        if not args.base:
            parser.error("--regions requires --base pointing to the standalone bundle")
        result = prepare_regions(args)
    elif not args.library:
        parser.error("initial preparation requires --library")
    elif args.outcome:
        if not args.corpus or not args.names or any((*standalone, args.base)):
            parser.error("--outcome requires --corpus and --names")
        result = prepare_outcome(args)
    elif args.world_entry:
        if not all(entry) or any(standalone):
            parser.error("--world-entry requires --base, --corpus and --names")
        result = prepare_entry(args)
    else:
        if not all(standalone) or any(entry):
            parser.error("--rom requires --donor and --controlled-start")
        result = prepare(args)
    print(json.dumps(result, indent=2))
