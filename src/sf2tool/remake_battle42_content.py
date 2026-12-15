"""Prepare the standalone Galam encounter, its world entry or its outcome."""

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
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    transport = prepare_encounter(args.upstream, args.rom.read_bytes(), 42, encounter)
    neutral_table = "disasm/data/battles/global/battleneutralentities.asm"
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", neutral_table,
                    "disasm/sf2enums.asm", "disasm/data/stats/enemies/enemymapsprites.asm"],
                   cwd=args.upstream, check=True)
    equates = _equates(args.upstream / "disasm")
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, equates,
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256), battle=42,
    )
    neutral = (args.upstream / neutral_table).read_text(encoding="utf-8").split(
        "battle.w VERSUS_GALAM", 1)[1].split("dc.w TERMINATOR_WORD", 1)[0]
    _require(neutral.split() == ["position", "13,15", "facing", "DOWN", "mapsprite", "ELIS",
                                 "dc.l", "eas_LyingLeft"], "expected the Galam field neutral")
    scene["fieldDeath"]["neutrals"] = [
        dict(sprite=equates["MAPSPRITE_ELIS"], x=13, y=15, facing=equates["DOWN"],
             completedFlag=542, lyingLeft=True)
    ]
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle42 scene reader budget exceeded")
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
        battle=42, code="VERSUS_GALAM", map_id=59,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def galam_routes(canonical, upstream, *, outcome=False):
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[58, 59, 60], battles=[42], unavailableBattles=[43],
                     unavailablePrograms=[], outcomeBattles=[])
    compiler = map_compiler(canonical, upstream, selection, [])
    compiler.register_file("disasm/data/battles/entries/battle42/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    if outcome:
        compiler.register_file("disasm/data/battles/entries/battle42/cs_afterbattle.asm")
        selection.update(outcomeBattles=[42], outcomeEgressMap={"42": 56}, paidRetreatBattles=[42])
    return compiler, selection, compile_routes(compiler, selection, upstream)


def open_galam_entry(canonical, upstream, world, stairs, gate):
    compiler, selection, routes = galam_routes(canonical, upstream)
    (compiled,) = compile_maps(compiler, canonical, selection, routes, only_maps=[60])
    # The inherited exit already contains the clear-F999 branch immediately after the frontier.
    symbol = "map-60-switched-58"
    (index,) = [i for i, row in enumerate(stairs["events"])
                if row.get("program") == dict(program=symbol, instruction=0)]
    (switched,) = [row for row in compiled["events"] if row.get("map") == "map-59"]
    clear = stairs["events"][index + 1]
    _require(clear == dict(switched, map="map-58", requiredValue=False)
             and all(stairs["events"][index][k] == switched[k]
                     for k in ("x", "y", "marker", "requiredFlag", "requiredValue")),
             "expected the paired Map60 SwitchMap exit")
    stairs["events"][index] = switched
    (frontier,) = [row for row in world["programs"] if row["id"] == symbol]
    _require(frontier["instructions"] == [compiler.native(symbol, "SwitchMap:58:999:59")],
             "expected the unopened Map59 transfer")
    world["programs"].remove(frontier)
    _require(gate["battle"] is None and "battles" not in gate, "expected unopened Galam routes")
    gate["battles"] = routes[59]
    return compiler, include_approach_programs(compiler, world, gate["battles"], set())


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output = fresh_output(args.output, base, bundle, args.upstream.resolve(),
                          args.library.resolve(), args.canonical.resolve().parent,
                          args.corpus.resolve().parent, args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    gate = maps["map-59"]
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    prior = package["encounters"][-1]
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and prior["placement"] == "inputs/battle41/placement.json"
             and any(row.get("map") == "map-60" for row in maps["map-56"]["events"]),
             "expected the pinned Ancient Tower stairway")
    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    scene = read_json(inputs["battleScenes"])
    field = read_json(relative_file(bundle, "field/battlefield.json"))
    _require(placement["battle"] == transport["battle"] == dict(id=42, code="VERSUS_GALAM")
             and transport["map"]["id"] == 59 and scene["encounter"] == field["encounter"]
             == "battle-42" and all(gate[key] == value for key, value in field["map"].items())
             and all(doc["provenance"][key] == pin[key] for doc in (placement, transport)
                     for key in ("repository", "commit")), "expected paired Galam battlefield")
    compiler, programs = open_galam_entry(canonical, args.upstream, world, maps["map-60"], gate)
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"][group]}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    names = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
             for row in placement["entities"] if row["kind"] == "enemy"}
    names.add(("name.ally", compiler.number("ALLY_LEMON")))
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3088, 3106), names))
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle42/{path.name}" for key, path in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle42"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=42, **receipt, map=59)


def prepare_outcome(args):
    base = args.outcome.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle42/placement.json",
             "expected the pinned Galam world entry")
    world = package["world"]
    (gate,) = [m for m in world["maps"] if m["id"] == "map-59"]
    compiler, _, routes = galam_routes(canonical, args.upstream, outcome=True)
    galam, zeon = routes[59]
    outcome = galam.pop("outcome")
    _require(gate["battles"] == [galam, zeon], "expected unchanged Map59 entry routes")
    gate["battles"][0]["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    sprites = {op["sprite"] for program in programs for op in program["instructions"]
               if op["op"] == "sprite"}
    mount_actors(args.library, world, sprites, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3106, 3147), {("name.ally", 0), ("name.ally", 7)}))
    previous = copy_candidate(base, output)
    for cue, timer in (("MUSIC_FINAL_BATTLE", 0xCD), ("MUSIC_ZEON_ATTACK", 0xCA)):
        command = compiler.number(cue)
        directory = args.library / "music" / str(command)
        asset = read_json(relative_file(directory, "candidate.json"))["asset"]
        _require((asset["cue"], asset["command"], asset["timerB"]) == (cue, command, timer),
                 "expected prepared music: " + cue)
        mount_prepared_audio(directory, command, output, world["presentation"])
    # The two prepared WAVs occupy 37.7 MiB together.
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=40 * 1024**2)
    return dict(battle=42, **receipt, map=59)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--rom", type=Path, help="prepare standalone Battle42")
    mode.add_argument("--base", type=Path, help="extend the retained Ancient Tower stairway")
    mode.add_argument("--outcome", type=Path, help="extend the retained Galam world entry")
    for name in ("donor", "controlled-start", "world-entry", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    if args.rom:
        if not (args.donor and args.controlled_start) or any(
            (args.world_entry, args.corpus, args.names)
        ):
            parser.error("--rom takes --donor and --controlled-start")
        result = prepare(args)
    elif args.outcome:
        if not (args.corpus and args.names) or any(
            (args.world_entry, args.donor, args.controlled_start)
        ):
            parser.error("--outcome takes --corpus and --names")
        result = prepare_outcome(args)
    else:
        if not (args.world_entry and args.corpus and args.names) or any(
            (args.donor, args.controlled_start)
        ):
            parser.error("--base takes --world-entry, --corpus and --names")
        result = prepare_entry(args)
    print(json.dumps(result, indent=2))
