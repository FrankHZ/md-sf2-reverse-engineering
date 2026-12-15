"""Prepare the chamber callback and its indexed ending picture from the pinned inputs."""

import base64
import hashlib
import subprocess

from sf2tool.compression import decode_stack_compressed
from sf2tool.paths import repo_path
from sf2tool.remake_battle33_content import encoded
from sf2tool.remake_battle34_content import (
    extend_catalog,
    include_approach_programs,
)
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_ending_content import ending_inputs
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, mount_prepared_audio, relative_file
from sf2tool.remake_promotion_appearances import read_json
from sf2tool.texture_extract import decode_md_4bpp_tile


def indexed_picture(compiler, rom):
    folder = "disasm/code/specialscreens/endkiss/"
    function = folder + "endkissfunctions_0.asm"
    compiler.sources.add(folder + "graphics.asm")
    rows = compiler.source_operations(function, "table_EndingKissPixelFillingData")
    order = [compiler.number(row["operandText"]) for row in rows if row["opcode"] == "dc.b"]
    _require(len(rows) == 64 and sorted(order) == list(range(64)), "kiss fill permutation")

    # Pinned graphics.asm spans: 16 palette words, followed by the Stack tile stream.
    colors = [int.from_bytes(rom[i : i + 2], "big") for i in range(0x1B6DDA, 0x1B6DFA, 2)]
    tiles = decode_stack_compressed(rom[0x1B6DFA:0x1B7C9A], expected_output_bytes=6144).output
    indices = bytearray(128 * 96)
    for tile in range(192):
        pixels = decode_md_4bpp_tile(tiles[tile * 32 : (tile + 1) * 32])
        for y in range(8):
            start = (tile // 16 * 8 + y) * 128 + tile % 16 * 8
            indices[start : start + 8] = pixels[y * 8 : y * 8 + 8]
    return dict(indices=base64.b64encode(indices).decode("ascii"), colors=colors, fillOrder=order)


def prepare_kiss(args):
    base, output, package, pin = ending_inputs(args)
    rom = args.rom.read_bytes()
    _require(hashlib.sha256(rom).hexdigest().upper() == pin["romSha256"], "kiss ROM identity")
    canonical = checked_canonical(args.canonical, args.upstream)
    settings = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    compiler = OriginalPrograms(
        canonical,
        args.upstream,
        settings["controlledEntitySpeed"],
        [20],
        tuple(settings["promotionClasses"]),
    )
    folder = "disasm/data/maps/entries/map20/mapsetups/"
    zone = folder + "s3_zoneevents_543.asm"
    compiler.register_file(zone)
    compiler.register_file(folder + "scripts_2.asm")
    symbol = compiler.compile("Map20_21F_ZoneEvent0")
    body = compiler.programs[symbol]
    world = package["world"]
    (chamber,) = [m for m in world["maps"] if m["id"] == "map-20"]
    (setup,) = [s for s in chamber["setups"] if s["id"] == "ms-map20-flag543"]
    (prior,) = [p for p in world["programs"] if p["id"] == body["id"]]
    marker = dict(program=body["id"], instruction=0)
    _require(
        any(e.get("program") == marker and (e["x"], e["y"]) == (19, 52) for e in setup["events"])
        and prior["instructions"] == [compiler.native(symbol, zone + ":" + symbol)]
        and "endingKiss" not in world["presentation"],
        "expected the chamber kiss frontier",
    )
    prior.update(body)
    added = include_approach_programs(compiler, world, [marker], {"playendingcredits"})
    world["presentation"]["endingKiss"] = indexed_picture(compiler, rom)
    include_sources(package, args.upstream, compiler.sources)
    catalog = encoded(
        extend_catalog(relative_file(base, "world.zh-CN.json"), package, pin, args, [4014], set())
    )

    music = args.library / "music" / "41"
    # Verify the metadata against the registered retail-v1 library revision before its WAV.
    asset_pin = "bae351a75fe36d1675877ef6af36e4b0ba6cc317"
    asset_path = "runtime/retail-v1/music/41/candidate.json"
    pinned = subprocess.check_output(["git", "-C", str(music), "show", f"{asset_pin}:{asset_path}"])
    _require(
        pinned.splitlines() == (music / "candidate.json").read_bytes().splitlines(),
        "Ending music library revision",
    )
    asset = read_json(relative_file(music, "candidate.json"))["asset"]
    _require(
        (asset["cue"], asset["timerB"], asset["runtime"]["loopEnd"]) == ("MUSIC_ENDING", 198, None),
        "expected the finite Ending music",
    )
    previous = copy_candidate(base, output)
    mount_prepared_audio(music, 41, output, world["presentation"])
    receipt = write_candidate(
        output, package, catalog, added, previous, growth_budget=27 * 1024**2
    )
    return dict(battle=43, **receipt, map=20)
