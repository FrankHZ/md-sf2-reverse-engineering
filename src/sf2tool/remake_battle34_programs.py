"""Finite named Nazca crew, Orb and voyage procedure lowering."""

from sf2tool.h2.battle_global_data import _tokens

CREW_SOURCE = "disasm/code/common/scripting/map/headquartersfunctions.asm"
MAP = "disasm/data/maps/entries/map37/mapsetups/"
CREW = "InitializeNazcaShipForceMembers"
ARRIVAL = "disasm/data/maps/entries/map59/mapsetups/s6_initfunction.asm"


def _shape(rows):
    return [(row["opcode"], _tokens(row["operandText"])) for row in rows]


def _require(rows, expected):
    shape = [(line.partition(" ")[0], _tokens(line.partition(" ")[2])) for line in expected]
    if _shape(rows) != shape:
        raise ValueError("Nazca named procedure shape changed")


def _location(symbol, index=0):
    return {"program": symbol.lower().replace("_", "-"), "instruction": index}


def _call(compiler, symbol, script=False):
    return {
        "op": "call",
        "target": _location(compiler.compile(symbol)),
        **({"activateEntities": True} if script else {}),
    }


def _init(compiler, relative, symbol, rows):
    later = symbol == "ms_map37_flag999_InitFunction"
    scene, flag, branch = ("cs_5FABC", 256, "bne.s") if later else ("cs_5FA9C", 836, "beq.s")
    _require(
        rows,
        [
            f"jsr {CREW}",
            f"chkFlg {flag}",
            f"{branch} @Return",
            f"script {scene}",
            *(["setFlg 256"] if later else []),
            "@Return:",
            "rts",
        ],
    )
    return [
        *initialize(compiler, relative, symbol),
        {
            "op": "branch-flag",
            "flag": flag,
            "whenSet": later,
            "target": _location(symbol, 4 if later else 3),
        },
        _call(compiler, scene, True),
        *([{"op": "set-flag", "flag": 256, "value": True}] if later else []),
        {"op": "end"},
    ]


def _arrival(compiler, rows):
    scenes = ["cs_5EB44", "cs_5EBFC", "cs_5ED06", "cs_5EDB8", "cs_5EF60"]
    _require(
        rows,
        [
            "chkFlg 999",
            "bne.s byte_5EB18",
            *[f"script {s}" for s in scenes],
            "setFlg 999",
            "move.b #MAP_DOJO,((EGRESS_MAP-$1000000)).w",
            *[f"setFlg {flag}" for flag in (436, 440, 442, 443)],
            "rts",
        ],
    )
    _require(
        compiler.source_operations(ARRIVAL, "byte_5EB18"),
        ["chkFlg 443", "beq.s return_5EB24", "script cs_5EB26"],
    )
    _require(compiler.source_operations(ARRIVAL, "return_5EB24"), ["rts"])
    symbol = "ms_map59_InitFunction"
    return [
        {"op": "branch-flag", "flag": 999, "whenSet": True, "target": _location(symbol, 13)},
        *[_call(compiler, scene, True) for scene in scenes],
        {"op": "set-flag", "flag": 999, "value": True},
        {"op": "egress-map", "map": "map-" + str(compiler.number("MAP_DOJO"))},
        *[{"op": "set-flag", "flag": flag, "value": True} for flag in (436, 440, 442, 443)],
        {"op": "end"},
        {"op": "branch-flag", "flag": 443, "whenSet": False, "target": _location(symbol, 15)},
        compiler.native("nazca-future-zeon-entry", ARRIVAL + ":byte_5EB18"),
        {"op": "end"},
    ]


