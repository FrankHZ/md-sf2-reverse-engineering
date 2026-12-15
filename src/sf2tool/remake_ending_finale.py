"""Prepare the source-order castle finale or its deliberate follower staging."""

import argparse
import json
from pathlib import Path

from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle34_content import fresh_output
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_ending_content import ending_inputs
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_exploration_scene import sound_operation
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.remake_promotion_appearances import read_json


def prepare_finale(args):
    base, output, package, _ = ending_inputs(args)
    settings = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    compiler = OriginalPrograms(
        checked_canonical(args.canonical, args.upstream),
        args.upstream,
        settings["controlledEntitySpeed"],
        [20],
        tuple(settings["promotionClasses"]),
    )

    def operations(path, symbol):
        return [(r["opcode"], r["operandText"]) for r in compiler.source_operations(path, symbol)]

    folder = "disasm/data/scripting/map/"
    wrapper = folder + "cs_introendroutine.asm"
    zone = "disasm/data/maps/entries/map20/mapsetups/s3_zoneevents_543.asm"
    caller_name = "Map20_21F_ZoneEvent0"
    _require(
        operations(zone, caller_name)[-4:]
        == [
            ("jsr", "PlayEndingCredits"),
            ("moveq", "#-1,d0"),
            ("jsr", "PlayIntroOrEndCutscene"),
            ("jmp", "(WitchEnd).w"),
        ],
        "ending zone return path",
    )
    prefix = operations(wrapper, "PlayIntroOrEndCutscene")
    vints = [
        "MapPlanes",
        "Entities",
        "ViewData",
        "ScrollingData",
        "Sprites",
        "Windows",
        "MapAnimations",
    ]
    _require(
        prefix[:6]
        == [
            ("move.w", "d0,-(sp)"),
            ("jsr", "(InitializeWindowProperties).w"),
            ("move.b", "#-1,((MOUTH_CONTROL_TOGGLE-$1000000)).w"),
            ("move.b", "#-1,((DEACTIVATE_WINDOW_HIDING-$1000000)).w"),
            ("trap", "#VINT_FUNCTIONS"),
            ("dc.w", "VINTS_CLEAR"),
        ]
        and prefix[6:27]
        == [
            row
            for service in vints
            for row in [
                ("trap", "#VINT_FUNCTIONS"),
                ("dc.w", "VINTS_ADD"),
                ("dc.l", "VInt_Update" + service),
            ]
        ]
        and prefix[27:31]
        == [
            ("move.b", "#NOT_CURRENTLY_IN_BATTLE,((CURRENT_BATTLE-$1000000)).w"),
            ("jsr", "(InitializeExplorationSpritesFrameCounter).w"),
            ("move.w", "(sp)+,d0"),
            ("bne.s", "byte_47F72"),
        ]
        and operations(wrapper, "byte_47F72")
        == [
            ("sndCom", "MUSIC_PIANO_THEME"),
            ("script", "EndCutscene"),
        ]
        and operations(wrapper, "return_47F7C") == [("rts", "")],
        "nonzero ending wrapper",
    )

    world = package["world"]
    existing = {p["id"]: p for p in world["programs"]}
    caller = existing[caller_name.lower().replace("_", "-")]
    entry = existing["playintroorendcutscene-end"]

    def target(program):
        return dict(program=program, instruction=0)

    _require(
        caller["instructions"][-2:]
        == [
            dict(op="call", target=target("playendingcredits")),
            dict(op="call", target=target(entry["id"])),
        ]
        and entry["source"] == wrapper + ":PlayIntroOrEndCutscene"
        and entry["instructions"]
        == [compiler.native("PlayIntroOrEndCutscene(-1)", entry["source"])]
        and "endingCredits" in world["presentation"],
        "expected the returned credits caller",
    )
    compiler.register_file(folder + "cs_end.asm")
    scene = compiler.programs[compiler.compile("EndCutscene")]
    _require(
        all(op["op"] != "native-call" for op in scene["instructions"])
        and scene["instructions"][-1]["op"] == "end-map-script",
        "incomplete castle script",
    )
    witch = "disasm/code/specialscreens/witchend/witchendinit.asm"
    _require(operations(witch, "WitchEnd"), "missing WitchEnd entry")
    frontier = compiler.programs[compiler.frontier("WitchEnd", witch + ":WitchEnd")]
    added = [scene, frontier]
    _require(all(p["id"] not in existing for p in added), "castle finale already mounted")
    world["programs"].extend(added)
    entry["instructions"] = [
        dict(op="activate-entity-updates"),
        sound_operation("MUSIC_PIANO_THEME"),
        dict(op="call", target=target(scene["id"]), activateEntities=True),
        dict(op="end"),
    ]
    caller["instructions"].append(dict(op="jump", target=target(frontier["id"])))
    include_sources(package, args.upstream, compiler.sources)
    command = compiler.number("MUSIC_PIANO_THEME")
    music = args.library / "music" / str(command)
    asset = read_json(relative_file(music, "candidate.json"))["asset"]
    _require(
        (asset["cue"], asset["command"], asset["timerB"]) == ("MUSIC_PIANO_THEME", command, 0xC9)
        and command == 17,
        "expected prepared piano theme",
    )
    previous = copy_candidate(base, output)
    mount_prepared_audio(music, command, output, world["presentation"])
    catalog = relative_file(base, "world.zh-CN.json").read_bytes()
    receipt = write_candidate(
        output, package, catalog, added, previous, growth_budget=32 * 1024**2
    )
    return dict(battle=43, **receipt, map=20)


