"""Compose the two late Yeel setups into a private campaign successor."""

import argparse
import json
from pathlib import Path

from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded
from sf2tool.remake_battle34_content import (
    extend_catalog,
    fresh_output,
    include_approach_programs,
)
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.remake_promotion_appearances import read_json

FOLDER = "disasm/data/maps/entries/map05/mapsetups/"


def register_visit(compiler):
    for name in ("s2_entityevents_530", "s3_zoneevents_530", "s6_initfunction_530",
                 "scripts_1", "scripts_2", "pointertable_530", "pointertable_28"):
        compiler.register_file(FOLDER + name + ".asm")
    path = FOLDER + "s5_itemevents_530.asm"
    table = "ms_map5_flag530_Section5"
    target = "Map5_212_DefaultItemEvent0"
    _require([(r["opcode"], r["operandText"]) for r in compiler.source_operations(path, table)] ==
             [("msDefaultItemEvent", target + "-" + table)]
             and [r["opcode"] for r in compiler.source_operations(path, target)] == ["rts"],
             "late Yeel item callback changed")


def bind_dialogue(compiler):
    path = FOLDER + "s2_entityevents_530.asm"
    symbol = "Map5_212_EntityEvent4"
    rows = compiler.source_operations(path, symbol)
    _require([(r["opcode"], r["operandText"]) for r in rows] == [
        ("chkFlg", "28"), ("beq.s", "byte_60494"),
        ("move.w", "((CURRENT_SPEECH_SFX-$1000000)).w,((SPEECH_SFX_COPY-$1000000)).w"),
        ("clr.w", "((CURRENT_SPEECH_SFX-$1000000)).w"),
        ("clr.w", "((DIALOGUE_NAME_INDEX_1-$1000000)).w"),
        ("txt", "423"), ("txt", "4082"), ("bra.s", "Map5_212_DefaultEntityEvent"),
    ], "Yeel hole callback changed")
    ops = compiler.programs[symbol]["instructions"]
    _require(ops[2] == compiler.native("clr.w", f"{path}:{symbol}[4]"),
             "Yeel hole name lowering changed")
    del ops[2]
    for op in ops:
        if op["op"] == "show-text":
            op["nameMember"] = 0
    for op in compiler.programs["Map5_212_EntityEvent0"]["instructions"]:
        if op["op"] == "show-text":
            op["useEventSpeaker"] = True
    for symbol in ("byte_60494", "Map5_212_DescFunc1", "byte_605C4"):
        ops = compiler.programs[symbol]["instructions"]
        _require({"op": "speaker", "entity": "entity-28"} in ops
                 and {"op": "text-cursor", "text": 3483} in ops
                 and sum(op["op"] == "show-text" for op in ops) == 1,
                 "Yeel explicit Lemon speech binding changed")
        next(op for op in ops if op["op"] == "show-text")["speaker"] = "entity-28"


def compose(args):
    base = args.base.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent, args.library.resolve())
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and len(package["encounters"]) == 44
             and package["encounters"][-1]["placement"] == "inputs/battle00/placement.json",
             "expected composed ending campaign")
    world = package["world"]
    current = next(m for m in world["maps"] if m["id"] == "map-5")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[int(m["id"][4:]) for m in world["maps"]
                           if m["id"].startswith("map-")],
                     battles=[], eventMaps=[5], searchMaps=[5], itemEventMaps=[],
                     churchSavepointMaps=[5])
    compiler = OriginalPrograms(canonical, args.upstream, selection["controlledEntitySpeed"],
                                selection["maps"], tuple(selection["promotionClasses"]))
    register_visit(compiler)
    setups = []
    for flag in (530, 28):
        row, = compile_maps(compiler, canonical, selection, {}, only_maps=[5],
                            selected_setups={5: f"ms_map5_flag{flag}"})
        key = f"ms-map5-flag{flag}"
        _require(all(row.get(k) == current.get(k) for k in
                     ("layout", "layoutEvents", "entryFlags", "areas", "setup", "churchSavepoint"))
                 and {"flag": flag, "setup": key} in current["setup"]["variants"]
                 and all(s["id"] != key for s in current.get("setups", [])),
                 "expected unmounted late Yeel setup")
        setup = dict(id=key, population=current["population"],
                     **{k: row[k] for k in ("entities", "events", "onLoad", "input", "search")})
        current.setdefault("setups", []).append(setup)
        setups.append(setup)
    bind_dialogue(compiler)
    # Source SFX symbols request commands under the current music timer.
    for program in compiler.programs.values():
        for op in program["instructions"]:
            if op["op"] == "present" and op.get("resource") in (
                    "SFX_FALLING", "SFX_BIG_DOOR_RUMBLE", "SFX_LANDSTALKER_ITEM"):
                op["soundCommand"] = compiler.number(op["resource"])
                op["resource"] = None
    programs = include_approach_programs(
        compiler, world, setups, {"map-5-warp-4", "map-5-warp-5"})
    include_sources(package, args.upstream, compiler.sources)
    texts = sorted(set(range(3388, 3488)) | set(range(3513, 3523)) |
                   {412, 423, 427, 429, 446, 4082})
    names = {("name.ally", i) for i in (0, 7, 27, 28)}
    names.update(("name.class", i) for i in (17, 31))
    names.update(("name.item", i) for i in (1, 11, 32))
    catalog = extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin,
                             args, texts, names)
    previous = copy_candidate(base, output)
    mount_prepared_audio(args.library / "sfx/101", 101, output, world["presentation"])
    receipt = write_candidate(output, package, encoded(catalog), programs, previous)
    _require(receipt["candidateBytes"] <= 700 * 1024**2, "late Yeel candidate budget")
    return dict(maps=[5], **receipt)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "canonical", "upstream", "corpus", "names", "library", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(compose(parser.parse_args())))


if __name__ == "__main__":
    main()