def admit_zeon_return(compiler, initializer):
    """Open the held-F443 arm of an already mounted Nazca initializer."""
    _require(compiler.source_operations(ARRIVAL, "byte_5EB18"),
             ["chkFlg 443", "beq.s return_5EB24", "script cs_5EB26"])
    _require(compiler.source_operations(ARRIVAL, "cs_5EB26"),
             ["executeSubroutine csub_5EB34", "warp MAP_ZEON_BATTLEFIELD,13,34,UP", "csc_end"])
    ops = initializer["instructions"]
    frontier = compiler.native("nazca-future-zeon-entry", ARRIVAL + ":byte_5EB18")
    if ops[13:] != [
        {"op": "branch-flag", "flag": 443, "whenSet": False,
         "target": _location("ms_map59_InitFunction", 15)}, frontier, {"op": "end"},
    ]:
        raise ValueError("expected the held-F443 Map59 initializer frontier")
    ops[14] = _call(compiler, "cs_5EB26", script=True)
    return ops[14]


def _orb(compiler, rows):
    from sf2tool.remake_exploration_services import raw_display_text

    _require(
        rows,
        [
            "chkFlg 999",
            "bne.s return_5FA86",
            "move.w #ITEM_SKY_ORB,((DIALOGUE_NAME_INDEX_1-$1000000)).w",
            "chkFlg 836",
            "bne.s byte_5FA76",
            "txt 3373",
            "clsTxt",
            "move.w ((CURRENT_SPEECH_SFX-$1000000)).w,((SPEECH_SFX_COPY-$1000000)).w",
            "move.w #128,d0",
            "jsr GetEntityPortaitAndSpeechSfx",
            "move.w d1,((CURRENT_PORTRAIT-$1000000)).w",
            "move.w d2,((CURRENT_SPEECH_SFX-$1000000)).w",
            "jsr DisplayCurrentPortrait",
            "txt 3374",
            "bra.s loc_5FA84",
        ],
    )
    path = MAP + "s5_itemevents.asm"
    _require(
        compiler.source_operations(path, "byte_5FA76"), ["txt 3375", "clsTxt", "script cs_5FB6A"]
    )
    _require(compiler.source_operations(path, "loc_5FA84"), ["moveq #-1,d6"])
    _require(compiler.source_operations(path, "return_5FA86"), ["rts"])
    name = "Map37_ItemEvent0"
    return [
        {"op": "branch-flag", "flag": 999, "whenSet": True, "target": _location(name, 14)},
        {"op": "name-dialogue-item", "item": compiler.number("ITEM_SKY_ORB")},
        {"op": "branch-flag", "flag": 836, "whenSet": True, "target": _location(name, 10)},
        {"op": "text-cursor", "text": 3373},
        raw_display_text(),
        {"op": "close-text"},
        {"op": "open-portrait", "entity": "entity-128", "flags": 0},
        {"op": "text-cursor", "text": 3374},
        raw_display_text(),
        {"op": "jump", "target": _location(name, 14)},
        {"op": "text-cursor", "text": 3375},
        raw_display_text(),
        {"op": "close-text"},
        _call(compiler, "cs_5FB6A", True),
        {"op": "end"},
    ]


