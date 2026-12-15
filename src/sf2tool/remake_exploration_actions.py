"""Lower source entity action streams used by maps and story programs."""

import re
from typing import Any

from sf2tool.h2.battle_global_data import _statements, _tokens


def finish_in_idle(actions: list[dict[str, Any]]) -> None:
    # Source esc34 clears the timer before entering eas_Idle in the same service.
    actions.extend([{"op": "jump", "instruction": len(actions) + 1}, {"op": "idle"}])


def cyclic_entry_actions(compiler, text, symbol, path):
    """Preserve a shared backward-branch loop entered through any of its labels."""
    entry = re.search(rf"^{re.escape(symbol)}:[ \t]*", text, re.MULTILINE)
    branch = re.search(
        r"^(\w+):[ \t]*ac_branch\s*\n\s*dc.w\s+\((\w+)-\1\)\s*&\s*\$FFFF",
        text[entry.end() :],
        re.MULTILINE,
    )
    if branch is None:
        raise ValueError("shared action loop branch is missing")
    root = re.search(rf"^{re.escape(branch[2])}:[ \t]*", text, re.MULTILINE)
    end = entry.end() + branch.start()
    if root is None or root.start() > entry.start():
        raise ValueError("shared action loop entry is outside its backward branch")
    actions, start = [], 0
    for line in text[root.start() : end].splitlines():
        if label := re.match(r"^(\w+):[ \t]*(.*)", line):
            if label[1] == symbol:
                start = len(actions)
            line = label[2]
        for statement in _statements(line):
            op, _, operands = statement.partition(" ")
            if op in ("ac_end", "ac_jump", "ac_branch"):
                raise ValueError("shared action loop has an earlier exit")
            actions.extend(compile_action(compiler, op, _tokens(operands), path + ":" + symbol))
    # The same cycle can begin at any quarter. Rotation preserves its first tail,
    # wrap and subsequent iterations without introducing an idle/stop boundary.
    return actions[start:] + actions[:start] + [{"op": "jump", "instruction": 0}]


