"""Mount Moun on the accepted predecessor using existing prepared private resources."""

import argparse
import json
import shutil
from pathlib import Path

from sf2tool.h2.battle_global_data import _arguments
from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_battles import compile_routes
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_private_package import bind_field_item_icons, include_sources, relative_file
from sf2tool.remake_promotion_appearances import installed_png, mount_walking, read_json


def chapter_content(canonical, upstream, world):
    """Lower both population profiles and replace only the two existing Moun exits.

    This returns metadata, not an admitted or publishable package. Presentation and
    the exact Battle33 encounter transports must be supplied to their real readers.
    """
    prior_maps = {row["id"]: row for row in world["maps"]}
    _require(
        "map-78" in prior_maps and "map-74" in prior_maps
        and not {"map-31", "map-39"} & prior_maps.keys(),
        "expected accepted Battle32 predecessor without Moun",
    )
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in prior_maps if key.startswith("map-")] + [31, 39],
        eventMaps=[31, 39, 74], searchMaps=[31, 39],
        battles=[33], unavailableBattles=[], unavailablePrograms=[],
        outcomeBattles=[33], paidRetreatBattles=[33], outcomeEgressMap={"33": 31},
        churchSavepointMaps=[31],
    )
    compiler = map_compiler(canonical, upstream, selection, [31, 39, 74])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = dict(id=source["symbol"], path=source["path"])
    for name in ("beforebattle", "afterbattle"):
        compiler.register_file(f"disasm/data/battles/entries/battle33/cs_{name}.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    routes = compile_routes(compiler, selection, upstream)
    _require(
        len(routes.get(31, [])) == 1
        and routes[31][0]["encounter"] == "battle-33"
        and not routes[31][0]["outcome"].get("fixedEgress", False),
        "Moun must retain ordinary dynamic church return",
    )
    fresh = {row["id"]: row for row in compile_maps(
        compiler, canonical, selection, routes, only_maps=[31, 39, 74]
    )}
    definitions = {row["id"]: row for row in canonical["maps"]}
    setups = {row["id"]: row for row in canonical["resources"]["setupRoutes"]}
    for number in (31, 39):
        route = setups[definitions[number]["references"]["setupRoute"]]
        variants = [row for row in route["flagVariants"] if row["flag"] == 830]
        _require(len(variants) == 1, "Moun requires its source F830 profile")
        identity = variants[0]["setup"]
        prepared = compile_maps(
            compiler, canonical, selection, routes, {number: identity}, [number]
        )[0]
        fresh[f"map-{number}"]["setups"] = [{
            "id": identity.lower().replace("_", "-"),
            **{key: prepared[key] for key in (
                "entities", "events", "onLoad", "input", "population", "search"
            ) if key in prepared},
        }]
    doors = [row for row in fresh["map-74"]["events"] if row.get("map") == "map-31"]
    _require(
        {(row["x"], row["y"]) for row in doors} == {(3, 25), (4, 25)}
        and len(doors) == 2 and all(row["kind"] == "warp" for row in doors),
        "Moun requires both source candidate entrances",
    )
    field = prior_maps["map-74"]
    events = list(field["events"])
    for door in doors:
        matches = [i for i, row in enumerate(events)
                   if (row.get("x"), row.get("y")) == (door["x"], door["y"])]
        _require(len(matches) == 1, "Moun predecessor entrance is not singular")
        old = events[matches[0]]
        _require(
            old["kind"] == "warp-program"
            and old["program"]["program"] in ("map-74-warp-0", "map-74-warp-1"),
            "expected accepted Moun disclosure before replacement",
        )
        events[matches[0]] = door
    added_maps = [fresh["map-31"], fresh["map-39"]]
    existing = {row["id"]: row for row in world["programs"]}
    compiled = {row["id"]: row for row in compiler.programs.values()}
    reached = set()

    def references(value):
        if isinstance(value, dict):
            _require(value.get("op") != "native-call", "unimplemented reached Moun operation")
            program = value.get("program")
            if isinstance(program, str) and program not in reached:
                reached.add(program)
                _require(program in existing or program in compiled,
                         "missing Moun program target: " + program)
                if program in existing and program in compiled:
                    _require(existing[program]["instructions"] == compiled[program]["instructions"],
                             "Moun changed a shared program: " + program)
                references(existing.get(program, compiled.get(program)))
            for child in value.values():
                references(child)
        elif isinstance(value, list):
            for child in value:
                references(child)

    references([added_maps, doors])
    programs = [row for key, row in compiled.items() if key in reached and key not in existing]
    return compiler, added_maps, {**field, "events": events}, programs


def encoded(value):
    return json.dumps(value, ensure_ascii=False, separators=(",", ":")).encode("utf-8")


def prepared_family(library, family, pin):
    record = read_json(relative_file(library, family + "/index.json"))
    _require(record["rom"] == pin["romSha256"] and record["upstream"] == pin["commit"],
             "prepared resource identity: " + family)
    return record["records"]


def mount_field(library, canonical, world, maps, pin):
    """Bind finished map and character records without decoding or rendering assets."""
    prepared = prepared_family(library, "maps", pin)
    by_id = {row["id"]: row for row in prepared["maps"]}
    definitions = {row["id"]: row for row in canonical["maps"]}
    blocks = {row["id"]: row["blocks"] for row in canonical["resources"]["blocksets"]}
    directory = library / "maps"
    for map_row in maps:
        number = int(map_row["id"][4:])
        row = by_id[number]
        refs = definitions[number]["references"]
        _require((row["blocks"], row["layout"]) ==
                 (refs["blockset"] + ".json", refs["layout"] + ".json"),
                 "prepared Moun map references")
        tiles = blocks[refs["blockset"]]
        _require(read_json(relative_file(directory, row["layout"])) ==
                 [word for line in map_row["layout"] for word in line]
                 and read_json(relative_file(directory, row["blocks"])) == tiles,
                 "prepared Moun map differs from canonical input")
        palette = prepared["palettes"][str(row["palette"])]
        map_row["basePalette"] = dict(color2=palette[2], color3=palette[3])
        music = [area["defaultMusic"] for area in row["areas"]]
        _require(set(music) == {8}, "Moun Town music profile")
        world["presentation"]["maps"].append(dict(
            map=map_row["id"], music=[dict(field=8, battle=33) for _ in music],
            atlas=installed_png(directory, row["atlas"]), scale=1, blocks=tiles,
        ))
    walking = prepared_family(library, "walking", pin)
    mount_walking(library / "walking", world, walking["sprites"], (89, 147, 174))
    portraits = prepared_family(library, "portraits", pin)
    portrait = next(row for row in portraits if row["portrait"] == 52)
    _require(all(row["portrait"] != 52 for row in world["presentation"]["portraits"]),
             "Moun portrait already mounted")
    world["presentation"]["portraits"].append(
        dict(portrait, raster=installed_png(library / "portraits", portrait["raster"])))


def prepared_enemy_sequence(index, rows):
    header, *frames = rows
    _require(len(header) == 4 and header[0] == len(frames)
             and all(len(row) == 4 for row in frames), "prepared enemy animation shape")

    def signed(value):
        return value if value < 128 else value - 256

    return dict(index=index, trigger=header[1], spell=header[2], terminate=header[3],
                idleWeapon=None, frames=[dict(frame=f, ticks=t, x=signed(x), y=signed(y),
                                             weapon=None) for f, t, x, y in frames])


def mount_scene(library, donor, placement, transport, upstream, equates, pin, *, battle=33,
                terrain_backgrounds=()):
    """Mount the selected successor without compiling a chapter or decoding media."""
    code, counts = {
        0: ("VERSUS_ALL_BOSSES", dict(allies=12, enemies=12, aiRegions=2, aiPoints=2)),
        33: ("INSIDE_MOUN", dict(allies=12, enemies=16, aiRegions=1, aiPoints=1)),
        34: ("VERSUS_CAMEELA", dict(allies=12, enemies=17, aiRegions=6, aiPoints=1)),
        35: ("TO_ROFT", dict(allies=12, enemies=18, aiRegions=4, aiPoints=1)),
        36: ("VERSUS_PRISM_FLOWERS", dict(allies=12, enemies=20, aiRegions=3, aiPoints=1)),
        37: ("VERSUS_RED_BARON", dict(allies=12, enemies=18, aiRegions=3, aiPoints=1)),
        38: ("VERSUS_GESHP", dict(allies=12, enemies=20, aiRegions=3, aiPoints=1)),
        39: ("TO_ANCIENT_SHRINE", dict(allies=12, enemies=14, aiRegions=0, aiPoints=1)),
        40: ("VERSUS_ODD_EYE", dict(allies=12, enemies=20, aiRegions=4, aiPoints=1)),
        41: ("OUTSIDE_ANCIENT_TOWER", dict(allies=12, enemies=20, aiRegions=5, aiPoints=1)),
        42: ("VERSUS_GALAM", dict(allies=12, enemies=19, aiRegions=4, aiPoints=1)),
        43: ("VERSUS_ZEON", dict(allies=12, enemies=16, aiRegions=1, aiPoints=2)),
    }[battle]
    predecessor = 43 if battle == 0 else battle - 1
    _require(donor["encounter"] == f"battle-{predecessor}" and "fieldDeath" in donor,
             "accepted predecessor scene donor")
    _require(placement["battle"] == dict(id=battle, code=code)
             and placement["counts"] == counts
             and transport["battle"] == placement["battle"], "complete selected transport")
    bodies = prepared_family(library, "bodies", pin)
    species = read_json(relative_file(library, "bodies/enemy-species.json"))
    animations = read_json(relative_file(library, "bodies/enemy-animations.json"))
    codes = sorted({row["identityExpression"] for row in placement["entities"]
                    if row["kind"] == "enemy"})
    indices = {code: equates["ENEMY_" + code] for code in codes}
    selected = {tuple(species[index]) for index in indices.values()}
    actors = [row for row in donor["actors"] if row["side"] == "ally"]
    for sprite, palette in sorted(selected):
        row = next(row for row in bodies if
                   (row["side"], row["sprite"], row["palette"]) == ("enemy", sprite, palette))
        frames = []
        for path in row["frames"]:
            key = path.removesuffix(".png")
            # Replace an inherited encoding of this same selected resource with its
            # prepared record. All actor references still resolve through this key.
            donor["rasters"][key] = installed_png(library / "bodies", path)
            frames.append(key)
        attack = prepared_enemy_sequence(sprite, animations[sprite])
        dodge = prepared_enemy_sequence(sprite + 60, animations[sprite + 60])
        actors.append(dict(side="enemy", sprite=sprite, palette=palette, item=None,
                           frames=frames, weaponFrames=[], idleTicks=row["idleTicks"],
                           sequences=dict(attack=attack, idle=attack, cast=attack, dodge=dodge)))
    terrain = prepared_family(library, "terrain", pin)
    background = equates["BATTLEBACKGROUND_" + transport["scene"]["customBackgroundExpression"]]
    if terrain_backgrounds:
        _require(background == 255 and len(terrain_backgrounds) == 16, "overworld scene selector")
        background = 0
        donor["terrainScenes"] = [
            dict(terrain=i, background=f"background{index}", ground=f"ground{index}")
            for i, index in enumerate(terrain_backgrounds)
        ]
    else:
        donor.pop("terrainScenes", None)
    for kind in ("background", "ground"):
        for index in sorted({background, *terrain_backgrounds}):
            _require(0 <= index < len(terrain[kind]), "selected scene backdrop")
            donor["rasters"][f"{kind}{index}"] = installed_png(
                library / "terrain", terrain[kind][index]
            )
        donor[kind] = f"{kind}{background}"
    donor.pop("enemyBackground", None)
    if "ZEON" in indices:
        index = equates["BATTLEBACKGROUND_VERSUS_ZEON"]
        key = f"background{index}"
        donor["rasters"][key] = installed_png(library / "terrain", terrain["background"][index])
        donor["enemyBackground"] = dict(enemy=indices["ZEON"], background=key)
    path = "disasm/data/stats/enemies/enemymapsprites.asm"
    sprites = _arguments((upstream / path).read_text(encoding="utf-8"), "mapsprite")
    donor["fieldDeath"]["enemies"] = [dict(
        code=code, sprite=equates["MAPSPRITE_" + sprites[index]]
    ) for code, index in indices.items()]
    donor["fieldDeath"].pop("neutrals", None)
    donor.update(encounter=f"battle-{battle}", actors=actors)
    return donor, indices.values()


def include_names(catalog, authority, enemies):
    """Preserve inherited names and include Moun enemy and recruitment operands."""
    names = _jsonl(authority, lambda row: (row["namespace"], row["index"]))
    current = {(row["namespace"], row["index"]) for row in catalog["names"]}
    # Ordinary join windows bind the starting class as well as the member name.
    _require(names[("name.class", 19)]["source"] == "VICR", "Frayja class name authority")
    _require(names[("name.class", 15)]["source"] == "GLDT", "Gyan class name authority")
    for key in [("name.enemy", index) for index in sorted(enemies)] + [
        ("name.class", 19), ("name.class", 15)
    ]:
        if key not in current:
            target = names[key]["translation"]
            _require(isinstance(target, str) and 0 < len(target.strip()) <= 128,
                     "Moun name authority")
            catalog["names"].append(dict(namespace=key[0], index=key[1], text=target))


def compose(args):
    canonical = checked_canonical(args.canonical, args.upstream)
    package = load_json(relative_file(args.base, "world.json"))
    world = package["world"]
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"]
             and len(package["encounters"]) == 32, "Battle32 predecessor identity")
    before = len(encoded({k: v for k, v in world.items() if k != "presentation"}))
    compiler, maps, field, programs = chapter_content(canonical, args.upstream, world)
    mount_field(args.library, canonical, world, maps, pin)
    world["maps"] = [field if row["id"] == "map-74" else row for row in world["maps"]] + maps
    world["programs"].extend(programs)
    prior = package["encounters"][-1]
    donor = load_json(relative_file(args.base, prior["battleScenes"]))
    placement = load_json(relative_file(args.encounter, "placement.json"))
    transport = load_json(relative_file(args.encounter, "scene.json"))
    compiler.sources.add("disasm/data/stats/enemies/enemymapsprites.asm")
    scene, enemies = mount_scene(
        args.library, donor, placement, transport, compiler.upstream, compiler.equates, pin
    )
    scene_bytes = encoded(scene)
    _require(len(scene_bytes) <= 8 * 1024**2, "Moun scene reader budget exceeded")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: "inputs/battle33/" + leaf for key, leaf in (
            ("placement", "placement.json"), ("scene", "scene.json"),
            ("terrain", "terrain.bin"), ("battleScenes", "battle-scenes.json"))},
    })
    include_sources(package, args.upstream, compiler.sources)
    catalog = load_json(args.catalog)
    _require(catalog["package"] == package["package"] and catalog["source"] == pin
             and catalog["locale"] == "zh-CN", "paired catalog identity")
    catalog_before = len(encoded(catalog))
    originals = {row["id"]: row["text"] for row in world["texts"]}
    corpus = _jsonl(args.corpus, lambda row: row["id"])
    known = {row["id"] for row in catalog["texts"] if row["namespace"] == "world.text"}
    # Preserve every inherited row, including local alternatives not naturally reached.
    for text in (*range(2017, 2077), *range(2866, 2895), *range(4165, 4170)):
        if text not in known:
            _require(corpus[text]["source"] == originals[text], "Moun dialogue/source mismatch")
            catalog["texts"].append(_world_row(corpus, text))
    include_names(catalog, args.names, enemies)
    metadata = len(encoded({k: v for k, v in world.items() if k != "presentation"}))
    delta = metadata - before + len(encoded(catalog)) - catalog_before
    _require(delta <= 192 * 1024, "Moun compact metadata budget exceeded")
    return package, catalog, scene_bytes, dict(newPrograms=len(programs), metadataBytes=delta)


