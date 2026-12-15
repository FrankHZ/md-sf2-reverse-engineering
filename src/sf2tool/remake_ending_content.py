"""Mount the Zeon ending and its Granseal town and castle continuations."""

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
from sf2tool.remake_battle35_content import mount_actors
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.remake_promotion_appearances import read_json

TOWN_CALLBACKS = (*(f"Map3_21F_EntityEvent{i}" for i in range(15)), "Map3_21F_ZoneEvent0")


def ending_inputs(args):
    base = args.base.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle43/placement.json",
             "expected the pinned Battle43 world")
    return base, output, package, pin


def prepare(args):
    base, output, package, pin = ending_inputs(args)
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
    for symbol in TOWN_CALLBACKS:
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
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=24 * 1024**2)
    return dict(battle=43, **receipt, map=3)


def prepare_epilogue(args):
    base, output, package, pin = ending_inputs(args)
    canonical = checked_canonical(args.canonical, args.upstream)
    world = package["world"]
    (town,) = [m for m in world["maps"] if m["id"] == "map-3"]
    (ordinary,) = [s for s in town["setups"] if s["id"] == "ms-map3-flag543"]
    (castle,) = [m for m in world["maps"] if m["id"] == "map-19"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[3, 19], eventMaps=[], populationMaps=[19], searchMaps=[19])
    compiler = OriginalPrograms(canonical, args.upstream, selection["controlledEntitySpeed"],
                                selection["maps"], tuple(selection["promotionClasses"]))
    folder = "disasm/data/maps/entries/map03/mapsetups/"
    for name in ("s2_entityevents_543.asm", "s3_zoneevents_543.asm", "scripts_2.asm"):
        compiler.register_file(folder + name)
    programs = {p["id"]: p for p in world["programs"]}
    # Replace only the callback bodies. The retained event table owns order and warp scope.
    for symbol in TOWN_CALLBACKS:
        compiler.compile(symbol)
        body = compiler.programs[symbol]
        prior = programs[body["id"]]
        _require(prior["instructions"] == [compiler.native(symbol, body["source"])],
                 "expected the Granseal callback frontier: " + symbol)
        prior.update(body)

    scene = "disasm/data/maps/entries/map19/mapsetups/s6_initfunction_543.asm"
    compiler.register_file(scene)
    compiler.frontier("cs_62D0E", scene + ":cs_62D0E")
    init = compiler.compile("ms_map19_flag543_InitFunction")
    (source,) = compile_maps(compiler, canonical, selection, {}, only_maps=[19],
                             selected_setups={19: "ms_map19_flag543"})
    setup_id = "ms-map19-flag543"
    _require(all(source[k] == castle[k] for k in ("layout", "areas", "setup", "entryFlags"))
             and {"flag": 543, "setup": setup_id} in castle["setup"]["variants"]
             and all(s["id"] != setup_id for s in castle["setups"]),
             "expected the unmounted F543 castle on the shared layout")
    arrival = dict(id=setup_id, entities=source["entities"], population=castle["population"],
                   search=source["search"], input=source["input"], events=[],
                   onLoad=dict(program=compiler.programs[init]["id"], instruction=0))
    castle["setups"].append(arrival)
    # Keep the initializer tails reachable in the package even past the council frontier.
    tails = [compiler.programs[s] for s in ("byte_62CCE", "byte_62CF2", "byte_62CFC")]
    later = {p["id"] for p in tails} | {"cs-62d0e", arrival["input"]["program"]}
    later.update(e["program"]["program"] for e in ordinary["events"]
                 if e["kind"] == "warp-frontier")
    added = include_approach_programs(compiler, world, [ordinary, arrival, *tails], later)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     [*range(3910, 3942), 4033, 4034],
                                     {("name.ally", i) for i in (0, 2, 28)}))
    receipt = write_candidate(output, package, catalog, added, copy_candidate(base, output))
    return dict(battle=43, **receipt, map=19)


