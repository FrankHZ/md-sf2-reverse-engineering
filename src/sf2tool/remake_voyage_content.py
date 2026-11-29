"""Prepare the remake voyage in a fresh private campaign package."""

import argparse
import json
import shutil
from pathlib import Path

from .remake_assets import _require_no_reparse_chain

MAP = "voyage-sea"
PROGRAM = "grans-to-parmecia"
WATER = 3
SHIP = "entity-132"


def position(x, y):
    return {"x": x, "y": y}


def destination(index):
    return {"program": PROGRAM, "instruction": index}


def motion(speed, *legs, wait_at_destination=False):
    actions = [{"op": "speed", "x": speed, "y": speed}]
    actions.extend({"op": "move", "x": x, "y": y} for x, y in legs)
    if wait_at_destination:
        # ScriptIdle can be true while the final relative move is still travelling.
        actions.append({"op": "wait-destination"})
    actions.append({"op": "idle"})
    return {
        "op": "motion",
        "entity": SHIP,
        "wait": True,
        "installation": "SlotTimerClearCollision",
        "actions": actions,
    }


def transition(source, target):
    return {"op": "field-dissolve", "from": position(*source), "to": position(*target)}


def voyage_program(programs):
    dock = programs["cs-54578"]
    talk = programs["cs-503a6"]
    coast = programs["cs-50426"]
    # Retain the admitted concert of dock actors, gangway edits and royal debate.
    # The new route replaces the source departure from the plane-scroll call on.
    if dock[93].get("target", {}).get("program") != "csub-54714":
        raise ValueError("unsupported dock staging program")
    ops = list(dock[:93])
    cast = talk[5]
    if cast["op"] != "scene-entities" or cast["entities"][-1]["id"] != SHIP:
        raise ValueError("unsupported voyage population")
    ship = dict(cast["entities"][-1], position=position(10, 33))
    ops += [
        transition((13, 15), (10, 33)),
        dock[96],
        {"op": "scene-map", "map": MAP, "camera": position(6, 27)},
        dict(cast, entities=[*cast["entities"][:-1], ship]),
        {"op": "camera-entity", "entity": SHIP},
        dock[102],
        motion(96, (3, 0), (0, -4), (6, 0)),
        *dock[106:112],
        {
            "op": "copy-layout",
            "copy": {
                "source": position(5, 49),
                "destination": position(0, 23),
                "width": 5,
                "height": 15,
            },
        },
        *dock[113:121],
        dock[122],
        talk[1],
        talk[8],
        motion(96, (0, 1), (13, 0)),
    ]
    # Shared shipboard reading, omitting the old plane autoscroll subroutine.
    if talk[47].get("target", {}).get("program") != "sub-5036e":
        raise ValueError("unsupported voyage conversation")
    ops += talk[10:47] + talk[48:61]
    branch = len(ops)
    ops.append(None)
    ops += talk[62:110]
    ops[branch] = dict(talk[61], target=destination(len(ops)))
    if coast[0] != {"op": "text-cursor", "text": 2229}:
        raise ValueError("unsupported landing conversation")
    ops += [motion(96, (13, 0)), *coast[:7], {"op": "segment-boundary"}, *coast[7:43]]
    # Slow down at the visible shoreline; the impact follows the joined action.
    ops += [
        motion(64, (7, 0), wait_at_destination=True),
        motion(24, (3, 0), wait_at_destination=True),
        coast[46],
        # Grounding is a visible impact, including when the approach is skipped.
        {
            "op": "present",
            "kind": "Gesture",
            "resource": "shiver",
            "entity": SHIP,
            "position": None,
            "durationTicks": 15,
        },
        *coast[52:82],
    ]
    # Rejoin ordinary hold setup at its fade. A settled save keeps its original
    # population and action-source addresses, including Jaha's later plank gag.
    if coast[166].get("map") != "map-14" or coast[168]["op"] != "scene-entities":
        raise ValueError("unsupported hold entry")
    ops += [
        transition((55, 30), (23, 30)),
        *coast[82:165],
        transition((23, 30), (45, 6)),
        {"op": "call", "target": {"program": "cs-50426", "instruction": 165}},
        {"op": "set-flag", "flag": 700, "value": True},
        {"op": "end-map-script"},
    ]
    return {"id": PROGRAM, "instructions": ops}


