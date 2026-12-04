"""Bind the nonzero ending wrapper, its castle map script and the zone's tail jump."""

from sf2tool.paths import repo_path
from sf2tool.remake_battle34_content import copy_candidate, write_candidate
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
    return write_candidate(
        output, package, catalog, added, previous, growth_budget=32 * 1024**2
    ) | {
        "battle": 43,
        "map": 20,
    }
