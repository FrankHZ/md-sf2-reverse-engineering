"""Lower source field services for shops, churches and area descriptions."""

from __future__ import annotations

import re
from typing import Any

from sf2tool.h2.battle_global_data import _arguments, _tokens
from sf2tool.h2.item_auxiliary import _parse_mithril
from sf2tool.h2.menus import _blacksmith_static_contract
from sf2tool.remake_exploration_scene import sound_operation


def labyrinth_zone(compiler, relative, symbol, rows):
    if (relative, symbol) != (
        "disasm/data/maps/entries/map28/mapsetups/s3_zoneevents.asm", "Map28_DefaultZoneEvent"
    ):
        return None
    prefix = [
        ("trap", "#VINT_FUNCTIONS"), ("dc.w", "VINTS_ACTIVATE"), ("dc.l", "VInt_UpdateEntities"),
        ("clr.w", "d0"), ("jsr", "WaitForEntityToStopMoving"),
        ("tst.b", "((ENTITY_FACING-$1000000)).w"), ("bne.s", "byte_5F38E"),
    ]
    def operations(body):
        return [(r["opcode"], r["operandText"]) for r in body]

    if operations(rows) != [
        *prefix, ("script", "cs_5F3A2"), ("bra.s", "return_5F394")
    ] or operations(compiler.source_operations(relative, "byte_5F38E")) != [
        ("script", "cs_5F3C4")
    ] or operations(compiler.source_operations(relative, "return_5F394")) != [("rts", "")]:
        raise ValueError("unexpected labyrinth physical-slot callback")
    target = compiler.compile(rows[len(prefix) - 1]["operandText"])
    # The existing script, bra and fallthrough lowering retains both scene calls and the rts.
    return [
        {"op": "activate-entity-updates"},
        {"op": "wait-physical-motion", "slot": 0},
        {"op": "branch-physical-facing", "slot": 0, "facing": 0, "whenEqual": False,
         "target": {"program": target.lower().replace("_", "-"), "instruction": 0}},
    ], len(prefix)


def smith_service(compiler):
    """Keep the original ordered, conditional draws, including repeated weapons."""
    menus = _blacksmith_static_contract(compiler.upstream / "disasm/code/common/menus")
    compiler.sources.update("disasm/" + path for path in menus["sourcePaths"])
    place = menus["derived"]["place"]
    eligible = "disasm/data/stats/allies/classes/blacksmitheligibleclasses.asm"
    table = "disasm/data/stats/items/mithrilweapons.asm"
    compiler.sources.update([eligible, table])
    classes, = _arguments((compiler.upstream / eligible).read_text(encoding="utf-8"), "classes")
    groups, rows, _, _ = _parse_mithril(
        (compiler.upstream / table).read_text(encoding="utf-8"), compiler.equates
    )
    return dict(
        op="smith", material=place["mithrilItem"], price=place["orderCost"],
        eligible=[compiler.number("CLASS_" + code) for code in _tokens(classes)],
        groups=[[entry["value"] for entry in group["classes"]] for group in groups],
        weapons=[[dict(range=choice["denominator"], item=choice["item"]["value"])
                  for choice in row["choices"]] for row in rows],
    )


def shop_service(compiler: Any, index: int) -> dict[str, Any]:
    """Resolve the selected ordinary inventory in source order."""
    path = "disasm/data/stats/items/shopinventories.asm"
    compiler.sources.add(path)
    source = (compiler.upstream / path).read_text(encoding="utf-8")
    source = re.sub(r"&\s*\n", "", source)
    inventories = _arguments(source, "shopInventory")
    if not 0 <= index < len(inventories):
        return compiler.native("j_ShopMenu", "stock-" + str(index))
    stock = [compiler.number("ITEM_" + token) for token in _tokens(inventories[index])]
    return {"op": "shop", "stock": stock}


def church_service(compiler: Any) -> dict[str, Any]:
    compiler.sources.update(
        {
            "disasm/code/common/menus/church/churchactions_1.asm",
            "disasm/code/common/menus/church/churchactions_2.asm",
        }
    )
    operands = {
        "raisePerLevel": "CHURCHMENU_PER_LEVEL_RAISE_COST",
        "promotedExtra": "CHURCHMENU_RAISE_COST_EXTRA_WHEN_PROMOTED",
        "raisedHpCap": "CHAR_STATCAP_HP",
        "poisonCost": "CHURCHMENU_CURE_POISON_COST",
        "stunCost": "CHURCHMENU_CURE_STUN_COST",
    }
    return {"op": "church", **{key: compiler.number(value) for key, value in operands.items()}}


def raw_display_text():
    return {
        "op": "show-text",
        "mode": "single",
        "speaker": None,
        "waitForAcknowledgement": False,
        "explicitWindows": True,
    }


