"""Prepare unselected epilogue routes on the reviewed village campaign."""

import argparse
import json
from pathlib import Path

from sf2tool.remake_battle34_content import fresh_output
from sf2tool.remake_battle36_content import open_warps
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_localization import _require
from sf2tool.remake_media_selection import shared_root
from sf2tool.remake_private_package import relative_file
from sf2tool.remake_promotion_appearances import read_json
from sf2tool.remake_windows_package import MOD, WORLD, read_pins, verify_review


def castle_return(world):
    # All town setups share Map03s6_WarpEvents. Reuse the admitted original
    # row, including its wildcard X, without copying the other town exits.
    town, = (m for m in world["maps"] if m["id"] == "map-3")
    ending, = (s for s in town["setups"] if s["id"] == "ms-map3-flag543")
    field = dict(id=town["id"], events=ending["events"])
    _require(open_warps(field, town, "map-19") == 1, "expected one castle entrance")
    stub, = (p for p in world["programs"] if p["id"] == "map-3-warp-0")
    world["programs"].remove(stub)


def prepare(output):
    root = shared_root()
    output = fresh_output(output, root.resolve())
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
    castle_return(package["world"])
    previous = copy_candidate(source.parent, output)
    return write_candidate(output, package, catalog.read_bytes(), [], previous)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, required=True)
    print(json.dumps(prepare(**vars(parser.parse_args())), indent=2))
