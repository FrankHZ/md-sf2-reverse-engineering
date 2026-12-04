"""Mount prepared Battle34 content and the Nazca voyage through the Dojo refuge."""

import argparse
import base64
import hashlib
import json
import shutil
import subprocess
import wave
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.h2.battle_global_data import _integer, _label_block, _statements
from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded, mount_scene, prepared_family
from sf2tool.remake_battle34_programs import CREW_SOURCE
from sf2tool.remake_exploration_battles import compile_routes
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_nazca_scenes import (
    crash_return_setup,
    mount_shootdown_actors,
    post_crash_programs,
    prepared_zeon,
)
from sf2tool.remake_private_package import (
    bind_field_item_icons,
    include_sources,
    mount_prepared_audio,
    relative_file,
)
from sf2tool.remake_promotion_appearances import installed_png, mount_walking, read_json
from sf2tool.texture_extract import decode_md_4bpp_tile


def fresh_output(path, *inputs):
    output = path.resolve()
    root = repo_path("").resolve()
    _require(output.is_relative_to(root / "local") and not output.exists()
             and not any(output.is_relative_to(source) for source in inputs),
             "output must be a fresh isolated worktree-local directory")
    subprocess.run(["git", "check-ignore", "--quiet", str(output)], cwd=root, check=True)
    return output


def prepare(args):
    """No world, canonical map import, raw ROM, media decode, or formal selection."""
    upstream = args.upstream.resolve(strict=True)
    library = args.library.resolve(strict=True)
    donor_path = args.donor.resolve(strict=True)
    encounter = args.encounter.resolve(strict=True)
    output = fresh_output(args.output, upstream, library, donor_path.parent, encounter)
    commit = subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=upstream, text=True).strip()
    _require(commit == ACCEPTED_UPSTREAM_COMMIT, "selected source commit drift")
    sources = ("disasm/sf2enums.asm", "disasm/data/stats/enemies/enemymapsprites.asm")
    for source in sources:
        raw = (upstream / source).read_bytes()
        pinned = subprocess.check_output(["git", "show", f"{commit}:{source}"], cwd=upstream)
        _require(raw.replace(b"\r\n", b"\n") == pinned.replace(b"\r\n", b"\n"),
                 "selected source has local changes: " + source)
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=commit,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(0 < donor_path.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    placement = read_json(relative_file(encounter, "placement.json"))
    transport = read_json(relative_file(encounter, "scene.json"))
    for document in (placement, transport):
        _require(all(document["provenance"][key] == pin[key] for key in ("repository", "commit")),
                 "selected transport source identity")
    scene, enemies = mount_scene(library, read_json(donor_path), placement, transport,
                                 upstream, _equates(upstream / "disasm"), pin, battle=34)
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle34 scene reader budget exceeded")
    output.mkdir(parents=True)
    (output / "battle-scenes.json").write_bytes(data)
    return dict(battle=34, sceneBytes=len(data), enemySpecies=sorted(enemies),
                background=scene["background"], ground=scene["ground"],
                sourceFiles=list(sources), source=pin)


def project_area(area):
    start, end = area["mainLayerStart"], area["mainLayerEnd"]
    front, rear = area["secondLayerForegroundStart"], area["secondLayerBackgroundStart"]
    view = dict(foregroundX=front["x"], foregroundY=front["y"],
                backgroundX=rear["x"], backgroundY=rear["y"], layer=area["mainLayerType"])
    for plane, layer in (("A", "main"), ("B", "second")):
        for kind in ("parallax", "autoscroll"):
            for axis in ("x", "y"):
                view[f"{kind}{plane}{axis.upper()}"] = area[layer + "Layer" + kind.title()][axis]
    return dict(minX=start["x"], minY=start["y"], maxX=end["x"], maxY=end["y"],
                view=view, overlay={axis: front[axis] - rear[axis] for axis in ("x", "y")})


def prepare_battlefield(args, *, battle=34, code="VERSUS_CAMEELA", map_id=55):
    """Mount only the selected battle crop and referenced walking resources."""
    upstream = args.upstream.resolve(strict=True)
    library = args.library.resolve(strict=True)
    encounter = args.encounter.resolve(strict=True)
    scene_path = args.battle_scenes.resolve(strict=True)
    output = fresh_output(args.output, upstream, library, encounter, scene_path.parent,
                          args.canonical.resolve().parent, args.controlled_start.resolve().parent)
    canonical = checked_canonical(args.canonical, upstream)
    pin = dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256)
    transport = read_json(relative_file(encounter, "scene.json"))
    crop = transport["map"]
    start = read_json(args.controlled_start)
    _require(transport["battle"] == dict(id=battle, code=code) and crop["id"] == map_id
             and transport["provenance"]["commit"] == pin["commit"]
             and start["formatVersion"] == 1 and start["battle"] == battle and start["allies"],
             "selected controlled start and battle crop")
    _require(0 < scene_path.stat().st_size <= 8 * 1024**2, "selected scene reader budget")
    scenes = read_json(scene_path)
    _require(scenes["version"] == 1 and scenes["encounter"] == f"battle-{battle}",
             "selected battle scene content")
    field = scenes["fieldDeath"]
    ally_sprites = {row["character"]: row["sprite"] for row in field["allies"]}
    sprites = ({ally_sprites[row["id"]] for row in start["allies"]}
               | {row["sprite"] for row in field["enemies"]}
               | {row["sprite"] for row in field.get("neutrals", [])})

    source = next(row for row in canonical["maps"] if row["id"] == map_id)
    refs = source["references"]
    resources = canonical["resources"]
    layout = next(row for row in resources["layouts"] if row["id"] == refs["layout"])
    blocks = next(row["blocks"] for row in resources["blocksets"] if row["id"] == refs["blockset"])
    areas = next(a["records"] for a in resources["areaTables"] if a["id"] == refs["areaTable"])
    maps_index = prepared_family(library, "maps", pin)["maps"]
    prepared = next(row for row in maps_index if row["id"] == map_id)
    maps = library / "maps"
    words = layout["words"]
    _require(layout["width"] == layout["height"] == 64 and len(words) == 4096
             and (prepared["layout"], prepared["blocks"]) ==
             (refs["layout"] + ".json", refs["blockset"] + ".json")
             and prepared["areas"] == areas
             and read_json(relative_file(maps, prepared["layout"])) == words
             and read_json(relative_file(maps, prepared["blocks"])) == blocks,
             "prepared map layout, areas and blocks differ from canonical input")
    geometry = [project_area(area) for area in areas]
    x, y = crop["x"], crop["y"]
    _require(0 <= x < x + crop["width"] <= layout["width"]
             and 0 <= y < y + crop["height"] <= layout["height"],
             "source battle crop outside layout")
    _require(any(area["minX"] <= x <= area["maxX"] and area["minY"] <= y <= area["maxY"]
                 for area in geometry), "no source map area at battle origin")

    map_row = dict(
        id=f"map-{map_id}", layout=[words[i : i + 64] for i in range(0, len(words), 64)],
        areas=geometry
    )
    document = dict(version=1, encounter=f"battle-{battle}", map=map_row, presentation=dict(
        maps=[dict(
            map=map_row["id"], atlas=installed_png(maps, prepared["atlas"]), scale=1, blocks=blocks
        )],
        sprites=[], portraits=[],
    ))
    walking = prepared_family(library, "walking", pin)
    directory = library / "walking"
    mount_walking(directory, document, walking["sprites"], sorted(sprites - {251}))
    if 251 in sprites:
        compiler = OriginalPrograms(canonical, upstream)
        document["presentation"]["sprites"].append(prepared_zeon(
            compiler, directory, walking["special"]["data/graphics/specialsprites/zeon.bin"]
        ))
    portraits = {row["portrait"] for row in document["presentation"]["sprites"]} - {None}
    for portrait in prepared_family(library, "portraits", pin):
        if portrait["portrait"] in portraits:
            document["presentation"]["portraits"].append(
                dict(portrait, raster=installed_png(library / "portraits", portrait["raster"])))
    _require({row["portrait"] for row in document["presentation"]["portraits"]} == portraits,
             "prepared walking portrait is unavailable")

    data = encoded(document)
    _require(len(data) <= 2 * 1024**2, "battlefield reader budget exceeded")
    output.mkdir(parents=True)
    (output / "battlefield.json").write_bytes(data)
    return dict(battle=battle, map=map_id, battlefieldBytes=len(data), walking=sorted(sprites),
                portraits=sorted(portraits), source=pin)