def callback_text(relative, speaker, registers):
    text = raw_display_text()
    if relative in (
        "disasm/data/maps/entries/map20/mapsetups/s2_entityevents_543.asm",
        "disasm/data/maps/entries/map21/mapsetups/s2_entityevents_543.asm",
    ):
        text["useEventSpeaker"] = True
    elif relative == "disasm/data/maps/entries/map20/mapsetups/s3_zoneevents_543.asm":
        text["speaker"] = speaker
    elif relative.rsplit("/", 1)[-1].startswith("s4_descriptions"):
        # CheckArea starts DIALOGUE_NAME_INDEX_1 at Bowie for a field investigation.
        text["nameMember"] = registers.get("nameMember", 0)
    return text


def direct_prompt(compiler, relative, symbol, source, rows, index):
    """Keep admitted d0-returning callers separate from the F89-writing script macro."""
    def location(target):
        return {"program": target.lower().replace("_", "-"), "instruction": 0}

    if (relative == "disasm/data/maps/entries/map31/mapsetups/s2_entityevents_830.asm"
            and symbol == "Map31_33E_EntityEvent4"):
        if index != 2 or [(r["opcode"], _tokens(r["operandText"])) for r in rows] != [
            ("txt", ["2040"]), ("jsr", ["j_YesNoPrompt"]), ("btst", ["#0", "d0"]),
            ("bne.s", ["byte_5D508"]), ("txt", ["2041"]), ("bra.s", ["return_5D50C"]),
        ]:
            raise ValueError("Moun girl direct Yes/No caller changed")
        # This source helper returns only Yes=0 or No/Cancel=-1, so bit0 selects No.
        index += 1
    elif index < len(rows) and (rows[index]["opcode"], rows[index]["operandText"]) == (
        "tst.w", "d0"
    ):
        index += 1
    if index < len(rows) and rows[index]["opcode"] in ("bne.s", "bne.w"):
        return [{"op": "prompt-yes-no",
                 "noTarget": location(compiler.compile(rows[index]["operandText"]))}], index + 1
    tail = rows[index:index + 3]
    if ([r["opcode"] for r in tail] != ["clsTxt", "tst.w", "bne.s"]
            or tail[1]["operandText"] != "d0"):
        raise ValueError("direct Yes/No caller is not admitted")
    declined = symbol + "-declined"
    compiler.programs[declined] = {
        "id": location(declined)["program"], "source": source, "entitiesRunning": False,
        "instructions": [
            {"op": "close-text"},
            {"op": "jump", "target": location(compiler.compile(tail[2]["operandText"]))},
        ],
    }
    return [{"op": "prompt-yes-no", "noTarget": location(declined)},
            {"op": "close-text"}], index + 3


def description_service(op, args, registers):
    if op == "clr.w" and args == ["((DIALOGUE_NAME_INDEX_1-$1000000)).w"]:
        registers["nameMember"] = 0
        return []
    if op in ("jsr", "jmp") and args == ["(DisplayText).w"]:
        text = {**raw_display_text(), "text": registers["d0"]}
        if "nameMember" in registers:
            text["nameMember"] = registers["nameMember"]
        return [text, {"op": "end"}] if op == "jmp" else [text]
    if op == "ori.b" and args == ["#0", "d0"]:
        return []  # No value change; the following sound service does not read the condition codes.
    if op == "sndCom":
        return [sound_operation(args[0])]
    if op == "jsr" and args == ["(Sleep).w"]:
        return [{"op": "wait-ticks", "ticks": registers["d0"]}]
    return None


def member_resource(compiler, args, registers, rows, index):
    """Bind a field member's HP test or the adjacent max-resource restore service."""
    if "d0" not in registers or index >= len(rows):
        return None
    member = registers["d0"]
    following = rows[index]
    if args == ["j_GetCurrentHp"] and index + 1 < len(rows):
        branch = rows[index + 1]
        if (following["opcode"], following["operandText"]) == ("tst.w", "d1") and branch[
            "opcode"
        ] in ("beq.s", "bne.s"):
            target = compiler.compile(branch["operandText"]).lower().replace("_", "-")
            return {
                "op": "branch-alive",
                "actor": f"ally-{member}",
                "whenAlive": branch["opcode"] == "bne.s",
                "target": {"program": target, "instruction": 0},
            }, 2
    if args in (["j_GetMaxHp"], ["j_GetMaxMp"]):
        hp = args == ["j_GetMaxHp"]
        if following["opcode"] == "jsr" and following["operandText"] == (
            "j_SetCurrentHp" if hp else "j_SetCurrentMp"
        ):
            return {"op": "restore-member-resource", "member": member, "hp": hp}, 1
    return None


