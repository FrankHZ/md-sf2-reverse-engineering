"""Prepare the standalone battle on the road to the Ancient Shrine."""

import argparse
import json
import shutil
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.remake_asset_build import ACCEPTED_ROM_SHA256, ACCEPTED_UPSTREAM_COMMIT
from sf2tool.remake_battle33_content import encoded, mount_scene, prepared_family
from sf2tool.remake_battle34_content import fresh_output, prepare_battlefield
from sf2tool.remake_battle_scene_content import battle_scene_backdrops
from sf2tool.remake_exploration_battles import prepare_encounter
from sf2tool.remake_localization import _require
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    retail = args.rom.read_bytes()
    transport = prepare_encounter(args.upstream, retail, 39, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    _, backgrounds = battle_scene_backdrops(lambda addr, size: retail[addr:addr + size], 39)
    pin = dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256)
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        pin, battle=39, terrain_backgrounds=backgrounds,
    )
    # Minotaur 136 carries Holy Thunder. The preceding encounter has no icon pair for it.
    prepared_family(args.library, "icons", pin)
    icons = read_json(args.library / "icons/identity-icons.json")
    for state in ("normal", "selected"):
        key = f"identity-icon.item.18.{state}"
        scene["rasters"][key] = icons[key]
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle39 scene reader budget exceeded")
    scenes = output / "scenes/battle-scenes.json"
    scenes.parent.mkdir()
    scenes.write_bytes(data)
    start = output / "start/controlled-start.json"
    start.parent.mkdir()
    shutil.copyfile(args.controlled_start, start)
    field = prepare_battlefield(
        argparse.Namespace(upstream=args.upstream, library=args.library, encounter=encounter,
                           battle_scenes=scenes, canonical=args.canonical, controlled_start=start,
                           output=output / "field"),
        battle=39, code="TO_ANCIENT_SHRINE", map_id=66,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "rom", "library", "canonical", "donor", "controlled-start", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(parser.parse_args()), indent=2))
