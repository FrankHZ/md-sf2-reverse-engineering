"""Prepare the Nazca shootdown cast and the crash return's selected setup."""

import struct

from sf2tool.remake_battle33_content import prepared_family
from sf2tool.remake_battle_scene_content import compose, special_battle_sprite_frames
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_localization import _require
from sf2tool.remake_opening_scene import raster
from sf2tool.remake_private_package import relative_file
from sf2tool.remake_promotion_appearances import installed_png, mount_walking
from sf2tool.texture_extract import md_palette_color


def crash_return_setup(compiler, canonical, selection, ship):
    """Load the alternate population, stopping at its original initializer entry."""
    symbol = "ms_map37_flag999"
    key = symbol.lower().replace("_", "-")
    _require(ship["setup"]["variants"] == [dict(flag=999, setup=key)] and not ship.get("setups"),
             "expected the unmounted F999 ship setup")
    (post_crash,) = compile_maps(compiler, canonical, selection, {}, {37: symbol}, [37])
    source = next(row for row in canonical["resources"]["setupDefinitions"] if row["id"] == symbol)
    init = compiler.programs[source["references"]["initFunction"]]
    frontier = dict(program=init["id"], instruction=0)
    # Init stops before field control. Keep subsequent event/input dispatch closed as well.
    return dict(id=key, entities=post_crash["entities"], population=post_crash["population"],
                onLoad=frontier, input=frontier, events=[])


def prepared_zeon(compiler, directory, record):
    tiles = relative_file(directory, record["tiles"]).read_bytes()
    words = bytes.fromhex(record["paletteWords"])
    _require(len(tiles) == 2304 and len(words) == 32, "expected prepared Zeon tiles and palette")
    colors = [md_palette_color(word) for (word,) in struct.iter_unpack(">H", words)]

    # Adapt the pinned two SAT tables to the existing frame compositor's 8-byte record reader.
    layout = "disasm/code/common/tech/graphics/specialspritesanims.asm"
    pieces = {}
    for address in (0x2786C, 0x2784C):
        rows = compiler.source_operations(layout, f"table_{address:X}")
        _require([row["opcode"] for row in rows] == ["dc.w", "dc.b", "dc.b", "dc.w", "dc.w"] * 4,
                 "expected four Zeon SAT records")
        for piece in range(4):
            y, size, link, tile, x = (compiler.number(row["operandText"])
                                      for row in rows[piece * 5:piece * 5 + 5])
            _require(size == 0xA, "expected Zeon 3x3 tile pieces")
            pieces[address + piece * 8] = struct.pack(">HBBHH", y, size, link, tile, x)

    sheet = bytearray(96 * 48 * 4)
    for frame, data, palette, cells in special_battle_sprite_frames(
        lambda _address, _size: tiles, lambda _address: colors,
        lambda address, size: pieces[address][:size], 0
    ):
        pixels = bytes(compose(data, palette, 48, 48, cells))
        for y in range(48):
            dest = (y * 96 + frame * 48) * 4
            sheet[dest:dest + 192] = pixels[y * 192:(y + 1) * 192]

    properties = compiler.source_operations("disasm/data/spritedialogproperties.asm",
                                            "table_MapspriteDialogueProperties")
    (index,) = [i for i, row in enumerate(properties)
                if (row["opcode"], row["operandText"]) == ("mapsprite", "ZEON")]
    portrait, speech = properties[index + 1:index + 3]
    _require((portrait["opcode"], speech["opcode"]) == ("portrait", "speechSfx"),
             "expected Zeon dialogue properties")
    return dict(sprite=compiler.number("MAPSPRITE_ZEON"), directions=[raster(96, 48, sheet)] * 3,
                portrait=compiler.number("PORTRAIT_" + portrait["operandText"]),
                speech=compiler.number("SFX_" + speech["operandText"]))


def mount_shootdown_actors(compiler, library, world, programs, pin):
    visuals = world["presentation"]
    mounted = {row["sprite"]: row for row in visuals["sprites"]}
    required = {entity["sprite"] for program in programs for op in program["instructions"]
                if op["op"] == "scene-entities" for entity in op["entities"]}
    zeon, ship = compiler.number("MAPSPRITE_ZEON"), compiler.number("MAPSPRITE_NAZCA_SHIP")
    _require({zeon, ship} <= required and mounted[ship].get("composite") and zeon not in mounted,
             "expected departure ship and first Zeon declaration")
    walking = prepared_family(library, "walking", pin)
    directory = library / "walking"
    mount_walking(directory, world, walking["sprites"], sorted(required - mounted.keys() - {zeon}))
    visuals["sprites"].append(prepared_zeon(
        compiler, directory, walking["special"]["data/graphics/specialsprites/zeon.bin"]
    ))
    portraits = {row["portrait"] for row in visuals["sprites"]
                 if row["sprite"] in required and row["portrait"] is not None}
    missing = portraits - {row["portrait"] for row in visuals["portraits"]}
    rows = [row for row in prepared_family(library, "portraits", pin) if row["portrait"] in missing]
    _require({row["portrait"] for row in rows} == missing, "missing Nazca scene portrait")
    visuals["portraits"].extend(
        dict(row, raster=installed_png(library / "portraits", row["raster"])) for row in rows
    )