def callback_register(compiler, op, args, registers, rows, index):
    if op == "move.b" and len(args) == 2 and args[0].startswith("#"):
        if args[1] == "((CURRENT_SHOP_INDEX-$1000000)).w":
            registers["shop"] = compiler.number(args[0][1:])
            return [], 0
        if args[1] == "((MESSAGE_SPEED-$1000000)).w" and "savedMessageSpeed" in registers:
            return [{"op": "message-speed", "speed": compiler.number(args[0][1:])}], 0
    if index >= len(rows):
        return None
    following = rows[index]["opcode"], _tokens(rows[index]["operandText"])
    speed = "((MESSAGE_SPEED-$1000000)).w"
    if op == "move.b" and args == [speed, "d0"] and following == ("movem.l", ["d0", "-(sp)"]):
        registers["savedMessageSpeed"] = 1
        return [{"op": "save-message-speed"}], 1
    if (op == "movem.l" and args == ["(sp)+", "d0"] and "savedMessageSpeed" in registers
            and following == ("move.b", ["d0", speed])):
        del registers["savedMessageSpeed"]
        return [{"op": "restore-message-speed"}], 1
    return None


def castle_service(relative, op, args):
    council = "disasm/data/maps/entries/map19/mapsetups/s6_initfunction_543.asm"
    chamber = "disasm/data/maps/entries/map20/mapsetups/s6_initfunction_543.asm"
    tower = "disasm/data/maps/entries/map21/mapsetups/s6_initfunction_543.asm"
    if relative not in (council, chamber, tower):
        return None
    if (relative == council and op == "move.b"
            and args == ["#-1", "((EXPLORATION_ENTITIES-$1000000)).w"]):
        return {"op": "clear-current-entities"}
    if op == "sndCom" and args == ["MUSIC_TOWN"]:
        return sound_operation(args[0])
    if op == "jsr" and args == ["(FadeInFromBlack).w"]:
        return {"op": "present", "kind": "FadeIn", "resource": "black",
                "entity": None, "position": None, "fullBlack": {"period": None}}
    return None


def menu_service(compiler, op, args, registers):
    if op not in ("jsr", "jmp"):
        return None
    if args == ["j_ShopMenu"] and "shop" in registers:
        result = shop_service(compiler, registers.pop("shop"))
    elif op == "jmp" and args == ["j_BlacksmithMenu"]:
        result = smith_service(compiler)
    elif args == ["j_ChurchMenu"]:
        result = church_service(compiler)
    elif args == ["j_CaravanMenu"]:
        compiler.sources.update(
            {
                "disasm/code/common/menus/caravan/caravanactions_1.asm",
                "disasm/code/common/menus/caravan/caravanactions_2.asm",
                "disasm/code/common/stats/battleparty.asm",
            }
        )
        result = {"op": "caravan"}
    else:
        return None
    return [result, {"op": "end"}] if op == "jmp" else [result]


_CHAMBER_ZONE = "disasm/data/maps/entries/map20/mapsetups/s3_zoneevents_543.asm"


def clears_speech(relative, symbol, op, args, rows, index):
    if op != "clr.w" or args != ["((CURRENT_SPEECH_SFX-$1000000)).w"]:
        return False
    return ((relative, symbol) == (_CHAMBER_ZONE, "Map20_21F_ZoneEvent0")
            or index >= 2 and rows[index - 2]["operandText"]
            == "((CURRENT_SPEECH_SFX-$1000000)).w,((SPEECH_SFX_COPY-$1000000)).w")


def guarded_field_write(compiler, op, args):
    actor = compiler.number(args[0]) & 0xff
    row = {"entity": compiler.entity(str(actor))}
    if actor < 30:
        row["aliveGuard"] = f"ally-{actor}"
    if op == "setFacing":
        return dict(row, op="face", facing=compiler.number(args[1]), refreshSprite=True)
    return dict(row, op="entity-animation", counter=0 if op == "startEntity" else 255)


def kiss_service(compiler, relative, symbol, op, args, source):
    if relative == _CHAMBER_ZONE:
        if symbol == "Map20_21F_ZoneEvent0":
            if op == "sndCom" and args == ["SOUND_COMMAND_FADE_OUT"]:
                return sound_operation(args[0])
            if op == "jsr" and args == ["PlayEndingCredits"]:
                compiler.sources.add("disasm/code/common/scripting/endcredits.asm")
                target = compiler.frontier(args[0], source)
                return {"op": "call", "target": {"program": target.lower(), "instruction": 0}}
        elif symbol == "byte_632E0" and op == "sndCom":
            if (args == ["SOUND_COMMAND_INIT_DRIVER"]
                    and compiler.number(args[0]) == compiler.number("MUSIC_STOP")):
                return sound_operation("MUSIC_STOP")
            if args == ["MUSIC_TOWN"]:
                return sound_operation(args[0])
    if (relative == "disasm/data/maps/entries/map20/mapsetups/scripts_2.asm"
            and symbol == "cs_EndingKiss" and op == "executeSubroutine"
            and args == ["j_PlayEndingKissSequence"]):
        return {"op": "play-ending-kiss"}
    return None
