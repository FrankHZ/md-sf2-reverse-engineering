"""Compose the untimed optional trial into an isolated selected gameplay package."""

from __future__ import annotations

import argparse
import copy
import json
import shutil
from pathlib import Path

from sf2tool.paths import repo_path
from sf2tool.remake_exploration_battles import compile_routes, prepare_encounter
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_visuals import prepare_visuals
from sf2tool.remake_hd_actors import strip
from sf2tool.remake_map3_hd import NEAREST, decode
from sf2tool.remake_map3_ramp import load_filter
from sf2tool.remake_private_package import include_sources, relative_file


def location(program, instruction=0):
    return {"program": program, "instruction": instruction}


def untimed_programs():
    """Authored non-scoring variation using the ordinary program vocabulary."""

    def text(identity):
        return {
            "op": "show-text", "mode": "single", "speaker": None, "text": identity,
            "explicitWindows": True, "waitForAcknowledgement": False,
        }

    def program(identity, instructions):
        return {
            "id": identity,
            "source": "authored/untimed-fairy-woods",
            "entitiesRunning": False,
            "instructions": instructions,
        }

    leave = {"op": "queue-warp", "map": "map-23", "position": {"x": 30, "y": 24}, "facing": 2}
    return [
        program(
            "fairy-woods-invitation",
            [
                {
                    "op": "branch-flag",
                    "flag": 544,
                    "whenSet": True,
                    "target": location("fairy-woods-result"),
                },
                text(60000),
                text(60001),
                {"op": "prompt-yes-no", "noTarget": location("fairy-woods-decline")},
                {"op": "close-text"},
                {"op": "set-flag", "flag": 444, "value": True},
                {"op": "queue-warp", "map": "map-24", "position": {"x": 1, "y": 24}, "facing": 2},
                {"op": "end"},
            ],
        ),
        program("fairy-woods-decline", [text(60002), {"op": "close-text"}, leave, {"op": "end"}]),
        program(
            "fairy-woods-result",
            [
                text(60003),
                {"op": "close-text"},
                {"op": "set-flag", "flag": 544, "value": False},
                leave,
                {"op": "end"},
            ],
        ),
    ]


TEXTS = {
    60000: "Welcome to the fairy woods!{N}This challenge is untimed.{W2}",
    60001: "Are you ready?",
    60002: "Come back whenever you are ready.{W1}",
    60003: "You completed the challenge!{N}Come back again!{W1}",
}
CHINESE_TEXTS = {
    60000: "欢迎来到妖精森林！{N}这次挑战不计时。{W2}",
    60001: "准备好了吗？",
    60002: "准备好了随时再来吧。{W1}",
    60003: "你完成了挑战！{N}欢迎再次挑战！{W1}",
}