def approach_maps(canonical, upstream, world):
    prior = {row["id"]: row for row in world["maps"]}
    _require({"map-31", "map-39", "map-74"} <= prior.keys()
             and not {"map-55", "map-75"} & prior.keys(), "expected Moun predecessor maps")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in prior if key.startswith("map-")] + [55, 75],
        eventMaps=[55, 75], searchMaps=[], battles=[34], unavailableBattles=[],
        unavailablePrograms=[], outcomeBattles=[], paidRetreatBattles=[],
    )
    compiler = map_compiler(canonical, upstream, selection, [55, 75])
    compiler.register_file("disasm/data/battles/entries/battle34/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = dict(id=source["symbol"], path=source["path"])

    # Keep the source F534/F999 guards while leaving their subsequent voyage calls
    # unadmitted. Map55 before uses neither path.
    later = ("cs_5E27C", "cs_5E320", "cs_5E346")
    for symbol in later:
        source = "disasm/" + compiler.raw[symbol]["path"]
        compiler.sources.add(source)
        compiler.frontier(symbol, f"{source}:{symbol}")

    routes = compile_routes(compiler, selection, upstream)
    (route,) = routes[55]
    _require(route["encounter"] == "battle-34" and route.get("outcome") is None
             and (route["unlockedFlag"], route["introFlag"], route["completedFlag"])
             == (434, 484, 534), "expected first Battle34 entry route")
    rebuilt, battlefield, west = compile_maps(
        compiler, canonical, selection, routes, only_maps=[74, 55, 75]
    )
    (outbound,) = [row for row in rebuilt["events"] if row.get("map") == "map-75"]
    (returning,) = [row for row in west["events"] if row.get("map") == "map-74"]
    _require(
        all(row["kind"] == "warp" and row["loadMode"] == "scroll"
            and (row["x"], row["y"], row["position"], row["facing"])
            == (trigger, None, {"x": x, "y": None}, facing)
            for row, trigger, x, facing in ((outbound, 0, 62, 2), (returning, 63, 1, 0))),
        "expected reversible source scroll rows",
    )
    doors = [row for row in west["events"] if row.get("map") == "map-55"]
    _require(len(doors) == 4 and all(
        row["kind"] == "warp" and row["loadMode"] == "rebuild"
        and row["position"] == {"x": 30, "y": 30} and row["facing"] == 1 for row in doors
    ), "expected four ordinary Map55 approach entrances")
    events = prior["map-74"]["events"]
    (ordinal,) = [index for index, event in enumerate(events)
                  if event.get("program", {}).get("program") == "map-74-warp-7"]
    _require(events[ordinal]["kind"] == "warp-program"
             and (events[ordinal]["x"], events[ordinal]["y"]) == (0, None),
             "expected accepted western disclosure before replacement")
    events[ordinal] = outbound

    disclosure = 60011
    localized = "本章节尚未开放前方道路。{N}你可以沿原路返回。{W1}"
    _require(all(row["id"] != disclosure for row in world["texts"]), "disclosure text collision")
    boundaries = [row for row in west["events"] if row["kind"] == "warp-frontier"]
    _require({row["program"]["program"] for row in boundaries}
             == {"map-75-warp-4", "map-75-warp-5"}, "expected unadmitted western exits")
    for row in boundaries:
        row["kind"] = "warp-program"
        symbol = row["program"]["program"]
        compiler.programs[symbol].update(
            source=f"authored/{symbol}", entitiesRunning=False,
            instructions=[
                dict(op="show-text", mode="single", speaker=None, text=disclosure,
                     explicitWindows=True, waitForAcknowledgement=False),
                dict(op="close-text"), dict(op="end"),
            ],
        )
    world["texts"].append(dict(
        id=disclosure, text="This road is unavailable in this chapter.{N}You can turn back.{W1}",
    ))
    maps = [battlefield, west]
    world["maps"].extend(maps)
    return compiler, maps, {symbol.lower().replace("_", "-") for symbol in later}, {
        "namespace": "world.text", "id": disclosure, "text": localized,
    }


def include_approach_programs(compiler, world, maps, later):
    existing = {row["id"]: row for row in world["programs"]}
    compiled = {row["id"]: row for row in compiler.programs.values()}
    reached = set()

    def visit(value):
        if isinstance(value, dict):
            program = value.get("program")
            if isinstance(program, str) and program not in reached:
                reached.add(program)
                _require(program in existing or program in compiled, "missing program: " + program)
                row = existing.get(program, compiled.get(program))
                if program in existing and program in compiled:
                    _require(row["instructions"] == compiled[program]["instructions"],
                             "approach changed a shared program: " + program)
                if program not in later:
                    _require(all(op["op"] != "native-call" for op in row["instructions"]),
                             "unimplemented approach program: " + program)
                    visit(row["instructions"])
            for child in value.values():
                visit(child)
        elif isinstance(value, list):
            for child in value:
                visit(child)

    visit(maps)
    added = [row for key, row in compiled.items() if key in reached and key not in existing]
    world["programs"].extend(added)
    return added


def prepared_map_indices(maps, tilesets, colors):
    """Arrange already prepared tile indices in the existing five-slot scene atlas."""
    _require(len(tilesets) == 5 and len(colors) == 16, "prepared scene palette layout")
    indices = bytearray(128 * 320)
    for bank, index in enumerate(tilesets):
        if index == 255:
            continue
        tiles = relative_file(maps, f"tileset-{index}.4bpp").read_bytes()
        _require(len(tiles) == 4096, "prepared scene tileset size")
        for tile in range(128):
            pixels = decode_md_4bpp_tile(tiles[tile * 32 : tile * 32 + 32])
            for y in range(8):
                start = (bank * 64 + tile // 16 * 8 + y) * 128 + tile % 16 * 8
                indices[start : start + 8] = pixels[y * 8 : y * 8 + 8]
    return dict(indices=base64.b64encode(indices).decode("ascii"), colors=colors)


def mount_field_maps(library, canonical, world, maps, pin):
    prepared = prepared_family(library, "maps", pin)
    by_id = {row["id"]: row for row in prepared["maps"]}
    definitions = {row["id"]: row for row in canonical["maps"]}
    blocksets = {row["id"]: row["blocks"] for row in canonical["resources"]["blocksets"]}
    areas = {row["id"]: row["records"] for row in canonical["resources"]["areaTables"]}
    directory = library / "maps"
    presentation = world["presentation"]
    for map_row in maps:
        number = int(map_row["id"][4:])
        row = by_id[number]
        refs = definitions[number]["references"]
        blocks = blocksets[refs["blockset"]]
        _require((row["blocks"], row["layout"]) ==
                 (refs["blockset"] + ".json", refs["layout"] + ".json")
                 and row["areas"] == areas[refs["areaTable"]]
                 and read_json(relative_file(directory, row["layout"])) ==
                 [word for line in map_row["layout"] for word in line]
                 and read_json(relative_file(directory, row["blocks"])) == blocks,
                 "prepared approach map differs from canonical input")
        palette = prepared["palettes"][str(row["palette"])]
        map_row["basePalette"] = dict(color2=palette[2], color3=palette[3])
        music = [area["defaultMusic"] for area in row["areas"]]
        _require(music == {
            28: [34], 37: [35], 45: [33, 33], 53: [33], 54: [34], 55: [34],
            56: [33, 34, 34], 59: [36], 63: [35, 35, 35], 75: [1],
        }[number], "Nazca source music profile")
        visual = dict(map=map_row["id"], music=[dict(field=cue, battle=cue) for cue in music],
                      atlas=installed_png(directory, row["atlas"]), scale=1, blocks=blocks)
        if number in (54, 55):
            visual["scenePalette"] = prepared_map_indices(directory, row["tilesets"], palette)
        presentation["maps"].append(visual)


def mount_approach_field(library, canonical, world, maps, programs, scene, pin):
    mount_field_maps(library, canonical, world, maps, pin)
    presentation = world["presentation"]
    _require(any(row["command"] == 34 and row["timerB"] == 0xBD
                 and row["cue"] == "MUSIC_BATTLE_THEME_1" for row in presentation["audio"]),
             "approach requires the prepared battle theme pair")

    field = scene["fieldDeath"]
    sprites = {
        row["sprite"] for key in ("allies", "enemies", "neutrals") for row in field.get(key, [])
    } | {
        entity["sprite"]
        for program in programs for op in program["instructions"] if op["op"] == "scene-entities"
        for entity in op["entities"]
    }
    walking = prepared_family(library, "walking", pin)["sprites"]
    mounted = {row["sprite"]: row for row in presentation["sprites"]}
    mount_walking(library / "walking", world, walking, sorted(sprites - mounted.keys()))
    mounted = {row["sprite"]: row for row in presentation["sprites"]}
    _require((mounted[156]["portrait"], mounted[159]["portrait"]) == (44, 45),
             "approach scene portrait selectors")
    portraits = {44, 45} - {row["portrait"] for row in presentation["portraits"]}
    rows = [row for row in prepared_family(library, "portraits", pin)
            if row["portrait"] in portraits]
    _require({row["portrait"] for row in rows} == portraits, "missing approach scene portrait")
    presentation["portraits"].extend(
        dict(row, raster=installed_png(library / "portraits", row["raster"])) for row in rows
    )


def extend_catalog(path, package, pin, args, texts, name_keys):
    catalog = read_json(path)
    _require(catalog["package"] == package["package"] and catalog["source"] == pin
             and catalog["locale"] == "zh-CN", "paired Battle34 catalog identity")
    originals = {row["id"]: row["text"] for row in package["world"]["texts"] if row["id"] in texts}
    known = {row["id"] for row in catalog["texts"] if row["namespace"] == "world.text"}
    candidates = {}
    with args.corpus.open(encoding="utf-8") as stream:
        for line in stream:
            row = json.loads(line)
            if row["id"] in texts:
                _require(row["id"] not in candidates, "duplicate approach dialogue row")
                candidates[row["id"]] = row
                if len(candidates) == len(texts):
                    break
    for text in texts:
        _require(candidates[text]["source"] == originals[text], "approach dialogue/source mismatch")
        if text not in known:
            catalog["texts"].append(_world_row(candidates, text))
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    keys = {(row["namespace"], row["index"]) for row in catalog["names"]}
    for key in sorted(name_keys):
        if key not in keys:
            text = names[key]["translation"]
            _require(isinstance(text, str) and 0 < len(text.strip()) <= 128,
                     "Battle34 name authority")
            catalog["names"].append(dict(namespace=key[0], index=key[1], text=text))
    return catalog


def approach_catalog(args, package, pin, compiler, programs, placement, disclosure):
    intro = [row for row in programs if row["id"] in ("bbcs-34", "cs-4d38e", "cs-4d3c6")]
    intro_ops = [op for row in intro for op in row["instructions"]]
    texts = range(2895, 2895 + sum(op["op"] == "show-text" for op in intro_ops))
    _require(
        [op["text"] for op in intro_ops if op["op"] == "text-cursor"] == [2895]
        and texts.stop == 2911, "expected complete Battle34 before text cursor",
    )
    enemies = {("name.enemy", compiler.equates["ENEMY_" + row["identityExpression"]])
               for row in placement["entities"] if row["kind"] == "enemy"}
    catalog = extend_catalog(args.catalog, package, pin, args, texts, enemies)
    _require(not any(row["namespace"] == "world.text" and row["id"] == disclosure["id"]
                     for row in catalog["texts"]), "approach disclosure catalog collision")
    catalog["texts"].append(disclosure)
    return encoded(catalog)


def prepare_approach(args):
    base = args.base.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.encounter.resolve(), args.approach.parent.resolve())
    canonical = checked_canonical(args.canonical, args.upstream)
    package = read_json(relative_file(base, "world.json"))
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    prior = package["encounters"][-1]
    _require(pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and len(package["encounters"]) == 33
             and prior["placement"] == "inputs/battle33/placement.json",
             "expected accepted Moun encounter predecessor")
    placement = read_json(relative_file(args.encounter, "placement.json"))
    transport = read_json(relative_file(args.encounter, "scene.json"))
    _require(0 < args.approach.stat().st_size <= 8 * 1024**2, "Battle34 scene reader budget")
    scene = read_json(args.approach)
    _require(placement["battle"] == transport["battle"] == dict(id=34, code="VERSUS_CAMEELA")
             and transport["map"]["id"] == 55 and scene["encounter"] == "battle-34",
             "expected admitted Battle34 transport and scene")

    world = package["world"]
    compiler, maps, later, disclosure = approach_maps(canonical, args.upstream, world)
    programs = include_approach_programs(compiler, world, maps, later)
    mount_approach_field(args.library, canonical, world, maps, programs, scene, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = approach_catalog(args, package, pin, compiler, programs, placement, disclosure)
    _require(len(catalog) <= 512 * 1024, "approach catalog reader budget")
    transports = dict(placement="placement.json", scene="scene.json", terrain="terrain.bin",
                      battleScenes="battle-scenes.json")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: f"inputs/battle34/{leaf}" for key, leaf in transports.items()},
    })
    previous = copy_candidate(base, output)
    target = output / "inputs/battle34"
    target.mkdir()
    for key, leaf in transports.items():
        source = args.approach if key == "battleScenes" else relative_file(args.encounter, leaf)
        shutil.copyfile(source, target / leaf)
    return write_candidate(output, package, catalog, programs, previous)