def action_stream(self, symbol: str) -> list[dict[str, Any]]:
    if symbol in self.actions:
        return self.actions[symbol]
    if symbol in ("eas_5FFC4", "eas_5FFC8"):
        path = "disasm/data/maps/entries/map45/mapsetups/s1_entities.asm"
        if self.raw.get(symbol, {}).get("path") != path.removeprefix("disasm/"):
            raise ValueError("Dojo shared action owner is not registered")
        head = self.source_operations(path, "eas_5FFC4")
        tail = self.source_operations(path, "word_60020")
        if [(r["opcode"], _tokens(r["operandText"])) for r in head] != [("ac_wait", ["16"])] or [
            (r["opcode"], _tokens(r["operandText"])) for r in tail
        ] != [("ac_branch", []), ("dc.w", ["(eas_5FFC8-word_60020) & $FFFF"])]:
            raise ValueError("Dojo shared action entry or backward branch changed")
        rows = self.source_operations(path, "eas_5FFC8") + self.source_operations(
            path, "byte_60000"
        )
        expected = [
            "ac_accelFactors",
            "ac_setSpeed",
            "ac_acceleration",
            "ac_deceleration",
            "ac_entityObstructable",
            "ac_motion",
            "ac_setFacing",
            "ac_updateSprite",
            "ac_moveRel",
            "ac_wait",
            "ac_moveRel",
            "ac_setFacing",
            "ac_updateSprite",
            "ac_wait",
            "ac_setFacing",
            "ac_updateSprite",
            "ac_moveRel",
            "ac_wait",
            "ac_moveRel",
            "ac_setFacing",
            "ac_updateSprite",
            "ac_wait",
        ]
        operands = [
            "0,0",
            "20,20",
            "OFF,OFF",
            "OFF,OFF",
            "ON",
            "OFF",
            "DOWN",
            "",
            "0,-1",
            "8",
            "0,0",
            "RIGHT",
            "",
            "8",
            "UP",
            "",
            "0,1",
            "8",
            "0,0",
            "RIGHT",
            "",
            "8",
        ]
        if [(r["opcode"], _tokens(r["operandText"])) for r in rows] != [
            (opcode, _tokens(args)) for opcode, args in zip(expected, operands, strict=True)
        ]:
            raise ValueError("Dojo shared action body changed")
        result = compile_action(self, "ac_wait", ["16"], path) if symbol == "eas_5FFC4" else []
        loop = len(result)
        for row in rows:
            result.extend(compile_action(self, row["opcode"], _tokens(row["operandText"]), path))
        result.append({"op": "jump", "instruction": loop})
        self.actions[symbol] = result
        return result
    if symbol == "eas_Walking":
        path = "disasm/data/scripting/entity/eas_main.asm"
        text = (self.upstream / path).read_text(encoding="utf-8")
        match = re.search(r"^byte_45074:[ \t]*ac_randomWalk ([^\r\n;]+)", text, re.MULTILINE)
        if match is None:
            raise ValueError("source walking action operands")
        result = walking_actions(self, *map(self.number, _tokens(match[1])))
        self.actions[symbol] = result
        return result
    path = "disasm/data/scripting/entity/eas_actions.asm"
    if symbol in ("eas_Motionless", "eas_LyingLeft", "eas_LyingRight"):
        path = "disasm/data/scripting/entity/eas_battleneutralentities.asm"
        self.sources.add(path)
        text = (self.upstream / path).read_text(encoding="utf-8")
        if not re.search(
            r"eas_Motionless:\s*ac_motion OFF\s+word_44984:\s*ac_branch"
            r"\s+dc.w eas_Idle-word_44984",
            text,
        ):
            raise ValueError("motionless source action drift")
        result = []
        if symbol != "eas_Motionless":
            direction = "Left" if symbol == "eas_LyingLeft" else "Right"
            if not re.search(rf"{symbol}:\s+ac_orient{direction}\s+ac_updateSprite", text):
                raise ValueError("lying source action drift")
            if direction == "Right" and not re.search(
                r"word_4498E:\s+ac_branch\s+dc.w \(eas_Motionless-word_4498E\) & \$FFFF", text
            ):
                raise ValueError("lying source continuation drift")
            result.extend(compile_action(self, "ac_orient" + direction, [], path + ":" + symbol))
            result.extend(compile_action(self, "ac_updateSprite", [], path + ":" + symbol))
        result.extend(compile_action(self, "ac_motion", ["OFF"], path + ":eas_Motionless"))
        finish_in_idle(result)
        self.actions[symbol] = result
        return result
    vehicle_action = symbol in ("eas_452BA", "eas_4536C")
    if vehicle_action:
        path = "disasm/code/common/scripting/map/vehiclefunctions.asm"
    elif symbol == "eas_WhirlsInWater":
        path = "disasm/data/scripting/entity/eas_battleneutralentities.asm"
    elif symbol in self.raw:
        path = "disasm/" + self.raw[symbol]["path"]
    if symbol.startswith("eas_Follower") or symbol == "eas_EvilGizmoCircle":
        path = "disasm/data/scripting/entity/eas_main.asm"
    self.sources.add(path)
    text = (self.upstream / path).read_text(encoding="utf-8")
    if symbol in (
        "eas_EvilGizmoCircle",
        "eas_RotateRight",
        "eas_RotateRightHighSpeed",
    ) or symbol.startswith(("eas_ClockwiseMove", "eas_CounterClockwiseMove")):
        result = cyclic_entry_actions(self, text, symbol, path)
        self.actions[symbol] = result
        return result
    body = re.search(
        rf"^{re.escape(symbol)}:[ \t]*(.*?)(?=^(?!byte_|word_)[A-Za-z_]\w*:|\Z)",
        text,
        re.MULTILINE | re.DOTALL,
    )
    if body is None:
        raise ValueError("selected action source label is missing: " + symbol)
    if symbol.startswith("eas_Follower") or symbol == "eas_WhirlsInWater":
        result, labels, pending = [], {}, False
        for line in body[1].splitlines():
            if match := re.match(r"^(\w+):[ \t]*(.*)", line):
                labels[match[1]] = len(result)
                line = match[2]
            for statement in _statements(line):
                op, _, operands = statement.partition(" ")
                if op == "ac_branch":
                    pending = True
                elif op == "dc.w" and pending:
                    target = re.match(r"\((\w+)-\w+\)", operands.strip())
                    if target is None or target[1] not in labels:
                        raise ValueError("source action branch")
                    result.append({"op": "jump", "instruction": labels[target[1]]})
                    pending = False
                else:
                    result.extend(compile_action(self, op, _tokens(operands), path + ":" + symbol))
        self.actions[symbol] = result
        return result
    rows = self.source_operations(path, symbol)
    result: list[dict[str, Any]] = []
    self.actions[symbol] = result
    for row in rows:
        op, args = row["opcode"], _tokens(row["operandText"])
        source = f"{path}:{symbol}[{row['index']}]"
        if op == "ac_jump" and args == ["eas_Idle"]:
            finish_in_idle(result)
            break
        if op == "ac_jump" and args == ["eas_Init"]:
            # A tail transfer executes Init's movement flags, size and sprite refresh.
            # Keep its local jumps relative to the combined stream.
            offset = len(result)
            result.extend(
                {**action, "instruction": action["instruction"] + offset}
                if action["op"] == "jump"
                else dict(action)
                for action in action_stream(self, "eas_Init")
            )
            break
        result.extend(compile_action(self, op, args, source))
        if op in ("ac_end", "ac_jump"):
            break
    if vehicle_action:
        if not re.search(
            r"^(word_\w+):\s+ac_branch\s+dc.w \(eas_Idle-\1\) & \$FFFF", body[1], re.MULTILINE
        ):
            raise ValueError("vehicle action idle continuation drift")
        finish_in_idle(result)
    return result


