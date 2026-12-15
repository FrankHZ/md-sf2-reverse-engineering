"""Bind ordinary visits to the selected bonus board in an unselected local candidate."""

import argparse
import json
from pathlib import Path

from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded
from sf2tool.remake_battle34_content import (
    extend_catalog,
    fresh_output,
    include_approach_programs,
    mount_field_maps,
)
from sf2tool.remake_battle36_content import open_warps
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_media_selection import debug_environment, read_selection, shared_root
from sf2tool.remake_private_package import include_sources, mount_prepared_audio
from sf2tool.remake_promotion_appearances import read_json


def prepare(upstream, output, *, bridge=False, scene=False, interaction=False):
    scene = scene or interaction
    bridge = bridge or scene
    root = shared_root()
    selected = debug_environment(read_selection(), root)
    world_path = Path(selected["SF2_PRIVATE_EXPLORATION_CONTENT"])
    base = world_path.parent
    output = fresh_output(output, root.resolve(), upstream.resolve())
    canonical = checked_canonical(root / "derived/canonical-map-import.json", upstream)
    package = read_json(world_path)
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    board = maps["map-63"]
    _require(board["battle"]["resetAfterBonus"] and board["setup"] is None
             and not board["entities"] and not board["events"]
             and board["onLoad"] == {"program": "ms-empty", "instruction": 0},
             "expected the selected inert bonus board")

    later = ["Map63_EntityEvent0", "Map63_ZoneEvent0", "Map63_ZoneEvent2", "Map63_ZoneEvent3"]
    if bridge:
        later.remove("Map63_ZoneEvent0")
    if scene:
        later.remove("Map63_ZoneEvent2")
        later.remove("Map63_ZoneEvent3")
        _require("map-64" not in maps, "pipe already mounted")
    if interaction:
        later.remove("Map63_EntityEvent0")
    unavailable = {name.lower().replace("_", "-") for name in later}
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[50, 63, 66], eventMaps=[63], itemEventMaps=[63] if interaction else [],
                     searchMaps=[], unavailablePrograms=later)
    if scene:
        selection["maps"].append(64)
    compiler = map_compiler(canonical, upstream, selection, [63])
    south, field, north = compile_maps(compiler, canonical, selection, {}, only_maps=[50, 63, 66])
    _require(all(open_warps(maps[row["id"]], row, "map-63") == 1 for row in (south, north)),
             "expected one tunnel frontier per entrance")
    _require(all(field[key] == board[key] for key in ("layout", "areas")), "bonus board mismatch")
    alternate, = compile_maps(compiler, canonical, selection, {}, {63: "ms_map63_flag29"}, [63])
    for setup in (field, alternate):
        for event in setup["events"]:
            if event["kind"] == "source-zone" and event["program"]["program"] in unavailable:
                # Preserve the marker and callback for pre-move feedback.
                event["kind"] = "warp-frontier"
                del event["actions"]
            elif not interaction and event["kind"] == "interact" and event["entity"] == "entity-29":
                event["unavailable"] = "This interaction is unavailable."
    field["setups"] = [dict(id="ms-map63-flag29", **{
        key: alternate[key] for key in ("entities", "events", "population", "input", "onLoad")
    })]
    mounted = [field]
    if scene:
        pipe, = compile_maps(compiler, canonical, selection, {}, only_maps=[64])
        _require(pipe["setup"] is None and not pipe["entities"] and not pipe["events"],
                 "expected a void setup for the pipe")
        # csc49 needs ordinary followers, but this scene has no field entry or init.
        del pipe["entryFlags"]
        pipe["onLoad"] = None
        mount_field_maps(root / "media/retail-preparation/v1/retail-v1", canonical, world,
                         [pipe], package["provenance"])
        world["maps"].append(pipe)
        mounted.append(pipe)
    programs = include_approach_programs(compiler, world, mounted, unavailable)
    board.update({key: value for key, value in field.items()
                  if key not in ("battle", "layout", "areas")})
    include_sources(package, upstream, compiler.sources)
    catalog_path = Path(selected["SF2_DISPLAY_CATALOG"])
    if interaction:
        source = root / "sources/localization/v1/full-text"
        inputs = argparse.Namespace(corpus=source / "source.jsonl",
                                    names=source / "names.zh-CN.jsonl")
        pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
                   romSha256=ACCEPTED_ROM_SHA256)
        catalog = encoded(extend_catalog(
            catalog_path, package, pin, inputs, [446, *range(4177, 4184)],
            {("name.ally", 29), ("name.item", 117), ("name.class", 30)}))
    else:
        catalog = catalog_path.read_bytes()
    previous = copy_candidate(base, output)
    if bridge:
        mount_prepared_audio(root / "media/retail-preparation/v1/retail-v1/sfx/78",
                             78, output, world["presentation"])
    return write_candidate(output, package, catalog, programs, previous)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--upstream", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--interaction", action="store_true", help="Include pipe, Talk and Use")
    mode.add_argument("--scene", action="store_true", help="Enable the bridge and both pipe scenes")
    mode.add_argument("--bridge", action="store_true", help="Enable both bridge switches")
    args = parser.parse_args()
    receipt = prepare(**vars(args))
    print(json.dumps(receipt, indent=2))
