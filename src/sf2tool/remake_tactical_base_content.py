"""Lower the pinned headquarters initializer and member quote callers."""

import re

from sf2tool.h2.battle_global_data import _tokens

SOURCE = "disasm/code/common/scripting/map/headquartersfunctions.asm"


def program(compiler, symbol, rows):
    def location(index):
        return {"program": symbol.lower().replace("_", "-"), "instruction": index}

    if (
        rows
        and rows[0]["opcode"] == "jmp"
        and rows[0]["operandText"] == "InitializeTacticalBaseForceMembers"
    ):
        if len(rows) != 2 or rows[1]["opcode"] != "rts":
            raise ValueError("headquarters initializer shape changed")
        compiler.sources.add(SOURCE)
        positions = compiler.source_operations(SOURCE, "table_TacticalBaseBattlePartyPositions")
        seats = []
        for row in positions:
            if row["opcode"] != "dc.b":
                raise ValueError("unsupported headquarters seating row")
            x, y = map(compiler.number, _tokens(row["operandText"]))
            seats.append({"x": x, "y": y})
        if len(seats) != 11:
            raise ValueError("headquarters active seating capacity changed")
        return [
            {
                "op": "initialize-tactical-base",
                "activePositions": seats,
                "deadSprite": compiler.equates["MAPSPRITE_BLUE_FLAME"],
            },
            {"op": "end"},
        ]
    if (
        len(rows) != 2
        or rows[1]["opcode"] != "jmp"
        or rows[1]["operandText"] != "DisplayTacticalBaseQuote"
    ):
        return None
    if rows[0]["opcode"] != "moveq":
        raise ValueError("unsupported headquarters member operand")
    operand, register = _tokens(rows[0]["operandText"])
    if register != "d0":
        raise ValueError("headquarters member register changed")
    member = compiler.number(operand.removeprefix("#"))
    compiler.sources.add(SOURCE)
    source = (compiler.upstream / SOURCE).read_text(encoding="utf-8")
    quote = source.split("DisplayTacticalBaseQuote:", 1)[1].split(
        "End of function DisplayTacticalBaseQuote", 1
    )[0]
    bases = re.findall(r"addi\.w\s+#\$([0-9A-F]+),d0", quote)
    if bases != ["DC3", "DE1"] or "move.w  #1,d0" not in quote:
        raise ValueError("headquarters quote selection changed")

    def text(number):
        return {
            "op": "show-text",
            "mode": "single",
            "speaker": None,
            "useEventSpeaker": True,
            "text": number,
            "explicitWindows": True,
            "displayMemberName": member,
        }

    return [
        {"op": "branch-alive", "actor": f"ally-{member}", "whenAlive": True, "target": location(3)},
        text(1),
        {"op": "end"},
        {
            "op": "branch-flag",
            "flag": compiler.equates["FORCEMEMBER_ACTIVE_FLAGS_START"] + member,
            "whenSet": False,
            "target": location(6),
        },
        text(int(bases[0], 16) + member),
        {"op": "end"},
        text(int(bases[1], 16) + member),
        {"op": "end"},
    ]