def _ship(compiler, relative, symbol, rows):
    departure = relative == MAP + "scripts.asm"
    arrival = relative == ARRIVAL
    if not (departure or arrival):
        return None
    layer = "((ENTITY_SPECIAL_SPRITE_LAYER-$1000000)).w"
    scroll = "((MAP_AREA_LAYER2_AUTOSCROLL_X-$1000000)).w"
    if (departure and symbol == "sub_5FD5E") or (arrival and symbol == "csub_5F326"):
        _require(rows, [f"move.b #$18,{layer}", "rts"])
        return [{"op": "entity-layer", "entity": "entity-128", "layer": 24}, {"op": "end"}]
    if arrival and symbol in ("sub_5F31E", "sub_5F32E"):
        first = symbol == "sub_5F31E"
        _require(
            rows, [f"move.b #{-16 if first else -8},{scroll}", "nop", *([] if first else ["rts"])]
        )
        return [
            {"op": "plane-autoscroll", "axis": 2, "value": -16 if first else -8, "relative": False},
            *([_call(compiler, "csub_5F326")] if first else []),
            {"op": "end"},
        ]
    loops = {
        "sub_5FD7C": ("loc_5FD82", "$17", 24, 4, "addq.b", layer),
        "sub_5F16C": ("loc_5F16E", "23", 24, 2, "subq.b", layer),
        "sub_5F338": ("loc_5F33A", "$F", 16, 4, "subq.b", scroll),
    }
    if symbol in loops and departure == (symbol == "sub_5FD7C"):
        label, count_text, count, delay, opcode, target = loops[symbol]
        _require(rows, [*(["bsr.w sub_5FD92"] if departure else []), f"moveq #{count_text},d7"])
        _require(
            compiler.source_operations(relative, label),
            [
                f"{opcode} #1,{target}",
                *(["nop"] if target == scroll else []),
                f"moveq #{delay},d0",
                "jsr (Sleep).w",
                f"dbf d7,{label}",
                "rts",
            ],
        )
        change = (
            {"op": "plane-autoscroll", "axis": 2, "value": -1, "relative": True}
            if target == scroll
            else {
                "op": "adjust-special-layer",
                "entity": "entity-128",
                "delta": 1 if opcode == "addq.b" else -1,
            }
        )
        return [
            *([_call(compiler, "sub_5FD92")] if departure else []),
            *[
                dict(op)
                for _ in range(count)
                for op in (change, {"op": "wait-ticks", "ticks": delay})
            ],
            {"op": "end"},
        ]
    if (departure and symbol == "sub_5FD92") or (arrival and symbol == "csub_5F14C"):
        palette = "palette_5FDB4" if departure else "palette_NazcaShip"
        timer = "((FADING_TIMER_BYTE-$1000000)).w"
        _require(
            rows,
            [
                *([f"move.b #1,{timer}"] if departure else []),
                f"lea {palette}(pc),a0",
                "lea (PALETTE_4_BASE).l,a1",
                "moveq #CRAM_PALETTE_SIZE,d7",
                "jsr (CopyBytes).w",
                "lea (PALETTE_1_BASE).l,a0",
                *([] if departure else [f"clr.b {timer}"]),
                "jsr (UpdateBasePalettesAndBackupCurrent).w",
                "rts",
            ],
        )
        colors = [
            compiler.number(v)
            for row in compiler.source_operations(relative, palette)
            if row["opcode"] == "dc.w"
            for v in _tokens(row["operandText"])
        ]
        if compiler.number("CRAM_PALETTE_SIZE") != 32 or len(colors) != 16:
            raise ValueError("Nazca special palette source shape")
        return [
            {
                "op": "special-palette",
                "entity": "entity-128",
                "colors": colors,
                "return": departure,
            },
            {"op": "end"},
        ]
    return None


def initialize(compiler, relative, symbol):
    if (relative, symbol) not in (
        (MAP + "s6_initfunction.asm", "ms_map37_InitFunction"),
        (MAP + "s6_initfunction_999.asm", "ms_map37_flag999_InitFunction"),
    ):
        raise ValueError("unsupported Nazca crew initializer caller")
    return crew(compiler, compiler.source_operations(CREW_SOURCE, CREW))[:-1]


