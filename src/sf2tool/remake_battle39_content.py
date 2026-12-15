"""Prepare the Ancient Shrine encounter and the field route through Devil's Head."""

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
    mount_field_maps,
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
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    retail = args.rom.read_bytes()
    transport = prepare_encounter(args.upstream, retail, 39, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    _, backgrounds = battle_scene_backdrops(lambda addr, size: retail[addr:addr + size], 39)
    pin = dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256)
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        pin, battle=39, terrain_backgrounds=backgrounds,
    )
    # Minotaur 136 carries Holy Thunder. The preceding encounter has no icon pair for it.
    prepared_family(args.library, "icons", pin)
    icons = read_json(args.library / "icons/identity-icons.json")
    for state in ("normal", "selected"):
        key = f"identity-icon.item.18.{state}"
        scene["rasters"][key] = icons[key]
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle39 scene reader budget exceeded")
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
        battle=39, code="TO_ANCIENT_SHRINE", map_id=66,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


def shrine_route(upstream, canonical, *, outcome=False):
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[66], battles=[39], unavailableBattles=[], unavailablePrograms=[],
                     outcomeBattles=[39] if outcome else [])
    if outcome:
        selection.update(outcomeEgressMap={"39": 38}, paidRetreatBattles=[39])
    compiler = map_compiler(canonical, upstream, selection, [])
    compiler.register_file("disasm/data/battles/entries/battle39/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    (route,) = compile_routes(compiler, selection, upstream)[66]
    return compiler, route


def append_shrine_route(upstream, canonical, world, field):
    (south,) = [row for row in world["maps"] if row["id"] == "map-66"]
    _require(field["encounter"] == "battle-39"
             and all(south[key] == value for key, value in field["map"].items())
             and [row["encounter"] for row in south["battles"]]
             == ["battle-2", "battle-3", "battle-4", "battle-6", "battle-38"]
             and south["battles"][-1].get("outcome"), "expected paired Map66 Geshp return")
    compiler, route = shrine_route(upstream, canonical)
    south["battles"].append(route)
    return compiler, include_approach_programs(compiler, world, [route], set())


def prepare_entry(args):
    base = args.base.resolve(strict=True)
    bundle = args.world_entry.resolve(strict=True)
    output = fresh_output(args.output, base, bundle, args.upstream.resolve(),
                          args.library.resolve(), args.canonical.resolve().parent,
                          args.corpus.resolve().parent, args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    prior = package["encounters"][-1]
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and prior["placement"] == "inputs/battle38/placement.json", "expected Battle38 world")
    inputs = {key: relative_file(bundle, path) for key, path in (
        ("placement", "encounter/placement.json"), ("scene", "encounter/scene.json"),
        ("terrain", "encounter/terrain.bin"), ("battleScenes", "scenes/battle-scenes.json"),
    )}
    placement = read_json(inputs["placement"])
    transport = read_json(inputs["scene"])
    scene = read_json(inputs["battleScenes"])
    _require(placement["battle"] == transport["battle"] == dict(id=39, code="TO_ANCIENT_SHRINE")
             and transport["map"]["id"] == 66 and scene["encounter"] == "battle-39"
             and all(doc["provenance"][key] == pin[key] for doc in (placement, transport)
                     for key in ("repository", "commit")), "expected admitted Battle39 transport")
    world = package["world"]
    compiler, programs = append_shrine_route(
        args.upstream, canonical, world, read_json(relative_file(bundle, "field/battlefield.json")))
    sprites = {actor["sprite"] for group in ("allies", "enemies", "neutrals")
               for actor in scene["fieldDeath"].get(group, [])}
    sprites.update(actor["sprite"] for program in programs for op in program["instructions"]
                   if op["op"] == "scene-entities" for actor in op["entities"])
    mount_actors(args.library, world, sprites, pin)
    # The world reader also binds Holy Thunder against the merged item definitions.
    for state in ("normal", "selected"):
        key = f"identity-icon.item.18.{state}"
        world["presentation"]["identityIcons"].setdefault(key, scene["rasters"][key])
    include_sources(package, args.upstream, compiler.sources)
    enemies = {("name.enemy", compiler.number("ENEMY_" + row["identityExpression"]))
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3029, 3036), enemies))
    _require(len(catalog) <= 512 * 1024, "Battle39 catalog reader budget")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle39/{source.name}" for key, source in inputs.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle39"
    target.mkdir()
    for source in inputs.values():
        shutil.copyfile(source, target / source.name)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=8 * 1024**2)
    return dict(battle=39, **receipt)