def copy_candidate(base, output):
    output.mkdir(parents=True)
    previous = 0
    for source in base.rglob("*"):
        if not source.is_file():
            continue
        previous += source.stat().st_size
        relative = source.relative_to(base)
        if relative.as_posix() in ("world.json", "world.zh-CN.json"):
            continue
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(relative_file(base, relative.as_posix()), target)
    return previous


def write_candidate(output, package, catalog, programs, previous, *, growth_budget=16 * 1024**2):
    (output / "world.zh-CN.json").write_bytes(catalog)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    total = sum(path.stat().st_size for path in output.rglob("*") if path.is_file())
    _require(total - previous <= growth_budget, "approach candidate growth budget exceeded")
    return dict(battle=34, newPrograms=len(programs), candidateBytes=total,
                growthBytes=total - previous, worldBytes=(output / "world.json").stat().st_size,
                catalogBytes=len(catalog))


def read_nazca_candidate(base):
    package = read_json(relative_file(base, "world.json"))
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(all(package["provenance"][key] == value for key, value in pin.items())
             and package["encounters"][-1]["placement"] == "inputs/battle34/placement.json",
             "expected pinned Battle34 candidate")
    return package, pin


def nazca_predecessor(args, base, *inputs):
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve(),
                          args.canonical.resolve().parent,
                          args.corpus.resolve().parent, args.names.resolve().parent, *inputs)
    canonical = checked_canonical(args.canonical, args.upstream)
    package, pin = read_nazca_candidate(base)
    return output, canonical, package, pin


