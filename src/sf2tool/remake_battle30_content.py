"""Compose Map1/Battle30 into the accepted rain-return predecessor, without selection."""

import argparse
import json
import os
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_battles import compile_routes
from sf2tool.remake_exploration_content import (
    checked_canonical,
    map_compiler,
    selected_map_palette_bindings,
)
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_visuals import prepare_visuals
from sf2tool.remake_hd_actors import encode
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_map3_hd import block_images
from sf2tool.remake_pre_voyage_terrain import phase_blocks
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.texture_extract import md_palette_color, palette_index_rgba


def shrine_animation(visual, library, canonical):
    """Map1 uses the latter half of the shared animation46 cache, unlike Map0."""
    index = load_json(relative_file(library, "index.json"))
    _require(index["upstream"] == canonical["upstream"]["commit"]
             and index["rom"].upper() == canonical["romSha256"].upper(), "map bank provenance")
    row = next(row for row in index["records"]["maps"] if row["id"] == 1)
    animation = row["animations"]
    _require(row["palette"] == 0 and row["tilesets"] == [5, 255, 40, 41, 42]
             and visual["blocks"] == load_json(relative_file(library, row["blocks"])),
             "Map1 visual identity")
    _require(animation["tileset"] == 46 and animation["cachedTileCount"] == 64
             and [(r["replacementStartTile"], r["tileCount"], r["targetStartTile"], r["counter"])
                  for r in animation["entries"]] == [(32, 16, 880, 20), (48, 16, 880, 20)],
             "Map1 animation shape")
    stream = relative_file(library, "tileset-46.4bpp").read_bytes()
    _require(len(stream) == 4096, "animation cache length")
    palette = [md_palette_color(word) for word in index["records"]["palettes"]["0"]]
    palette[0] = (0, 0, 0)
    colors = [bytes(palette_index_rgba(palette, i)) for i in range(16)]
    originals = list(block_images(visual))
    phases = []
    for entry in animation["entries"]:
        pieces, changed = phase_blocks(originals, visual["blocks"], entry, stream, colors)
        phases.append({"source": entry["replacementStartTile"], "ticks": entry["counter"],
                       "contexts": [], "blocks": [
                           {"block": block, "original": encode(pieces[block]),
                            "hd": encode(pieces[block].resize((96, 96), resample=0))}
                           for block in sorted(changed)]})
    visual["tileAnimation"] = {"target": 880, "count": 16, "capacity": 64, "phases": phases}