def prepare_outcome(args):
    base = args.outcome.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle39/placement.json",
             "expected pinned Battle39 world entry")
    world = package["world"]
    (south,) = [row for row in world["maps"] if row["id"] == "map-66"]
    compiler, route = shrine_route(args.upstream, canonical, outcome=True)
    (entry,) = [row for row in south["battles"] if row["encounter"] == route["encounter"]]
    outcome = route.pop("outcome")
    _require(entry == route, "expected unchanged Battle39 entry without outcome")
    entry["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    include_sources(package, args.upstream, compiler.sources)
    items = {("name.item", compiler.number(key)) for key in ("ITEM_EVIL_RING", "ITEM_HOLY_THUNDER")}
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     (), items))
    _require(len(catalog) <= 512 * 1024, "Battle39 catalog reader budget")
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=1024**2)
    return dict(battle=39, **receipt)


def shrine_programs(canonical, upstream, world):
    maps = {row["id"]: row for row in world["maps"]}
    (battle,) = [r for r in maps["map-66"]["battles"] if r["encounter"] == "battle-39"]
    _require(battle.get("outcome"), "expected Battle39 outcome predecessor")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[41, 42, 66], eventMaps=[41, 42], searchMaps=[41, 42],
                     itemEventMaps=[41, 42], unavailablePrograms=[])
    compiler = map_compiler(canonical, upstream, selection, [41, 42])
    head, shrine = compile_maps(compiler, canonical, selection, {}, only_maps=[41, 42])
    (use,) = [e for e in head["events"] if e["kind"] == "use-item"]
    for row in (head, shrine):
        prior = maps[row["id"]]
        _require(all(prior[k] == row[k] for k in ("onLoad", "input", "search"))
                 and prior["events"] == [e for e in row["events"] if e != use],
                 "expected the mounted shrine maps without the head item event")
    maps[head["id"]]["events"] = head["events"]

    mounted = {row["id"]: row for row in world["programs"]}
    for symbol in ("cs_5F4AE", "cs_5FE9A", "cs_5FF06"):
        body = compiler.programs[symbol]
        prior = mounted[body["id"]]
        _require(prior["source"] == body["source"] and prior["instructions"] ==
                 [compiler.native(symbol, body["source"])], "expected shrine frontier: " + symbol)
        prior.update(body)

    # Older paired worlds retain the lookup, comparison and branch as three native ops.
    # Accept a freshly built predecessor whose description already uses joined inventory.
    body = compiler.programs["Map41_DescFunc0"]
    prior = mounted[body["id"]]
    ops = body["instructions"]
    native = [compiler.native(op, f"{body['source']}[{i}]")
              for i, op in enumerate(("jsr", "cmpi.w", "bne.s"), 3)]
    _require(ops[1]["op"] == "branch-has-item" and prior in
             (body, {**body, "instructions": [ops[0], *native, *ops[2:]]}),
             "unexpected Devil's Head inventory description")
    prior.update(body)
    route_maps = (maps[head["id"]], maps[shrine["id"]])
    programs = include_approach_programs(compiler, world, list(route_maps), {"map-41-warp-4"})
    return compiler, programs, route_maps