def prepare_outcome(args):
    """Extend the retained Nazca approach using its admitted transport and media."""
    base = args.outcome.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base)
    world = package["world"]
    (battlefield,) = [row for row in world["maps"] if row["id"] == "map-55"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[55], battles=[34], unavailableBattles=[], unavailablePrograms=[],
                     outcomeBattles=[34], outcomeEgressMap={"34": 31}, paidRetreatBattles=[])
    compiler = map_compiler(canonical, args.upstream, selection, [])
    for name in ("beforebattle", "afterbattle"):
        compiler.register_file(f"disasm/data/battles/entries/battle34/cs_{name}.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    (route,) = compile_routes(compiler, selection, args.upstream)[55]
    outcome = route.pop("outcome")
    _require(battlefield["battle"] == route, "expected unchanged Battle34 entry without outcome")
    battlefield["battle"]["outcome"] = outcome
    programs = include_approach_programs(compiler, world, [outcome], set())
    include_sources(package, args.upstream, compiler.sources)
    # The F76 branch adds 2927–2931. Both paths reset the cursor to 2932.
    orb = compiler.equates["ITEM_SKY_ORB"]
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(2911, 2934), {("name.item", orb)}))
    _require(len(catalog) <= 512 * 1024, "outcome catalog reader budget")
    icons = {row["resource"] for row in prepared_family(args.library, "icons", pin)}
    _require(all(f"identity-icon.item.{orb}.{state}" in icons for state in ("normal", "selected")),
             "missing prepared Sky Orb icon pair")
    previous = copy_candidate(base, output)
    # Every mounted scene admits the same carry identity, including earlier battles on revisit.
    scenes = {row["battleScenes"] for row in package["encounters"]} | {"main-scenes.json"}
    for scene in scenes:
        relative_file(output, scene)
    bind_field_item_icons(world["presentation"], args.library, output, scenes, {orb})
    return write_candidate(output, package, catalog, programs, previous)


