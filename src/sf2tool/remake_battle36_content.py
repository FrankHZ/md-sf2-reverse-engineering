"""Prepare Battle36, its western approach from Roft and its field return."""

import argparse
import json
import shutil
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded, mount_scene, prepared_family
from sf2tool.remake_battle34_content import (
    extend_catalog,
    fresh_output,
    include_approach_programs,
    prepare_battlefield,
)
from sf2tool.remake_battle35_content import mount_actors
from sf2tool.remake_battle_scene_content import battle_scene_backdrops
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import installed_png, read_json


def prepare(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    retail = args.rom.read_bytes()
    transport = prepare_encounter(args.upstream, retail, 36, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    _, backgrounds = battle_scene_backdrops(
        lambda address, size: retail[address:address + size], 36
    )
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256),
        battle=36, terrain_backgrounds=backgrounds,
    )
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle36 scene reader budget exceeded")
    scenes = output / "scenes/battle-scenes.json"
    scenes.parent.mkdir()
    scenes.write_bytes(data)
    start = output / "start/controlled-start.json"
    start.parent.mkdir()
    shutil.copyfile(args.controlled_start, start)
    field = prepare_battlefield(
        argparse.Namespace(upstream=args.upstream, library=args.library, encounter=encounter,
                           battle_scenes=scenes, canonical=args.canonical, controlled_start=start,
                           output=output / "field"),
        battle=36, code="VERSUS_PRISM_FLOWERS", map_id=53,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def open_warps(field, compiled, destination):
    """Replace only the predecessor's frontier at each selected source row."""
    count = 0
    for index, event in enumerate(compiled["events"]):
        if event.get("map") != destination:
            continue
        previous = field["events"][index]
        _require(previous["kind"] == "warp-frontier"
                 and previous["program"]["program"] == f"{field['id']}-warp-{index}"
                 and all(previous[key] == event[key]
                         for key in ("x", "y", "marker", "requiredFlag", "requiredValue")),
                 "expected matching predecessor warp frontier")
        field["events"][index] = event
        count += 1
    return count


def dry_stone_frontier(compiler, canonical):
    source = "disasm/data/maps/entries/map77/mapsetups/s5_itemevents.asm"
    tables = canonical["resources"]["itemEventHandlers"]
    specific, default = next(row["records"] for row in tables if row["id"] == "ms_map77_Section5")
    _require(specific["kind"] == "specific"
             and specific["item"] == compiler.number("ITEM_DRY_STONE")
             and default["kind"] == "default", "expected the Dry Stone item table")
    compiler.sources.add(source)
    target = compiler.frontier("map-77-dry-stone", source + ":Map77_ItemEvent0")
    return dict(kind="use-item", **{key: specific[key] for key in ("x", "y", "facing", "item")},
                requiredFlag=None, requiredValue=True, program=dict(program=target, instruction=0))


def battle_compiler(upstream, canonical, selection, event_maps, *, outcome=False):
    compiler = map_compiler(canonical, upstream, selection, event_maps)
    compiler.register_file("disasm/data/battles/entries/battle36/cs_beforebattle.asm")
    if outcome:
        compiler.register_file("disasm/data/battles/entries/battle36/cs_afterbattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = dict(id=source["symbol"], path=source["path"])
    return compiler


def entry_programs(upstream, canonical, world):
    maps = {row["id"]: row for row in world["maps"]}
    roft, battlefield = maps["map-76"], maps["map-53"]
    _require("map-77" not in maps and "map-38" in maps and roft["battle"].get("outcome")
             and battlefield["battle"] is None and battlefield["setup"] is None,
             "expected Roft town and the Nazca scene on Map53")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[53, 76, 77], eventMaps=[77], battles=[36], unavailableBattles=[37],
                     itemEventMaps=[], searchMaps=[], unavailablePrograms=[], outcomeBattles=[])
    compiler = battle_compiler(upstream, canonical, selection, [77])
    routes = compile_routes(compiler, selection, upstream)
    prism, east, west = compile_maps(compiler, canonical, selection, routes)
    scrolls = open_warps(roft, east, "map-77")
    returns = open_warps(battlefield, prism, "map-77")
    _require((scrolls, returns) == (1, 2),
             "expected west scroll and both Map53 return rows")
    battlefield["battle"] = prism["battle"]
    west["events"].append(dry_stone_frontier(compiler, canonical))
    world["maps"].append(west)
    later = {"map-77-dry-stone", "map-77-warp-0", "map-77-warp-3"}
    programs = include_approach_programs(compiler, world, [west, battlefield["battle"]], later)
    return compiler, west, battlefield, programs


def mount_field(library, canonical, world, west, battlefield, field, scene, programs, pin):
    visual = next(row for row in world["presentation"]["maps"] if row["map"] == battlefield["id"])
    (standalone_visual,) = field["presentation"]["maps"]
    _require(field["encounter"] == scene["encounter"] == "battle-36"
             and all(battlefield[key] == value for key, value in field["map"].items())
             and all(visual[key] == value for key, value in standalone_visual.items()),
             "retained Map53 differs from admitted Battle36 field")
    directory = library / "maps"
    prepared = prepared_family(library, "maps", pin)
    row = next(row for row in prepared["maps"] if row["id"] == 77)
    refs = next(row["references"] for row in canonical["maps"] if row["id"] == 77)
    resources = canonical["resources"]
    areas = next(r["records"] for r in resources["areaTables"] if r["id"] == refs["areaTable"])
    blocks = next(r["blocks"] for r in resources["blocksets"] if r["id"] == refs["blockset"])
    _require(row["areas"] == areas and [area["defaultMusic"] for area in areas] == [1]
             and (row["blocks"], row["layout"]) ==
             (refs["blockset"] + ".json", refs["layout"] + ".json")
             and read_json(relative_file(directory, row["blocks"])) == blocks
             and read_json(relative_file(directory, row["layout"])) ==
             [word for line in west["layout"] for word in line], "prepared Map77 differs")
    palette = prepared["palettes"][str(row["palette"])]
    west["basePalette"] = dict(color2=palette[2], color3=palette[3])
    world["presentation"]["maps"].append(dict(
        map=west["id"], music=[dict(field=1, battle=1)], scale=1,
        atlas=installed_png(directory, row["atlas"]), blocks=blocks,
    ))
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"].get(group, [])}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(library, world, sprites, pin)


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output = fresh_output(args.output, base, bundle, args.upstream.resolve(),
                          args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    prior = package["encounters"][-1]
    _require(pin["repository"] == ACCEPTED_UPSTREAM_REPOSITORY
             and pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and prior["placement"] == "inputs/battle35/placement.json", "expected Roft world")
    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    _require(placement["battle"] == transport["battle"] == dict(id=36, code="VERSUS_PRISM_FLOWERS")
             and transport["map"]["id"] == 53 and all(
                 doc["provenance"]["commit"] == pin["commit"] for doc in (placement, transport)
             ), "expected admitted Battle36 transport")
    world = package["world"]
    compiler, west, battlefield, programs = entry_programs(args.upstream, canonical, world)
    mount_field(args.library, canonical, world, west, battlefield,
                read_json(relative_file(bundle, "field/battlefield.json")),
                read_json(inputs["battleScenes"]), programs, pin)
    include_sources(package, args.upstream, compiler.sources)
    enemies = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(2946, 2953), enemies))
    _require(len(catalog) <= 512 * 1024, "Battle36 catalog reader budget")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle36/{source.name}" for key, source in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle36"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=36, **receipt)