def prepare_force_sword(args):
    base = args.force_sword.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent, args.corpus.resolve().parent,
                          args.names.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    encounter = package["encounters"][-1]
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and encounter["placement"] == "inputs/battle39/placement.json",
             "expected pinned Battle39 candidate")
    world = package["world"]
    compiler, programs, maps = shrine_programs(canonical, args.upstream, world)
    lemon = compiler.number("ALLY_LEMON")
    static = read_json(relative_file(base, encounter["static"]))
    (member,) = [a for a in static["allies"] if a["id"] == lemon]
    (job,) = [c for c in static["classes"] if c["code"] == member["startClass"]]
    sprites = {e["sprite"] for e in maps[0]["population"]["allySprites"] if e["character"] == lemon}
    mount_actors(args.library, world, sprites | {compiler.number("MAPSPRITE_OBJECT3")}, pin)
    include_sources(package, args.upstream, compiler.sources)
    names = {("name.ally", lemon), ("name.class", job["id"]),
             ("name.item", compiler.number("ITEM_FORCE_SWORD"))}
    names.update(("name.item", item["itemWord"]) for row in maps
                 for table in ("chests", "otherItems") for item in row["search"][table]
                 if item["itemWord"] is not None)
    texts = [412, 423, 424, 434, 446, *range(3334, 3341), *range(3511, 3523)]
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     texts, names))
    _require(len(catalog) <= 512 * 1024, "Force Sword catalog reader budget")
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=2 * 1024**2)
    return dict(battle=39, **receipt)


def prepare_labyrinth(args):
    base = args.labyrinth.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent)
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    head = maps["map-41"]
    _require(all(package["provenance"][k] == v for k, v in pin.items())
             and "map-28" not in maps and any(e["kind"] == "use-item" for e in head["events"])
             and package["encounters"][-1]["placement"] == "inputs/battle39/placement.json",
             "expected the retained Force Sword route")

    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[28, 41], eventMaps=[28], searchMaps=[28], itemEventMaps=[],
                     battles=[], unavailablePrograms=[])
    compiler = map_compiler(canonical, args.upstream, selection, [28])
    labyrinth, exterior = compile_maps(compiler, canonical, selection, {}, only_maps=[28, 41])
    (entrance,) = [e for e in exterior["events"] if e.get("map") == "map-28"]
    frontier = "map-41-warp-4"
    (index,) = [i for i, e in enumerate(head["events"])
                if e.get("program", {}).get("program") == frontier]
    prior = head["events"][index]
    _require(prior["kind"] == "warp-frontier" and all(prior[key] == entrance[key] for key in
             ("x", "y", "marker", "requiredFlag", "requiredValue")), "expected the Map41 exit")
    head["events"][index] = entrance
    (obsolete,) = [p for p in world["programs"] if p["id"] == frontier]
    _require(obsolete["instructions"] == [compiler.native(frontier, obsolete["source"])],
             "expected the unmounted labyrinth entrance")
    world["programs"].remove(obsolete)
    programs = include_approach_programs(compiler, world, [labyrinth], {"map-28-warp-0"})
    world["maps"].append(labyrinth)
    mount_field_maps(args.library, canonical, world, [labyrinth], pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = relative_file(base, "world.zh-CN.json").read_bytes()
    previous = copy_candidate(base, output)
    receipt = write_candidate(output, package, catalog, programs, previous,
                              growth_budget=2 * 1024**2)
    return dict(battle=39, **receipt)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "canonical", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--rom", type=Path, help="prepare the standalone encounter")
    mode.add_argument("--world-entry", type=Path, help="mount the retained standalone encounter")
    mode.add_argument("--outcome", type=Path, help="extend the retained world-entry candidate")
    mode.add_argument("--force-sword", type=Path, help="extend the retained Battle39 outcome")
    mode.add_argument("--labyrinth", type=Path, help="mount Map28 on the Force Sword route")
    for name in ("donor", "controlled-start", "base", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    standalone_inputs = (args.donor, args.controlled_start)
    entry_inputs = (args.base, args.corpus, args.names)
    if args.labyrinth:
        if any((*standalone_inputs, *entry_inputs)):
            parser.error("--labyrinth needs only its predecessor and the shared required options")
        result = prepare_labyrinth(args)
    elif args.world_entry:
        if not all(entry_inputs) or any(standalone_inputs):
            parser.error("--world-entry requires --base, --corpus and --names")
        result = prepare_entry(args)
    elif args.outcome or args.force_sword:
        if not args.corpus or not args.names or any((*standalone_inputs, args.base)):
            parser.error("the selected route requires --corpus and --names")
        result = prepare_force_sword(args) if args.force_sword else prepare_outcome(args)
    else:
        if not all(standalone_inputs) or any(entry_inputs):
            parser.error("--rom requires --donor and --controlled-start")
        result = prepare(args)
    print(json.dumps(result, indent=2))
