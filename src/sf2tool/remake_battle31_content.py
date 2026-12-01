"""Add Frayja's offer and Battle31 to the accepted unselected Battle30 package."""

import argparse
import json
import shutil
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_battles import compile_routes
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_visuals import prepare_visuals
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_private_package import include_sources, relative_file


def encoded(value):
    return json.dumps(value, ensure_ascii=False, separators=(",", ":")).encode("utf-8")


def compose(args):
    canonical = checked_canonical(args.canonical, args.upstream)
    package = load_json(relative_file(args.base, "world.json"))
    world = package["world"]
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"], "canonical/gameplay mismatch")
    maps = {row["id"]: row for row in world["maps"]}
    _require(len(maps) == 61 and "map-1" in maps and "map-78" not in maps
             and len(package["encounters"]) == 30, "expected Battle30 predecessor")
    town, castle = maps["map-2"], maps["map-36"]
    _require(town["battle"] == dict(encounter="battle-31", unlockedFlag=431,
                                   completedFlag=531, unavailable=True), "Battle31 frontier")
    rain = next(row for row in castle["setups"] if row["id"] == "ms-map36-flag530")
    offer = next(row for row in rain["events"] if row.get("entity") == "entity-22")
    _require(offer["program"] == dict(program="frayja-journey-boundary", instruction=0),
             "Frayja frontier")
    metadata_before = len(encoded({k: v for k, v in world.items() if k != "presentation"}))
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[int(key[4:]) for key in maps if key.startswith("map-")], battles=[31],
                     unavailableBattles=[], unavailablePrograms=[], outcomeBattles=[31],
                     paidRetreatBattles=[31], outcomeEgressMap={"31": 36})
    compiler = map_compiler(canonical, args.upstream, selection, [36])
    compiler.register_file("disasm/data/battles/entries/battle31/cs_beforebattle.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    routes = compile_routes(compiler, selection, args.upstream)
    town["battle"] = routes[2][0]
    _require(town["battle"]["outcome"]["fixedEgress"]
             and town["battle"]["outcome"]["egress"] == dict(
                 map="map-36", position=dict(x=40, y=5), facing=1), "source fixed castle return")
    compiler.compile("Map36_212_EntityEvent0")
    offer["program"] = dict(program="map36-212-entityevent0", instruction=0)
    existing = {row["id"]: row for row in world["programs"]}
    compiled = {row["id"]: row for row in compiler.programs.values()}
    reached = set()

    def references(value):
        if isinstance(value, dict):
            _require(value.get("op") != "native-call", "unimplemented reached instruction")
            program = value.get("program")
            if isinstance(program, str) and program not in reached:
                reached.add(program)
                references(existing[program] if program in existing else compiled[program])
            for child in value.values():
                references(child)
        elif isinstance(value, list):
            for child in value:
                references(child)

    references([town["battle"], offer])
    programs = [row for key, row in compiled.items() if key in reached and key not in existing]
    world["programs"].extend(programs)
    visuals = prepare_visuals(compiler, canonical, [], args.rom, args.asset_root,
                              args.asset_manifest, {}, battles=(31,),
                              audio_cues=("MUSIC_BATTLE_THEME_1",))
    added_visuals = []
    for kind, identity in (("sprites", "sprite"), ("portraits", "portrait")):
        known = {r[identity] for r in world["presentation"][kind]}
        added = [r for r in visuals[kind] if r[identity] not in known]
        world["presentation"][kind].extend(added)
        added_visuals.extend(added)
    include_sources(package, args.upstream, compiler.sources)

    prior = package["encounters"][-1]
    _require(load_json(relative_file(args.base, prior["placement"]))["battle"]["id"] == 30,
             "Battle30 scene donor")
    donor = load_json(relative_file(args.base, prior["battleScenes"]))
    scene = load_json(args.scene)
    _require(scene["encounter"] == "battle-31" and "fieldDeath" in scene, "Battle31 scene")
    donor["actors"] = [r for r in donor["actors"] if r["side"] == "ally"] + [
        r for r in scene["actors"] if r["side"] == "enemy"]
    new_rasters = {k: v for k, v in scene["rasters"].items() if k not in donor["rasters"]}
    donor["rasters"].update(new_rasters)
    donor.pop("terrainScenes", None)
    for key in ("background", "ground", "encounter"):
        donor[key] = scene[key]
    donor["fieldDeath"]["enemies"] = scene["fieldDeath"]["enemies"]
    donor["fieldDeath"].pop("neutrals", None)
    scene_bytes = encoded(donor)
    _require(len(scene_bytes) < 8 * 1024**2, "scene exceeds reader budget")
    placement = load_json(args.encounter / "placement.json")
    _require(placement["battle"] == dict(id=31, code="PACALON")
             and placement["counts"] == dict(allies=12, enemies=15, aiRegions=4, aiPoints=1),
             "complete Battle31 encounter")
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: "inputs/battle31/" + leaf for key, leaf in (
            ("placement", "placement.json"), ("scene", "scene.json"),
            ("terrain", "terrain.bin"), ("battleScenes", "battle-scenes.json"))}})
    catalog = load_json(args.catalog)
    catalog_before = len(encoded(catalog))
    _require(catalog["package"] == package["package"] and catalog["source"] == pin
             and catalog["locale"] == "zh-CN", "paired catalog identity")
    originals = {r["id"]: r["text"] for r in world["texts"]}
    corpus = _jsonl(args.corpus, lambda row: row["id"])
    known = {r["id"] for r in catalog["texts"]}
    for text in [*range(2811, 2845), *range(3323, 3334)]:
        _require(text not in known and corpus[text]["source"] == originals[text],
                 "new dialogue/source mismatch")
        catalog["texts"].append(_world_row(corpus, text))
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    current = {(r["namespace"], r["index"]) for r in catalog["names"]}
    for index in (23, 73):
        key = ("name.enemy", index)
        target = names[key]["translation"]
        _require(key not in current and isinstance(target, str) and 0 < len(target.strip()) <= 128,
                 "new enemy name authority")
        catalog["names"].append(dict(namespace=key[0], index=key[1], text=target))
    metadata = len(encoded({k: v for k, v in world.items() if k != "presentation"}))
    metadata_delta = metadata - metadata_before + len(encoded(catalog)) - catalog_before
    image_delta = len(encoded(added_visuals)) + len(encoded(new_rasters))
    _require(metadata_delta <= 256 * 1024 and image_delta <= 512 * 1024,
             "new metadata/image budget exceeded")
    return package, catalog, scene_bytes, dict(newPrograms=len(programs),
                                              metadataBytes=metadata_delta, imageBytes=image_delta)


