"""Add Battle32, Jaro and reversible rain-state travel to the accepted Battle31 pair."""

import argparse
import json
import shutil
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
from sf2tool.remake_localization import _jsonl, _require, _world_row
from sf2tool.remake_private_package import include_sources, relative_file


def encoded(value):
    return json.dumps(value, ensure_ascii=False, separators=(",", ":")).encode("utf-8")


def compose(args):
    canonical = checked_canonical(args.canonical, args.upstream)
    package = load_json(relative_file(args.base, "world.json"))
    world = package["world"]
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    _require(
        pin["commit"] == canonical["upstream"]["commit"]
        and pin["romSha256"] == canonical["romSha256"],
        "canonical/gameplay mismatch",
    )
    maps = {row["id"]: row for row in world["maps"]}
    _require(
        len(maps) == 61 and "map-78" not in maps and len(package["encounters"]) == 31,
        "expected formal Battle31 predecessor",
    )
    metadata_before = len(encoded({k: v for k, v in world.items() if k != "presentation"}))
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(
        maps=[int(key[4:]) for key in maps if key.startswith("map-")] + [78],
        battles=[32],
        unavailableBattles=[],
        unavailablePrograms=[],
        outcomeBattles=[32],
        paidRetreatBattles=[32],
        outcomeEgressMap={"32": 2},
    )
    compiler = map_compiler(canonical, args.upstream, selection, [2, 15, 70, 71, 72, 74, 78])
    for source in selection["additionalProgramSources"]:
        compiler.raw[source["symbol"]] = dict(
            id=source["symbol"],
            path=source["path"],
            operations=compiler.source_operations("disasm/" + source["path"], source["symbol"]),
        )
    for name in ("beforebattle", "regiontriggered_1", "afterbattle"):
        compiler.register_file(f"disasm/data/battles/entries/battle32/cs_{name}.asm")
    compiler.register_file("disasm/code/common/scripting/map/ms_empty.asm")
    routes = compile_routes(compiler, selection, args.upstream)
    compiler.compile("rbcs_battle32")
    field = maps["map-74"]
    _require(
        [row["encounter"] for row in field["battles"]] == ["battle-27", "battle-32"]
        and field["battles"][1]["unavailable"],
        "ordered Battle32 frontier",
    )
    field["battles"][1] = routes[74][0]
    _require(
        field["battles"][1]["outcome"]["fixedEgress"]
        and field["battles"][1]["outcome"]["egress"]
        == dict(map="map-2", position=dict(x=41, y=10), facing=1),
        "fixed Pacalon return",
    )
    fresh = {
        row["id"]: row
        for row in compile_maps(
            compiler, canonical, selection, routes, only_maps=[2, 15, 70, 71, 72, 74, 78]
        )
    }
    changed_events = []
    for identity in ("map-2", "map-15", "map-70", "map-71", "map-72", "map-74"):
        # Match only the real switched target. Keep accepted populations, services,
        # battle scans, search and all unrelated event rows verbatim.
        replacements = [e for e in fresh[identity]["events"] if e.get("map") == "map-78"]
        if identity == "map-15":
            replacements = [
                {**e, "requiredFlag": 530}
                for e in fresh[identity]["events"]
                if e.get("map") == "map-74"
            ]
        for setup in [maps[identity], *maps[identity].get("setups", [])]:
            for replacement in replacements:
                matches = [
                    i
                    for i, e in enumerate(setup["events"])
                    if (e.get("x"), e.get("y"), e.get("requiredFlag"), e.get("requiredValue", True))
                    == (
                        replacement.get("x"),
                        replacement.get("y"),
                        replacement.get("requiredFlag"),
                        replacement.get("requiredValue", True),
                    )
                    and e["kind"] in ("warp", "warp-frontier", "step")
                ]
                _require(
                    len(matches) == (2 if identity == "map-74" else 1), "switched exit identity"
                )
                for ordinal in matches:
                    setup["events"][ordinal] = replacement
                    changed_events.append(replacement)
    rain = fresh["map-78"]
    rain["basePalette"] = selected_map_palette_bindings(compiler, [78], args.rom)[0]["base"]
    rain["population"]["allySprites"] = maps["map-74"]["population"]["allySprites"]
    world["maps"].append(rain)
    disclosures = [
        (
            "map-74-warp-0",
            60009,
            "Moun is not available in this chapter.{N}You can return along the road.{W1}",
            "本章节尚未开放莫恩镇。{N}你可以沿原路返回。{W1}",
        ),
        ("map-74-warp-1", 60009, None, None),
        (
            "map-74-warp-7",
            60010,
            "The western route is not available{N}in this chapter. You can return east.{W1}",
            "本章节尚未开放西方道路。{N}你可以向东返回。{W1}",
        ),
    ]
    for identity, text, english, _ in disclosures:
        event = next(e for e in field["events"] if e.get("program", {}).get("program") == identity)
        _require(event["kind"] == "warp-frontier", "candidate warp boundary")
        event["kind"] = "warp-program"
        current = next(p for p in world["programs"] if p["id"] == identity)
        _require(
            any(i["op"] == "native-call" for i in current["instructions"]),
            "expected unreached boundary",
        )
        current.update(
            source="authored/" + identity,
            entitiesRunning=False,
            instructions=[
                dict(
                    op="show-text",
                    mode="single",
                    speaker=None,
                    text=text,
                    explicitWindows=True,
                    waitForAcknowledgement=False,
                ),
                dict(op="close-text"),
                dict(op="end"),
            ],
        )
        if english:
            _require(all(r["id"] != text for r in world["texts"]), "disclosure text collision")
            world["texts"].append(dict(id=text, text=english))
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

    references([field["battles"][1], rain, changed_events, {"program": "rbcs-battle32"}])
    programs = [row for key, row in compiled.items() if key in reached and key not in existing]
    world["programs"].extend(programs)
    visuals = prepare_visuals(
        compiler,
        canonical,
        [rain],
        args.rom,
        args.asset_root,
        args.asset_manifest,
        {},
        battles=(32,),
        audio_cues=("MUSIC_BATTLE_THEME_1",),
    )
    added_visuals = list(visuals["maps"])
    world["presentation"]["maps"].extend(visuals["maps"])
    for kind, identity in (("sprites", "sprite"), ("portraits", "portrait")):
        known = {r[identity] for r in world["presentation"][kind]}
        added = [r for r in visuals[kind] if r[identity] not in known]
        world["presentation"][kind].extend(added)
        added_visuals.extend(added)
    include_sources(package, args.upstream, compiler.sources)

    prior = package["encounters"][-1]
    _require(
        load_json(relative_file(args.base, prior["placement"]))["battle"]["id"] == 31,
        "Battle31 scene donor",
    )
    donor = load_json(relative_file(args.base, prior["battleScenes"]))
    scene = load_json(args.scene)
    _require(scene["encounter"] == "battle-32" and "fieldDeath" in scene, "Battle32 scene")
    donor["actors"] = [r for r in donor["actors"] if r["side"] == "ally"] + [
        r for r in scene["actors"] if r["side"] == "enemy"
    ]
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
    _require(
        placement["battle"] == dict(id=32, code="TO_MOUN")
        and placement["counts"] == dict(allies=12, enemies=16, aiRegions=2, aiPoints=1),
        "complete Battle32 encounter",
    )
    package["encounters"].append(
        {
            **{key: prior[key] for key in ("static", "enemies", "gold")},
            **{
                key: "inputs/battle32/" + leaf
                for key, leaf in (
                    ("placement", "placement.json"),
                    ("scene", "scene.json"),
                    ("terrain", "terrain.bin"),
                    ("battleScenes", "battle-scenes.json"),
                )
            },
        }
    )
    catalog = load_json(args.catalog)
    catalog_before = len(encoded(catalog))
    _require(
        catalog["package"] == package["package"]
        and catalog["source"] == pin
        and catalog["locale"] == "zh-CN",
        "paired catalog identity",
    )
    originals = {r["id"]: r["text"] for r in world["texts"]}
    corpus = _jsonl(args.corpus, lambda row: row["id"])
    known = {r["id"] for r in catalog["texts"]}
    for text in range(2845, 2866):
        _require(
            text not in known and corpus[text]["source"] == originals[text],
            "new dialogue/source mismatch",
        )
        catalog["texts"].append(_world_row(corpus, text))
    catalog["texts"].extend(
        dict(namespace="world.text", id=text, text=zh) for _, text, en, zh in disclosures if en
    )
    names = _jsonl(args.names, lambda row: (row["namespace"], row["index"]))
    current = {(r["namespace"], r["index"]) for r in catalog["names"]}
    for index in (24, 48, 63, 99):
        key = ("name.enemy", index)
        target = names[key]["translation"]
        _require(
            key not in current and isinstance(target, str) and 0 < len(target.strip()) <= 128,
            "new enemy name authority",
        )
        catalog["names"].append(dict(namespace=key[0], index=key[1], text=target))
    metadata = len(encoded({k: v for k, v in world.items() if k != "presentation"}))
    metadata_delta = metadata - metadata_before + len(encoded(catalog)) - catalog_before
    image_delta = len(encoded(added_visuals)) + len(encoded(new_rasters))
    _require(
        metadata_delta <= 256 * 1024 and image_delta <= 1024 * 1024,
        "new metadata/image budget exceeded",
    )
    return (
        package,
        catalog,
        scene_bytes,
        dict(newPrograms=len(programs), metadataBytes=metadata_delta, imageBytes=image_delta),
    )