def mount(base, upstream, canonical_path, rom_path, output, assets, graphics, scene, catalog):
    base = base.resolve(strict=True)
    output = output.resolve()
    scratch = repo_path("local").resolve()
    if (
        output == scratch
        or not output.is_relative_to(scratch)
        or output.exists()
        or output.is_relative_to(base)
    ):
        raise ValueError("trial candidate requires a fresh separate checkout-local directory")
    package = json.loads(relative_file(base, "world.json").read_bytes())
    canonical = checked_canonical(canonical_path, upstream)
    if any(
        package["provenance"][key] != value
        for key, value in {
            "commit": canonical["upstream"]["commit"],
            "romSha256": canonical["romSha256"],
        }.items()
    ):
        raise ValueError("selected package and canonical identities differ")
    world = package["world"]
    if any(row["id"] == "map-24" for row in world["maps"]):
        raise ValueError("trial is already mounted")
    selection = json.loads(repo_path("remake/content/private/pre-voyage-opening.json").read_bytes())
    for key in ("maps", "eventMaps"):
        selection[key] = [*selection[key], 24]
    selection.update(
        battles=[44],
        unavailableBattles=[],
        outcomeBattles=[44],
        paidRetreatBattles=[44],
        outcomeEgressMap=23,
    )
    compiler = map_compiler(canonical, upstream, selection, [24])
    for source in selection["additionalProgramSources"]:
        compiler.register_file("disasm/" + source["path"])
    routes = compile_routes(compiler, selection, upstream)
    addition = compile_maps(compiler, canonical, selection, routes, only_maps=[24])[0]
    addition["onLoad"] = location("fairy-woods-invitation")
    maps = {row["id"]: row for row in canonical["maps"]}
    if any(maps[23][key] != maps[24][key] for key in ("palette", "tilesets")) or (
        maps[23]["references"]["blockset"] != maps[24]["references"]["blockset"]
    ):
        raise ValueError("trial map atlas donor differs")
    village = next(row for row in world["maps"] if row["id"] == "map-23")
    addition["basePalette"] = copy.deepcopy(village["basePalette"])
    visual = copy.deepcopy(
        next(row for row in world["presentation"]["maps"] if row["map"] == "map-23")
    )
    visual["map"] = "map-24"
    area = next(
        row
        for row in canonical["resources"]["areaTables"]
        if row["id"] == maps[24]["references"]["areaTable"]
    )
    visual["music"] = [
        {"field": row["defaultMusic"], "battle": row["defaultMusic"]} for row in area["records"]
    ]
    world["presentation"]["maps"].append(visual)
    world["maps"].append(addition)
    incoming = compile_maps(
        compiler, canonical, {**selection, "eventMaps": [], "searchMaps": []}, {}, only_maps=[23]
    )[0]
    (warp,) = (row for row in incoming["events"] if row.get("map") == "map-24")
    for setup in (village, *village.get("setups", [])):
        (index,) = (
            i
            for i, row in enumerate(setup["events"])
            if row["kind"] == "warp-frontier" and (row["x"], row["y"]) == (warp["x"], warp["y"])
        )
        setup["events"][index] = copy.deepcopy(warp)
    existing = {row["id"]: row for row in world["programs"]}
    compiled = {row["id"]: row for row in compiler.programs.values()}
    pending = set()

    def references(value):
        if isinstance(value, dict):
            if isinstance(value.get("program"), str):
                pending.add(value["program"])
            for child in value.values():
                references(child)
        elif isinstance(value, list):
            for child in value:
                references(child)

    for program in untimed_programs():
        if program["id"] in existing:
            raise ValueError("trial program identity already exists")
        compiled[program["id"]] = program
    references(addition)
    visited = set()
    while pending:
        identity = pending.pop()
        if identity in visited:
            continue
        visited.add(identity)
        program = existing.get(identity) or compiled[identity]
        if identity not in existing and any(
            op["op"] == "native-call" for op in program["instructions"]
        ):
            raise ValueError("trial callback needs implementation: " + identity)
        references(program["instructions"])
    world["programs"].extend(compiled[key] for key in sorted(visited - existing.keys()))
    if set(TEXTS) & {row["id"] for row in world["texts"]}:
        raise ValueError("authored trial text identity already exists")
    world["texts"].extend({"id": key, "text": value} for key, value in TEXTS.items())
    visuals = prepare_visuals(
        compiler,
        canonical,
        [],
        rom_path,
        assets,
        selection["presentationManifestSha256"],
        {},
        battles=(44,),
        audio_cues=("MUSIC_JOIN",),
    )
    finish_visuals(world, visuals, graphics)
    include_sources(package, upstream, compiler.sources)
    files = [
        relative_file(base, path.relative_to(base).as_posix())
        for path in base.rglob("*")
        if path.is_file()
    ]
    if sum(path.stat().st_size for path in files) > 400 * 1024 * 1024:
        raise ValueError("selected gameplay exceeds the measured copy budget")
    shutil.copytree(base, output)
    pins = prepare_encounter(upstream, rom_path.read_bytes(), 44, output / "inputs/battle44")
    encounter = {
        key: value
        for key, value in package["encounters"][-1].items()
        if key in ("static", "enemies", "gold")
    }
    encounter.update(
        {
            key: f"inputs/battle44/{leaf}"
            for key, leaf in (
                ("placement", "placement.json"),
                ("scene", "scene.json"),
                ("terrain", "terrain.bin"),
            )
        }
    )
    encounter["battleScenes"] = "inputs/battle44/battle-scenes.json"
    compose_scene(base, scene, output / encounter["battleScenes"])
    package["encounters"].append(encounter)
    (output / "world.json").write_text(
        json.dumps(package, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
    )
    compose_catalog(catalog, output / "fairy-woods-zh-CN.json")
    return {"encounter": 44, "map": 24, "pins": pins}


def compose_catalog(source, output):
    catalog = json.loads(source.read_bytes())
    if set(CHINESE_TEXTS) & {row["id"] for row in catalog["texts"]}:
        raise ValueError("trial translation identity already exists")
    catalog["texts"].extend(
        {"namespace": "world.text", "id": key, "text": value}
        for key, value in CHINESE_TEXTS.items()
    )
    output.write_text(json.dumps(catalog, ensure_ascii=False) + "\n", encoding="utf-8")


def finish_visuals(world, visuals, graphics):
    existing = {row["sprite"] for row in world["presentation"]["sprites"]}
    missing = [row for row in visuals["sprites"] if row["sprite"] not in existing]
    _, scale = load_filter(graphics)
    for row in missing:
        row["hdDirections"] = [strip(direction, scale) for direction in row["directions"]]
    world["presentation"]["sprites"].extend(missing)
    portraits = {row["portrait"] for row in world["presentation"]["portraits"]}
    needed = {row["portrait"] for row in missing} - portraits - {None}
    if needed:
        raise ValueError("trial introduces an unbound portrait")


def compose_scene(base, scene_path, output):
    scene = json.loads(scene_path.read_bytes())
    donor = json.loads(relative_file(base, "inputs/battle26/battle-scenes.json").read_bytes())
    if (
        scene["encounter"] != "battle-44"
        or donor["encounter"] != "battle-26"
        or "fieldDeath" not in scene
    ):
        raise ValueError("trial scene requires prepared field death and the selected donor")
    scene["actors"] = [row for row in donor["actors"] if row["side"] == "ally"] + [
        row for row in scene["actors"] if row["side"] == "enemy"
    ]
    # Discard the raw producer's ally/weapon banks together with its ally rows.
    # Current party visuals include accepted native sizing and equipment corrections.
    scene["rasters"] = {
        key: value
        for key, value in scene["rasters"].items()
        if not key.startswith(("ally", "weapon"))
    }
    # Party bodies, equipment, menus and learned spells travel with the party.
    # The encounter owns enemy bodies, backgrounds, ground and field-death frames.
    shared = {
        key: value
        for key, value in donor["rasters"].items()
        if not key.startswith(("enemy", "background", "ground", "field-death-"))
    }
    for key in shared.keys() & scene["rasters"].keys():
        if shared[key] != scene["rasters"][key]:
            original = decode(shared[key])
            generated = decode(scene["rasters"][key])
            if original.resize(generated.size, NEAREST).tobytes() != generated.tobytes():
                raise ValueError("trial raster conflicts with selected shared resource: " + key)
    scene["rasters"].update(shared)
    scene["hdRasters"] = {key: value for key, value in donor["hdRasters"].items() if key in shared}
    scene["healing"] = donor["healing"]
    scene["texts"] = {**donor["texts"], **scene["texts"]}
    encoded = (json.dumps(scene, ensure_ascii=False, separators=(",", ":")) + "\n").encode("utf-8")
    if len(encoded) > 8 * 1024 * 1024:
        raise ValueError("trial scene exceeds consumer admission size")
    output.write_bytes(encoded)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in (
        "base", "upstream", "canonical", "rom", "output", "assets", "graphics", "scene", "catalog"
    ):
        parser.add_argument("--" + name, type=Path, required=True)
    args = parser.parse_args()
    print(
        json.dumps(
            mount(
                args.base,
                args.upstream,
                args.canonical,
                args.rom,
                args.output,
                args.assets,
                args.graphics,
                args.scene,
                args.catalog,
            )
        )
    )


if __name__ == "__main__":
    main()
