"""Prepare a private voyage package or split the selected voyage into an offline pair."""

import argparse
import json
import shutil
from pathlib import Path

from .remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from .remake_assets import _require_no_reparse_chain
from .remake_battle33_content import encoded
from .remake_battle34_content import fresh_output
from .remake_command_menu import world_dependencies
from .remake_localization import _program_texts, _require
from .remake_media_selection import package_arguments, shared_root, unique_keys, voyage_predecessor

MAP = "voyage-sea"
PROGRAM = "grans-to-parmecia"
WATER = 3
SHIP = "entity-132"

CAPTAIN = "map44-1fb-entityevent7"
INIT = "ms-map73-initfunction"
BASE = "campaign-ending-tunnel-original-v1"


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


def voyage_map(maps, programs, visuals):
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
    return {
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


def compose(source):
    doc = json.loads((source / "world.json").read_bytes())
    world = doc["world"]
    maps = {m["id"]: m for m in world["maps"]}
    programs = {p["id"]: p["instructions"] for p in world["programs"]}
    visuals = {v["map"]: v for v in world["presentation"]["maps"]}
    captain = programs[CAPTAIN]
    if (
        PROGRAM in programs
        or MAP in maps
        or captain[8].get("target") != {"program": "cs-54578", "instruction": 0}
    ):
        raise ValueError("unexpected departure binding")
    chart = voyage_program(programs)
    world["maps"].append(voyage_map(maps, programs, visuals))
    world["programs"].append(chart)
    captain[8] = dict(captain[8], target=destination(0))
    # The ordinary post-voyage overland init still owns its later flag branches.
    # Remove the alternate first-visit trigger for the superseded sea sequence.
    old_init = programs[INIT]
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


def _index(rows, key="id"):
    result = {row[key]: row for row in rows}
    _require(len(rows) == len(result), f"duplicate voyage input {key}")
    return result


def _read_world(path):
    doc = json.loads(path.read_bytes(), object_pairs_hook=unique_keys)
    pin = doc["provenance"]
    _require(
        doc["formatVersion"] == 2
        and doc["profile"] == "private-local-controlled-start"
        and doc["package"] == "private-battle01-to-battle02"
        and doc["world"]["gameplayRevision"] == 4
        and pin["repository"] == ACCEPTED_UPSTREAM_REPOSITORY
        and pin["commit"] == ACCEPTED_UPSTREAM_COMMIT
        and pin["romSha256"] == ACCEPTED_ROM_SHA256,
        "unexpected private campaign identity",
    )
    return doc


def _entry(program):
    return {"program": program, "instruction": 0}


def _original_route(path):
    # Retain only the audited closure and maps before opening the current world.
    world = _read_world(path)["world"]
    rows = _index(world["programs"])
    maps = _index(world["maps"])
    captain, init = rows[CAPTAIN], rows[INIT]
    _require(
        captain["source"].endswith(":Map44_1FB_EntityEvent7")
        and init["source"].endswith(":ms_map73_InitFunction")
        and captain["entitiesRunning"] is init["entitiesRunning"] is False
        and maps["map-73"]["onLoad"] == _entry(INIT),
        "unexpected original departure or arrival",
    )
    dock = rows["cs-54578"]["instructions"]
    hold = rows["cs-50426"]["instructions"]
    _require(
        dock[121]
        == {"op": "queue-warp", "map": "map-73", "position": position(26, 13), "facing": 0}
        and hold[165].get("kind") == "FadeOut"
        and hold[166].get("map") == "map-14"
        and hold[168]["op"] == "scene-entities"
        and hold[168]["entities"],
        "unexpected warp or hold entry",
    )
    pending = [CAPTAIN, INIT]
    closure = {}
    while pending:
        key = pending.pop()
        if key in closure:
            continue
        closure[key] = rows[key]
        for op in rows[key]["instructions"]:
            for target in op.values():
                if isinstance(target, dict) and "program" in target:
                    pending.append(target["program"])
    return closure, {key: maps[key] for key in ("map-44", "map-66", "map-73", "map-14")}


def _check_donors(maps, visuals):
    _require({"map-66", "map-73"} <= visuals.keys(), "missing voyage donor")
    west, east = visuals["map-66"], visuals["map-73"]
    _require(
        MAP not in visuals and west["scale"] == east["scale"] and west["atlas"] == east["atlas"],
        "incompatible voyage atlas or scale",
    )
    for donor in (west, east):
        layout = maps[donor["map"]]["layout"]
        count = len(donor["blocks"])
        _require(
            donor.get("hdTerrainFile") == f"hd/terrain/{donor['map']}.json"
            and count > WATER
            and len(layout) == 64
            and all(
                len(row) == 64 and all((word & 1023) < count for word in row) for row in layout
            ),
            "invalid voyage donor geometry",
        )

    def clock(animation):
        return (
            animation["target"],
            animation["count"],
            [(phase["source"], phase["ticks"]) for phase in animation["phases"]],
        )

    if west.get("tileAnimation") is not None and east.get("tileAnimation") is not None:
        _require(
            clock(west["tileAnimation"]) == clock(east["tileAnimation"]),
            "incompatible voyage animation",
        )


def _restore_callers(rows, maps, original, shores):
    for key, old in shores.items():
        # Only Map66 acquired later events and battles.
        if key == "map-66":
            old = dict(old, events=maps[key]["events"], battles=maps[key]["battles"])
        _require(maps[key] == old, f"unexpected voyage map change: {key}")

    # Rebuild from selected bodies. The older publication is only a comparison oracle.
    captain = rows[CAPTAIN]["instructions"]
    init = rows[INIT]["instructions"]
    _require(
        captain[7:]
        == [
            {"op": "prompt-yes-no", "noTarget": _entry("byte-5454a")},
            {"op": "call", "target": destination(0), "activateEntities": True},
            {"op": "jump", "target": _entry("return-5454e")},
        ]
        and init
        == [
            {"op": "branch-flag", "flag": 700, "whenSet": True, "target": _entry("byte-50354")},
            {"op": "end"},
        ],
        "unexpected selected voyage callers",
    )
    restored = {
        CAPTAIN: [*captain[:8], dict(captain[8], target=_entry("cs-54578")), captain[9]],
        INIT: [
            init[0],
            {"op": "call", "target": _entry("cs-503a6"), "activateEntities": True},
            {"op": "set-flag", "flag": 700, "value": True},
            init[1],
        ],
    }
    for key, old in original.items():
        row = rows[key]
        if key in restored:
            row = dict(row, instructions=restored[key])
        _require(encoded(row) == encoded(old), f"unexpected voyage program change: {key}")
    return restored


def _texts(rows, originals, roots):
    programs = {key: row["instructions"] for key, row in rows.items()}
    texts, unresolved = _program_texts(programs, [_entry(key) for key in roots], originals)
    _require(not unresolved, "unresolved voyage text")
    return texts


def _split(doc, original, shores, translated):
    world = doc["world"]
    rows, maps = _index(world["programs"]), _index(world["maps"])
    visuals = _index(world["presentation"]["maps"], "map")
    _require(
        "map-64" in maps
        and "map63-itemevent0" in rows
        and "cs-endingkiss" in rows
        and "playendingcredits" in rows
        and "endingWitch" in world["presentation"],
        "expected the tunnel and ending campaign",
    )
    _require(
        original.keys() <= rows.keys()
        and shores.keys() <= maps.keys()
        and PROGRAM in rows
        and MAP in maps,
        "missing voyage program or map",
    )
    restored = _restore_callers(rows, maps, original, shores)
    _check_donors(maps, visuals)
    programs = {key: row["instructions"] for key, row in rows.items()}
    _require(
        encoded(rows[PROGRAM]) == encoded(voyage_program(programs))
        and encoded(maps[MAP]) == encoded(voyage_map(maps, programs, visuals)),
        "continuous voyage differs from the reviewed recipe",
    )
    originals = _index(world["texts"])
    continuous = _texts(rows, originals, [CAPTAIN])
    delta = {
        "format": 1,
        "id": "continuous-voyage",
        "version": 1,
        "base": BASE,
        "requires": [],
        "capabilities": ["field-program-v1", "paired-terrain-v1"],
        "replacePrograms": [{"id": key, "instructions": programs[key]} for key in (CAPTAIN, INIT)],
        "addPrograms": [rows[PROGRAM]],
        "addMaps": [maps[MAP]],
    }
    for key in (CAPTAIN, INIT):
        rows[key]["instructions"] = restored[key]
    world["programs"].remove(rows.pop(PROGRAM))
    world["maps"].remove(maps.pop(MAP))
    # The text walker does not follow the queued warp into Map73.
    default = _texts(rows, originals, [CAPTAIN, "cs-503a6"])
    _require(
        continuous == default <= translated and len(default) == 53, "voyage text coverage drift"
    )
    delta = encoded(delta)
    _require(len(delta) <= 256 * 1024, "voyage Mod exceeds 256 KiB")
    base = encoded(doc)
    # Check every remaining string, including references outside field programs.
    _require(
        encoded(PROGRAM) not in base and encoded(MAP) not in base,
        "another reference to the removed voyage remains",
    )
    return base, delta


def split_mod(output):
    roles, root = voyage_predecessor(), shared_root()
    _require(
        roles["gameplay"] == "media/gameplay/campaign-ending-tunnel-v1",
        "unsupported voyage baseline",
    )
    paths = package_arguments(roles, root)
    _require_no_reparse_chain(output.absolute(), "candidate")
    output = fresh_output(output, root.resolve())
    original, shores = _original_route(root / "media/gameplay/kiwi-v1/world.json")
    translated = set(_index(json.loads(paths["catalog"].read_bytes())["texts"]))
    source = paths["campaign"] / "world.json"
    doc = _read_world(source)
    world_dependencies(doc, source)
    base, delta = _split(doc, original, shores, translated)
    output.mkdir(parents=True)
    (output / "base").mkdir()
    (output / "mods").mkdir()
    with (output / "base/world.json").open("xb") as stream:
        stream.write(base)
    with (output / "mods/continuous-voyage-1.json").open("xb") as stream:
        stream.write(delta)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--split-mod", action="store_true", help="split the predecessor into base and Mod"
    )
    parser.add_argument("source", type=Path, nargs="?")
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    if args.split_mod:
        if args.source is not None:
            parser.error("--split-mod uses the selected campaign and takes only OUTPUT")
        split_mod(args.output)
    elif args.source is None:
        parser.error("supply SOURCE OUTPUT or --split-mod OUTPUT")
    else:
        prepare(args.source, args.output)


if __name__ == "__main__":
    main()