def crew(compiler, rows):
    compiler.sources.add(CREW_SOURCE)
    if (
        compiler.number("COMBATANT_ALLIES_MINUS_PLAYER_COUNTER") != 28
        or compiler.number("DOWN") != 3
    ):
        raise ValueError("Nazca fixed crew constants changed")
    if _shape(rows) != [
        ("movem.l", ["d0-a2", "-(sp)"]),
        ("moveq", ["#1", "d0"]),
        ("moveq", ["#COMBATANT_ALLIES_MINUS_PLAYER_COUNTER", "d7"]),
        ("lea", ["((OTHER_ENTITIES_DATA-$1000000)).w", "a0"]),
        ("lea", ["table_TacticalBaseBattlePartyPositions(pc)", "a2"]),
        ("@PositionMember_Loop:", []),
        ("move.w", ["d0", "d1"]),
        ("jsr", ["j_CheckFlag"]),
        ("bne.s", ["@Next"]),
        ("move.w", ["#$5E80", "d2"]),
        ("move.w", ["d2", "(a0)"]),
        ("move.w", ["d2", "ENTITYDEF_OFFSET_Y(a0)"]),
        ("move.w", ["d2", "ENTITYDEF_OFFSET_XDEST(a0)"]),
        ("move.w", ["d2", "ENTITYDEF_OFFSET_YDEST(a0)"]),
        ("move.b", ["#DOWN", "ENTITYDEF_OFFSET_FACING(a0)"]),
        ("move.l", ["#eas_Idle", "ENTITYDEF_OFFSET_ACTSCRIPTADDR(a0)"]),
        ("@Next:", []),
        ("addq.w", ["#1", "d0"]),
        ("lea", ["NEXT_ENTITYDEF(a0)", "a0"]),
        ("dbf", ["d7", "@PositionMember_Loop"]),
        ("movem.l", ["(sp)+", "d0-a2"]),
        ("rts", []),
    ]:
        raise ValueError("Nazca fixed crew initializer shape changed")
    return [{"op": "initialize-nazca-crew"}, {"op": "end"}]


def helper(compiler, relative, symbol, rows):
    if (relative, symbol) in (
        (MAP + "s6_initfunction.asm", "ms_map37_InitFunction"),
        (MAP + "s6_initfunction_999.asm", "ms_map37_flag999_InitFunction"),
    ):
        return _init(compiler, relative, symbol, rows)
    if (relative, symbol) == (ARRIVAL, "ms_map59_InitFunction"):
        return _arrival(compiler, rows)
    if (relative, symbol) == (ARRIVAL, "csub_5EB34"):
        _require(rows, ["lea (PALETTE_1_BASE).l,a0", "moveq #$1F,d7"])
        _require(compiler.source_operations(relative, "loc_5EB3C"),
                 ["clr.l (a0)+", "dbf d7,loc_5EB3C", "rts"])
        return [{"op": "clear-base-palette"}, {"op": "end"}]
    if (relative, symbol) == (MAP + "s5_itemevents.asm", "Map37_ItemEvent0"):
        return _orb(compiler, rows)
    if (relative, symbol) == (
        "disasm/data/battles/entries/battle34/cs_afterbattle.asm",
        "csub_4D694",
    ):
        _require(rows, ["moveq #ITEM_SKY_ORB,d0", "moveq #1,d1", "jmp ReceiveMandatoryItem"])
        return [
            {"op": "receive-mandatory-item", "item": compiler.number("ITEM_SKY_ORB")},
            {"op": "end"},
        ]
    if ship := _ship(compiler, relative, symbol, rows):
        return ship
    if (relative, symbol) == (CREW_SOURCE, CREW):
        return crew(compiler, rows)
    if (relative, symbol) != (MAP + "s2_entityevents_999.asm", "Map37_DefaultEntityEvent"):
        return None
    if _shape(rows) != [
        ("moveq", ["#4", "d6"]),
        ("jsr", ["(GenerateRandomNumber).w"]),
        ("move.w", ["#$EAC", "d0"]),
        ("add.w", ["d7", "d0"]),
        ("jsr", ["(DisplayText).w"]),
    ] or _shape(compiler.source_operations(relative, "Map37_3E7_EntityEvent2")) != [("rts", [])]:
        raise ValueError("Nazca default Talk selection or return changed")
    return [
        {"op": "random-text-cursor", "first": 3756, "count": 4},
        {
            "op": "show-text",
            "mode": "single",
            "speaker": None,
            "waitForAcknowledgement": False,
            "explicitWindows": True,
        },
        {"op": "end"},
    ]
