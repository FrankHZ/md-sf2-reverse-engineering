"""Prepare Battle35, its overworld routes and the Roft town visit."""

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
    nazca_predecessor,
    prepare_battlefield,
    prepared_map_indices,
)
from sf2tool.remake_battle_scene_content import battle_scene_backdrops
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.remake_promotion_appearances import installed_png, mount_walking, read_json


def prepare(*, upstream, rom, library, donor, canonical, controlled_start, output):
    output = fresh_output(output, *(path.resolve(strict=True) for path in
                                    (upstream, rom, library, donor, canonical, controlled_start)))
    _require(0 < donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    # prepare_encounter authenticates the ROM, checkout and placement/scene sources.
    encounter = output / "encounter"
    retail = rom.read_bytes()
    transport = prepare_encounter(upstream, retail, 35, encounter)
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    subprocess.run(["git", "diff", "--quiet", pin["commit"], "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=upstream, check=True)
    _, backgrounds = battle_scene_backdrops(
        lambda address, size: retail[address:address + size], 35
    )
    scene, enemies = mount_scene(
        library, read_json(donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), upstream, _equates(upstream / "disasm"), pin,
        battle=35, terrain_backgrounds=backgrounds,
    )
    scene_bytes = encoded(scene)
    _require(len(scene_bytes) <= 8 * 1024**2, "Battle35 scene reader budget exceeded")
    scene_path = output / "scenes/battle-scenes.json"
    scene_path.parent.mkdir()
    scene_path.write_bytes(scene_bytes)
    start_path = output / "start/controlled-start.json"
    start_path.parent.mkdir()
    shutil.copyfile(controlled_start, start_path)
    field = prepare_battlefield(
        argparse.Namespace(upstream=upstream, library=library, encounter=encounter,
                           battle_scenes=scene_path, canonical=canonical,
                           controlled_start=start_path, output=output / "field"),
        battle=35, code="TO_ROFT", map_id=76,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(scene_bytes),
                battlefield=field)


def battle_compiler(canonical, upstream, selection, event_maps):
    compiler = map_compiler(canonical, upstream, selection, event_maps)
    compiler.register_file("disasm/data/battles/entries/battle35/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = dict(id=source["symbol"], path=source["path"])
    return compiler


def entry_programs(canonical, upstream, world):
    maps = {row["id"]: row for row in world["maps"]}
    events = maps["map-75"]["events"]
    _require("map-76" not in maps and maps["map-75"]["onLoad"]["program"] == "ms-map75-initfunction"
             and any(event.get("map") == "map-45" for event in events),
             "expected post-crash Nazca and Dojo predecessor")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [76],
                     eventMaps=[76], searchMaps=[], battles=[35], unavailableBattles=[],
                     unavailablePrograms=[], outcomeBattles=[], paidRetreatBattles=[])
    compiler = battle_compiler(canonical, upstream, selection, [76])
    routes = compile_routes(compiler, selection, upstream)
    nazca, roft = compile_maps(compiler, canonical, selection, routes, only_maps=[75, 76])

    (west,) = [event for event in nazca["events"] if event.get("map") == "map-76"]
    (index,) = [i for i, event in enumerate(events)
                if event.get("program", {}).get("program") == "map-75-warp-5"]
    _require(events[index]["kind"] == "warp-program" and west["loadMode"] == "scroll"
             and all(events[index][key] == west[key]
                     for key in ("x", "y", "marker", "requiredFlag", "requiredValue")),
             "expected Nazca west scroll disclosure")
    events[index] = west
    world["maps"].append(roft)
    # Map38 and Map77 remain reader-visible unavailable exits.
    frontiers = {row["program"]["program"] for row in roft["events"]
                 if row["kind"] == "warp-frontier"}
    _require(frontiers == {"map-76-warp-0", "map-76-warp-1"}, "unexpected Roft region frontier")
    programs = include_approach_programs(compiler, world, [roft], frontiers)
    return compiler, roft, programs


def mount_entry_field(library, world, roft, programs, field, scene, pin):
    _require(field["encounter"] == scene["encounter"] == "battle-35"
             and all(field["map"][key] == roft[key] for key in ("id", "layout", "areas")),
             "standalone battlefield differs from Map76")
    prepared = prepared_family(library, "maps", pin)
    row = next(row for row in prepared["maps"] if row["id"] == 76)
    palette = prepared["palettes"][str(row["palette"])]
    music = [area["defaultMusic"] for area in row["areas"]]
    _require(music == [1], "Map76 main theme")
    (visual,) = field["presentation"]["maps"]
    roft["basePalette"] = dict(color2=palette[2], color3=palette[3])
    presentation = world["presentation"]
    presentation["maps"].append(dict(
        visual, music=[dict(field=cue, battle=cue) for cue in music],
        scenePalette=prepared_map_indices(library / "maps", row["tilesets"], palette),
    ))

    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"].get(group, [])}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(library, world, sprites, pin)


def mount_actors(library, world, sprites, pin):
    presentation = world["presentation"]
    walking = prepared_family(library, "walking", pin)["sprites"]
    mounted = {row["sprite"] for row in presentation["sprites"]}
    mount_walking(library / "walking", world, walking, sorted(sprites - mounted))
    portraits = {walking[sprite]["portrait"] for sprite in sprites} - {None}
    missing = portraits - {row["portrait"] for row in presentation["portraits"]}
    rows = [row for row in prepared_family(library, "portraits", pin) if row["portrait"] in missing]
    _require({row["portrait"] for row in rows} == missing, "missing Battle35 portrait")
    presentation["portraits"].extend(
        dict(row, raster=installed_png(library / "portraits", row["raster"])) for row in rows
    )


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base, bundle)
    world = package["world"]
    prior = package["encounters"][-1]
    transports = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(transports["placement"])
    transport = read_json(transports["scene"])
    _require(placement["battle"] == transport["battle"] == dict(id=35, code="TO_ROFT")
             and transport["map"]["id"] == 76 and all(
                 doc["provenance"]["commit"] == pin["commit"] for doc in (placement, transport)
             ), "expected admitted Battle35 transport")
    compiler, roft, programs = entry_programs(canonical, args.upstream, world)
    mount_entry_field(args.library, world, roft, programs,
                      read_json(relative_file(bundle, "field/battlefield.json")),
                      read_json(transports["battleScenes"]), pin)
    include_sources(package, args.upstream, compiler.sources)
    enemies = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(2934, 2946), enemies))
    _require(len(catalog) <= 512 * 1024, "Battle35 catalog reader budget")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle35/{source.name}" for key, source in transports.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle35"
    target.mkdir()
    for source in transports.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=35, **receipt)