def prepare_boarding(args):
    """Replace the guarded boarding frontier and mount the first ship setup."""
    base = args.boarding.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base)
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    _require("map-37" not in maps and maps["map-55"]["battle"].get("outcome"),
             "boarding requires the Nazca victory return")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[37, 55], eventMaps=[37], searchMaps=[], itemEventMaps=[], battles=[],
                     unavailablePrograms=[])
    compiler = map_compiler(canonical, args.upstream, selection, [37, 55])
    (ship,) = compile_maps(compiler, canonical, selection, {}, only_maps=[37])
    (entry,) = [row for row in maps["map-55"]["events"] if row["kind"] == "source-zone"
                and (row["x"], row["y"]) == (7, 7)]
    compiler.compile("Map55_ZoneEvent0")
    boarding = compiler.programs["cs_5E27C"]
    (frontier,) = [row for row in world["programs"] if row["id"] == boarding["id"]]
    _require(frontier["instructions"] == [compiler.native("cs_5E27C", boarding["source"])],
             "expected the unmounted Map55 boarding call")
    world["programs"].remove(frontier)
    programs = include_approach_programs(compiler, world, [entry, ship], set())
    world["maps"].append(ship)
    mount_field_maps(args.library, canonical, world, [ship], pin)
    include_sources(package, args.upstream, compiler.sources)

    # The first ship's explicit member quotes, NPC lines and shared random default.
    texts, names = set(), set()
    for program in programs:
        for op in program["instructions"]:
            if op["op"] == "show-text" and "text" in op:
                texts.add(op["text"])
            if op["op"] == "random-text-cursor":
                texts.update(range(op["first"], op["first"] + op["count"]))
            if "displayMemberName" in op:
                names.add(("name.ally", op["displayMemberName"]))
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     sorted(texts), names))
    _require(len(catalog) <= 512 * 1024, "boarding catalog reader budget")
    previous = copy_candidate(base, output)
    return write_candidate(output, package, catalog, programs, previous)


def prepared_nazca_ship(library, pin, layout):
    records = prepared_family(library, "walking", pin)
    record = records["special"]["data/graphics/specialsprites/nazcaship.bin"]
    data = relative_file(library / "walking", record["tiles"]).read_bytes()
    palette = bytes.fromhex(record["paletteWords"])
    colors = [int.from_bytes(palette[i:i + 2], "big") for i in range(0, len(palette), 2)]
    _require(len(data) == 162 * 32 and len(palette) == 32 and all(c & ~0xEEE == 0 for c in colors),
             "expected prepared Nazca tiles and base palette")

    table = _label_block(layout.read_text(encoding="utf-8"), "SpecialSpriteData_NazcaShip")
    rows = _statements(table)
    _require(len(rows) == 18 * 5, "expected eighteen Nazca sprite records")
    # One atlas row per group. Overlapping SAT destinations still have distinct source pixels.
    width, height = 9 * 24, 2 * 24
    indices, parts = bytearray(width * height), []
    for part in range(18):
        record_rows = rows[part * 5:part * 5 + 5]
        y, size, _, attributes, x = [_integer(row.split()[1]) for row in record_rows]
        first = (attributes & 0x7FF) - 0xA3C0 // 32
        _require(size == 0xA and attributes >> 11 == 0xC and first == part * 9,
                 "expected unflipped Nazca 3x3 tiles in DMA order")
        sx, sy = part % 9 * 24, part // 9 * 24
        # DrawShip uses the ordinary entity sprite origin (SAT bias +128, +112).
        parts.append(dict(x=x - 128, y=y - 112, width=24, height=24, sourceX=sx, sourceY=sy))
        for tile in range(9):
            offset = (first + tile) * 32
            pixels = decode_md_4bpp_tile(data[offset:offset + 32])
            for row in range(8):
                start = (sy + tile % 3 * 8 + row) * width + sx + tile // 3 * 8
                indices[start:start + 8] = pixels[row * 8:row * 8 + 8]
    return dict(width=width, height=height, indices=base64.b64encode(indices).decode("ascii"),
                colors=colors, parts=parts)


