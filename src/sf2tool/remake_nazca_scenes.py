"""Prepare the Nazca shootdown cast and the crash return's selected setup."""

import struct

from sf2tool.h2.battle_global_data import _tokens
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


def post_crash_programs(compiler, canonical, selection, world):
    """Complete the F999 setup and the two scene calls in the mounted Map55 initializer."""
    ship = next(row for row in world["maps"] if row["id"] == "map-37")
    (body,) = ship["setups"]
    symbol = "ms_map37_flag999"
    (selected,) = compile_maps(compiler, canonical, selection, {}, {37: symbol}, [37])
    _require(body["id"] == symbol.replace("_", "-") and body["input"] == body["onLoad"]
             and not body["events"] and all(body[k] == selected[k] for k in
                                            ("entities", "population", "onLoad")),
             "expected the post-crash ship population and initializer frontier")
    # The table continues at an inline address label after Zynk. Use the same compiled
    # interaction format, retaining the full canonical row order and handler flags.
    events = selected["events"]
    (zynk,) = [row for row in events if row["kind"] == "interact"]
    table = symbol + "_EntityEvents"
    records = next(row["records"] for row in canonical["resources"]["entityEventHandlers"]
                   if row["id"] == table)
    tail = compiler.source_operations(
        "disasm/data/maps/entries/map37/mapsetups/s2_entityevents_999.asm", "byte_5F9D6"
    )
    _require(zynk["entity"] == "entity-" + str(records[0]["entity"])
             and zynk["entityFlags"] == records[0]["flags"], "expected the leading Zynk callback")
    callbacks = []
    for row, record in zip(tail, records[1:], strict=True):
        args = _tokens(row["operandText"])
        default = record["kind"] == "default"
        handler, base = args[-1].split("-")
        opcode = "msDefaultEntityEvent" if default else "msEntityEvent"
        _require(base == table and row["opcode"] == opcode and
                 (default or tuple(map(compiler.number, args[:2])) ==
                  (record["entity"], record["flags"])), "unexpected post-crash crew callback")
        program = compiler.programs[compiler.compile(handler)]
        callbacks.append(dict(
            zynk, entity=None if default else compiler.entity(args[0]),
            entityFlags=record["flags"], program=dict(program=program["id"], instruction=0),
        ))
    start = events.index(zynk) + 1
    events[start:start] = callbacks
    _require([e for e in events if e["kind"] != "interact"] ==
             [e for e in ship["events"] if e["kind"] != "interact"],
             "expected shared ship exit, item and zone events")
    body.update(input=selected["input"], events=events)

    # Each of these roots was deliberately closed in the predecessor. Keep the existing
    # Map55 initializer and battle route, and replace only the reached native frontiers.
    for name in ("ms_map37_flag999_InitFunction", "cs_5E320", "cs_5E346"):
        program = compiler.programs[compiler.compile(name)]
        prior = next(row for row in world["programs"] if row["id"] == program["id"])
        _require(prior["instructions"] == [compiler.native(name, program["source"])],
                 "expected post-crash frontier: " + name)
        world["programs"].remove(prior)
    compiler.compile("ms_map55_InitFunction")
    # ce_5E33E runs after mapLoad 75. InitializeMapEntities uses this overworld's
    # follower table (including its F65 Caravan prefix) before the empty fixed list.
    overworld = next(row for row in world["maps"] if row["id"] == "map-75")
    scene = compiler.programs["cs_5E320"]["instructions"]
    (arrival,) = [op for op in scene if op["op"] == "scene-entities"]
    arrival["population"] = overworld["population"]
    return [body["onLoad"], zynk, *callbacks, dict(program="ms-map55-initfunction")]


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