def compile_action(self, op: str, args: list[str], source: str) -> list[dict[str, Any]]:
    directions = {
        "Right": (1, 0),
        "Up": (0, -1),
        "Left": (-1, 0),
        "Down": (0, 1),
        "UpRight": (1, -1),
        "UpLeft": (-1, -1),
        "DownLeft": (-1, 1),
        "DownRight": (1, 1),
    }
    if op in ("jumpUp", "jumpRight", "jumpLeft"):
        # csc2D_D/E/F copy the selected 34-byte body, excluding its jump to idle.
        # The inline operand is consumed but does not change this fixed template.
        self.sources.add("disasm/code/common/scripting/map/mapscriptengine_1.asm")
        jump = action_stream(self, "eas_Jump" + ("" if op == "jumpUp" else op[4:]))
        return jump[:-2]
    if op.startswith("move") and op[4:] in directions:
        x, y = directions[op[4:]]
        return [{"op": "move", "x": x * self.number(args[0]), "y": y * self.number(args[0])}]
    face = op.startswith("face") and op[4:] in directions
    if face or op in ("eaWait", "ac_wait"):
        operand = self.number(args[0])
        if op == "ac_wait":
            if not -32768 <= operand <= 65535:
                return [self.native(op, source)]
        else:
            if not -128 <= operand <= 255:
                return [self.native(op, source)]
            # csc2D sign-extends the encoded byte before writing the esc00 operand word.
            operand = (operand & 0x7F) - (operand & 0x80)
        wait = {"op": "wait-timer", "operand": operand & 0xFFFF}
        if face:
            return [{"op": "face", "facing": list(directions).index(op[4:])}, wait]
        return [wait]
    if op == "ac_motion":
        return [{"op": "animation-counter", "counter": 1 if self.number(args[0]) else 255}]
    if op == "ac_moveRel":
        return [{"op": "move", "x": self.number(args[0]), "y": self.number(args[1]), "wait": False}]
    if op == "ac_moveAbs":
        return [
            {
                "op": "destination",
                "position": {"x": self.number(args[0]), "y": self.number(args[1])},
                "wait": False,
            }
        ]
    if op in ("ac_setSpeed", "ac_accelFactors"):
        return [
            {
                "op": "speed" if op == "ac_setSpeed" else "acceleration",
                "x": self.number(args[0]),
                "y": self.number(args[1]),
            }
        ]
    flag_ops = {
        "ac_transparency": ("b", 128),
        "ac_entityObstructable": ("a", 128),
        "ac_mapUncollidable": ("a", 64),
        "ac_entityUncollidable": ("a", 32),
        "ac_autoFacing": ("b", 64),
        "ac_immersed": ("b", 32),
        "ac_animSpeedX2": ("b", 16),
        "ac_resizable": ("b", 8),
    }
    if op in flag_ops:
        field, mask = flag_ops[op]
        return [
            {
                "op": "flags",
                "field": field,
                "mask": mask,
                "value": mask if args[0] == "ON" else 0,
            }
        ]
    if op in ("ac_acceleration", "ac_deceleration"):
        shift = 0 if op == "ac_acceleration" else 2
        return [
            {
                "op": "flags",
                "field": "a",
                "mask": 3 << shift,
                "value": (
                    (int(self.number(args[0]) != 0) | (int(self.number(args[1]) != 0) << 1))
                    << shift
                ),
            }
        ]
    if op in ("ac_orientUp", "ac_orientLeft", "ac_orientDown", "ac_orientRight"):
        return [
            {
                "op": "flags",
                "field": "b",
                "mask": 3,
                "value": [
                    "ac_orientUp",
                    "ac_orientLeft",
                    "ac_orientDown",
                    "ac_orientRight",
                ].index(op),
            }
        ]
    if op == "ac_setSprite":
        return [{"op": "sprite", "sprite": self.number(args[0])}]
    if op == "ac_setSize":
        return [{"op": "sprite-size", "size": self.number(args[0])}]
    if op == "ac_clonePos":
        return [{"op": "clone-physical-position", "slot": self.number(args[0])}]
    if op == "ac_moveFacRelPos" and self.number(args[0]) == 0:
        return [{"op": "move-own-facing", "distance": self.number(args[1])}]
    if op == "ac_setPos":
        return [
            {"op": "position", "position": {"x": self.number(args[0]), "y": self.number(args[1])}}
        ]
    if op == "ac_updateSprite":
        return [{"op": "refresh-sprite", "source": source}]
    if op == "ac_follow":
        return [
            {
                "op": "follow-physical",
                "slot": self.number(args[0]),
                "x": self.number(args[1]),
                "y": self.number(args[2]),
            }
        ]
    if op == "ac_waitDest":
        return [{"op": "wait-destination"}]
    if op == "ac_soundCommand":
        return [{"op": "sound", "command": self.number(args[0])}]
    if op == "ac_setFacing":
        return [{"op": "face", "facing": self.number(args[0])}]
    return [self.native(op, source)]


