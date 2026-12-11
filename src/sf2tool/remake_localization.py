"""Derive the selected private campaign display catalogs; never edit corpus inputs.

Paths are relative to this checkout, independent of the caller's working directory.
The ignored output directory must be fresh. See the tracked pre-voyage and
post-voyage Chinese admission owners for selection and reproduction.
"""

from __future__ import annotations

import argparse
import json
import re
import subprocess
from collections import Counter, defaultdict
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import REPO_ROOT
from sf2tool.remake_identity_icons import field_encounters, field_item_ids
from sf2tool.source_text import read_upstream_text

_PRE_VOYAGE_RANGES = (
    (363, 363),
    (403, 405),
    (408, 410),
    (412, 412),
    (423, 423),
    (425, 430),
    (446, 447),
    (480, 505),
    (507, 573),
    (575, 581),
    (583, 586),
    (588, 596),
    (598, 617),
    (620, 651),
    (657, 789),
    (810, 842),
    (844, 878),
    (880, 1020),
    (2176, 2254),
    (2292, 2460),
    (4035, 4059),
    (4065, 4073),
)
_RANGES = (
    *_PRE_VOYAGE_RANGES,
    (110, 110),
    (158, 158),
    (2261, 2291),
    (2461, 2482),
    (3204, 3206),
    (1066, 1098),
    (1136, 1155),
    (1198, 1236),
    (1290, 1320),
    (1347, 1348),
    (3613, 3623),
    (3627, 3638),
    (1397, 1409),
    (1420, 1561),
    (1562, 1589),
    (1593, 1689),
    (2483, 2502),
    (3147, 3196),
)
# Admitted voyage, Parmecia through first Pacalon, and the New Granseal base.
# Keep later trial/region roots out even when paired with their published world.
_POST_VOYAGE_MAPS = {
    f"map-{number}"
    for number in (
        2,
        *range(6, 15),
        22,
        23,
        25,
        26,
        27,
        30,
        32,
        33,
        34,
        36,
        46,
        *range(48, 53),
        61,
        62,
        *range(67, 73),
    )
} | {"voyage-sea"}
NAME_IDS = {
    "name.ally": (0, 1, 2, 3, 4, 5, 6, 25, 28),
    "name.class": (0, 1, 2, 3, 4, 10, 11),
    "name.item": (0, 1, 2, 3, 4, 33, 45, 56, 57, 71, 72, 73, 85, 86, 103),
    "name.spell": (0, 2, 4, 6, 7, 8, 10, 11, 13, 14),
    "name.enemy": (0, 1, 2, 3, 39, 40, 56, 67, 76, 86),
}
_CALIBRATED = (
    447,
    480,
    483,
    487,
    491,
    495,
    497,
    504,
    520,
    538,
    544,
    545,
    551,
    553,
    560,
    568,
    569,
    579,
    590,
    591,
    2178,
    2187,
    2192,
    2193,
    2197,
    2203,
    2206,
    2211,
    2212,
    2299,
    2304,
    4044,
    4048,
    4052,
)
_COMMIT = "c834c652b6862bc5679fd7f69a38a7093206efc6"
_ROM = "9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9"
_CONTROL = re.compile(r"\{(?:N|W1|W2|D1|D2|D3|CLEAR)\}")
_TOKEN = re.compile(r"\{[^{}]+\}")
_SUPPORTED = re.compile(r"\{(?:N|W1|W2|D1|D2|D3|CLEAR|LEADER|NAME(?:;[0-9]+)?|CLASS|ITEM)\}")


def _require(ok: bool, message: str) -> None:
    if not ok:
        raise ValueError(message)


def _path(value: str) -> Path:
    return (REPO_ROOT / value).resolve()


def _jsonl(path: Path, key) -> dict:
    rows = [json.loads(line) for line in path.read_text(encoding="utf-8").splitlines()]
    result = {key(row): row for row in rows}
    _require(len(result) == len(rows), "duplicate corpus identity")
    return result


def _topology(source: str, target: str) -> bool:
    return (
        _CONTROL.findall(source) == _CONTROL.findall(target)
        and [Counter(_TOKEN.findall(s)) for s in _CONTROL.split(source)]
        == [Counter(_TOKEN.findall(s)) for s in _CONTROL.split(target)]
        and not re.search(r"[{}]", _TOKEN.sub("", target))
    )