def prepare_ship_resource(args):
    base = args.ship_resource.resolve(strict=True)
    output = fresh_output(args.output, base, args.upstream.resolve(), args.library.resolve())
    package, pin = read_nazca_candidate(base)
    world = package["world"]
    sprites = world["presentation"]["sprites"]
    maps = {row["id"]: row for row in world["maps"]}
    _require("map-37" in maps and maps["map-55"]["battle"].get("outcome")
             and all(row["sprite"] != 253 for row in sprites),
             "ship resource requires a first-boarding candidate without sprite 253")
    graphics = "disasm/code/common/tech/graphics/"
    layout = graphics + "specialspritesanims.asm"
    include_sources(package, args.upstream, [
        layout, graphics + "specialsprites.asm",
        "disasm/code/common/scripting/entity/entityscriptengine_1.asm",
    ])
    composite = prepared_nazca_ship(args.library, pin, args.upstream / layout)
    sprites.append(dict(sprite=253, portrait=None, speech=0, composite=composite))
    catalog = relative_file(base, "world.zh-CN.json").read_bytes()
    previous = copy_candidate(base, output)
    return write_candidate(output, package, catalog, [], previous)


def prepare_departure(args):
    """Attach cockpit Item Use and its complete scene up to the Map59 handoff."""
    base = args.departure.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base)
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    _require("map-59" not in maps and "map-75" in maps
             and any(row["sprite"] == 253 and row.get("composite")
                     for row in world["presentation"]["sprites"]),
             "departure requires the prepared Nazca ship candidate")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    init = "ms_map59_InitFunction"
    selection.update(maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [59],
                     eventMaps=[37, 59], itemEventMaps=[37],
                     searchMaps=[], battles=[], unavailablePrograms=[init])
    compiler = map_compiler(canonical, args.upstream, selection, [37, 59])
    ship, target = compile_maps(compiler, canonical, selection, {}, only_maps=[37, 59])
    (use,) = [row for row in ship["events"] if row["kind"] == "use-item"]
    _require([row for row in ship["events"] if row != use] == maps["map-37"]["events"],
             "cockpit item event requires unchanged first-visit events")
    maps["map-37"]["events"] = ship["events"]
    programs = include_approach_programs(
        compiler, world, [use, target], {compiler.programs[init]["id"]}
    )
    world["maps"].append(target)
    mount_field_maps(args.library, canonical, world, [target], pin)
    include_sources(package, args.upstream, compiler.sources)

    # The callback selects three explicit lines; cs_5FB6A opens its own sequential cursor.
    scene = compiler.programs["cs_5FB6A"]["instructions"]
    (first,) = [op["text"] for op in scene if op["op"] == "text-cursor"]
    count = sum(op["op"] == "show-text" for op in scene)
    texts = [op["text"] for op in compiler.programs["Map37_ItemEvent0"]["instructions"]
             if op["op"] == "text-cursor"] + list(range(first, first + count))
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     texts, {("name.item", use["item"]), ("name.ally", 0)}))
    _require(len(catalog) <= 512 * 1024, "departure catalog reader budget")
    previous = copy_candidate(base, output)
    return write_candidate(output, package, catalog, programs, previous)


def prepare_shootdown_opening(args):
    """Run Map59's original first-visit initializer up to the Prism firing scene."""
    base = args.shootdown_opening.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base)
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    init = "ms_map59_InitFunction"
    later = ["cs_5EDB8", "cs_5EF60"]
    _require(not {"map-45", "map-53"} & maps.keys() and "map-73" in maps
             and maps["map-59"]["onLoad"] == dict(program="ms-map59-initfunction", instruction=0),
             "expected the departure candidate Map59 transfer")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [45, 53],
                     eventMaps=[], searchMaps=[], battles=[], unavailablePrograms=later)
    compiler = map_compiler(canonical, args.upstream, selection, [37, 59])
    # Reader validation resolves the original post-volley EgressMap even on this prefix.
    dojo, prism = compile_maps(compiler, canonical, selection, {}, only_maps=[45, 53])
    init_row = compiler.programs[compiler.compile(init)]
    (prior,) = [row for row in world["programs"] if row["id"] == init_row["id"]]
    _require(prior["instructions"] == [compiler.native(init, init_row["source"])],
             "expected the unadmitted Map59 initializer")
    calls = [op["target"] for op in init_row["instructions"] if op["op"] == "call"]
    frontiers = {compiler.programs[symbol]["id"] for symbol in later}
    frontiers.update(("map-45-setup", "map-45-input"))
    frontiers.update(event["program"]["program"] for event in prism["events"]
                     if event["kind"] == "warp-frontier")
    programs = include_approach_programs(compiler, world, [dojo, prism, calls], frontiers)
    # Keep the entire source initializer, including its conditional future-entry native call.
    world["programs"][world["programs"].index(prior)] = init_row
    world["maps"].extend([dojo, prism])
    mount_field_maps(args.library, canonical, world, [dojo, prism], pin)
    # fadeInFromBlackHalf uses all four banks on the existing Map59 terrain.
    prepared = prepared_family(args.library, "maps", pin)
    chamber = next(row for row in prepared["maps"] if row["id"] == 59)
    visual = next(row for row in world["presentation"]["maps"] if row["map"] == "map-59")
    visual["scenePalette"] = prepared_map_indices(
        args.library / "maps", chamber["tilesets"], prepared["palettes"][str(chamber["palette"])]
    )
    mount_shootdown_actors(compiler, args.library, world, programs, pin)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3699, 3737), {("name.ally", 0), ("name.ally", 7)}))
    _require(len(catalog) <= 512 * 1024, "shootdown catalog reader budget")
    previous = copy_candidate(base, output)
    return write_candidate(output, package, catalog, programs, previous)


