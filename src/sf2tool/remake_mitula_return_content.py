"""Add the real rain-state Tristan/Pacalon visits to the selected Battle29 package.

Only metadata and the paired catalog are written. Retained immutable media are
hardlinked; the three later-chapter stops do not admit Map1 or Frayja's journey.
"""

import argparse
import json
import os
import shutil
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_private_package import include_sources, relative_file

BOUNDARIES = (
    (
        60006,
        "tristan-rain-south-boundary",
        "The southern route is not available{N}in this chapter. "
        "You can return{N}to town or Mitula Shrine.{W1}",
        "本章节尚未开放南方路线。{N}你可以返回镇上{N}或密图拉神殿。{W1}",
    ),
    (
        60007,
        "pacalon-rain-south-boundary",
        "The route beyond Pacalon is not{N}available in this chapter. "
        "You can{N}still explore the town and castle.{W1}",
        "本章节尚未开放{N}帕卡隆外的路线。{N}你仍可探索镇上和城堡。{W1}",
    ),
    (
        60008,
        "frayja-journey-boundary",
        "Frayja's journey is not available{N}in this chapter. "
        "You can continue{N}exploring the town and castle.{W1}",
        "本章节尚未开放{N}弗雷亚的旅程。{N}你仍可继续探索镇上和城堡。{W1}",
    ),
)
RETURN_TEXTS = [*range(1997, 2017), *range(3308, 3323), *range(3595, 3604), 4150]


def compact_bytes(value):
    return sum(
        len(part.encode("utf-8"))
        for part in json.JSONEncoder(ensure_ascii=False, separators=(",", ":")).iterencode(value)
    )


def location(program, instruction=0):
    return {"program": program, "instruction": instruction}


def south_boundary(events, map_id):
    """Keep drought travel and make only the held-530 southern request recoverable."""
    boundary = BOUNDARIES[0 if map_id == 15 else 1][1]
    result = []
    for row in events:
        if row.get("x") is None and row.get("y") == 31:
            if map_id == 15:
                _require(
                    row["kind"] == "warp"
                    and row["map"] == "map-74"
                    and row["requiredFlag"] is None,
                    "Tristan south source shape",
                )
                result.append(
                    dict(
                        kind="step",
                        x=None,
                        y=31,
                        marker=row["marker"],
                        requiredFlag=530,
                        requiredValue=True,
                        program=location(boundary),
                    )
                )
                row = {**row, "requiredFlag": 530, "requiredValue": False}
            elif row["requiredFlag"] == 530 and row["requiredValue"]:
                _require(
                    row["kind"] == "warp-frontier"
                    and row["program"] == location("map-2-switched-71"),
                    "Pacalon south source shape",
                )
                row = {**row, "kind": "step", "program": location(boundary)}
        result.append(row)
    return result