def prepare_outcome(args):
    base = args.outcome.resolve(strict=True)
    output = fresh_output(args.output, base, args.canonical.resolve().parent,
                          args.upstream.resolve())
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = package["provenance"]
    _require(pin["repository"] == ACCEPTED_UPSTREAM_REPOSITORY
             and pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and package["encounters"][-1]["placement"] == "inputs/battle35/placement.json",
             "expected pinned Battle35 world-entry candidate")
    world = package["world"]
    (field,) = [row for row in world["maps"] if row["id"] == "map-76"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[76], battles=[35], unavailableBattles=[], unavailablePrograms=[],
                     outcomeBattles=[35], outcomeEgressMap={"35": 45}, paidRetreatBattles=[35])
    compiler = battle_compiler(canonical, args.upstream, selection, [])
    (route,) = compile_routes(compiler, selection, args.upstream)[76]
    outcome = route.pop("outcome")
    _require(field["battle"] == route, "expected unchanged Battle35 entry without outcome")
    field["battle"]["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    include_sources(package, args.upstream, compiler.sources)
    catalog = relative_file(base, "world.zh-CN.json").read_bytes()
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous)
    return dict(battle=35, **receipt)


def roft_programs(canonical, upstream, world):
    maps = {row["id"]: row for row in world["maps"]}
    field = maps["map-76"]
    _require("map-38" not in maps and field["battle"].get("outcome"),
             "expected Battle35 outcome and unopened Roft")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[38, 76], eventMaps=[38], searchMaps=[38], itemEventMaps=[38],
                     churchSavepointMaps=[38], battles=[], unavailablePrograms=[])
    compiler = map_compiler(canonical, upstream, selection, [38])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = dict(id=source["symbol"], path=source["path"])
    town, region = compile_maps(compiler, canonical, selection, {}, only_maps=[38, 76])
    (entrance,) = [event for event in region["events"] if event.get("map") == "map-38"]
    events = field["events"]
    (index,) = [i for i, event in enumerate(events)
                if event.get("program", {}).get("program") == "map-76-warp-0"]
    selector = ("x", "y", "marker", "requiredFlag", "requiredValue")
    _require(events[index]["kind"] == "warp-frontier"
             and all(events[index][key] == entrance[key] for key in selector),
             "expected Roft entrance frontier")
    events[index] = entrance
    world["maps"].append(town)
    programs = include_approach_programs(compiler, world, [town], set())
    return compiler, town, programs


