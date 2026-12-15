"""Prepare the returning ending credits service from the retained bedside world."""

import base64
import hashlib
import struct

from sf2tool.compression import decode_stack_compressed
from sf2tool.paths import repo_path
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_ending_content import ending_inputs
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json
from sf2tool.texture_extract import decode_md_4bpp_tile


def font_indices(rom):
    tiles = decode_stack_compressed(rom[0x1EF5E6:0x1EFE32], expected_output_bytes=8192).output
    ink = bytearray(4096)
    shadow = bytearray(4096)
    words = struct.Struct(">I")
    for i in range(512):
        (packed,) = words.unpack_from(tiles, 0x400 + i * 4)
        words.pack_into(ink, i * 8, ((packed & 0x22222222) ^ 0x22222222) >> 1)
    for glyph in range(64):
        for row in range(1, 15, 2):
            offset = (glyph * 16 + row) * 4
            words.pack_into(
                ink,
                offset,
                words.unpack_from(ink, offset - 4)[0] & words.unpack_from(ink, offset + 4)[0],
            )
    # Both MULU.W instructions truncate their input to a word, then write a long.
    for offset in range(0, 4092, 4):
        (value,) = words.unpack_from(ink, offset)
        words.pack_into(shadow, offset + 4, ((value >> 4) & 0xFFFF) * 2)
    for offset in range(0, 4092, 4):
        (value,) = words.unpack_from(ink, offset)
        (shade,) = words.unpack_from(shadow, offset)
        words.pack_into(ink, offset, value | (shade & ~((value & 0x1111) * 15)))
    return b"".join(bytes(decode_md_4bpp_tile(ink[i : i + 32])) for i in range(0, 4096, 32))


def prepare_credits(args):
    base, output, package, pin = ending_inputs(args)
    rom = args.rom.read_bytes()
    _require(hashlib.sha256(rom).hexdigest().upper() == pin["romSha256"], "credits ROM identity")
    settings = read_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    compiler = OriginalPrograms(
        checked_canonical(args.canonical, args.upstream),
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
    suffix = [
        (r["opcode"], r["operandText"]) for r in compiler.source_operations(zone, symbol)[-4:]
    ]
    _require(
        suffix
        == [
            ("jsr", "PlayEndingCredits"),
            ("moveq", "#-1,d0"),
            ("jsr", "PlayIntroOrEndCutscene"),
            ("jmp", "(WitchEnd).w"),
        ],
        "credits caller",
    )
    world = package["world"]
    existing = {p["id"]: p for p in world["programs"]}
    caller = existing[compiler.programs[symbol]["id"]]
    credits = existing["playendingcredits"]
    _require(
        caller == compiler.programs[symbol]
        and credits == compiler.programs["PlayEndingCredits"]
        and caller["instructions"][-1]
        == dict(op="call", target=dict(program=credits["id"], instruction=0))
        and "endingKiss" in world["presentation"]
        and "endingCredits" not in world["presentation"],
        "expected the retained kiss caller and credits frontier",
    )
    routine = "disasm/code/common/scripting/endcredits.asm"
    finale = "disasm/data/scripting/map/cs_introendroutine.asm"
    receiver = finale + ":PlayIntroOrEndCutscene"
    frontier = dict(
        id="playintroorendcutscene-end",
        source=receiver,
        entitiesRunning=False,
        instructions=[compiler.native("PlayIntroOrEndCutscene(-1)", receiver)],
    )
    _require(
        frontier["id"] not in existing
        and compiler.source_operations(finale, "PlayIntroOrEndCutscene"),
        "expected the finale entry",
    )
    credits.update(
        source=routine + ":PlayEndingCredits",
        entitiesRunning=False,
        instructions=[dict(op="play-ending-credits"), dict(op="end")],
    )
    caller["instructions"].append(
        dict(op="call", target=dict(program=frontier["id"], instruction=0))
    )
    world["programs"].append(frontier)
    selectors = [
        ("HERO", "BOWIE"),
        ("PHNX", "PETER"),
        ("WFBR", "GERHALT"),
        ("NINJ", "SLADE"),
        ("MNST", "KIWI"),
    ]
    world["presentation"]["endingCredits"] = dict(
        staff=base64.b64encode(rom[0x4201E:0x425E7]).decode("ascii"),
        fontIndices=base64.b64encode(font_indices(rom)).decode("ascii"),
        fontColors=list(struct.unpack_from(">16H", rom, 0x309E)),
        memberPortraits=list(range(compiler.number("COMBATANT_ALLIES_NUMBER"))),
        classPortraits=[
            dict(
                classId=compiler.number("CLASS_" + name),
                portrait=compiler.number("PORTRAIT_" + ally + "_PROMO"),
            )
            for name, ally in selectors
        ],
    )
    compiler.sources.update(
        {
            routine,
            "disasm/data/scripting/gamestaff.asm",
            "disasm/code/common/menus/getallyportrait.asm",
            "disasm/code/common/tech/incbins/s17_incbins_basetiles.asm",
        }
    )
    include_sources(package, args.upstream, compiler.sources)
    catalog = relative_file(base, "world.zh-CN.json").read_bytes()
    receipt = write_candidate(
        output, package, catalog, [frontier], copy_candidate(base, output), growth_budget=32 * 1024
    )
    return dict(battle=43, **receipt, map=20)