def compose(args):
    canonical = checked_canonical(args.canonical, args.upstream)
    package = load_json(relative_file(args.base, "world.json"))
    previous_bytes = compact_bytes(package)
    world = package["world"]
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(
        pin["commit"] == canonical["upstream"]["commit"]
        and pin["romSha256"] == canonical["romSha256"],
        "canonical/gameplay mismatch",
    )
    maps = {row["id"]: row for row in world["maps"]}
    _require(
        len(maps) == 60
        and "map-0" in maps
        and "map-1" not in maps
        and len(package["encounters"]) == 29,
        "expected selected Battle29 predecessor",
    )
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in maps if key.startswith("map-")],
        battles=[],
        eventMaps=[2, 15, 36],
        searchMaps=[2, 15, 36],
        itemEventMaps=[2, 15, 36],
        churchSavepointMaps=[2, 15, 36],
    )
    compiler = map_compiler(canonical, args.upstream, selection, [2, 15, 36])
    prepared = compile_maps(
        compiler,
        canonical,
        selection,
        {},
        selected_setups={n: f"ms_map{n}_flag530" for n in (2, 15, 36)},
        only_maps=[2, 15, 36],
    )
    variants = []
    for row in prepared:
        current = maps[row["id"]]
        n = int(row["id"][4:])
        identity = f"ms-map{n}-flag530"
        _require(
            any(v == {"flag": 530, "setup": identity} for v in current["setup"]["variants"])
            and all(v["id"] != identity for v in current.get("setups", [])),
            "expected unbound rain setup",
        )
        for key in ("layout", "layoutEvents", "entryFlags", "setup", "areas", "churchSavepoint"):
            _require(current[key] == row[key], "changed shared map definition: " + key)
        if n in (2, 15):
            current["events"] = south_boundary(current["events"], n)
            row["events"] = south_boundary(row["events"], n)
        else:
            offer = next(e for e in row["events"] if e.get("entity") == "entity-22")
            _require(offer["program"] == location("map36-212-entityevent0"), "Frayja callback")
            offer["program"] = location(BOUNDARIES[2][1])
        variant = {
            "id": identity,
            **{key: row[key] for key in ("entities", "events", "onLoad", "input", "search")},
            # The accepted corpus includes the expanded promotion appearance bindings.
            "population": current["population"],
        }
        current.setdefault("setups", []).append(variant)
        variants.append(variant)

    existing = {row["id"]: row for row in world["programs"]}
    compiled = {row["id"]: row for row in compiler.programs.values()}
    boundary_ids = {row[1] for row in BOUNDARIES}
    reached = set()

    def references(value):
        if isinstance(value, dict):
            key = value.get("program")
            if isinstance(key, str) and key not in reached and key not in boundary_ids:
                reached.add(key)
                if key not in existing:
                    references(compiled[key])
            for child in value.values():
                references(child)
        elif isinstance(value, list):
            for child in value:
                references(child)

    references(variants)
    additions = [row for key, row in compiled.items() if key in reached and key not in existing]
    _require(
        not any(op["op"] == "native-call" for r in additions for op in r["instructions"]),
        "unimplemented reached program",
    )
    # RunMapSetupEntityEvent installs the interacting resident's speech. Scene texts
    # have explicit speakers; descriptions remain speakerless. The temporary257
    # callback's fall-through lives in its own source label.
    for row in additions:
        if "-212-entityevent" in row["id"] or row["id"] == "byte-5d998":
            for op in row["instructions"]:
                if op["op"] == "show-text" and op["speaker"] is None:
                    op["useEventSpeaker"] = True
    for text, key, english, _ in BOUNDARIES:
        _require(
            key not in existing and all(r["id"] != text for r in world["texts"]),
            "authored identity collision",
        )
        instructions = [
            dict(
                op="show-text",
                mode="single",
                speaker=None,
                text=text,
                explicitWindows=True,
                waitForAcknowledgement=False,
            ),
            {"op": "close-text"},
            {"op": "end"},
        ]
        if key == BOUNDARIES[2][1]:
            instructions.insert(
                0, dict(op="branch-flag", flag=811, whenSet=True, target=location(key, 3))
            )
        additions.append(
            dict(id=key, source="authored/" + key, entitiesRunning=False, instructions=instructions)
        )
        world["texts"].append(dict(id=text, text=english))
    world["programs"].extend(additions)
    compiler.sources.add("disasm/code/common/scripting/map/mapsetupsfunctions_1.asm")
    include_sources(package, args.upstream, compiler.sources)

    catalog = load_json(args.catalog)
    _require(
        catalog["package"] == package["package"]
        and catalog["source"] == pin
        and catalog["locale"] == "zh-CN"
        and len(catalog["texts"]) == 2509
        and len(catalog["names"]) == 211,
        "paired Battle29 catalog mismatch",
    )
    originals = {row["id"]: row["text"] for row in world["texts"]}
    corpus = _jsonl(args.corpus, lambda row: row["id"])
    known = {row["id"] for row in catalog["texts"]}
    for text in RETURN_TEXTS:
        _require(
            text not in known and corpus[text]["source"] == originals[text],
            "source/catalog row mismatch",
        )
        catalog["texts"].append(_world_row(corpus, text))
    catalog["texts"].extend(
        dict(namespace="world.text", id=text, text=chinese) for text, _, _, chinese in BOUNDARIES
    )
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    name = names[("name.class", 23)]
    _require(
        name["source"] == "BDBT"
        and isinstance(name["translation"], str)
        and 0 < len(name["translation"].strip()) <= 128
        and not any(
            row["namespace"] == "name.class" and row["index"] == 23 for row in catalog["names"]
        ),
        "Skreech class name authority",
    )
    catalog["names"].append(dict(namespace="name.class", index=23, text=name["translation"]))
    delta = compact_bytes(package) - previous_bytes
    _require(0 < delta <= 128 * 1024, "metadata budget exceeded")
    return package, catalog, len(additions), delta


def prepare(args):
    args.base = args.base.resolve(strict=True)
    output = args.output.resolve()
    _require(
        output.is_relative_to(repo_path("local"))
        and not output.exists()
        and not output.is_relative_to(args.base),
        "use a fresh checkout-local candidate",
    )
    _require(shutil.disk_usage(repo_path("local")).free >= 4 * 1024**3, "need 4 GiB free")
    package, catalog, count, delta = compose(args)
    encoded = json.dumps(catalog, ensure_ascii=False, separators=(",", ":")).encode("utf-8")
    _require(len(encoded) <= 260 * 1024, "catalog output budget exceeded")
    output.mkdir(parents=True)
    for source in args.base.rglob("*"):
        if not source.is_file() or source in (
            args.base / "world.json",
            args.base / "world.zh-CN.json",
        ):
            continue
        relative = source.relative_to(args.base)
        source = relative_file(args.base, relative.as_posix())
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        os.link(source, target)
    (output / "world.zh-CN.json").write_bytes(encoded)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    size = (output / "world.json").stat().st_size
    total = sum(p.stat().st_size for p in output.rglob("*") if p.is_file())
    _require(
        0 < delta <= 128 * 1024 and size <= 124 * 1024**2 and total <= 465 * 1024**2,
        "candidate budget exceeded",
    )
    return dict(
        worldBytes=size,
        metadataDeltaBytes=delta,
        candidateBytes=total,
        catalogBytes=len(encoded),
        newPrograms=count,
        catalogTexts=len(catalog["texts"]),
    )


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "canonical", "catalog", "corpus", "names", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(parser.parse_args())))


if __name__ == "__main__":
    main()
