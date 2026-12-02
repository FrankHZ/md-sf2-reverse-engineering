"""Bind Battle32's source-specific operations to the shared story interpreter."""

ROOT = "disasm/data/battles/entries/battle32/"


def helper(relative, symbol):
    if (relative, symbol) == (ROOT + "cs_regiontriggered_1.asm", "csub_JaroJoinForce"):
        return [{"op": "convert-battle-actor", "enemySlot": 143, "allySlot": 23}, {"op": "return"}]
    if (relative, symbol) == (ROOT + "cs_afterbattle.asm", "csub_4CEE4"):
        return [{"op": "leave-outcome-battle-party", "member": 23}, {"op": "return"}]
    return None


def join_ai(compiler, relative, args):
    member, value = map(compiler.number, args)
    if relative == ROOT + "cs_regiontriggered_1.asm":
        if (member, value) != (23, 65535):
            raise ValueError("unexpected Battle32 automatic-ally binding")
        return {"op": "join-force-ai", "allySlot": member, "value": value}
    if relative == ROOT + "cs_afterbattle.asm":
        if (member, value) != (23, 0):
            raise ValueError("unexpected Battle32 outcome-ally binding")
        return {"op": "clear-outcome-party-ai", "member": member}
    return {"op": "join-ai-party" if value else "join-player-party", "member": member}


def finish(relative, symbol, instructions):
    if (relative, symbol) != (ROOT + "cs_regiontriggered_1.asm", "rbcs_battle32"):
        return
    # The world remains the only program/text dictionary. Battle actor references
    # address live source slots; field entity indexes are not battle physical slots.
    for row in instructions:
        for key in ("entity", "speaker"):
            if isinstance(row.get(key), str) and row[key].startswith("entity-"):
                slot = int(row[key][7:])
                row[key] = f"ally-{slot}" if slot < 30 else f"enemy-{slot - 128}"
        if row["op"] == "show-text":
            row["explicitWindows"] = False
        elif row["op"] == "wait-view":
            row.clear()
            row.update(op="present", kind="CameraWait", resource=None, entity=None, position=None)
