"""Extend the post-crash field candidate with the Dojo visit and its return route."""

from sf2tool.paths import repo_path
from sf2tool.remake_battle33_content import encoded, prepared_family
from sf2tool.remake_battle34_content import (
    extend_catalog,
    include_approach_programs,
    nazca_predecessor,
)
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_content import map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import installed_png, mount_walking, read_json


def mount_dojo_actors(library, world, dojo, programs, pin):
    presentation = world["presentation"]
    required = {entity["sprite"] for entity in dojo["entities"]}
    required.update(op["sprite"] for program in programs for op in program["instructions"]
                    if op["op"] == "sprite")
    sheela = next(row for row in dojo["population"]["allySprites"] if row["character"] == 25)
    required.add(sheela["sprite"])
    mounted = {row["sprite"] for row in presentation["sprites"]}
    walking = prepared_family(library, "walking", pin)["sprites"]
    mount_walking(library / "walking", world, walking, sorted(required - mounted))
    portraits = {row["portrait"] for row in presentation["sprites"]
                 if row["sprite"] in required and row["portrait"] is not None}
    missing = portraits - {row["portrait"] for row in presentation["portraits"]}
    rows = [row for row in prepared_family(library, "portraits", pin) if row["portrait"] in missing]
    _require({row["portrait"] for row in rows} == missing, "missing Dojo portrait")
    presentation["portraits"].extend(
        dict(row, raster=installed_png(library / "portraits", row["raster"])) for row in rows
    )


def prepare_dojo(args):
    base = args.dojo.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base)
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    prior = maps["map-45"]
    _require(prior["onLoad"]["program"] == "map-45-setup"
             and any(row["id"] == "cs-5e346" for row in world["programs"]),
             "expected post-crash candidate with the unopened Dojo")

    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[int(key[4:]) for key in maps if key.startswith("map-")],
                     eventMaps=[45], searchMaps=[45], itemEventMaps=[45], churchSavepointMaps=[45],
                     battles=[], unavailablePrograms=[])
    compiler = map_compiler(canonical, args.upstream, selection, [45])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = dict(id=source["symbol"], path=source["path"])
    dojo, west = compile_maps(compiler, canonical, selection, {}, only_maps=[45, 75])
    _require(all(prior[key] == dojo[key] for key in ("layout", "areas", "setup", "battle")),
             "Dojo physical map differs from its mounted predecessor")
    prior.update(dojo)
    (entrance,) = [event for event in west["events"] if event.get("map") == "map-45"]
    events = maps["map-75"]["events"]
    (index,) = [i for i, event in enumerate(events)
                if event.get("program", {}).get("program") == "map-75-warp-4"]
    _require(all(events[index][key] == entrance[key] for key in
                 ("x", "y", "marker", "requiredFlag", "requiredValue")),
             "Dojo disclosure must select the source entrance")
    events[index] = entrance
    programs = include_approach_programs(compiler, world, [dojo], set())
    mount_dojo_actors(args.library, world, dojo, programs, pin)
    include_sources(package, args.upstream, compiler.sources)

    # Entity Talk uses explicit cursors, the ceremony advances 2083..2124 around join text 446.
    texts = [*range(2077, 2125), 446, 428, 4170]
    names = {("name.ally", 0), ("name.ally", 25), ("name.class", 20)}
    names.update(("name.item", row["itemWord"]) for table in ("chests", "otherItems")
                 for row in dojo["search"][table])
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     texts, names))
    _require(len(catalog) <= 512 * 1024, "Dojo catalog reader budget")
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=34, **receipt)
