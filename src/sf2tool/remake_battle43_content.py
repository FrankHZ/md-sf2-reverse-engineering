"""Prepare the standalone Zeon field, connected entry or victory return."""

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
from sf2tool.remake_battle34_programs import ARRIVAL, admit_zeon_return
from sf2tool.remake_battle35_content import mount_actors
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
    transport = prepare_encounter(args.upstream, args.rom.read_bytes(), 43, encounter)
    neutral_table = "disasm/data/battles/global/battleneutralentities.asm"
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", neutral_table,
                    "disasm/sf2enums.asm", "disasm/data/stats/enemies/enemymapsprites.asm",
                    "disasm/code/common/tech/graphics/specialspritesanims.asm",
                    "disasm/data/spritedialogproperties.asm",
                    "disasm/code/gameflow/battle/battlescenes/getbattlescenebackground.asm"],
                   cwd=args.upstream, check=True)
    equates = _equates(args.upstream / "disasm")
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, equates,
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256), battle=43,
    )
    neutral = (args.upstream / neutral_table).read_text(encoding="utf-8").split(
        "battle.w VERSUS_ZEON", 1)[1].split("dc.w TERMINATOR_WORD", 1)[0]
    _require(neutral.split() == ["position", "11,15", "facing", "DOWN", "mapsprite", "ELIS",
                                 "dc.l", "eas_LyingLeft"], "expected the Zeon field neutral")
    scene["fieldDeath"]["neutrals"] = [
        dict(sprite=equates["MAPSPRITE_ELIS"], x=11, y=15, facing=equates["DOWN"],
             completedFlag=543, lyingLeft=True)
    ]
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle43 scene reader budget exceeded")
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
        battle=43, code="VERSUS_ZEON", map_id=59,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output = fresh_output(
        args.output, base, bundle, args.upstream.resolve(), args.library.resolve(),
        args.canonical.resolve().parent, args.corpus.resolve().parent, args.names.resolve().parent,
    )
    compiler = OriginalPrograms(checked_canonical(args.canonical, args.upstream), args.upstream,
                                scene_maps=[59])
    compiler.register_file(ARRIVAL)
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    world = package["world"]
    (gate,) = [m for m in world["maps"] if m["id"] == "map-59"]
    galam, frontier = gate["battles"]
    prior = package["encounters"][-1]
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and prior["placement"] == "inputs/battle42/placement.json"
             and galam["outcome"]["after"]["program"] == "abcs-battle42",
             "expected the pinned Galam aftermath world")
    (route,) = compile_routes(compiler, {"battles": [43]}, args.upstream)[59]
    _require(frontier == dict(encounter=route["encounter"], unlockedFlag=route["unlockedFlag"],
                              completedFlag=route["completedFlag"], unavailable=True),
             "expected the unavailable Zeon route after Galam")
    gate["battles"][1] = route
    (initializer,) = [p for p in world["programs"] if p["id"] == "ms-map59-initfunction"]
    call = admit_zeon_return(compiler, initializer)
    programs = include_approach_programs(compiler, world, [call, route], set())

    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    scenes = read_json(inputs["battleScenes"])
    field = read_json(relative_file(bundle, "field/battlefield.json"))
    _require(placement["battle"] == transport["battle"] == dict(id=43, code="VERSUS_ZEON")
             and transport["map"]["id"] == 59 and scenes["encounter"] == field["encounter"]
             == route["encounter"] and all(gate[k] == v for k, v in field["map"].items())
             and all(doc["provenance"][k] == pin[k] for doc in (placement, transport)
                     for k in ("repository", "commit")), "expected the paired Zeon battlefield")
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scenes["fieldDeath"][group]}

    # The special Zeon sheet is already mounted by the Nazca chapter.
    def zeon(document):
        (row,) = [r for r in document["presentation"]["sprites"] if r["sprite"] == 251]
        return row

    _require(zeon(world) == zeon(field), "Zeon special sprite differs from the paired field")
    mount_actors(args.library, world, sprites - {251}, pin)
    include_sources(package, args.upstream, compiler.sources)
    names = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
             for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     (), names))
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle43/{path.name}" for key, path in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle43"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=43, **receipt, map=59)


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
             and package["encounters"][-1]["placement"] == "inputs/battle43/placement.json",
             "expected the pinned Zeon entry world")
    world = package["world"]
    (gate,) = [m for m in world["maps"] if m["id"] == "map-59"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[59], battles=[43], unavailableBattles=[], outcomeBattles=[43],
                     paidRetreatBattles=[43], outcomeEgressMap={"43": 56}, eventMaps=[59],
                     populationMaps=[59], itemEventMaps=[], searchMaps=[],
                     unavailablePrograms=["cs_615E6"])
    compiler = map_compiler(canonical, args.upstream, selection, [59])
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    for hook in ("battleend", "afterbattle"):
        compiler.register_file(f"disasm/data/battles/entries/battle43/cs_{hook}.asm")
    (route,) = compile_routes(compiler, selection, args.upstream)[59]
    outcome = route.pop("outcome")
    galam, zeon = gate["battles"]
    _require(zeon == route and galam["outcome"]["after"]["program"] == "abcs-battle42",
             "expected the connected Galam and Zeon entry routes")
    zeon["outcome"] = outcome

    (source,) = compile_maps(compiler, canonical, selection, {},
                             selected_setups={59: "ms_map59_flag543"})
    setup_id = "ms-map59-flag543"
    shared = ("layout", "layoutEvents", "entryFlags", "areas", "setup")
    _require(all(source[k] == gate[k] for k in shared)
             and {"flag": 543, "setup": setup_id} in gate["setup"]["variants"]
             and all(s["id"] != setup_id for s in gate.get("setups", [])),
             "expected the unmounted ending setup on the shared Map59 layout")
    # The variant uses the existing party appearances and its own fixed actors and initializer.
    setup = dict(id=setup_id, entities=source["entities"], population=gate["population"],
                 onLoad=source["onLoad"], events=[],
                 input=dict(program="map-59-input", instruction=0))
    gate.setdefault("setups", []).append(setup)
    programs = include_approach_programs(compiler, world, [outcome, setup],
                                         {"cs-615e6", "map-59-input"})
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     (), set()))
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=43, **receipt, map=59)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--rom", type=Path, help="prepare standalone Battle43")
    mode.add_argument("--base", type=Path, help="extend the paired Galam aftermath")
    mode.add_argument("--outcome", type=Path, help="extend the retained Zeon world entry")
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
