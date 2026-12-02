"""Lower the named Moun forced-participation caller and conditional notification."""

from sf2tool.h2.battle_global_data import _tokens

SOURCE = "disasm/data/battles/entries/battle33/cs_beforebattle.asm"
HELPER = "csub_4D078"


def _shape(rows):
    return [(row["opcode"], _tokens(row["operandText"])) for row in rows]


def participation(compiler, relative, symbol, rows, index):
    """Consume only the named join and its immediately following helper call."""
    if (
        (relative, symbol) != (SOURCE, "bbcs_33")
        or _shape(rows[index - 1 : index + 3])
        != [
            ("joinBatParty", ["ALLY_FRAYJA"]),
            ("executeSubroutine", [HELPER]),
            ("textCursor", ["2875"]),
            ("nextSingleText", ["$0", "FOLLOWER_B"]),
        ]
        or compiler.number("ALLY_FRAYJA") != 22
    ):
        raise ValueError("unsupported forced-party caller; expected Moun Frayja continuation")
    compiler.compile(HELPER)
    return [
        {"op": "force-party-participation", "member": 22},
        {"op": "call", "target": {"program": "csub-4d078", "instruction": 0}},
    ]


def helper(relative, symbol, rows):
    if (relative, symbol) != (SOURCE, HELPER):
        return None
    if _shape(rows) != [
        ("cmpi.w", ["#-1", "(DIALOGUE_NAME_INDEX_1).l"]),
        ("beq.s", ["@Return"]),
        ("jsr", ["(CloseDialogueWindow).l"]),
        ("move.w", ["#2874", "d0"]),
        ("jsr", ["(DisplayText).l"]),
        ("jsr", ["(CloseDialogueWindow).l"]),
        ("@Return:", []),
        ("rts", []),
    ]:
        raise ValueError("Moun removed-member notification helper changed")
    return [
        {
            "op": "branch-removed-party-member",
            "whenPresent": False,
            "target": {"program": "csub-4d078", "instruction": 4},
        },
        {"op": "close-text"},
        {
            "op": "show-text", "text": 2874, "mode": "single", "speaker": None,
            "narration": True, "explicitWindows": True, "useRemovedPartyMember": True,
        },
        {"op": "close-text"},
        {"op": "return"},
    ]
