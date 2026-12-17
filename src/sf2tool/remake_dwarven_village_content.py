"""Open the Dry Stone crossing and Village29 in an unselected campaign candidate."""

import argparse
import json
from pathlib import Path

from sf2tool.paths import repo_path
from sf2tool.remake_battle33_content import encoded, prepared_family
from sf2tool.remake_battle34_content import (
    extend_catalog,
    fresh_output,
    include_approach_programs,
    mount_field_maps,
)
from sf2tool.remake_battle36_content import dry_stone_frontier, open_warps
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_hd_actors import encode
from sf2tool.remake_localization import _require, _world_row
from sf2tool.remake_map3_hd import block_images
from sf2tool.remake_media_selection import debug_environment, shared_root, village_predecessor
from sf2tool.remake_pre_voyage_terrain import phase_blocks
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json
from sf2tool.texture_extract import md_palette_color, palette_index_rgba


def village_animation(library, visual, pin):
    prepared = prepared_family(library, "maps", pin)
    row = next(m for m in prepared["maps"] if m["id"] == 29)
    animation = row["animations"]
    _require(row["palette"] == 3 and row["tilesets"] == [0, 89, 48, 255, 65]
             and animation["tileset"] == 77 and animation["cachedTileCount"] == 64
             and [(r["replacementStartTile"], r["tileCount"], r["targetStartTile"], r["counter"])
                  for r in animation["entries"]] == [(0, 32, 768, 20), (32, 32, 768, 20)],
             "unexpected Village29 terrain or animation")
    stream = relative_file(library / "maps", "tileset-77.4bpp").read_bytes()
    _require(len(stream) == 4096, "animation cache length")
    palette = [md_palette_color(word) for word in prepared["palettes"]["3"]]
    palette[0] = (0, 0, 0)
    colors = [bytes(palette_index_rgba(palette, i)) for i in range(16)]
    originals = list(block_images(visual))
    phases = []
    for entry in animation["entries"]:
        pieces, changed = phase_blocks(originals, visual["blocks"], entry, stream, colors)
        phases.append(dict(source=entry["replacementStartTile"], ticks=entry["counter"],
                           contexts=[], blocks=[
                               dict(block=i, original=encode(pieces[i]),
                                    hd=encode(pieces[i].resize((96, 96), resample=0)))
                               for i in sorted(changed)]))
    visual["tileAnimation"] = dict(target=768, count=32, capacity=64, phases=phases)


def village_routes(world, canonical, upstream, smithing):
    maps = {row["id"]: row for row in world["maps"]}
    _require("map-29" not in maps, "village already mounted")
    road = maps["map-77"]
    selection = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    selection.update(maps=[29, 77], eventMaps=[29, 77], itemEventMaps=[77],
                     searchMaps=[29], churchSavepointMaps=[29],
                     unavailablePrograms=[] if smithing else ["Map29_EntityEvent0"])
    compiler = map_compiler(canonical, upstream, selection, selection["eventMaps"])
    village, west = compile_maps(compiler, canonical, selection, {})
    smith, = (e for e in village["events"] if e.get("entity") == "entity-128")
    _require(smith["program"]["program"] == "map29-entityevent0", "expected smith callback")
    if smithing:
        instructions = compiler.programs["Map29_EntityEvent0"]["instructions"]
        _require([op["op"] for op in instructions] == ["smith", "end"], "expected smith tail")
    else:
        smith["unavailable"] = "This interaction is unavailable."

    stone, = (e for e in west["events"] if e["kind"] == "use-item")
    previous = dry_stone_frontier(compiler, canonical)
    _require(road["events"].count(previous) == 1 and stone["requiredFlag"] is None,
             "expected unguarded Dry Stone frontier")
    road["events"][road["events"].index(previous)] = stone
    _require(open_warps(road, west, "map-29") == 1, "expected one village entrance")
    # Retire only the two displaced native stubs. Keep every other road route intact.
    for name, source in (("map-77-warp-0", "Map77s6_WarpEvents[0]"),
                         ("map-77-dry-stone", compiler.programs["map-77-dry-stone"]["source"])):
        world["programs"].remove(dict(id=name, source=source,
                                      instructions=[compiler.native(name, source)]))
    later = set() if smithing else {"map29-entityevent0"}
    programs = include_approach_programs(compiler, world, [village, stone], later)
    world["maps"].append(village)
    return compiler, village, programs


def smith_catalog(world, inputs, service):
    # This price is a source constant. Bind the single numeric operand in both languages
    # before ordinary text admission, without enabling arbitrary dialogue number tokens.
    price = str(service["price"])
    original, = (row for row in world["texts"] if row["id"] == 202)
    with inputs.corpus.open(encoding="utf-8") as stream:
        row = next(r for r in map(json.loads, stream) if r["id"] == 202)
    _require(row["source"] == original["text"] and price == "5000", "smith price source")
    for field in ("source", "translation"):
        _require(row[field].count("{#}") == 1, "expected one smith price operand")
        row[field] = row[field].replace("{#}", price)
    original["text"] = row["source"]
    return _world_row({202: row}, 202)


def prepare(upstream, output, smithing=False):
    root = shared_root()
    selected = debug_environment(village_predecessor(), root)
    base = Path(selected["SF2_PRIVATE_EXPLORATION_CONTENT"])
    output = fresh_output(output, root.resolve(), upstream.resolve())
    canonical = checked_canonical(root / "derived/canonical-map-import.json", upstream)
    package = read_json(base)
    world = package["world"]
    compiler, village, programs = village_routes(world, canonical, upstream, smithing)
    library = root / "media/retail-preparation/v1/retail-v1"
    pin = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    mount_field_maps(library, canonical, world, [village], pin)
    village_animation(library, world["presentation"]["maps"][-1], pin)
    compiler.sources.add("disasm/data/maps/entries/map29/9-animations.asm")
    include_sources(package, upstream, compiler.sources)
    source = root / "sources/localization/v1/full-text"
    inputs = argparse.Namespace(corpus=source / "source.jsonl", names=source / "names.zh-CN.jsonl")
    texts = [421, 422, 427, 4175, *range(2125, 2132)]
    items = {6, 23, 101, 115}
    if smithing:
        service = compiler.programs["Map29_EntityEvent0"]["instructions"][0]
        items.add(service["material"])
        items.update(choice["item"] for row in service["weapons"] for choice in row)
        texts.extend([166, 167, *range(173, 177), *range(194, 202), *range(203, 213)])
    catalog = extend_catalog(Path(selected["SF2_DISPLAY_CATALOG"]), package, pin, inputs,
                             texts, {("name.item", item) for item in items})
    if smithing:
        catalog["texts"].append(smith_catalog(world, inputs, service))
    previous = copy_candidate(base.parent, output)
    return write_candidate(output, package, encoded(catalog), programs, previous)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--upstream", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--smithing", action="store_true", help="Enable the smith service")
    print(json.dumps(prepare(**vars(parser.parse_args())), indent=2))
