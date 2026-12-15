"""Compose the late Galam visit into a private ending-world successor."""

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
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json

GALAM = (16, 17, 18)


def register_visit(compiler, n):
    folder = f"disasm/data/maps/entries/map{n}/mapsetups/"
    for section in ("s2_entityevents", "s3_zoneevents", "s6_initfunction"):
        compiler.register_file(folder + section + "_530.asm")
    # All three Section5 tables contain only the ordinary no-effect default.
    path = folder + "s5_itemevents_530.asm"
    table = f"ms_map{n}_flag530_Section5"
    target = f"Map{n}_212_DefaultItemEvent0"
    rows = compiler.source_operations(path, table)
    _require([(r["opcode"], r["operandText"]) for r in rows] ==
             [("msDefaultItemEvent", target + "-" + table)]
             and [r["opcode"] for r in compiler.source_operations(path, target)] == ["rts"],
             "late Galam item callback changed")
    compiler.sources.add(folder + "pointertable_530.asm")
    if n == 18:
        compiler.register_file(folder + "scripts.asm")


def bind_resident_speech(compiler):
    # This entity callback describes the hole. The name register is cleared to
    # Bowie just before the two speakerless texts, as in an area investigation.
    symbol = "Map16_212_EntityEvent14"
    path = "disasm/data/maps/entries/map16/mapsetups/s2_entityevents_530.asm"
    rows = compiler.source_operations(path, symbol)
    _require([(r["opcode"], r["operandText"]) for r in rows] == [
        ("move.w", "((CURRENT_SPEECH_SFX-$1000000)).w,((SPEECH_SFX_COPY-$1000000)).w"),
        ("clr.w", "((CURRENT_SPEECH_SFX-$1000000)).w"),
        ("clr.w", "((DIALOGUE_NAME_INDEX_1-$1000000)).w"),
        ("txt", "423"), ("txt", "4082"), ("rts", ""),
    ], "Galam hole investigation changed")
    ops = compiler.programs[symbol]["instructions"]
    _require(ops[1] == compiler.native("clr.w", f"{path}:{symbol}[2]"),
             "hole name register lowering changed")
    del ops[1]
    for key, program in compiler.programs.items():
        if not key.startswith(("Map16_212_EntityEvent", "Map17_212_EntityEvent")):
            continue
        for op in program["instructions"]:
            if op["op"] == "show-text":
                if key == symbol:
                    op["nameMember"] = 0
                else:
                    op["useEventSpeaker"] = True


def compose(args):
    base = args.base.resolve(strict=True)
    output = fresh_output(
        args.output, base, args.upstream.resolve(), args.canonical.resolve().parent,
        args.corpus.resolve().parent, args.names.resolve().parent,
    )
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and len(package["encounters"]) == 44  # Opening Battle01 is supplied separately.
             and package["encounters"][-1]["placement"] == "inputs/battle00/placement.json",
             "expected the composed ending and Battle00 world")
    world = package["world"]
    maps = {m["id"]: m for m in world["maps"]}
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[int(k[4:]) for k in maps if k.startswith("map-")], battles=[],
                     eventMaps=GALAM, itemEventMaps=[], searchMaps=GALAM, churchSavepointMaps=[16])
    compiler = OriginalPrograms(canonical, args.upstream, selection["controlledEntitySpeed"],
                                selection["maps"], tuple(selection["promotionClasses"]))
    for n in GALAM:
        register_visit(compiler, n)
    compiled = compile_maps(compiler, canonical, selection, {}, only_maps=GALAM,
                            selected_setups={n: f"ms_map{n}_flag530" for n in GALAM})
    setups = []
    for row in compiled:
        current = maps[row["id"]]
        key = "ms-" + row["id"].replace("-", "") + "-flag530"
        _require(all(row.get(k) == current.get(k) for k in
                     ("layout", "layoutEvents", "entryFlags", "areas", "setup", "churchSavepoint"))
                 and {"flag": 530, "setup": key} in current["setup"]["variants"]
                 and all(s["id"] != key for s in current.get("setups", [])),
                 "expected unmounted late Galam setup on shared map " + row["id"])
        setup = dict(id=key, population=current["population"],
                     **{k: row[k] for k in ("entities", "events", "onLoad", "input", "search")})
        current.setdefault("setups", []).append(setup)
        setups.append(setup)
    bind_resident_speech(compiler)
    programs = include_approach_programs(compiler, world, setups, set())
    compiler.sources.update(("disasm/code/common/scripting/map/mapfunctions.asm",
                             "disasm/code/common/scripting/map/mapsetupsfunctions_1.asm"))
    include_sources(package, args.upstream, compiler.sources)
    # Explicit resident cursors, the sequential audience and departure and the
    # two-part descriptions all use the paired registered full-text corpus.
    texts = {op["text"] for p in programs for op in p["instructions"] if op["op"] == "text-cursor"}
    texts.update(range(3681, 3699))
    for setup in setups:
        for description in setup["search"]["descriptions"]:
            texts.update(description["texts"])
    catalog = extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                             sorted(texts), {("name.ally", i) for i in (0, 26, 28)})
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, encoded(catalog), programs, previous)
    _require(receipt["candidateBytes"] <= 700 * 1024**2, "late Galam candidate budget")
    return dict(maps=GALAM, **receipt)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "canonical", "corpus", "names", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(compose(parser.parse_args())))


if __name__ == "__main__":
    main()