def prepare_outcome(args):
    base = args.outcome.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(pin["repository"] == ACCEPTED_UPSTREAM_REPOSITORY
             and pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and package["encounters"][-1]["placement"] == "inputs/battle36/placement.json",
             "expected pinned Battle36 world-entry candidate")
    world = package["world"]
    (field,) = [row for row in world["maps"] if row["id"] == "map-53"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[53], battles=[36], unavailableBattles=[], unavailablePrograms=[],
                     outcomeBattles=[36], outcomeEgressMap={"36": 45}, paidRetreatBattles=[36])
    compiler = battle_compiler(args.upstream, canonical, selection, [], outcome=True)
    (route,) = compile_routes(compiler, selection, args.upstream)[53]
    outcome = route.pop("outcome")
    _require(field["battle"] == route, "expected unchanged Battle36 entry without outcome")
    field["battle"]["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    include_sources(package, args.upstream, compiler.sources)
    sword = ("name.item", compiler.number("ITEM_BATTLE_SWORD"))
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(2953, 2956), {sword}))
    _require(len(catalog) <= 512 * 1024, "outcome catalog reader budget")
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=36, **receipt)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--rom", type=Path, help="prepare the standalone encounter")
    mode.add_argument("--world-entry", type=Path, help="compose the admitted standalone bundle")
    mode.add_argument("--outcome", type=Path, help="extend the admitted world-entry candidate")
    for name in ("library", "donor", "controlled-start", "base", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    entry_inputs = (args.base, args.corpus, args.names)
    if args.world_entry:
        if not args.library or not all(entry_inputs) or args.donor or args.controlled_start:
            parser.error("--world-entry requires --library, --base, --corpus and --names")
        result = prepare_entry(args)
    elif args.outcome:
        if not args.corpus or not args.names or any((args.donor, args.controlled_start, args.base)):
            parser.error("--outcome requires --corpus and --names")
        result = prepare_outcome(args)
    else:
        if not all((args.library, args.donor, args.controlled_start)) or any(entry_inputs):
            parser.error("--rom requires --library, --donor and --controlled-start")
        result = prepare(args)
    print(json.dumps(result, indent=2))
