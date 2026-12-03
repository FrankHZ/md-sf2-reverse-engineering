"""Bind Battle34 close-up or independent battlefield presentation from prepared resources."""

import argparse
import json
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
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import relative_file
from sf2tool.remake_promotion_appearances import installed_png, mount_walking, read_json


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


def prepare_battlefield(args):
    """Mount only the selected Battle34 crop and referenced walking resources."""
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
    _require(transport["battle"] == dict(id=34, code="VERSUS_CAMEELA") and crop["id"] == 55
             and transport["provenance"]["commit"] == pin["commit"]
             and start["formatVersion"] == 1 and start["battle"] == 34 and start["allies"],
             "selected Battle34 start and Map55 crop")
    _require(0 < scene_path.stat().st_size <= 8 * 1024**2, "selected scene reader budget")
    scenes = read_json(scene_path)
    _require(scenes["version"] == 1 and scenes["encounter"] == "battle-34",
             "selected Battle34 scene content")
    field = scenes["fieldDeath"]
    ally_sprites = {row["character"]: row["sprite"] for row in field["allies"]}
    sprites = ({ally_sprites[row["id"]] for row in start["allies"]}
               | {row["sprite"] for row in field["enemies"]}
               | {row["sprite"] for row in field.get("neutrals", [])})

    source = next(row for row in canonical["maps"] if row["id"] == 55)
    refs = source["references"]
    resources = canonical["resources"]
    layout = next(row for row in resources["layouts"] if row["id"] == refs["layout"])
    blocks = next(row["blocks"] for row in resources["blocksets"] if row["id"] == refs["blockset"])
    areas = next(
        row["records"] for row in resources["areaTables"] if row["id"] == refs["areaTable"]
    )
    prepared = next(row for row in prepared_family(library, "maps", pin)["maps"] if row["id"] == 55)
    maps = library / "maps"
    words = layout["words"]
    _require(layout["width"] == layout["height"] == 64 and len(words) == 4096
             and (prepared["layout"], prepared["blocks"]) ==
             (refs["layout"] + ".json", refs["blockset"] + ".json")
             and prepared["areas"] == areas
             and read_json(relative_file(maps, prepared["layout"])) == words
             and read_json(relative_file(maps, prepared["blocks"])) == blocks,
             "prepared Map55 layout, areas and blocks differ from canonical input")
    geometry = [project_area(area) for area in areas]
    _require(any(area["minX"] <= crop["x"] <= crop["x"] + crop["width"] - 1 <= area["maxX"]
                 and area["minY"] <= crop["y"] <= crop["y"] + crop["height"] - 1 <= area["maxY"]
                 for area in geometry), "source battle crop outside Map55 area")

    map_row = dict(
        id="map-55", layout=[words[i : i + 64] for i in range(0, len(words), 64)], areas=geometry
    )
    document = dict(version=1, encounter="battle-34", map=map_row, presentation=dict(
        maps=[dict(
            map=map_row["id"], atlas=installed_png(maps, prepared["atlas"]), scale=1, blocks=blocks
        )],
        sprites=[], portraits=[],
    ))
    walking = prepared_family(library, "walking", pin)["sprites"]
    mount_walking(library / "walking", document, walking, sorted(sprites))
    portraits = {walking[sprite]["portrait"] for sprite in sprites} - {None}
    for portrait in prepared_family(library, "portraits", pin):
        if portrait["portrait"] in portraits:
            document["presentation"]["portraits"].append(
                dict(portrait, raster=installed_png(library / "portraits", portrait["raster"])))
    _require({row["portrait"] for row in document["presentation"]["portraits"]} == portraits,
             "prepared walking portrait is unavailable")

    data = encoded(document)
    _require(len(data) <= 2 * 1024**2, "Battle34 battlefield reader budget exceeded")
    output.mkdir(parents=True)
    (output / "battlefield.json").write_bytes(data)
    return dict(battle=34, map=55, battlefieldBytes=len(data), walking=sorted(sprites),
                portraits=sorted(portraits), source=pin)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "encounter", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--donor", type=Path, help="admitted Battle33 scene used to mount Battle34")
    mode.add_argument(
        "--battle-scenes", type=Path, help="existing Battle34 scene for battlefield preparation"
    )
    parser.add_argument("--canonical", type=Path)
    parser.add_argument("--controlled-start", type=Path)
    args = parser.parse_args()
    if args.battle_scenes:
        if not args.canonical or not args.controlled_start:
            parser.error("--battle-scenes requires --canonical and --controlled-start")
        result = prepare_battlefield(args)
    else:
        if args.canonical or args.controlled_start:
            parser.error("--canonical and --controlled-start require --battle-scenes")
        result = prepare(args)
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
