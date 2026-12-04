"""Mount the Zeon sealing scene and its ordinary Granseal return in the paired world."""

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
    copy_candidate,
    extend_catalog,
    fresh_output,
    include_approach_programs,
    write_candidate,
)
from sf2tool.remake_battle35_content import mount_actors
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    base = args.base.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle43/placement.json",
             "expected the pinned Zeon aftermath world")
    world = package["world"]
    (town,) = [m for m in world["maps"] if m["id"] == "map-3"]
    (gate,) = [m for m in world["maps"] if m["id"] == "map-59"]
    (admission,) = [s for s in gate["setups"] if s["id"] == "ms-map59-flag543"]
    (frontier,) = [p for p in world["programs"] if p["id"] == "cs-615e6"]

    canonical = checked_canonical(args.canonical, args.upstream)
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[3, 59], eventMaps=[3], itemEventMaps=[], searchMaps=[3])
    compiler = OriginalPrograms(canonical, args.upstream, selection["controlledEntitySpeed"],
                                selection["maps"], tuple(selection["promotionClasses"]))
    scene = "disasm/data/maps/entries/map59/mapsetups/s6_initfunction_543.asm"
    compiler.register_file(scene)
    _require(frontier["instructions"] == [compiler.native("cs_615E6", scene + ":cs_615E6")],
             "expected the ending entry frontier")
    compiler.compile("ms_map59_flag543_InitFunction")
    frontier.update(compiler.programs["cs_615E6"])

    folder = "disasm/data/maps/entries/map03/mapsetups/"
    for filename in ("s6_initfunction_543.asm", "s2_entityevents_543.asm", "s3_zoneevents_543.asm"):
        compiler.register_file(folder + filename)
    # Each later conversation and the X2 zone keep their source callback. The two defaults
    # are real rts bodies. External warps remain bounded at their source table rows.
    later = set()
    for symbol in [*(f"Map3_21F_EntityEvent{i}" for i in range(15)), "Map3_21F_ZoneEvent0"]:
        source = "disasm/" + compiler.raw[symbol]["path"]
        compiler.frontier(symbol, f"{source}:{symbol}")
        later.add(compiler.programs[symbol]["id"])
    (source,) = compile_maps(compiler, canonical, selection, {}, only_maps=[3],
                             selected_setups={3: "ms_map3_flag543"})
    setup_id = "ms-map3-flag543"
    shared = ("layout", "layoutEvents", "entryFlags", "areas", "setup")
    _require(all(source[k] == town[k] for k in shared)
             and all(s["id"] != setup_id for s in town["setups"]),
             "expected the unmounted ending setup on the shared Granseal layout")
    setup = dict(id=setup_id, population=town["population"],
                 **{k: source[k] for k in ("entities", "onLoad", "input", "events", "search")})
    town["setups"].append(setup)
    later.update(e["program"]["program"] for e in setup["events"] if e["kind"] == "warp-frontier")
    programs = include_approach_programs(compiler, world, [admission["onLoad"], setup], later)
    sprites = {op["sprite"] for op in frontier["instructions"] if op["op"] == "sprite"}
    mount_actors(args.library, world, sprites | {e["sprite"] for e in setup["entities"]}, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3760, 3910), {("name.ally", i) for i in (0, 7, 28)}))
    command = compiler.number("MUSIC_MITULA")
    music = args.library / "music" / str(command)
    asset = read_json(relative_file(music, "candidate.json"))["asset"]
    _require((asset["cue"], asset["command"], asset["timerB"]) == ("MUSIC_MITULA", command, 0xCF),
             "expected prepared Mitula music")
    previous = copy_candidate(base, output)
    mount_prepared_audio(music, command, output, world["presentation"])
    return write_candidate(output, package, catalog, programs, previous,
                           growth_budget=24 * 1024**2) | {"battle": 43, "map": 3}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "library", "canonical", "corpus", "names", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(parser.parse_args()), indent=2))