def prepare(args):
    args.base = args.base.resolve(strict=True)
    output = args.output.resolve()
    _require(output.is_relative_to(repo_path("local")) and not output.exists()
             and not output.is_relative_to(args.base), "fresh independent local candidate required")
    package, catalog, scene, report = compose(args)
    catalog_bytes = encoded(catalog)
    _require(len(catalog_bytes) <= 512 * 1024, "catalog output budget exceeded")
    output.mkdir(parents=True)
    for source in args.base.rglob("*"):
        if not source.is_file() or source in (
            args.base / "world.json", args.base / "world.zh-CN.json"
        ):
            continue
        relative = source.relative_to(args.base)
        source = relative_file(args.base, relative.as_posix())
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
    target = output / "inputs/battle33"
    target.mkdir()
    for leaf in ("placement.json", "scene.json", "terrain.bin"):
        shutil.copyfile(relative_file(args.encounter, leaf), target / leaf)
    (target / "battle-scenes.json").write_bytes(scene)
    # The joined Arm is a new legal held item. Existing readers require its icon
    # pair in every retained scene as well as the field, even on a later revisit.
    scenes = {row["battleScenes"] for row in package["encounters"]} | {"main-scenes.json"}
    bind_field_item_icons(package["world"]["presentation"], args.library, output, scenes, {117})
    (output / "world.zh-CN.json").write_bytes(catalog_bytes)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    total = sum(p.stat().st_size for p in output.rglob("*") if p.is_file())
    previous = sum(p.stat().st_size for p in args.base.rglob("*") if p.is_file())
    _require(total <= 465 * 1024**2 and total - previous <= 16 * 1024**2,
             "Moun candidate/package growth budget exceeded")
    return dict(**report, candidateBytes=total, growthBytes=total - previous,
                worldBytes=(output / "world.json").stat().st_size,
                catalogBytes=len(catalog_bytes),
                sceneBytes=(target / "battle-scenes.json").stat().st_size)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "canonical", "encounter", "catalog", "corpus",
                 "names", "library", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(parser.parse_args())))


if __name__ == "__main__":
    main()