def _field_text_ids(world: dict) -> set[int]:
    texts, pending = set(), set()
    for row in world["maps"]:
        for setup in (row, *row.get("setups", [])):
            if row["id"] in ("map-23", "map-46"):
                pending.update(
                    event["program"]["program"]
                    for event in setup["events"]
                    if event["kind"] == "interact" and event.get("program")
                )
            for description in setup.get("search", {}).get("descriptions", []):
                if "texts" in description:
                    texts.update(description["texts"])
                else:
                    pending.add(description["program"]["program"])
    programs = {row["id"]: row for row in world["programs"]}
    visited = set()
    while pending:
        program = pending.pop()
        visited.add(program)
        for op in programs[program]["instructions"]:
            if op["op"] in ("text-cursor", "show-text") and "text" in op:
                texts.add(op["text"])
            for key in ("target", "noTarget"):
                if isinstance(target := op.get(key), dict) and target["program"] not in visited:
                    pending.add(target["program"])
    return texts


def _entry(value: str) -> str:
    result = value.removeprefix("{CLEAR}").removesuffix("{W2}").replace("{N}", "\n")
    _require(not re.search(r"[{}]", result), "entry boundary changed")
    return result


def _location(value: dict) -> tuple[str, int]:
    return value["program"], value["instruction"]


def _program_texts(
    programs: dict, roots: list[dict | None], originals: dict
) -> tuple[set[int], set[str]]:
    """Walk instruction locations with a return stack and the last assigned text cursor."""
    pending = [(_location(root), (), None) for root in roots if root is not None]
    visited, texts, frontiers = set(), set(), set()
    while pending:
        location, callers, cursor = state = pending.pop()
        if state in visited:
            continue
        visited.add(state)
        program, index = location
        instruction = programs[program][index]
        opcode = instruction["op"]
        following = (program, index + 1)
        if opcode == "native-call":
            frontiers.add(instruction["symbol"])
            continue
        if opcode in ("end", "end-map-script", "return"):
            if callers:
                pending.append((callers[-1], callers[:-1], cursor))
            continue
        if opcode in ("call", "jump"):
            if opcode == "call":
                _require(len(callers) < 32, f"unbounded text call stack at {program}/{index}")
                callers = (*callers, following)
            pending.append((_location(instruction["target"]), callers, cursor))
            continue
        for key in ("target", "noTarget", "fullTarget", "onRequest"):
            if isinstance(target := instruction.get(key), dict):
                pending.append((_location(target), callers, cursor))
        if opcode == "text-cursor":
            cursor = instruction["text"]
        if opcode == "show-text":
            text = instruction.get("text", cursor)
            _require(text in originals, f"unresolved text cursor at {program}/{index}")
            texts.add(text)
            if "text" not in instruction:
                cursor = text + 1
        pending.append((following, callers, cursor))
    return texts, frontiers


def _post_voyage_texts(world: dict, originals: dict) -> dict:
    programs = {row["id"]: row["instructions"] for row in world["programs"]}
    result = {}
    for row in world["maps"]:
        if row["id"] not in _POST_VOYAGE_MAPS:
            continue
        direct, roots = set(), []
        for setup in (row, *row.get("setups", [])):
            roots.extend((setup.get("onLoad"), setup.get("input")))
            roots.extend(event.get("program") for event in setup["events"])
            for description in setup.get("search", {}).get("descriptions", []):
                direct.update(description.get("texts", []))
                roots.append(description.get("program"))
        for route in (row["battle"], *row.get("battles", [])):
            if route is None or route.get("unavailable"):
                continue
            roots.extend(route.get(key) for key in ("before", "start", "load"))
            outcome = route.get("outcome", {})
            roots.extend(outcome.get(key) for key in ("after", "defeated", "defeat", "return"))
        texts, frontiers = _program_texts(programs, roots, originals)
        result[row["id"]] = (texts | direct, sorted(frontiers))
    return result


