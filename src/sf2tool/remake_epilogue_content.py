"""Prepare unselected epilogue routes on the reviewed village campaign."""

import argparse
import json
from pathlib import Path

from sf2tool.paths import repo_path
from sf2tool.remake_battle34_content import fresh_output, include_approach_programs
from sf2tool.remake_battle36_content import open_warps
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _require
from sf2tool.remake_media_selection import shared_root
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json
from sf2tool.remake_windows_package import MOD, WORLD, read_pins, verify_review


def open_ending_exit(world, origin, destination, index):
    # Reuse the admitted original row from the shared warp table only for F543.
    field, = (m for m in world["maps"] if m["id"] == f"map-{origin}")
    ending, = (s for s in field["setups"] if s["id"] == f"ms-map{origin}-flag543")
    visit = dict(id=field["id"], events=ending["events"])
    _require(open_warps(visit, field, f"map-{destination}") == 1, "expected one ending exit")
    stub, = (p for p in world["programs"] if p["id"] == f"map-{origin}-warp-{index}")
    world["programs"].remove(stub)


def west_tower(package, canonical, upstream):
    world = package["world"]
    tower, = (m for m in world["maps"] if m["id"] == "map-21")
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[20, 21, 40], eventMaps=[21], itemEventMaps=[], searchMaps=[21])
    compiler = OriginalPrograms(canonical, upstream, selection["controlledEntitySpeed"],
                                selection["maps"], tuple(selection["promotionClasses"]))
    folder = "disasm/data/maps/entries/map21/mapsetups/"
    for name in ("s2_entityevents_543.asm", "s3_zoneevents_543.asm", "s6_initfunction_543.asm"):
        compiler.register_file(folder + name)
    source, = compile_maps(compiler, canonical, selection, {}, only_maps=[21],
                           selected_setups={21: "ms_map21_flag543"})
    setup_id = "ms-map21-flag543"
    _require(all(source[k] == tower[k] for k in
                 ("layout", "layoutEvents", "entryFlags", "areas", "setup"))
             and source["events"][:2] == tower["events"][:2]
             and all(s["id"] != setup_id for s in tower["setups"]),
             "expected shared west tower layout and exits without F543")
    body = {k: source[k] for k in ("entities", "onLoad", "input", "events", "search")}
    setup = dict(id=setup_id, population=tower["population"], **body)
    tower["setups"].append(setup)
    added = include_approach_programs(compiler, world, [setup], set())
    compiler.sources.update({folder + "pointertable_543.asm", folder + "s5_itemevents_543.asm",
                             "disasm/data/maps/entries/map21/6-warp-events.asm"})
    include_sources(package, upstream, compiler.sources)
    return added


def prepare(output, upstream):
    root = shared_root()
    output = fresh_output(output, root.resolve(), upstream.resolve())
    media = root / "media"
    base = "campaign-ending-village-original-v1"
    source = relative_file(media, f"gameplay/{base}/world.json")
    catalog = relative_file(
        media, "display-catalog/campaign-zh-cn-ending-village-v1/world.zh-CN.json"
    )
    pins = read_pins(read_json(relative_file(media, f"reviews/{base}/pins.json")))
    script = relative_file(media, "mods/continuous-voyage-2/continuous-voyage-2.json")
    verify_review({WORLD: source, MOD: script}, pins)
    package = read_json(source)
    canonical = checked_canonical(root / "derived/canonical-map-import.json", upstream)
    open_ending_exit(package["world"], 3, 19, 0)
    open_ending_exit(package["world"], 20, 21, 3)
    added = west_tower(package, canonical, upstream)
    previous = copy_candidate(source.parent, output)
    return write_candidate(output, package, catalog.read_bytes(), added, previous)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--upstream", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    print(json.dumps(prepare(**vars(parser.parse_args())), indent=2))