def mount_roft_field(library, canonical, world, town, pin):
    prepared = prepared_family(library, "maps", pin)
    row = next(row for row in prepared["maps"] if row["id"] == 38)
    refs = next(row["references"] for row in canonical["maps"] if row["id"] == 38)
    resources = canonical["resources"]
    areas = next(r["records"] for r in resources["areaTables"] if r["id"] == refs["areaTable"])
    blocks = next(r["blocks"] for r in resources["blocksets"] if r["id"] == refs["blockset"])
    directory = library / "maps"
    _require(row["areas"] == areas and row["blocks"] == refs["blockset"] + ".json"
             and row["layout"] == refs["layout"] + ".json"
             and read_json(relative_file(directory, row["blocks"])) == blocks
             and read_json(relative_file(directory, row["layout"])) ==
             [word for line in town["layout"] for word in line], "prepared Roft map differs")
    palette = prepared["palettes"][str(row["palette"])]
    town["basePalette"] = dict(color2=palette[2], color3=palette[3])
    music = [area["defaultMusic"] for area in areas]
    _require(music == [8, 8, 8, 8], "Roft town music")
    world["presentation"]["maps"].append(dict(
        # PlayMapMusic substitutes Battle Theme 3 for Town in battle context.
        map=town["id"], music=[dict(field=cue, battle=33) for cue in music],
        atlas=installed_png(directory, row["atlas"]), scale=1, blocks=blocks,
    ))
    sprites = {entity["sprite"] for entity in town["entities"]}
    sprites.update(row["sprite"] for row in town["population"]["allySprites"]
                   if row["character"] == 26)
    mount_actors(library, world, sprites, pin)


def prepare_roft(args):
    base = args.roft.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(pin["repository"] == ACCEPTED_UPSTREAM_REPOSITORY
             and pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and package["encounters"][-1]["placement"] == "inputs/battle35/placement.json",
             "expected pinned Battle35 outcome candidate")
    world = package["world"]
    compiler, town, programs = roft_programs(canonical, args.upstream, world)
    mount_roft_field(args.library, canonical, world, town, pin)
    include_sources(package, args.upstream, compiler.sources)
    descriptions = {text for row in town["search"]["descriptions"] for text in row["texts"]}
    texts = sorted(descriptions | set(range(2132, 2176)) | {446})
    names = {("name.ally", 0), ("name.ally", 26), ("name.class", compiler.number("CLASS_RBT"))}
    names.update(("name.item", row["itemWord"]) for row in town["search"]["chests"])
    names.update(("name.item", item) for program in programs for op in program["instructions"]
                 if op["op"] == "shop" for item in op["stock"])
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     texts, names))
    _require(len(catalog) <= 512 * 1024, "Roft catalog reader budget")
    command = compiler.number("MUSIC_SAD_THEME_3")
    directory = args.library / "music" / str(command)
    asset = read_json(relative_file(directory, "candidate.json"))["asset"]
    _require((asset["cue"], asset["command"], asset["timerB"]) ==
             ("MUSIC_SAD_THEME_3", command, 0xC0),
             "expected prepared Petro scene music")
    previous = copy_candidate(base, output)
    mount_prepared_audio(directory, command, output, world["presentation"])
    # The prepared Petro music alone occupies 21.7 MiB.
    result = write_candidate(output, package, catalog, programs, previous,
                             growth_budget=24 * 1024**2)
    return dict(battle=35, **result, map=38)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--world-entry", type=Path, help="prepared standalone Battle35 bundle")
    mode.add_argument("--outcome", type=Path, help="admitted Battle35 world-entry candidate")
    mode.add_argument("--roft", type=Path, help="admitted Battle35 outcome candidate")
    mode.add_argument("--rom", type=Path, help="prepare the standalone bundle")
    for name in ("library", "donor", "controlled-start", "base", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    world_inputs = (args.base, args.corpus, args.names)
    if args.roft:
        if not all((args.library, args.corpus, args.names)) or any(
            (args.base, args.donor, args.controlled_start)
        ):
            parser.error("--roft requires --library, --corpus and --names")
        result = prepare_roft(args)
    elif args.outcome:
        if any((*world_inputs, args.library, args.donor, args.controlled_start)):
            parser.error("--outcome consumes only the entry candidate, --upstream and --canonical")
        result = prepare_outcome(args)
    elif args.world_entry:
        if not all((*world_inputs, args.library)) or args.donor or args.controlled_start:
            parser.error("--world-entry requires --library, --base, --corpus and --names")
        result = prepare_entry(args)
    else:
        if not args.library or not args.donor or not args.controlled_start or any(world_inputs):
            parser.error("--rom requires --library, --donor and --controlled-start")
        result = prepare(
            upstream=args.upstream, rom=args.rom, library=args.library, donor=args.donor,
            canonical=args.canonical, controlled_start=args.controlled_start, output=args.output,
        )
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
