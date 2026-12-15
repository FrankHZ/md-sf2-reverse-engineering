"""Admit the two tail-jumped ending programs and their indexed special screens."""

import base64
import hashlib

from sf2tool.compression import decode_stack_compressed
from sf2tool.paths import repo_path
from sf2tool.remake_battle33_content import encoded
from sf2tool.remake_battle34_content import extend_catalog
from sf2tool.remake_candidate import copy_candidate, write_candidate
from sf2tool.remake_ending_content import ending_inputs
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_scene import sound_operation
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import include_sources, relative_file
from sf2tool.remake_promotion_appearances import read_json


def material(library, rom, pin):
    ui = library / "ui"
    index = read_json(relative_file(ui, "index.json"))
    _require(
        (index["rom"], index["upstream"]) == (pin["romSha256"], pin["commit"]),
        "ending UI index identity",
    )
    records = {row["file"]: row for row in index["records"]}
    fixtures = repo_path("tests/fixtures/h2")
    packed = read_json(fixtures / "special-screen-graphics-decode-v1.json")["table"]
    spans = read_json(fixtures / "special-screen-presentation-static-v1.json")
    lengths = {row["symbol"]: row["byteCount"] for row in spans["resourceFacts"]}
    components = {}
    for key, symbol, size, count in (
        ("old", "Witch", 6460, 13568),
        ("restored", "EndingWitch", 4176, 7808),
        ("jewels", "EndingJewels", 888, 1856),
    ):
        tiles = "tiles_" + symbol
        file = tiles + ".4bpp"
        pool = relative_file(ui, file).read_bytes()
        offset = packed[tiles]
        _require(
            records[file]["sizeBytes"] == count == len(pool)
            and records[file]["symbol"] == tiles
            and decode_stack_compressed(
                rom[offset : offset + size], expected_output_bytes=count
            ).output
            == pool,
            "ending tile pool mismatch: " + symbol,
        )
        members = {"tiles": pool}
        for kind in ("layout", "palette"):
            name = kind + "_" + symbol
            start = spans["table"][name]
            members[kind] = rom[start : start + lengths[name]]
        components[key] = {k: base64.b64encode(v).decode("ascii") for k, v in members.items()}
    return components


def prepare_witch(args):
    base, output, package, pin = ending_inputs(args)
    checked_canonical(args.canonical, args.upstream)
    rom = args.rom.read_bytes()
    _require(hashlib.sha256(rom).hexdigest().upper() == pin["romSha256"], "ending ROM identity")
    world = package["world"]
    programs = {p["id"]: p for p in world["programs"]}
    entry = programs["witchend"]
    folder = "disasm/code/specialscreens/witchend/"
    old, end = folder + "witchendinit.asm", folder + "witchend.asm"
    zone = programs["map20-21f-zoneevent0"]
    area = "disasm/data/battles/global/battlemapcoords.asm"
    sources = [old, end, area, "disasm/code/specialscreens/witch/witchfunctions.asm"]

    def body(file):
        return [
            " ".join(line.partition(";")[0].split())
            for line in relative_file(args.upstream, file).read_text(encoding="utf-8").splitlines()
        ]

    row = list(rom[0x7A36:0x7A3D])
    _require(
        row == [63, 0, 12, 32, 36, 255, 255]
        and next(line for line in body(area) if line.startswith("battleMapCoordinates "))
        == "battleMapCoordinates " + ", ".join(map(str, row)),
        "bonus row binding",
    )
    _require(
        entry["source"] == old + ":WitchEnd"
        and entry["instructions"]
        == [dict(op="native-call", symbol="WitchEnd", source=entry["source"])]
        and zone["instructions"][-1]
        == dict(op="jump", target=dict(program="witchend", instruction=0))
        and "endgame" not in programs
        and {"WitchEnd:", "txt 238", "jmp j_EndGame"} <= set(body(old))
        and {"EndGame:", "txt 239", "txt 465", "jsr (CheckBattle).w"} <= set(body(end)),
        "ending caller or source mismatch",
    )
    visuals = world["presentation"]
    _require(
        {(17, 201), (70, 203), (72, 203)}
        <= {(a["command"], a["timerB"]) for a in visuals["audio"]},
        "ending music/speech binding",
    )
    visuals["endingWitch"] = material(args.library, rom, pin)

    def text(i):
        return dict(op="show-text", mode="single", speaker=None, explicitWindows=True, text=i)

    close = dict(op="close-text")
    entry["instructions"] = [
        dict(op="enter-farewell"),
        text(238),
        close,
        dict(op="leave-old-witch"),
        dict(op="jump", target=dict(program="endgame", instruction=0)),
    ]
    program = dict(
        id="endgame",
        source=end + ":EndGame",
        instructions=[
            dict(op="record-completion"),
            dict(op="reveal-restored-witch"),
            text(239),
            close,
            dict(op="play-ending-jewels"),
            sound_operation("SOUND_COMMAND_FADE_OUT"),
            dict(op="hold-ending-jewels"),
            text(465),
            close,
            dict(op="remove-ending-screen"),
            dict(op="request-bonus-battle", row=row),
        ],
    )
    world["programs"].append(program)
    include_sources(package, args.upstream, sources)
    catalog = extend_catalog(
        relative_file(base, "world.zh-CN.json"),
        package,
        pin,
        args,
        (238, 239, 465),
        {("name.ally", 0)},
    )
    receipt = write_candidate(
        output,
        package,
        encoded(catalog),
        [program],
        copy_candidate(base, output),
        growth_budget=128 * 1024,
    )
    return dict(battle=0, **receipt, map=63)