def prepare(args):
    args.base = args.base.resolve(strict=True)
    output = args.output.resolve()
    _require(
        output.is_relative_to(repo_path("local"))
        and not output.exists()
        and not output.is_relative_to(args.base),
        "fresh independent local candidate required",
    )
    package, catalog, scene, report = compose(args)
    catalog_bytes = encoded(catalog)
    _require(len(catalog_bytes) <= 320 * 1024, "catalog output budget exceeded")
    output.mkdir(parents=True)
    for source in args.base.rglob("*"):
        if not source.is_file() or source in (
            args.base / "world.json",
            args.base / "world.zh-CN.json",
        ):
            continue
        relative = source.relative_to(args.base)
        source = relative_file(args.base, relative.as_posix())
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        # The predecessor is retained by another lane; never share a writable file with it.
        shutil.copyfile(source, target)
    target = output / "inputs/battle32"
    target.mkdir()
    for leaf in ("placement.json", "scene.json", "terrain.bin"):
        shutil.copyfile(relative_file(args.encounter, leaf), target / leaf)
    (target / "battle-scenes.json").write_bytes(scene)
    (output / "world.zh-CN.json").write_bytes(catalog_bytes)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    total = sum(p.stat().st_size for p in output.rglob("*") if p.is_file())
    previous = sum(p.stat().st_size for p in args.base.rglob("*") if p.is_file())
    _require(
        total <= 440 * 1024**2 and total - previous <= 8 * 1024**2,
        "candidate/package growth budget exceeded",
    )
    return dict(
        **report,
        candidateBytes=total,
        growthBytes=total - previous,
        worldBytes=(output / "world.json").stat().st_size,
        catalogBytes=len(catalog_bytes),
        sceneBytes=len(scene),
    )


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in (
        "base",
        "upstream",
        "canonical",
        "rom",
        "encounter",
        "scene",
        "catalog",
        "corpus",
        "names",
        "output",
        "asset-root",
    ):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--asset-manifest", required=True)
    print(json.dumps(prepare(parser.parse_args())))


if __name__ == "__main__":
    main()