def prepare_council(args):
    base, output, package, pin = ending_inputs(args)
    canonical = checked_canonical(args.canonical, args.upstream)
    world = package["world"]
    (castle,) = [m for m in world["maps"] if m["id"] == "map-19"]
    (arrival,) = [s for s in castle["setups"] if s["id"] == "ms-map19-flag543"]
    _require(all(s["id"] != "ms-map19-flag982" for s in castle["setups"]),
             "expected the castle invitation predecessor")

    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[19], eventMaps=[19], searchMaps=[19], itemEventMaps=[])
    compiler = OriginalPrograms(canonical, args.upstream, selection["controlledEntitySpeed"],
                                selection["maps"], tuple(selection["promotionClasses"]))
    folder = "disasm/data/maps/entries/map19/mapsetups/"
    for name in ("s6_initfunction_543.asm", "s2_entityevents_543.asm", "s2_entityevents_982.asm",
                 "s3_zoneevents_543.asm"):
        compiler.register_file(folder + name)
    setups = []
    for flag in (543, 982):
        symbol = f"ms_map19_flag{flag}"
        (source,) = compile_maps(compiler, canonical, selection, {}, only_maps=[19],
                                 selected_setups={19: symbol})
        _require(all(source[k] == castle[k] for k in
                     ("layout", "layoutEvents", "entryFlags", "areas", "setup")),
                 "expected the shared castle map and setup selector")
        body = {k: source[k] for k in ("entities", "onLoad", "input", "events", "search")}
        setups.append(dict(id=symbol.replace("_", "-"), population=castle["population"], **body))
    carried = ("entities", "onLoad", "population", "search")
    _require(all(setups[0][k] == arrival[k] for k in carried),
             "expected the admitted council arrival population")
    arrival.update(setups[0])
    castle["setups"].append(setups[1])

    existing = {p["id"]: p for p in world["programs"]}
    council = compiler.programs["cs_62D0E"]
    _require(existing[council["id"]]["instructions"] ==
             [compiler.native("cs_62D0E", council["source"])],
             "expected the royal council frontier")
    for symbol in ("cs_62D0E", "byte_62CCE", "byte_62CF2", "byte_62CFC"):
        body = compiler.programs[symbol]
        existing[body["id"]].update(body)
    later = {e["program"]["program"] for s in setups for e in s["events"]
             if e["kind"] == "warp-frontier"}
    added = include_approach_programs(compiler, world, setups, later)
    include_sources(package, args.upstream, compiler.sources)
    texts = [*range(3945, 4010), *range(4017, 4022), *range(4026, 4033)]
    names = {("name.ally", i) for i in (0, 1, 2, 3, 4, 7, 10, 11, 28)}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     texts, names))
    receipt = write_candidate(output, package, catalog, added, copy_candidate(base, output))
    return dict(battle=43, **receipt, map=19)


