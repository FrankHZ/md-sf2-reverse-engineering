"""Prepare the Odd Eye encounter or mount its opening on the Devil's Head route."""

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
    copy_candidate,
    extend_catalog,
    fresh_output,
    include_approach_programs,
    mount_field_maps,
    prepare_battlefield,
    write_candidate,
)
from sf2tool.remake_battle35_content import mount_actors
from sf2tool.remake_battle36_content import open_warps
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
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def opening_route(canonical, upstream, world):
    (maze,) = [m for m in world["maps"] if m["id"] == "map-28"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[28, 41, 54], eventMaps=[54], searchMaps=[], battles=[40],
                     unavailableBattles=[], unavailablePrograms=[], outcomeBattles=[])
    compiler = map_compiler(canonical, upstream, selection, [])
    folder = "disasm/data/battles/entries/battle40"
    compiler.register_file(folder + "/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    routes = compile_routes(compiler, selection, upstream)
    approach, field = compile_maps(compiler, canonical, selection, routes, only_maps=[28, 54])
    _require(open_warps(maze, approach, "map-54") == 1, "expected the labyrinth's north door")
    (obsolete,) = [p for p in world["programs"] if p["id"] == "map-28-warp-0"]
    _require(obsolete["instructions"] == [compiler.native(obsolete["id"], obsolete["source"])],
             "expected the unopened Map54 frontier")
    world["programs"].remove(obsolete)
    world["maps"].append(field)

    # The active-battle runner cannot yet apply the two layout animations. Keep the
    # dispatch targets distinct from the map's flag-driven copies on ordinary load.
    regions = []
    compiler.sources.add("disasm/data/battles/cutscenes/regionactivatedcutscenes.asm")
    for index in (1, 2):
        path = f"{folder}/cs_regiontriggered_{index}.asm"
        symbol = f"rbcs_battle40_{index}"
        compiler.register_file(path)
        program = compiler.frontier(symbol, path + ":" + symbol)
        regions.append({"program": compiler.programs[program]["id"]})
    later = {"map-54-warp-1", *(row["program"] for row in regions)}
    programs = include_approach_programs(compiler, world, [field, *regions], later)
    return compiler, field, programs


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
    return write_candidate(output, package, catalog, programs, previous) | {"battle": 40}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--rom", type=Path, help="prepare the standalone encounter")
    mode.add_argument("--world-entry", type=Path, help="mount the retained encounter")
    for name in ("donor", "controlled-start", "base", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    standalone = (args.donor, args.controlled_start)
    entry = (args.base, args.corpus, args.names)
    if args.world_entry:
        if not all(entry) or any(standalone):
            parser.error("--world-entry requires --base, --corpus and --names")
        result = prepare_entry(args)
    else:
        if not all(standalone) or any(entry):
            parser.error("--rom requires --donor and --controlled-start")
        result = prepare(args)
    print(json.dumps(result, indent=2))