def compose(args):
    canonical = checked_canonical(args.canonical, args.upstream)
    package = load_json(relative_file(args.base, "world.json"))
    world = package["world"]
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(pin["commit"] == canonical["upstream"]["commit"]
             and pin["romSha256"] == canonical["romSha256"], "canonical/gameplay mismatch")
    maps = {row["id"]: row for row in world["maps"]}
    _require(len(maps) == 60 and "map-0" in maps and "map-1" not in maps
             and len(package["encounters"]) == 29, "expected Battle29 predecessor")
    for map_id in (2, 15, 36):
        _require(any(row["id"] == f"ms-map{map_id}-flag530"
                     for row in maps[f"map-{map_id}"].get("setups", [])),
                 "accepted rain-return setup required")
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [1],
                     battles=[30], unavailableBattles=[], outcomeBattles=[30],
                     paidRetreatBattles=[30], outcomeEgressMap={"30": 15})
    selection["eventMaps"] = list(dict.fromkeys([*selection["eventMaps"], 0, 1]))
    selection["searchMaps"] = list(dict.fromkeys([*selection["searchMaps"], 1]))
    compiler = map_compiler(canonical, args.upstream, selection, [0, 1])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = {
            "id": source["symbol"], "path": source["path"],
            "operations": compiler.source_operations("disasm/" + source["path"], source["symbol"])}
    for name in ("beforebattle", "afterbattle"):
        compiler.register_file(f"disasm/data/battles/entries/battle30/cs_{name}.asm")
    routes = compile_routes(compiler, selection, args.upstream)
    compiled = compile_maps(compiler, canonical, selection, routes, only_maps=[0, 1])
    exterior, shrine = (next(row for row in compiled if row["id"] == identity)
                        for identity in ("map-0", "map-1"))
    for ordinal, x in ((0, 14), (1, 15)):
        old, new = maps["map-0"]["events"][ordinal], exterior["events"][ordinal]
        _require(old["kind"] == "step"
                 and old["program"]["program"] == "mitula-interior-chapter-boundary"
                 and (old["x"], old["y"]) == (x, 11)
                 and new["kind"] == "warp" and new["map"] == "map-1",
                 "Map0 northern admission row mismatch")
        maps["map-0"]["events"][ordinal] = new
    shrine["basePalette"] = selected_map_palette_bindings(compiler, [1], args.rom)[0]["base"]
    # Keep the accepted expanded promotion appearances when creating the new population.
    shrine["population"]["allySprites"] = maps["map-0"]["population"]["allySprites"]
    world["maps"].append(shrine)
    existing = {row["id"] for row in world["programs"]}
    compiled_programs = {row["id"]: row for row in compiler.programs.values()}
    reached = set()

    def references(value):
        if isinstance(value, dict):
            program = value.get("program")
            if isinstance(program, str) and program not in reached:
                reached.add(program)
                if program not in existing:
                    references(compiled_programs[program])
            for child in value.values():
                references(child)
        elif isinstance(value, list):
            for child in value:
                references(child)

    references([shrine, routes])
    programs = [r for key, r in compiled_programs.items() if key in reached and key not in existing]
    _require(not any(op["op"] == "native-call" for r in programs for op in r["instructions"]),
             "unimplemented reached program")
    world["programs"].extend(programs)
    visuals = prepare_visuals(compiler, canonical, [shrine], args.rom, args.asset_root,
                              args.asset_manifest, {}, battles=(30,), audio_cues=("MUSIC_TOWN",))
    shrine_animation(visuals["maps"][0], args.map_library, canonical)
    world["presentation"]["maps"].extend(visuals["maps"])
    for kind, identity in (("sprites", "sprite"), ("portraits", "portrait")):
        known = {r[identity] for r in world["presentation"][kind]}
        world["presentation"][kind].extend(r for r in visuals[kind] if r[identity] not in known)
    include_sources(package, args.upstream, compiler.sources)

    prior = next(r for r in package["encounters"]
                 if load_json(relative_file(args.base, r["placement"]))["battle"]["id"] == 29)
    donor = load_json(relative_file(args.base, prior["battleScenes"]))
    scene = load_json(args.scene)
    _require(scene["encounter"] == "battle-30" and "fieldDeath" in scene, "expected Battle30 scene")
    donor["actors"] = [r for r in donor["actors"] if r["side"] == "ally"] + [
        r for r in scene["actors"] if r["side"] == "enemy"]
    for key, value in scene["rasters"].items():
        donor["rasters"].setdefault(key, value)
    donor.pop("terrainScenes", None)
    for key in ("background", "ground", "encounter"):
        donor[key] = scene[key]
    donor["fieldDeath"]["enemies"] = scene["fieldDeath"]["enemies"]
    donor["fieldDeath"].pop("neutrals", None)
    encoded_scene = json.dumps(donor, ensure_ascii=False, separators=(",", ":")).encode()
    _require(len(encoded_scene) < 8 * 1024**2, "scene exceeds reader budget")
    placement = load_json(args.encounter / "placement.json")
    _require(
        placement["battle"] == {"id": 30, "code": "VERSUS_ZALBARD"}
        and placement["counts"] == {"allies": 12, "enemies": 16, "aiRegions": 4, "aiPoints": 1},
        "expected complete Battle30 encounter",
    )
    package["encounters"].append({
        **{key: prior[key] for key in ("static", "enemies", "gold")},
        **{key: "inputs/battle30/" + leaf for key, leaf in (
            ("placement", "placement.json"), ("scene", "scene.json"),
            ("terrain", "terrain.bin"), ("battleScenes", "battle-scenes.json"))}})
    catalog = load_json(args.catalog)
    _require(catalog["package"] == package["package"] and catalog["source"] == pin
             and catalog["locale"] == "zh-CN" and len(catalog["texts"]) == 2557
             and len(catalog["names"]) == 212, "paired rain-return catalog mismatch")
    originals = {r["id"]: r["text"] for r in world["texts"]}
    corpus = _jsonl(args.corpus, lambda row: row["id"])
    known = {r["id"] for r in catalog["texts"]}
    for text in [*range(2760, 2811), *range(3649, 3681), 4164]:
        _require(text not in known and corpus[text]["source"] == originals[text],
                 "new dialogue/source mismatch")
        catalog["texts"].append(_world_row(corpus, text))
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    current = {(r["namespace"], r["index"]) for r in catalog["names"]}
    for index in (91, 47):
        key = ("name.enemy", index)
        target = names[key]["translation"]
        _require(key not in current and isinstance(target, str) and 0 < len(target.strip()) <= 128,
                 "new enemy name authority")
        catalog["names"].append({"namespace": key[0], "index": key[1], "text": target})
    return package, catalog, len(programs), encoded_scene


def prepare(args):
    args.base = args.base.resolve(strict=True)
    output = args.output.resolve()
    _require(
        output.is_relative_to(repo_path("local")) and not output.exists()
        and not output.is_relative_to(args.base),
        "use a fresh independent checkout-local candidate",
    )
    audio = load_json(relative_file(args.lightning, "candidate.json"))["asset"]
    _require((audio["command"], audio["timerB"]) == (118, 189), "correct-timer lightning required")
    package, catalog, count, scene = compose(args)
    encoded = json.dumps(catalog, ensure_ascii=False, separators=(",", ":")).encode("utf-8")
    _require(len(encoded) <= 260 * 1024, "catalog output budget exceeded")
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
        os.link(source, target)
    mount_prepared_audio(args.lightning, 118, output, package["world"]["presentation"])
    target = output / "inputs/battle30"
    target.mkdir()
    for leaf in ("placement.json", "scene.json", "terrain.bin"):
        os.link(relative_file(args.encounter, leaf), target / leaf)
    (target / "battle-scenes.json").write_bytes(scene)
    (output / "world.zh-CN.json").write_bytes(encoded)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    size = (output / "world.json").stat().st_size
    total = sum(p.stat().st_size for p in output.rglob("*") if p.is_file())
    _require(size <= 124 * 1024**2 and total <= 465 * 1024**2, "candidate budget exceeded")
    return dict(
        worldBytes=size, candidateBytes=total, catalogBytes=len(encoded), sceneBytes=len(scene),
        newPrograms=count, maps=len(package["world"]["maps"]),
        encounters=len(package["encounters"]),
    )


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "canonical", "rom", "encounter", "scene", "catalog", "corpus",
                 "names", "output", "asset-root", "map-library", "lightning"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--asset-manifest", required=True)
    print(json.dumps(prepare(parser.parse_args())))


if __name__ == "__main__":
    main()
