"""Prepare HD banks or stage the Intro2 reveal in a closed HD opening."""

from __future__ import annotations

import argparse
import base64
import copy
import json
import shutil
import time
from pathlib import Path

from PIL import Image

from sf2tool.remake_command_menu import world_dependencies
from sf2tool.remake_hd_actors import strip
from sf2tool.remake_map3_hd import block_images
from sf2tool.remake_map3_ramp import TerrainFilter, load_filter, png_raster, publish_terrain
from sf2tool.remake_opening_scene import raster, write
from sf2tool.remake_private_package import OPENING_INPUTS, private_output, read_json, relative_file
from sf2tool.texture_extract import md_palette_color


def offset(words, value):
    return [
        sum(max(0, min(14, ((word >> shift) & 14) + value * 2)) << shift for shift in (0, 4, 8))
        for word in words
    ]


def reduced(previous, target):
    return [
        sum(
            ((((a >> shift) & 14) * 3 + ((b >> shift) & 14)) // 4 & 14) << shift
            for shift in (0, 4, 8)
        )
        for a, b in zip(previous, target, strict=True)
    ]


class IndexedTerrain(TerrainFilter):
    """Freeze base-palette geometry; recolor ramp endpoints by their original slots.

    RGB equality cannot identify a slot. The pinned filter operates on these actual
    indices, and its ordered levels_added result retains each generated ramp's pair.
    Palette changes only recolor this fixed geometry; they never reclassify edges.
    """

    def __init__(self, visual, algorithms, colors):
        self.expand, self.scale = algorithms
        self.hole = 0
        self.base = visual["scenePalette"]["colors"]
        self.colors = [md_palette_color(word)[:3] for word in self.base]
        self.target = colors
        plane = base64.b64decode(visual["scenePalette"]["indices"], validate=True)
        indexed = dict(
            visual,
            atlas=raster(128, 320, bytes(c for slot in plane for c in (slot, slot, slot, 255))),
        )
        self.blocks = [block.convert("L") for block in block_images(indexed)]

    def render(self, indices):
        from remaster.color import lerp_oklch, oklch_to_srgb, srgb_to_oklch

        width, height = indices.size
        raw = indices.tobytes()
        ramp = self.expand(
            [raw[y : y + width] for y in range(0, len(raw), width)],
            self.colors,
            exclude_indices={0},
        )
        base_lch = [srgb_to_oklch(tuple(c / 255 for c in rgb)) for rgb in self.colors]
        colors = [
            (*md_palette_color(word)[:3], 0 if i == 0 else 255)
            for i, word in enumerate(self.target)
        ]
        target_lch = [srgb_to_oklch(tuple(c / 255 for c in rgb[:3])) for rgb in colors]
        for (a, b), count in ramp.levels_added.items():
            dark, light = (a, b) if base_lch[a][0] <= base_lch[b][0] else (b, a)
            for level in range(count):
                rgb = oklch_to_srgb(
                    lerp_oklch(target_lch[dark], target_lch[light], (level + 1) / (count + 1))
                )
                colors.append((*[round(c * 255) for c in rgb], 255))
        rows = self.scale(ramp.new_grid)
        image = Image.frombytes("P", (width * 2, height * 2), b"".join(rows))
        image.putpalette(bytes(c for color in colors for c in color), rawmode="RGBA")
        return image.convert("RGBA")


def prepare(base: Path, output: Path, graphics: Path, pilot: bool):
    began = time.monotonic()
    output = private_output(output)
    if output.exists():
        raise ValueError("use a fresh output; preserve completed runs")
    algorithms = load_filter(graphics)
    document = read_json(base / "world.json")
    world = document["world"]
    visual = next(row for row in world["presentation"]["maps"] if row["map"] == "map-65")
    map_def = copy.deepcopy(next(row for row in world["maps"] if row["id"] == "map-65"))
    map_def["layoutEvents"] = {"roofs": [], "doors": [], "flags": []}
    base_colors = visual["scenePalette"]["colors"]
    pulses = {
        tuple(op["colors"])
        for p in world["programs"]
        for op in p["instructions"]
        if op["op"] == "scene-palette-pulse"
    }
    # Cover every admitted fade offset, including reduced-flash pulses entered
    # from a dark bank. Runtime selection remains exact sixteen-word equality.
    targets = set(pulses)
    for pulse in pulses:
        targets.update(tuple(reduced(offset(base_colors, step), pulse)) for step in range(-7, 1))
    targets.discard(tuple(base_colors))
    palette_banks = []
    samples = []
    for colors in [base_colors, *sorted(targets)]:
        filter_ = IndexedTerrain(visual, algorithms, colors)
        if pilot:
            rows = [png_raster(filter_.render(filter_.blocks[i])) for i in (1, 64, 126)]
            samples.append({"colors": colors, "blocks": rows})
        else:
            bank = {}
            publish_terrain(bank, map_def, filter_, None)
            if colors == base_colors:
                visual.update(bank)
            else:
                palette_banks.append({"colors": colors, **bank})
    sprites = [row for row in world["presentation"]["sprites"] if row["sprite"] in (183, 187)]
    if len(sprites) != 2:
        raise ValueError("opening requires both 183 and 187 inputs")
    for sprite in sprites:
        sprite["hdDirections"] = [strip(row, algorithms[1]) for row in sprite["directions"]]
    output.mkdir(parents=True)
    if pilot:
        write(output / "pilot.json", {"terrain": samples, "effects": sprites})
    else:
        visual["scenePalette"]["hdBanks"] = palette_banks
        # Published opening is already a closed package. Copy regular files only,
        # retaining its relative audio, Map42 and independent catalog selections.
        for source in base.rglob("*"):
            if source.is_symlink():
                raise ValueError("opening input contains a link")
            if source.is_file():
                target = output / source.relative_to(base)
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(source, target)
        write(output / "world.json", document)
    report = {
        "pilot": pilot,
        "paletteBanks": len(targets),
        "map65Blocks": len(visual["blocks"]),
        "effects": [183, 187],
        "elapsedSeconds": round(time.monotonic() - began, 3),
        "bytes": sum(p.stat().st_size for p in output.rglob("*") if p.is_file()),
    }
    write(output / "hd-preparation.json", report)
    return report


def targets_span(value, program, start, stop):
    if isinstance(value, dict):
        return (value.get("program") == program and start <= value["instruction"] < stop) or any(
            targets_span(child, program, start, stop) for child in value.values()
        )
    return isinstance(value, list) and any(
        targets_span(child, program, start, stop) for child in value
    )


def stage_intro2_reveal(base: Path, output: Path):
    """Move the retained-layout reload under black in the reviewed Intro2 program."""
    base = base.resolve(strict=True)
    output = private_output(output)
    if output.exists() or output.is_relative_to(base):
        raise ValueError("use a fresh output outside the input opening")
    opening = read_json(relative_file(base, "opening.json"))
    if opening["world"] != "world.json":
        raise ValueError("expected the closed HD opening world")
    world_path = relative_file(base, opening["world"])
    document = read_json(world_path)
    start = read_json(relative_file(base, opening["start"]))
    names = {
        "opening.json",
        opening["world"],
        opening["start"],
        opening["party"],
        opening["catalog"],
        *(f"opening-inputs/{key}.json" for key in OPENING_INPUTS),
        *world_dependencies(document, world_path),
    }
    files = {Path(name): relative_file(base, name) for name in names}
    for source in base.rglob("*"):
        if source.is_symlink() or source.is_junction():
            raise ValueError("opening input contains a link")
    if files.keys() != {source.relative_to(base) for source in base.rglob("*") if source.is_file()}:
        raise ValueError("opening input differs from its declared package closure")

    world = document["world"]
    if not any(
        row["map"] == "map-65" and row["scenePalette"].get("hdBanks")
        for row in world["presentation"]["maps"]
    ):
        raise ValueError("program staging requires the prepared Map65 HD palette banks")
    program_id = "introcutscene2"
    programs = [row for row in world["programs"] if row["id"] == program_id]
    if len(programs) != 1:
        raise ValueError("expected one Intro2 program")
    instructions = programs[0]["instructions"]
    camera = {"x": 7, "y": 2}
    fade = {
        "op": "present",
        "kind": "FadeIn",
        "resource": "black",
        "entity": None,
        "position": None,
        "fullBlack": {"period": None},
    }
    reload = {"op": "reload-scene-map", "camera": camera}
    tick = {"op": "wait-ticks", "ticks": 1}
    prefix = [
        {"op": "reset-scene-map"},
        tick,
        fade,
        reload,
        tick,
        {"op": "open-portrait", "entity": "entity-128", "flags": 128},
        {"op": "wait-view"},
        {
            "op": "show-text",
            "mode": "single",
            "speaker": "entity-128",
            "speakerFlags": 128,
            "explicitWindows": True,
        },
    ]
    matches = [i for i in range(len(instructions)) if instructions[i : i + len(prefix)] == prefix]
    if len(matches) != 1:
        raise ValueError("expected one Intro2 reset, black tick, fade, reload and dialogue span")
    first = matches[0]
    stop = first + len(prefix)
    if targets_span(document, program_id, first, stop) or targets_span(
        start, program_id, first, stop
    ):
        raise ValueError("a program location enters the Intro2 reveal span")
    instructions[first + 2 : first + 4] = [reload, fade]

    output.mkdir(parents=True)
    for relative, source in sorted(files.items()):
        if relative == Path("world.json"):
            continue
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
    write(output / "world.json", document)
    return {
        "mode": "stage-intro2-reveal",
        "program": program_id,
        "reloadBeforeFade": first + 2,
        "files": len(files),
        "bytes": sum((output / path).stat().st_size for path in files),
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--graphics", type=Path)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--pilot", action="store_true")
    mode.add_argument("--stage-intro2-reveal", action="store_true")
    args = parser.parse_args()
    if args.stage_intro2_reveal:
        if args.graphics is not None:
            parser.error("--stage-intro2-reveal reuses the prepared HD banks without --graphics")
        report = stage_intro2_reveal(args.base, args.output)
    else:
        if args.graphics is None:
            parser.error("--graphics is required when preparing HD banks")
        report = prepare(args.base, args.output, args.graphics, args.pilot)
    print(json.dumps(report))


if __name__ == "__main__":
    main()