def _world_row(rows: dict, text: int) -> dict:
    row = rows[text]
    source, target = row["source"], row["translation"]
    _require(row["namespace"] == "world.text" and isinstance(target, str), f"invalid row {text}")
    _require(_topology(source, target), f"control/parameter mismatch {text}")
    _require(
        all(_SUPPORTED.fullmatch(t) for t in _TOKEN.findall(source)), f"unsupported token {text}"
    )
    _require(len(target.encode("utf-16-le")) // 2 <= 8192, f"message too long {text}")
    return {"namespace": "world.text", "id": text, "text": target}


def _post_voyage_catalog(
    base: dict, world: dict, pin: dict, rows: dict, originals: dict
) -> tuple[bytes, dict]:
    _require(
        set(base) == {"package", "locale", "source", "texts", "names"}
        and base["package"] == world["package"]
        and base["locale"] == "zh-CN"
        and base["source"] == pin,
        "base catalog source identity mismatch",
    )
    old_ids = set()
    for row in base["texts"]:
        text = row["id"]
        _require(
            set(row) == {"namespace", "id", "text"}
            and row["namespace"] == "world.text"
            and text not in old_ids
            and text in originals
            and _topology(originals[text], row["text"]),
            f"invalid base catalog row {text}",
        )
        old_ids.add(text)
    closure = _post_voyage_texts(world["world"], originals)
    missing = set().union(*(texts for texts, _ in closure.values())) - old_ids
    _require(missing <= rows.keys(), "unbound non-ROM text requires its paired accepted catalog")
    additions = [_world_row(rows, text) for text in sorted(missing)]
    _require(all(row["text"].strip() for row in additions), "empty added translation")
    candidate = {**base, "texts": [*base["texts"], *additions]}
    encoded = (json.dumps(candidate, ensure_ascii=False, separators=(",", ":")) + "\n").encode(
        "utf-8"
    )
    _require(len(encoded) <= 256 * 1024, "candidate exceeds reader byte limit")
    return encoded, {
        "messages": len(candidate["texts"]),
        "names": len(candidate["names"]),
        "added": sorted(missing),
        "bytes": len(encoded),
        "maps": {
            map_id: {
                "bound": len(texts & old_ids),
                "added": sorted(texts - old_ids),
                "frontiers": frontiers,
            }
            for map_id, (texts, frontiers) in closure.items()
        },
    }


def _wooden_panel_catalog(args: argparse.Namespace) -> dict:
    inputs = (args.base_catalog, args.names)
    before = [(p.stat().st_size, p.stat().st_mtime_ns) for p in inputs]
    base = load_json(args.base_catalog)
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    authority = names["name.item", 112]
    matches = [
        row for row in base["names"] if (row["namespace"], row["index"]) == ("name.item", 112)
    ]
    _require(
        base["locale"] == "zh-CN"
        and len(matches) == 1
        and authority["source"] == "Wooden\rPanel"
        and authority["translation"] == matches[0]["text"] == "木板",
        "Wooden Panel name identity mismatch",
    )
    matches[0]["text"] = "木质面板"
    encoded = (json.dumps(base, ensure_ascii=False, separators=(",", ":")) + "\n").encode("utf-8")
    _require(len(encoded) <= 256 * 1024, "candidate exceeds reader byte limit")
    _require(
        before == [(p.stat().st_size, p.stat().st_mtime_ns) for p in inputs],
        "input changed during selection",
    )
    args.output.mkdir(parents=True)
    (args.output / "world.zh-CN.json").write_bytes(encoded)
    return {
        "messages": len(base["texts"]),
        "names": len(base["names"]),
        "changed": ["name.item/112"],
        "bytes": len(encoded),
    }


def _campaign_catalog_omissions(
    args: argparse.Namespace, world: dict, pin: dict, rows: dict
) -> tuple[bytes, dict]:
    base = load_json(args.base_catalog)
    _require(
        set(base) == {"package", "locale", "source", "texts", "names"}
        and base["package"] == world["package"]
        and base["locale"] == "zh-CN"
        and base["source"] == pin,
        "base catalog source identity mismatch",
    )
    text_id = 3376
    originals = [row["text"] for row in world["world"]["texts"] if row["id"] == text_id]
    _require(originals == [rows[text_id]["source"]], "source mismatch for world.text/3376")
    message = _world_row(rows, text_id)
    _require(bool(message["text"].strip()), "empty translation for world.text/3376")

    item_key = ("name.item", 65)
    _require(item_key[1] in field_item_ids(world["world"]), "item 65 is absent from field content")
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    authority = names[item_key]
    lines = read_upstream_text(args.upstream / authority["source_file"]).splitlines()
    _require(
        authority["source"].replace("\r", " ") == "Critical Sword"
        and authority["source_expression"] in lines[authority["source_line"] - 1],
        "source mismatch for name.item/65",
    )
    name = _name_row(item_key, authority["translation"])

    report = {"added": [], "alreadyPresent": []}
    for collection, field, addition in (("texts", "id", message), ("names", "index", name)):
        namespace, index = addition["namespace"], addition[field]
        key = f"{namespace}/{index}"
        matches = [
            row for row in base[collection]
            if (row["namespace"], row[field]) == (namespace, index)
        ]
        _require(matches in ([], [addition]), f"base catalog conflicts with authority for {key}")
        if matches:
            report["alreadyPresent"].append(key)
        else:
            base[collection].append(addition)
            report["added"].append(key)

    encoded = (json.dumps(base, ensure_ascii=False, separators=(",", ":")) + "\n").encode("utf-8")
    _require(len(encoded) <= 512 * 1024, "candidate exceeds reader byte limit")
    _require(len(base["names"]) <= 337, "candidate exceeds reader name limit")
    return encoded, {
        **report,
        "messages": len(base["texts"]),
        "names": len(base["names"]),
        "bytes": len(encoded),
    }


def _name_row(key: tuple[str, int], target: str) -> dict:
    space, index = key
    _require(
        isinstance(target, str)
        and target.strip() != ""
        and len(target.encode("utf-16-le")) // 2 <= 128
        and not re.search(r"[{}\x00-\x1f\x7f-\x9f\u2028\u2029]", target),
        f"invalid name {space}/{index}",
    )
    return {"namespace": space, "index": index, "text": target}


def derive(args: argparse.Namespace) -> dict:
    output = args.output
    _require(
        output.is_relative_to(REPO_ROOT / "local") and not output.exists(),
        "output must be a fresh directory beneath this checkout's local/",
    )
    ignored = subprocess.run(
        ["git", "-C", str(REPO_ROOT), "check-ignore", "--quiet", str(output)], check=False
    )
    _require(ignored.returncode == 0, "output must be ignored")
    if args.scope == "wooden-panel-name":
        return _wooden_panel_catalog(args)
    extra_inputs = {
        "post-voyage": (args.base_catalog,),
        "campaign-catalog-omissions": (args.base_catalog, args.names),
    }.get(args.scope, (args.names, args.entry, args.previous_world, args.previous_entry))
    inputs = (args.world, args.corpus, *extra_inputs)
    before = [(p.stat().st_size, p.stat().st_mtime_ns) for p in inputs]
    head = subprocess.run(
        ["git", "-C", str(args.upstream), "rev-parse", "HEAD"],
        check=True,
        capture_output=True,
        text=True,
    ).stdout.strip()
    _require(head == _COMMIT, "upstream commit mismatch")
    world = load_json(args.world)  # One existing world parse; no media copy or regeneration.
    pin = {k: world["provenance"][k] for k in ("repository", "commit", "romSha256")}
    _require(
        pin
        == {
            "repository": "https://github.com/ShiningForceCentral/SF2DISASM.git",
            "commit": _COMMIT,
            "romSha256": _ROM,
        },
        "world source mismatch",
    )
    rows = _jsonl(args.corpus, lambda r: r["id"])
    if args.scope == "campaign-catalog-omissions":
        encoded, report = _campaign_catalog_omissions(args, world, pin, rows)
    else:
        _require(set(rows) == set(range(4267)), "corpus identity set changed")
        originals = {r["id"]: r["text"] for r in world["world"]["texts"]}
        pinned = {
            int(m[1], 16): m[2]
            for line in read_upstream_text(
                args.upstream / "disasm/data/scripting/text/gamescript.txt"
            ).splitlines()
            if (m := re.fullmatch(r"([0-9A-Fa-f]{4})=(.*)", line))
        }
        _require(
            all(rows[i]["source"] == originals[i] == pinned[i] for i in rows),
            "source text mismatch",
        )
        if args.scope == "post-voyage":
            encoded, report = _post_voyage_catalog(
                load_json(args.base_catalog), world, pin, rows, originals
            )
    if args.scope in ("post-voyage", "campaign-catalog-omissions"):
        _require(
            before == [(p.stat().st_size, p.stat().st_mtime_ns) for p in inputs],
            "input changed during selection",
        )
        output.mkdir(parents=True)
        (output / "world.zh-CN.json").write_bytes(encoded)
        return report
    names = _jsonl(args.names, lambda r: (r["namespace"], r["index"]))
    _require(len(names) == 337, "name corpus identity set changed")
    package = world["package"]
    growth_members = {
        int(row["actor"].removeprefix("ally-")) for row in world["world"].get("growth", [])
    }
    field_texts, field_items = set(), set()
    if args.scope == "current":
        field_texts = _field_text_ids(world["world"])
        if any(
            op["op"] == "caravan"
            for program in world["world"]["programs"]
            for op in program["instructions"]
        ):
            field_texts.update((2, 10))
        field_items = field_item_ids(world["world"]) - {127}
    pacalon_castle = args.scope == "current" and any(
        row["id"] == "map-36" for row in world["world"]["maps"]
    )
    if pacalon_castle:
        field_texts.update(range(3281, 3308))
    if args.scope == "current" and any(row["id"] == "map-2" for row in world["world"]["maps"]):
        field_texts.update(range(3583, 3595))
    if args.scope == "current" and any(row["id"] == "map-25" for row in world["world"]["maps"]):
        field_texts.update(range(1956, 1970))
        field_texts.update(range(1971, 1979))
    if args.scope == "current" and any(row["id"] == "map-30" for row in world["world"]["maps"]):
        field_texts.update(range(1705, 1733))
    if args.scope == "current" and any(
        row["id"] == "cs-55bee" for row in world["world"]["programs"]
    ):
        # New Granseal return: existing town callers, audience, Janet and the
        # mandatory gift's actual recipient/item acknowledgement.
        field_texts.update(range(1021, 1136))
        field_texts.update(range(1237, 1290))
        field_texts.add(213)
    if args.scope == "current" and any(
        row["id"] == "cs-4ffda" for row in world["world"]["programs"]
    ):
        field_texts.update(range(3341, 3359))
    hassan = args.scope == "current" and any(row["id"] == "map-9" for row in world["world"]["maps"])
    if hassan:
        field_texts.update(range(2513, 2520))
        field_texts.update(range(1363, 1397))
        if 12 in growth_members:
            field_texts.update(range(1411, 1420))
    shrine = args.scope == "current" and any(
        row["id"] == "map-12" for row in world["world"]["maps"]
    )
    if shrine:
        field_texts.update(range(3197, 3204))
    taros = shrine and any(row["id"] == "abcs-battle18" for row in world["world"]["programs"])
    if taros:
        field_texts.update(range(2520, 2543))
        field_items.update((61, 110))
    if args.scope == "current" and any(row["id"] == "map-51" for row in world["world"]["maps"]):
        field_texts.update(range(2543, 2566))
    if args.scope == "current" and any(row["id"] == "map-32" for row in world["world"]["maps"]):
        field_texts.update(range(2590, 2596))
    if args.scope == "current" and any(row["id"] == "map-33" for row in world["world"]["maps"]):
        if any(
            setup["id"] == "ms-map33-flag786"
            for row in world["world"]["maps"]
            if row["id"] == "map-33"
            for setup in row.get("setups", [])
        ):
            field_texts.update(range(1898, 1956))
        field_texts.update(range(1804, 1840))
    if args.scope == "current" and any(
        setup["id"] == "ms-map33-flag523"
        for row in world["world"]["maps"]
        for setup in row.get("setups", [])
    ):
        field_texts.update(range(1840, 1898))
        field_texts.add(1904)  # Goliath's F783-set ordinary return dialogue.
    if args.scope == "current" and any(row["id"] == "map-22" for row in world["world"]["maps"]):
        field_texts.update(range(1748, 1804))
    if args.scope == "current" and any(
        row["id"] == "cs-5b6c0" for row in world["world"]["programs"]
    ):
        field_texts.update(range(3207, 3280))
    floor_world = args.scope == "current" and any(
        row["id"] == "map-26" for row in world["world"]["maps"]
    )
    if floor_world:
        field_texts.update(range(1739, 1748))
    willard = args.scope == "current" and any(
        row["id"] == "map-27" for row in world["world"]["maps"]
    )
    if willard:
        field_texts.update(range(1733, 1739))
    eastern_shrine = args.scope == "current" and any(
        row["id"] == "map-61" for row in world["world"]["maps"]
    )
    if eastern_shrine:
        field_texts.update(range(3642, 3649))
        field_texts.update(range(2503, 2513))
    shrine_battle = eastern_shrine and any(
        route.get("encounter") == "battle-15" and not route.get("unavailable")
        for row in world["world"]["maps"]
        if (route := row.get("battle"))
    )
    battle19 = args.scope == "current" and any(
        route.get("encounter") == "battle-19" and not route.get("unavailable")
        for row in world["world"]["maps"]
        if (route := row.get("battle"))
    )
    battle20 = args.scope == "current" and any(
        route.get("encounter") == "battle-20" and not route.get("unavailable")
        for row in world["world"]["maps"]
        if (route := row.get("battle"))
    )
    battle21 = args.scope == "current" and any(
        route.get("encounter") == "battle-21" and not route.get("unavailable")
        for row in world["world"]["maps"]
        if (route := row.get("battle"))
    )
    if battle21:
        field_texts.update(range(2576, 2590))
    battle22 = args.scope == "current" and any(
        route.get("encounter") == "battle-22" and not route.get("unavailable")
        for row in world["world"]["maps"]
        if (route := row.get("battle"))
    )
    if battle20:
        field_texts.update(range(2566, 2576))
    encounters = field_encounters(world["world"]) if args.scope == "current" else set()
    northern_enemies = bool(encounters & {"battle-24", "battle-25"})
    battle26 = "battle-26" in encounters
    if battle26:
        field_texts.update(range(2596, 2658))
    battle25 = "battle-25" in encounters
    repeat_enemies = {
        enemy for entry in world.get("encounters", []) for enemy in entry.get("repeatEnemies", [])
    }
    growth_classes = {row["classId"] for row in world["world"].get("growth", [])}
    party_boost = args.scope == "current" and any(
        spell["spell"] == "boost"
        for growth in world["world"].get("growth", [])
        for spell in growth["spells"]
    )
    del world
    ranges = _PRE_VOYAGE_RANGES if args.scope == "pre-voyage" else _RANGES
    base_texts = {i for start, end in ranges for i in range(start, end + 1)}
    world_ids = sorted(base_texts | field_texts)
    selected = [_world_row(rows, text) for text in world_ids]
    selected_names = []
    name_ids = dict(NAME_IDS)
    if args.scope == "current":
        name_ids["name.ally"] = tuple(sorted((*name_ids["name.ally"], 7, 8, 9, 10)))
        name_ids["name.class"] = tuple(sorted((*name_ids["name.class"], 6, 7, 8, 9)))
        name_ids["name.item"] = tuple(sorted((*name_ids["name.item"], 19, 35, 46, 58, 87, 88)))
        name_ids["name.spell"] = tuple(sorted((*name_ids["name.spell"], 12)))
        name_ids["name.enemy"] = tuple(
            sorted((*name_ids["name.enemy"], 4, 5, 6, 7, 8, 41, 42, 57, 58, 68, 69, 77, 78))
        )
    if hassan:
        name_ids["name.enemy"] += (10, 59, 87)
        name_ids["name.spell"] += (40,)
        name_ids["name.ally"] += (11, 12)
    if shrine or shrine_battle:
        name_ids["name.enemy"] += (9, 43, 60)
    if shrine:
        name_ids["name.enemy"] += (11,)
    if taros:
        name_ids["name.enemy"] += (88,)
    if battle19:
        name_ids["name.enemy"] += (12, 70, 79)
    if battle20:
        name_ids["name.ally"] += (13,)
        name_ids["name.enemy"] += (44,)
        name_ids["name.class"] += (5,)
    if battle21:
        name_ids["name.enemy"] += (17,)  # Skeleton
    if battle22:
        name_ids["name.enemy"] += (13, 14, 61, 71, 80, 89)  # Chess pieces
    if willard:
        name_ids["name.enemy"] += (15, 16, 90)
    if pacalon_castle:
        name_ids["name.ally"] += (22,)  # Frayja is named before joining.
    if floor_world:
        name_ids["name.ally"] += (16, 17)  # Floor World residents; text1747 fixes Randolf's name.
    extra_growth = (
        growth_members.difference(name_ids["name.ally"]) if args.scope == "current" else set()
    )
    name_ids["name.ally"] += tuple(sorted(extra_growth))
    extra_classes = (
        growth_classes.difference(name_ids["name.class"]) if args.scope == "current" else set()
    )
    name_ids["name.class"] += tuple(sorted(extra_classes))
    if 82 in repeat_enemies:
        field_items.add(28)  # Equipped Brass Knuckles
    road_enemies = (
        {17, 45, 62, 81}.difference(name_ids["name.enemy"]) if northern_enemies else set()
    )
    if battle26:
        road_enemies.update({19, 72}.difference(name_ids["name.enemy"]))
    name_ids["name.enemy"] += tuple(sorted(road_enemies))
    if northern_enemies or party_boost:
        name_ids["name.spell"] += (3,)  # BOOST
    if northern_enemies or 81 in repeat_enemies:
        name_ids["name.spell"] += (1,)  # AURA
    if battle25:
        name_ids["name.enemy"] += (18,)  # Dark Soldier
        name_ids["name.spell"] += (5,)  # ATTACK
    repeat_names = repeat_enemies.difference(name_ids["name.enemy"])
    name_ids["name.enemy"] += tuple(sorted(repeat_names))
    extra_items = field_items.difference(name_ids["name.item"])
    name_ids["name.item"] = tuple(sorted((*name_ids["name.item"], *extra_items)))
    for space, indices in sorted(name_ids.items()):
        for i in indices:
            row = names[space, i]
            target = row["translation"]
            lines = read_upstream_text(args.upstream / row["source_file"]).splitlines()
            _require(
                row["source_expression"] in lines[row["source_line"] - 1],
                f"name source {space}/{i}",
            )
            selected_names.append(_name_row((space, i), target))
    previous = load_json(args.previous_world)
    _require(
        previous["package"] == package
        and previous["source"] == pin
        and len(previous["texts"]) == 209,
        "historical world identity mismatch",
    )
    old = {r["id"]: r["text"] for r in previous["texts"]}
    _require(len(old) == 209 and set(old) <= set(world_ids), "historical subset mismatch")
    changed = sorted(i for i in old if old[i] != rows[i]["translation"])
    _require(tuple(changed) == _CALIBRATED, "unexpected historical translation change")
    review = [
        {
            "id": i,
            "source": rows[i]["source"],
            "old": old[i],
            "new": rows[i]["translation"],
            "reason": (
                "Accepted full-corpus name/title calibration; preserved source control topology."
            ),
        }
        for i in changed
    ]
    entry_source = load_json(args.entry)
    old_entry = load_json(args.previous_entry)
    _require(
        old_entry["package"] == entry_source["profile"]
        and old_entry["source"]["commit"] == entry_source["upstreamCommit"]
        and old_entry["source"]["romSha256"] == entry_source["romSha256"],
        "entry source mismatch",
    )
    entry_rows = [
        {"namespace": "entry.text", "id": i, "text": _entry(rows[i]["translation"])}
        for i in range(216, 222)
    ]
    _require(
        entry_rows == old_entry["texts"]
        and all(_topology(rows[i]["source"], rows[i]["translation"]) for i in range(216, 222))
        and all(
            _entry(rows[i]["source"]) == entry_source["dialogue"][str(i)] for i in range(216, 222)
        ),
        "approved entry aliases changed",
    )
    catalog = {
        "package": package,
        "locale": "zh-CN",
        "source": pin,
        "texts": selected,
        "names": selected_names,
    }
    entry_catalog = {**old_entry, "texts": entry_rows}
    texts = defaultdict(list)
    for row in selected:
        texts[row["text"]].append(row["id"])
    heuristic = {
        "visiblePlaceholderIds": [
            r["id"] for r in selected if re.search(r"TODO|空白占位|\(blank\)", r["text"], re.I)
        ],
        "literalControlIds": [
            r["id"] for r in selected if re.search(r"[\x00-\x08\x0b-\x1f\x7f-\x9f]", r["text"])
        ],
        "rawSymbolIds": [
            r["id"]
            for r in selected
            if re.search(r"\b(?:cs_|byte_|word_|loc_)[0-9A-Fa-f]+\b", r["text"])
        ],
        "repeatedLongTargets": [
            ids
            for target, ids in texts.items()
            if len(target) > 16 and len({rows[i]["source"] for i in ids}) > 2
        ],
    }
    _require(not any(heuristic.values()), "selected heuristic QA needs review")
    files = {
        "world.zh-CN.json": catalog,
        "entry.zh-CN.json": entry_catalog,
        "historical-review.json": review,
        "heuristic.json": heuristic,
    }
    encoded = {
        name: (json.dumps(value, ensure_ascii=False, indent=2) + "\n").encode("utf-8")
        for name, value in files.items()
    }
    if args.scope == "current":
        # The growing campaign needs no larger reader budget: omit transport
        # whitespace while retaining the exact selected messages and identities.
        encoded["world.zh-CN.json"] = (
            json.dumps(catalog, ensure_ascii=False, separators=(",", ":")) + "\n"
        ).encode("utf-8")
    _require(
        len(encoded["world.zh-CN.json"]) <= 256 * 1024
        and len(selected)
        == (806 if args.scope == "pre-voyage" else 1362 + len(field_texts - base_texts))
        and len(selected_names) <= 337
        and len(selected_names)
        == (
            51
            if args.scope == "pre-voyage"
            else 79
            + 6 * hassan
            + 3 * (shrine or shrine_battle)
            + shrine
            + taros
            + 3 * battle19
            + 3 * battle20
            + battle21
            + 6 * battle22
            + 2 * floor_world
            + pacalon_castle
            + 3 * willard
            + len(extra_items)
            + len(repeat_names)
            + len(road_enemies)
            + northern_enemies
            + 2 * battle25
            + (northern_enemies or 81 in repeat_enemies)
            + len(extra_growth)
            + len(extra_classes)
        ),
        "candidate budget/selection mismatch",
    )
    _require(
        before == [(p.stat().st_size, p.stat().st_mtime_ns) for p in inputs],
        "input changed during selection",
    )
    output.mkdir(parents=True)
    for name, value in encoded.items():
        (output / name).write_bytes(value)
    return {
        "messages": len(selected),
        "names": len(selected_names),
        "entryAliases": 6,
        "historicalChanges": changed,
        "bytes": {k: len(v) for k, v in encoded.items()},
        "strict": "passed",
        "heuristic": heuristic,
    }


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", required=True, type=_path)
    text_inputs = ("world", "corpus", "upstream")
    seed_inputs = ("names", "entry", "previous-world", "previous-entry")
    for key in (*text_inputs, *seed_inputs, "base-catalog"):
        parser.add_argument("--" + key, type=_path)
    parser.add_argument(
        "--scope",
        choices=(
            "current",
            "pre-voyage",
            "post-voyage",
            "wooden-panel-name",
            "campaign-catalog-omissions",
        ),
        default="current",
    )
    args = parser.parse_args()
    required = {
        "wooden-panel-name": ("base-catalog", "names"),
        "post-voyage": (*text_inputs, "base-catalog"),
        "campaign-catalog-omissions": (*text_inputs, "base-catalog", "names"),
    }.get(args.scope, (*text_inputs, *seed_inputs))
    if missing := [f"--{key}" for key in required if getattr(args, key.replace("-", "_")) is None]:
        parser.error(f"--scope {args.scope} requires {', '.join(missing)}")
    try:
        result = derive(args)
    except (OSError, ValueError, KeyError, TypeError, subprocess.CalledProcessError) as error:
        parser.exit(1, f"Catalog selection failed: {error}\n")
    print(json.dumps(result, ensure_ascii=False))


if __name__ == "__main__":
    main()