def mount_shootdown_scene(compiler, world, symbol, effects):
    scene = compiler.programs[compiler.compile(symbol)]
    (prior,) = [row for row in world["programs"] if row["id"] == scene["id"]]
    _require(prior["instructions"] == [compiler.native(symbol, scene["source"])],
             "expected the Map59 scene frontier: " + symbol)
    for op in scene["instructions"]:
        if op.get("kind") == "Sound" and op.get("resource") in effects:
            # Keep the source command. The audio consumer selects its live TimerB variant.
            op.update(soundCommand=compiler.number(op["resource"]), resource=None)
    world["programs"][world["programs"].index(prior)] = scene
    return include_approach_programs(compiler, world, [dict(program=scene["id"])], set())


def prepare_prism_volley(args):
    """Replace the fourth Map59 call's frontier in the retained opening candidate."""
    base = args.prism_volley.resolve(strict=True)
    audio_inputs = [p.resolve(strict=True) for p in (args.death_audio, args.firing_audio) if p]
    output, canonical, package, pin = nazca_predecessor(args, base, *audio_inputs)
    world = package["world"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[53], unavailablePrograms=[])
    compiler = map_compiler(canonical, args.upstream, selection, [59])
    effects = {
        "SFX_BATTLEFIELD_DEATH": args.death_audio,
        "SFX_PRISM_LASER_CUTSCENE_FIRING": args.firing_audio,
    }
    added = mount_shootdown_scene(compiler, world, "cs_5EDB8", effects)
    effect = compiler.number("MAPSPRITE_EFFECT5")
    walking = prepared_family(args.library, "walking", pin)["sprites"]
    mount_walking(args.library / "walking", world, walking, [effect])
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3737, 3739), set()))
    _require(len(catalog) <= 512 * 1024, "volley catalog reader budget")
    previous = copy_candidate(base, output)
    for name, directory in effects.items():
        command = compiler.number(name)
        cue = name + "_TIMER_CC"
        audio = world["presentation"]["audio"]
        inline = next((row for row in audio if (row["command"], row["timerB"], row["cue"]) ==
                       (command, 0xCC, cue) and "pcm16" in row), None)
        if directory is None:
            _require(inline is not None, "missing prepared Prism volley sound: " + name)
            continue
        asset = read_json(relative_file(directory, "candidate.json"))["asset"]
        _require((asset["command"], asset["timerB"], asset["cue"]) == (command, 0xCC, cue),
                 "expected prepared Prism volley sound: " + name)
        if inline is None:
            mount_prepared_audio(directory, command, output, world["presentation"])
        else:
            # Keep the inline PCM and its default binding when the capture is already admitted.
            wav_path = relative_file(directory, f"command-{command:02x}-timer-cc.wav")
            with wave.open(str(wav_path)) as wav:
                _require((wav.getframerate(), wav.getnchannels(), wav.getsampwidth()) ==
                         (inline["sampleRate"], inline["channels"], 2)
                         and wav.readframes(wav.getnframes()) ==
                         base64.b64decode(inline["pcm16"], validate=True),
                         "prepared volley audio differs from retained PCM: " + name)
    return write_candidate(output, package, catalog, added, previous)


def prepare_crash(args):
    """Mount the fifth scene. The returned ship's F999 setup remains unadmitted."""
    base = args.crash.resolve(strict=True)
    lightning = args.lightning_audio.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base, lightning)
    world = package["world"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[37, 75], populationMaps=[37], eventMaps=[], searchMaps=[],
                     unavailablePrograms=["ms_map37_flag999_InitFunction"])
    compiler = map_compiler(canonical, args.upstream, selection, [37, 59])
    compiler.register_file(CREW_SOURCE)
    death = compiler.number("SFX_BATTLEFIELD_DEATH")
    volley = next(row for row in world["programs"] if row["id"] == "cs-5edb8")
    _require(any(op.get("soundCommand") == death for op in volley["instructions"])
             and any((row["command"], row["timerB"]) == (death, 0xCC)
                     for row in world["presentation"]["audio"]),
             "crash requires the mounted Prism volley and its death sound at TimerB $CC")
    sound = "SFX_INTRO_LIGHTNING"
    added = mount_shootdown_scene(compiler, world, "cs_5EF60", {sound, "SFX_BATTLEFIELD_DEATH"})
    ship = next(row for row in world["maps"] if row["id"] == "map-37")
    body = crash_return_setup(compiler, canonical, selection, ship)
    added.extend(include_approach_programs(compiler, world, [body], {body["onLoad"]["program"]}))
    ship["setups"] = [body]
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     range(3739, 3756), {("name.ally", 0), ("name.ally", 26)}))
    _require(len(catalog) <= 512 * 1024, "crash catalog reader budget")
    command = compiler.number(sound)
    asset = read_json(relative_file(lightning, "candidate.json"))["asset"]
    _require((asset["command"], asset["timerB"], asset["cue"]) ==
             (command, 0xCC, sound + "_TIMER_CC"),
             "expected prepared intro lightning at TimerB $CC")
    previous = copy_candidate(base, output)
    mount_prepared_audio(lightning, command, output, world["presentation"])
    return write_candidate(output, package, catalog, added, previous)