def chart_layout(west, east, preconstruction):
    # The published overland grid includes the completed town. Its later reveal
    # starts from this shore patch. Apply it only to the private chart donor.
    if preconstruction.get("op") != "copy-layout":
        raise ValueError("unsupported preconstruction coast")
    patch = preconstruction["copy"]
    source, target = patch["source"], patch["destination"]
    unbuilt = [row.copy() for row in east]
    for dy in range(patch["height"]):
        row = east[source["y"] + dy]
        unbuilt[target["y"] + dy][target["x"] : target["x"] + patch["width"]] = row[
            source["x"] : source["x"] + patch["width"]
        ]

    # World cells carry their donor until block indices and neighborhoods have
    # been rebound. Column 32 is deep water on both sides at the sailing latitude.
    grid = []
    for y in range(64):
        row = []
        for x in range(64):
            if x < 31 and y < 49:
                row.append((0, west[y][x + 33]))
            elif x >= 32 and y + 17 < 64:
                row.append((1, unbuilt[y + 17][x - 23]))
            else:
                row.append((0, WATER))
        grid.append(row)
    for dy in range(15):
        grid[49 + dy][:10] = [(0, word) for word in west[49 + dy][:10]]
    return grid


def dump(path, value):
    with path.open("w", encoding="utf-8") as stream:
        json.dump(value, stream, separators=(",", ":"), ensure_ascii=False)


def compose(source):
    doc = json.loads((source / "world.json").read_bytes())
    world = doc["world"]
    maps = {m["id"]: m for m in world["maps"]}
    programs = {p["id"]: p["instructions"] for p in world["programs"]}
    visuals = {v["map"]: v for v in world["presentation"]["maps"]}
    captain = programs["map44-1fb-entityevent7"]
    if (
        PROGRAM in programs
        or MAP in maps
        or captain[8].get("target") != {"program": "cs-54578", "instruction": 0}
    ):
        raise ValueError("unexpected departure binding")
    chart = voyage_program(programs)
    west, east = maps["map-66"], maps["map-73"]
    grid = chart_layout(west["layout"], east["layout"], programs["cs-50806"][8])
    donors = [visuals[m["id"]] for m in (west, east)]
    west_art, east_art = donors
    if (
        west_art["atlas"]["sha256"] != east_art["atlas"]["sha256"]
        or west_art["blocks"][WATER] != east_art["blocks"][WATER]
    ):
        raise ValueError("voyage coasts require compatible tile art")
    offset = len(west_art["blocks"])
    block_count = offset + len(east_art["blocks"])
    if block_count > 1024:
        raise ValueError("voyage block index exceeds ten bits")
    layout = [
        [
            (word & ~1023) | ((word & 1023) + (offset if side and (word & 1023) != WATER else 0))
            for side, word in row
        ]
        for row in grid
    ]
    world["maps"].append(
        {
            "id": MAP,
            "layout": layout,
            "areas": west["areas"],
            "entities": [],
            "events": [],
            "onLoad": None,
            "battle": None,
            "setup": None,
            "basePalette": west["basePalette"],
            "population": west["population"],
        }
    )

    world["programs"].append(chart)
    captain[8] = dict(captain[8], target=destination(0))
    # The ordinary post-voyage overland init still owns its later flag branches.
    # Remove the alternate first-visit trigger for the superseded sea sequence.
    old_init = programs["ms-map73-initfunction"]
    if old_init[0].get("flag") != 700 or old_init[1].get("target", {}).get("program") != "cs-503a6":
        raise ValueError("unsupported overland arrival entry")
    old_init[1:] = [{"op": "end"}]
    return doc


def prepare(source, output):
    _require_no_reparse_chain(output.absolute(), "candidate")
    source, output = source.resolve(), output.resolve()
    if output.exists() or source in output.parents or output in source.parents:
        raise ValueError("select a fresh output outside the source campaign")
    doc = compose(source)

    def members(folder, names):
        for name in names:
            member = Path(folder) / name
            if member.is_symlink() or member.is_junction():
                raise ValueError("linked members cannot be staged as voyage content")
        return {"world.json"} if Path(folder) == source else set()

    shutil.copytree(source, output, ignore=members)
    dump(output / "world.json", doc)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    prepare(args.source, args.output)


if __name__ == "__main__":
    main()
