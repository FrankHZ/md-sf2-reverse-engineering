"""Prepare the Ancient Tower exploration visit or its standalone Battle41 encounter."""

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
    return write_candidate(output, package, catalog, programs, previous,
                           growth_budget=1024**2) | {"battle": 41, "map": 56}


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


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--base", type=Path, help="extend the Odd Eye exploration candidate")
    mode.add_argument("--rom", type=Path, help="prepare standalone Battle41")
    for name in ("donor", "controlled-start", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    if args.rom:
        if not (args.donor and args.controlled_start) or args.corpus or args.names:
            parser.error("--rom takes --donor and --controlled-start")
        result = prepare_standalone(args)
    else:
        if not (args.corpus and args.names) or args.donor or args.controlled_start:
            parser.error("--base takes --corpus and --names")
        result = prepare(args)
    print(json.dumps(result, indent=2))