def mount(base, upstream, canonical_path, output):
    """Prepare one isolated successor of the selected gameplay role."""
    import copy
    import json
    import shutil

    from sf2tool.paths import repo_path
    from sf2tool.remake_exploration_content import checked_canonical, map_compiler
    from sf2tool.remake_exploration_maps import compile_maps
    from sf2tool.remake_private_package import include_sources, relative_file

    output = output.resolve()
    scratch = repo_path("local").resolve()
    if output == scratch or not output.is_relative_to(scratch) or output.exists():
        raise ValueError("candidate requires a fresh directory under this checkout local/")
    package = json.loads(relative_file(base, "world.json").read_bytes())
    canonical = checked_canonical(canonical_path, upstream)
    if (
        package["provenance"]["commit"] != canonical["upstream"]["commit"]
        or package["provenance"]["romSha256"] != canonical["romSha256"]
    ):
        raise ValueError("candidate and canonical source identity differ")
    selection = json.loads(repo_path("remake/content/private/pre-voyage-opening.json").read_bytes())
    if any(46 not in selection[key] for key in ("maps", "eventMaps", "searchMaps")):
        raise ValueError("headquarters is not selected for map, events and Search")
    world = package["world"]
    if any(row["id"] == "map-46" for row in world["maps"]):
        raise ValueError("headquarters is already mounted")
    compiler = map_compiler(canonical, upstream, selection, [46])
    addition = compile_maps(compiler, canonical, selection, {}, only_maps=[46])[0]
    maps = {row["id"]: row for row in canonical["maps"]}
    castle, headquarters = maps[7], maps[46]
    for key in ("palette", "tilesets"):
        if castle[key] != headquarters[key]:
            raise ValueError("headquarters atlas donor differs")
    if castle["references"]["blockset"] != headquarters["references"]["blockset"]:
        raise ValueError("headquarters block donor differs")
    mounted_castle = next(row for row in world["maps"] if row["id"] == "map-7")
    addition["basePalette"] = copy.deepcopy(mounted_castle["basePalette"])
    visual = copy.deepcopy(
        next(row for row in world["presentation"]["maps"] if row["map"] == "map-7")
    )
    visual["map"] = "map-46"
    area_table = next(
        row
        for row in canonical["resources"]["areaTables"]
        if row["id"] == headquarters["references"]["areaTable"]
    )
    visual["music"] = [
        {"field": row["defaultMusic"], "battle": row["defaultMusic"]}
        for row in area_table["records"]
    ]
    world["presentation"]["maps"].append(visual)
    world["maps"].append(addition)
    old_programs = {row["id"]: row for row in world["programs"]}
    new_programs = {row["id"]: row for row in compiler.programs.values()}
    pending = set()

    def references(value):
        if isinstance(value, dict):
            if "program" in value and isinstance(value["program"], str):
                pending.add(value["program"])
            for child in value.values():
                references(child)
        elif isinstance(value, list):
            for child in value:
                references(child)

    references(addition)
    visited = set()
    texts = set()
    while pending:
        identity = pending.pop()
        if identity in visited:
            continue
        visited.add(identity)
        row = old_programs.get(identity) or new_programs[identity]
        if identity not in old_programs and any(
            op["op"] == "native-call" for op in row["instructions"]
        ):
            raise ValueError("unimplemented headquarters callback: " + identity)
        for op in row["instructions"]:
            if op["op"] in ("show-text", "text-cursor") and "text" in op:
                texts.add(op["text"])
        references(row["instructions"])
    world["programs"].extend(
        new_programs[identity] for identity in sorted(visited - old_programs.keys())
    )
    # Change only the incoming source warp in each admitted castle setup.
    warp_selection = {**selection, "eventMaps": [], "searchMaps": []}
    incoming = compile_maps(compiler, canonical, warp_selection, {}, only_maps=[7])[0]
    (warp,) = (row for row in incoming["events"] if row.get("map") == "map-46")
    for setup in (mounted_castle, *mounted_castle.get("setups", [])):
        (index,) = (
            i
            for i, row in enumerate(setup["events"])
            if row["kind"] == "warp-frontier" and (row["x"], row["y"]) == (warp["x"], warp["y"])
        )
        setup["events"][index] = copy.deepcopy(warp)
    gamescript = "disasm/data/scripting/text/gamescript.txt"
    compiler.sources.add(gamescript)
    source_texts = {
        int(line[:4], 16): line[5:]
        for line in (upstream / gamescript).read_text(encoding="utf-8").splitlines()
        if re.match(r"^[0-9A-Fa-f]{4}=", line)
    }
    existing_texts = {row["id"] for row in world["texts"]}
    world["texts"].extend(
        {"id": key, "text": source_texts[key]} for key in sorted(texts - existing_texts)
    )
    include_sources(package, upstream, compiler.sources)
    files = [path for path in base.rglob("*") if path.is_file()]
    if sum(path.stat().st_size for path in files) > 400 * 1024 * 1024:
        raise ValueError("base role exceeds the measured 400 MiB copy allowance")
    for path in files:
        relative_file(base, path.relative_to(base).as_posix())
    shutil.copytree(base, output)
    (output / "world.json").write_text(
        json.dumps(package, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
    )
    return {
        "map": addition["id"],
        "residents": len(addition["entities"]),
        "programs": len(visited),
        "addedTexts": len(texts - existing_texts),
    }


def catalog(world_path, base_path, derived_path, output):
    """Keep the selected catalog unchanged except for reached headquarters identities."""
    import copy
    import json

    from sf2tool.paths import repo_path
    from sf2tool.remake_localization import _field_text_ids

    if output.exists() or not output.resolve().is_relative_to(repo_path("local").resolve()):
        raise ValueError("catalog output requires a fresh checkout-local path")
    base = json.loads(base_path.read_bytes())
    derived = json.loads(derived_path.read_bytes())
    if any(base[key] != derived[key] for key in ("package", "locale", "source")):
        raise ValueError("catalog source identity differs")
    world = json.loads(world_path.read_bytes())["world"]
    (headquarters,) = (row for row in world["maps"] if row["id"] == "map-46")
    ids = _field_text_ids({"maps": [headquarters], "programs": world["programs"]})
    members = {
        op["displayMemberName"]
        for program in world["programs"]
        for op in program["instructions"]
        if op.get("text") in ids and "displayMemberName" in op
    }
    result = copy.deepcopy(base)
    added = {}
    for kind, key, required in (
        ("texts", "id", {("world.text", value) for value in ids}),
        ("names", "index", {("name.ally", value) for value in members}),
    ):
        old = {(row["namespace"], row[key]): row for row in base[kind]}
        new = {(row["namespace"], row[key]): row for row in derived[kind]}
        if not required <= new.keys() or any(old[k] != new[k] for k in required & old.keys()):
            raise ValueError("missing or changed required catalog entry")
        additions = [new[k] for k in sorted(required - old.keys())]
        result[kind].extend(additions)
        added[kind] = [row[key] for row in additions]
    encoded = (json.dumps(result, ensure_ascii=False, separators=(",", ":")) + "\n").encode("utf-8")
    if len(encoded) > 256 * 1024:
        raise ValueError("catalog exceeds consumer admission budget")
    output.write_bytes(encoded)
    return {"added": added, "changed": [], "removed": [], "bytes": len(encoded)}


if __name__ == "__main__":
    import argparse
    import json
    from pathlib import Path

    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    mount_parser = commands.add_parser("mount")
    for option in ("base", "upstream", "canonical", "output"):
        mount_parser.add_argument("--" + option, required=True, type=Path)
    catalog_parser = commands.add_parser("catalog")
    for option in ("world", "base", "derived", "output"):
        catalog_parser.add_argument("--" + option, required=True, type=Path)
    args = parser.parse_args()
    if args.command == "mount":
        result = mount(args.base, args.upstream, args.canonical, args.output)
    else:
        result = catalog(args.world, args.base, args.derived, args.output)
    print(json.dumps(result))
