"""Prepare the independent Versus All Bosses encounter and its Map63 battlefield."""

import argparse
import json
import shutil
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded, mount_scene
from sf2tool.remake_battle34_content import (
    extend_catalog,
    fresh_output,
    mount_field_maps,
    prepare_battlefield,
    project_area,
)
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter, savepoints
from sf2tool.remake_exploration_content import checked_canonical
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
    transport = prepare_encounter(args.upstream, args.rom.read_bytes(), 0, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--",
                    "disasm/sf2enums.asm", "disasm/data/stats/enemies/enemymapsprites.asm",
                    "disasm/code/common/tech/graphics/specialspritesanims.asm",
                    "disasm/data/spritedialogproperties.asm",
                    "disasm/code/gameflow/battle/battlescenes/getbattlescenebackground.asm"],
                   cwd=args.upstream, check=True)
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256), battle=0,
    )
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle00 scene reader budget exceeded")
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
        battle=0, code="VERSUS_ALL_BOSSES", map_id=63,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def connect(args):
    base, donor = args.base.resolve(strict=True), args.world_entry.resolve(strict=True)
    output = fresh_output(args.output, base, donor, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent)
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    canonical = checked_canonical(args.canonical, args.upstream)
    compiler = OriginalPrograms(canonical, args.upstream)
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    compiler.register_file("disasm/data/battles/entries/battle00/cs_afterbattle.asm")
    (route,) = compile_routes(compiler, {"battles": [0]}, args.upstream)[63]
    after = compiler.programs[compiler.compile("abcs_battle00")]
    source = (args.upstream / after["source"].split(":")[0]).read_text(encoding="utf-8")
    lines = source.split("abcs_battle00:", 1)[1].splitlines()
    body = [line.partition(";")[0].strip() for line in lines]
    _require([line.split() for line in body if line] == [
        ["textCursor", "466"], ["playSound", "MUSIC_ITEM"], ["nextSingleText", "$FF,ENTITY_NONE"],
        ["hideText"], ["csc_end"]], "unexpected after00 instructions")
    # This FF speakerless line has no actor or portrait. Its logical text and explicit
    # close run on the battle board. EndGame has already removed the field services.
    ops = after["instructions"]
    after["instructions"] = [ops[0], ops[1], next(op for op in ops if op["op"] == "show-text"),
                             {"op": "close-text"}, {"op": "end"}]
    after["entitiesRunning"] = False
    def loc(program):
        return dict(program=program, instruction=0)

    route["resetAfterBonus"] = dict(
        after=loc(after["id"]), defeated=loc("ms-empty"), defeat=loc("source-ordinary-defeat"),
        joinMember=0, paidRetreat=True, savepoints=list(savepoints(compiler).values()),
    )
    package = read_json(relative_file(base, "world.json"))
    world = package["world"]
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and len(package["encounters"]) == 43 and "endingWitch" in world["presentation"]
             and not any(m["id"] == "map-63" for m in world["maps"]), "expected ending candidate")
    inputs = {key: relative_file(donor, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"))}
    placement, scene = read_json(inputs["placement"]), read_json(inputs["scene"])
    field = read_json(relative_file(donor, "field/battlefield.json"))
    region = dict(id=63, x=0, y=12, width=32, height=36, triggerX=255, triggerY=255)
    scene_encounter = read_json(inputs["battleScenes"])["encounter"]
    _require(placement["battle"] == scene["battle"] == dict(id=0, code="VERSUS_ALL_BOSSES")
             and scene["map"] == region
             and scene_encounter == field["encounter"] == route["encounter"]
             and all(doc["provenance"][key] == pin[key] for doc in (placement, scene)
                     for key in ("repository", "commit")), "expected paired Battle00")
    board = field["map"]
    refs = next(row["references"] for row in canonical["maps"] if row["id"] == 63)
    areas = next(row["records"] for row in canonical["resources"]["areaTables"]
                 if row["id"] == refs["areaTable"])
    _require(board["id"] == "map-63" and board["areas"] == [project_area(area) for area in areas],
             "Map63 area mismatch")
    board.update(entities=[], events=[], onLoad=loc("ms-empty"), battle=route, setup=None)
    mount_field_maps(args.library, canonical, world, [board], pin)
    visual = world["presentation"]["maps"][-1]
    _require(all(visual[k] == v for k, v in field["presentation"]["maps"][0].items()),
             "Map63 visual mismatch")
    world["maps"].append(board)
    world["programs"].append(after)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     [466], set()))
    _require(len(catalog) <= 512 * 1024, "bonus catalog reader budget")
    prior = package["encounters"][-1]
    encounter = {key: prior[key] for key in ("static", "enemies", "gold")}
    encounter.update((key, "inputs/battle00/" + path.name) for key, path in inputs.items())
    package["encounters"].append(encounter)
    previous = copy_candidate(base, output)
    directory = output / "inputs/battle00"
    directory.mkdir()
    for path in inputs.values():
        shutil.copyfile(path, directory / path.name)
    receipt = write_candidate(output, package, catalog, [after], previous)
    return dict(battle=0, **receipt, map=63)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--rom", type=Path)
    mode.add_argument("--base", type=Path)
    for name in ("donor", "controlled-start", "world-entry", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    standalone = (args.donor, args.controlled_start)
    connected = (args.world_entry, args.corpus, args.names)
    if args.rom and all(standalone) and not any(connected):
        result = prepare(args)
    elif args.base and all(connected) and not any(standalone):
        result = connect(args)
    else:
        parser.error("--rom requires --donor/--controlled-start; "
                     "--base requires --world-entry/--corpus/--names")
    print(json.dumps(result, indent=2))