def prepare_post_crash(args):
    """Restore the crashed ship's field events and return to the Nazca overworld."""
    base = args.post_crash.resolve(strict=True)
    output, canonical, package, pin = nazca_predecessor(args, base)
    world = package["world"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[37, 55, 59, 75], eventMaps=[37], itemEventMaps=[37],
                     searchMaps=[], unavailablePrograms=[])
    compiler = map_compiler(canonical, args.upstream, selection, [37, 55])
    compiler.register_file(CREW_SOURCE)
    roots = post_crash_programs(compiler, canonical, selection, world)
    added = include_approach_programs(compiler, world, roots, set())

    # Music_32 points all ten channels at channel_end. Represent that silent target
    # as the smallest valid PCM resource while preserving a normal music request.
    compiler.sources.add("disasm/data/sound/musicbank0/music32.asm")
    pcm = bytes(4)
    world["presentation"]["audio"].append(dict(
        cue="MUSIC_STOP", command=compiler.number("MUSIC_STOP"), timerB=0xC8,
        sampleRate=44100, channels=2, sampleFrames=1, loopBegin=None, loopEnd=None,
        pcm16=base64.b64encode(pcm).decode("ascii"), sha256=hashlib.sha256(pcm).hexdigest().upper(),
    ))
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args,
                                     [*range(3359, 3373), *range(3756, 3760)],
                                     {("name.ally", 0), ("name.ally", 26)}))
    _require(len(catalog) <= 512 * 1024, "post-crash catalog reader budget")
    previous = copy_candidate(base, output)
    return write_candidate(output, package, catalog, added, previous)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--encounter", type=Path)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--donor", type=Path, help="admitted Battle33 scene used to mount Battle34")
    mode.add_argument(
        "--battle-scenes", type=Path, help="existing Battle34 scene for battlefield preparation"
    )
    mode.add_argument(
        "--approach", type=Path, help="existing Battle34 scene for the Nazca approach"
    )
    mode.add_argument("--outcome", type=Path, help="admitted Nazca approach candidate directory")
    mode.add_argument("--boarding", type=Path, help="admitted Nazca victory candidate directory")
    mode.add_argument("--ship-resource", type=Path, help="admitted first-boarding candidate")
    mode.add_argument("--departure", type=Path, help="admitted ship-resource candidate")
    mode.add_argument("--shootdown-opening", type=Path, help="admitted cockpit departure candidate")
    mode.add_argument("--prism-volley", type=Path, help="admitted shootdown opening candidate")
    mode.add_argument("--crash", type=Path, help="admitted Prism volley candidate")
    mode.add_argument("--post-crash", type=Path, help="admitted Nazca crash candidate")
    mode.add_argument("--dojo", type=Path, help="admitted post-crash overworld candidate")
    parser.add_argument("--lightning-audio", type=Path, help="prepared intro lightning 118/CC")
    parser.add_argument("--death-audio", type=Path, help="prepared battlefield death 116/CC")
    parser.add_argument("--firing-audio", type=Path, help="prepared Prism firing 111/CC")
    parser.add_argument("--canonical", type=Path)
    parser.add_argument("--controlled-start", type=Path)
    for name in ("base", "catalog", "corpus", "names"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    approach_inputs = (args.base, args.catalog, args.corpus, args.names)
    if bool(args.crash) != bool(args.lightning_audio):
        parser.error("--crash and --lightning-audio must be supplied together")
    if args.prism_volley and not args.death_audio:
        parser.error("--prism-volley requires --death-audio")
    if not args.prism_volley and (args.death_audio or args.firing_audio):
        parser.error("--death-audio and --firing-audio require --prism-volley")
    if args.ship_resource:
        if any((*approach_inputs, args.canonical, args.encounter, args.controlled_start)):
            parser.error("--ship-resource takes only --upstream, --library and --output")
        result = prepare_ship_resource(args)
    elif (args.outcome or args.boarding or args.departure or args.shootdown_opening
          or args.prism_volley or args.crash or args.post_crash or args.dojo):
        if not all((args.canonical, args.corpus, args.names)) or any(
            (args.base, args.catalog, args.encounter, args.controlled_start)
        ):
            parser.error("this candidate extension takes --canonical, --corpus and --names")
        if args.dojo:
            from sf2tool.remake_dojo_content import prepare_dojo

            result = prepare_dojo(args)
        elif args.post_crash:
            result = prepare_post_crash(args)
        elif args.crash:
            result = prepare_crash(args)
        elif args.prism_volley:
            result = prepare_prism_volley(args)
        elif args.shootdown_opening:
            result = prepare_shootdown_opening(args)
        elif args.departure:
            result = prepare_departure(args)
        else:
            result = prepare_outcome(args) if args.outcome else prepare_boarding(args)
    elif not args.encounter:
        parser.error("this preparation requires --encounter")
    elif args.approach:
        if not (args.canonical and all(approach_inputs)) or args.controlled_start:
            parser.error("--approach requires --canonical, --base, --catalog, --corpus and --names")
        result = prepare_approach(args)
    elif any(approach_inputs):
        parser.error("--base, --catalog, --corpus and --names require --approach")
    elif args.battle_scenes:
        if not args.canonical or not args.controlled_start:
            parser.error("--battle-scenes requires --canonical and --controlled-start")
        result = prepare_battlefield(args)
    else:
        if args.canonical or args.controlled_start:
            parser.error("--canonical or --controlled-start requires a compatible preparation mode")
        result = prepare(args)
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