def prepare(args):
    args.base = args.base.resolve(strict=True)
    output = args.output.resolve()
    _require(output.is_relative_to(repo_path("local")) and not output.exists()
             and not output.is_relative_to(args.base), "fresh independent local candidate required")
    package, catalog, scene, report = compose(args)
    catalog_bytes = encoded(catalog)
    _require(len(catalog_bytes) <= 280 * 1024, "catalog output budget exceeded")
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
        # The predecessor is retained by another lane; never share a writable file with it.
        shutil.copyfile(source, target)
    target = output / "inputs/battle31"
    target.mkdir()
    for leaf in ("placement.json", "scene.json", "terrain.bin"):
        shutil.copyfile(relative_file(args.encounter, leaf), target / leaf)
    (target / "battle-scenes.json").write_bytes(scene)
    (output / "world.zh-CN.json").write_bytes(catalog_bytes)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    total = sum(p.stat().st_size for p in output.rglob("*") if p.is_file())
    previous = sum(p.stat().st_size for p in args.base.rglob("*") if p.is_file())
    _require(total <= 440 * 1024**2 and total - previous <= 8 * 1024**2,
             "candidate/package growth budget exceeded")
    return dict(**report, candidateBytes=total, growthBytes=total - previous,
                worldBytes=(output / "world.json").stat().st_size,
                catalogBytes=len(catalog_bytes), sceneBytes=len(scene))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "canonical", "rom", "encounter", "scene", "catalog", "corpus",
                 "names", "output", "asset-root"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--asset-manifest", required=True)
    print(json.dumps(prepare(parser.parse_args())))


if __name__ == "__main__":
    main()