def prepare_peter_staging(base, catalog, output):
    base = base.resolve(strict=True)
    catalog = relative_file(catalog.parent.resolve(strict=True), catalog.name)
    output = fresh_output(output, base)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][key] == value for key, value in pin.items()),
             "expected the pinned gameplay world")

    scene_id = "endcutscene"
    (scene,) = [p for p in package["world"]["programs"] if p["id"] == scene_id]
    instructions = scene["instructions"]
    insert_at = 4
    _require(
        scene["source"] == "disasm/data/scripting/map/cs_end.asm:EndCutscene"
        and len(instructions) == 121
        and instructions[:3] == [
            dict(op="camera-entity", entity=None),
            dict(op="scene-map", map="map-20", camera=dict(x=19, y=33)),
            dict(op="wait-ticks", ticks=1),
        ]
        and instructions[3]["op"] == "scene-entities"
        and instructions[4]["op"] == "motion"
        and instructions[4]["entity"] == "entity-0"
        and instructions[4]["wait"]
        and instructions[4]["installation"] == "SlotTimer"
        and instructions[11].get("kind") == "FadeIn",
        "expected the unstaged castle program and black setup span",
    )
    population = instructions[3]
    (peter,) = [row for row in population["entities"] if row["id"] == "entity-7"]
    _require(
        peter["position"] == dict(x=63, y=63)
        and peter["facing"] == 3
        and population["position"] == peter["position"]
        and [row for row in population["population"]["followers"]
             if row["flag"] == 67 or row["character"] == 7]
        == [dict(flag=67, character=7, sprite=7)]
        and instructions[86:88] == [
            dict(op="position", entity="entity-7", position=dict(x=23, y=37),
                 facing=3, aliveGuard="ally-7"),
            dict(op="motion", entity="entity-7", wait=False, installation="SlotTimerClearCollision",
                 actions=[
                     dict(op="move", x=0, y=1), dict(op="jump", instruction=2), dict(op="idle"),
                 ]),
        ],
        "expected the parked follower row and guarded fifth entrance",
    )

    def check_locations(node):
        # Named story locations carry a program ID. Entity-action jumps do not.
        if isinstance(node, dict):
            if node.get("program") == scene_id:
                _require(node["instruction"] < insert_at,
                         "castle program location would be shifted by staging")
            for value in node.values():
                check_locations(value)
        elif isinstance(node, list):
            for value in node:
                check_locations(value)

    check_locations(package)
    _require(not (base / "world.zh-CN.json").exists(), "select the separate gameplay role")
    instructions[insert_at:insert_at] = [
        dict(op="branch-flag", flag=67, whenSet=False,
             target=dict(program=scene_id, instruction=insert_at + 2)),
        dict(op="motion", entity="entity-7", wait=False, actions=[dict(op="idle")]),
    ]
    catalog_bytes = catalog.read_bytes()
    previous = copy_candidate(base, output) + len(catalog_bytes)
    result = write_candidate(output, package, catalog_bytes, [], previous, growth_budget=64 * 1024)
    return result | dict(map=20, program=scene_id, insertAt=insert_at, insertedInstructions=2)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Prepare a closed castle staging candidate.")
    parser.add_argument("--stage-peter", action="store_true", required=True)
    parser.add_argument("--base", type=Path, required=True, help="selected gameplay role directory")
    parser.add_argument("--catalog", type=Path, required=True, help="paired display catalog JSON")
    parser.add_argument("--output", type=Path, required=True, help="fresh local destination")
    args = parser.parse_args()
    print(json.dumps(prepare_peter_staging(args.base, args.catalog, args.output), indent=2))