def inline_actions(self, rows, index, op, args, relative, symbol):
    actions = []
    entered_idle = False
    while index < len(rows) and rows[index]["opcode"] not in ("endActions", "ac_end"):
        action = rows[index]
        if entered_idle:
            # Consume inline bytes through the delimiter, without making code
            # after an unconditional idle jump executable.
            index += 1
            continue
        if action["opcode"] == "ac_jump" and _tokens(action["operandText"]) == ["eas_Idle"]:
            finish_in_idle(actions)
            entered_idle = True
            index += 1
            continue
        actions.extend(
            compile_action(
                self,
                action["opcode"],
                _tokens(action["operandText"]),
                f"{relative}:{symbol}[{action['index']}]",
            )
        )
        index += 1
    if index == len(rows):
        raise ValueError("unterminated entity action: " + symbol)
    index += 1
    sequence = op.startswith("entityActions")
    if sequence and not entered_idle:
        finish_in_idle(actions)
    return index, {
        "op": "motion",
        "entity": self.entity(args[0]),
        "wait": op.endswith("Wait"),
        "installation": "SlotTimerClearCollision" if sequence else "SlotTimer",
        "actions": actions,
    }


def walking_actions(self, x: int, y: int, radius: int) -> list[dict[str, Any]]:
    path = "disasm/data/scripting/entity/eas_main.asm"
    self.sources.add(path)
    text = (self.upstream / path).read_text(encoding="utf-8")
    block = re.search(
        r"^eas_Walking:(.*?ac_branch\s*\n\s*dc\.w[^\n]+)", text, re.MULTILINE | re.DOTALL
    )
    if block is None:
        raise ValueError("source walking template")
    result, labels = [], {}
    branch = False
    for index, line in enumerate(block.group(1).splitlines()):
        if match := re.match(r"^(\w+):\s*(.*)", line):
            labels[match[1]] = len(result)
            line = match[2]
        for statement in _statements(line):
            op, _, operands = statement.partition(" ")
            if op == "ac_randomWalk":
                result.append({"op": "random-walk", "x": x, "y": y, "radius": radius})
            elif op == "ac_waitDest":
                continue  # RandomWalkEntity owns the movement wait.
            elif op == "ac_branch":
                branch = True
            elif op == "dc.w" and branch:
                target = re.match(r"\((\w+)-\w+\)", operands.strip())
                if target is None or target[1] not in labels:
                    raise ValueError("source walking branch")
                result.append({"op": "jump", "instruction": labels[target[1]]})
            else:
                result.extend(
                    compile_action(self, op, _tokens(operands), f"{path}:eas_Walking[{index}]")
                )
    return result
