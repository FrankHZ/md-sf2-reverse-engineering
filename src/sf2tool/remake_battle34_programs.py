"""Finite Nazca crew initialization and the shared ordinary Talk callback."""

from sf2tool.h2.battle_global_data import _tokens

CREW_SOURCE = "disasm/code/common/scripting/map/headquartersfunctions.asm"
MAP = "disasm/data/maps/entries/map37/mapsetups/"
CREW = "InitializeNazcaShipForceMembers"


def _shape(rows):
    return [(row["opcode"], _tokens(row["operandText"])) for row in rows]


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
    if (relative, symbol) == (CREW_SOURCE, CREW):
        return crew(compiler, rows)
    if (relative, symbol) != (MAP + "s2_entityevents_999.asm", "Map37_DefaultEntityEvent"):
        return None
    if _shape(rows) != [
        ("moveq", ["#4", "d6"]), ("jsr", ["(GenerateRandomNumber).w"]),
        ("move.w", ["#$EAC", "d0"]), ("add.w", ["d7", "d0"]),
        ("jsr", ["(DisplayText).w"]),
    ] or _shape(compiler.source_operations(relative, "Map37_3E7_EntityEvent2")) != [("rts", [])]:
        raise ValueError("Nazca default Talk selection or return changed")
    return [
        {"op": "random-text-cursor", "first": 3756, "count": 4},
        {"op": "show-text", "mode": "single", "speaker": None,
         "waitForAcknowledgement": False, "explicitWindows": True},
        {"op": "end"},
    ]