def prepare_chamber(args):
    base, output, package, pin = ending_inputs(args)
    canonical = checked_canonical(args.canonical, args.upstream)
    world = package["world"]
    (castle,) = [m for m in world["maps"] if m["id"] == "map-19"]
    (chamber,) = [m for m in world["maps"] if m["id"] == "map-20"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[3, 19, 20], eventMaps=[20], itemEventMaps=[], searchMaps=[20])
    compiler = OriginalPrograms(canonical, args.upstream, selection["controlledEntitySpeed"],
                                selection["maps"], tuple(selection["promotionClasses"]))
    folder = "disasm/data/maps/entries/map20/mapsetups/"
    for name in ("s2_entityevents_543.asm", "s3_zoneevents_543.asm", "s6_initfunction_543.asm"):
        compiler.register_file(folder + name)
    kiss = compiler.frontier(
        "Map20_21F_ZoneEvent0", folder + "s3_zoneevents_543.asm:Map20_21F_ZoneEvent0"
    )
    castle_routes, source = compile_maps(
        compiler, canonical, selection, {}, only_maps=[19, 20],
        selected_setups={19: "ms_map19_flag982", 20: "ms_map20_flag543"},
    )
    setup_id = "ms-map20-flag543"
    _require(
        all(source[k] == chamber[k] for k in
            ("layout", "layoutEvents", "entryFlags", "areas", "setup"))
        and all(s["id"] != setup_id for s in chamber["setups"]),
        "expected the unmounted F543 chamber on the shared castle layout",
    )
    body = {k: source[k] for k in ("entities", "onLoad", "input", "events", "search")}
    setup = dict(id=setup_id, population=chamber["population"], **body)
    chamber["setups"].append(setup)

    # The shared warp table has no setup-specific callbacks. Only the two ending
    # populations receive its newly admitted exits, before their original Talk/zone rows.
    routes = castle_routes["events"]
    for flag in (543, 982):
        (visit,) = [s for s in castle["setups"] if s["id"] == f"ms-map19-flag{flag}"]
        prior = [e for e in visit["events"] if e["kind"] == "warp-frontier"]
        _require(prior == visit["events"][:len(prior)] and len(prior) == 7,
                 "expected the council castle exit frontiers")
        visit["events"][:len(prior)] = routes
    later = {compiler.programs[kiss]["id"]}
    later.update(e["program"]["program"] for e in [*routes, *setup["events"]]
                 if e["kind"] == "warp-frontier")
    added = include_approach_programs(compiler, world, [routes, setup], later)
    compiler.sources.update({folder + "s5_itemevents_543.asm",
                             "disasm/data/maps/entries/map19/6-warp-events.asm",
                             "disasm/data/maps/entries/map20/6-warp-events.asm"})
    include_sources(package, args.upstream, compiler.sources)
    texts = [*range(3942, 3945), *range(4009, 4013), 4015, 4016, *range(4022, 4026),
             424, 427, 430, *range(4055, 4061)]
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     texts, {("name.ally", 0)}))
    receipt = write_candidate(output, package, catalog, added, copy_candidate(base, output))
    return dict(battle=43, **receipt, map=20)


if __name__ == "__main__":
    from sf2tool.remake_ending_credits import prepare_credits
    from sf2tool.remake_ending_finale import prepare_finale
    from sf2tool.remake_ending_kiss import prepare_kiss
    from sf2tool.remake_ending_witch import prepare_witch

    parser = argparse.ArgumentParser(description=__doc__)
    modes = parser.add_mutually_exclusive_group()
    modes.add_argument("--epilogue", dest="produce", action="store_const", const=prepare_epilogue,
                       help="extend the retained ending world")
    modes.add_argument("--council", dest="produce", action="store_const", const=prepare_council,
                       help="extend the retained castle invitation")
    modes.add_argument("--chamber", dest="produce", action="store_const", const=prepare_chamber,
                       help="extend the retained council world")
    modes.add_argument("--kiss", dest="produce", action="store_const", const=prepare_kiss,
                       help="extend the retained chamber through its kiss picture")
    modes.add_argument("--credits", dest="produce", action="store_const", const=prepare_credits,
                       help="extend the retained picture through credits and return")
    modes.add_argument("--finale", dest="produce", action="store_const", const=prepare_finale,
                       help="extend the returned credits through the castle finale")
    modes.add_argument("--witch", dest="produce", action="store_const", const=prepare_witch,
                       help="extend the castle farewell through the bonus battle request")
    parser.add_argument("--rom", type=Path, help="registered USA retail ROM for the ending visuals")
    parser.set_defaults(produce=prepare)
    for name in ("base", "upstream", "library", "canonical", "corpus", "names", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    args = parser.parse_args()
    if args.produce in (prepare_kiss, prepare_credits, prepare_witch) and not args.rom:
        parser.error("the selected ending service requires --rom")
    print(json.dumps(args.produce(args), indent=2))
