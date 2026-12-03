"""Prepare the standalone Battle36 encounter, scene resources and Map53 battlefield."""

import argparse
import json
import shutil
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.remake_asset_build import ACCEPTED_ROM_SHA256, ACCEPTED_UPSTREAM_COMMIT
from sf2tool.remake_battle33_content import encoded, mount_scene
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
    transport = prepare_encounter(args.upstream, retail, 36, encounter)
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=args.upstream, check=True)
    _, backgrounds = battle_scene_backdrops(
        lambda address, size: retail[address:address + size], 36
    )
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, _equates(args.upstream / "disasm"),
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256),
        battle=36, terrain_backgrounds=backgrounds,
    )
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle36 scene reader budget exceeded")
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
        battle=36, code="VERSUS_PRISM_FLOWERS", map_id=53,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "rom", "library", "canonical", "donor", "controlled-start", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(parser.parse_args()), indent=2))
