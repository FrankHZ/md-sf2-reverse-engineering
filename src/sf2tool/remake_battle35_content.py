"""Prepare the standalone first Battle35 encounter, scene and Map76 battlefield."""

import argparse
import json
import shutil
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded, mount_scene
from sf2tool.remake_battle34_content import fresh_output, prepare_battlefield
from sf2tool.remake_battle_scene_content import battle_scene_backdrops
from sf2tool.remake_exploration_battles import prepare_encounter
from sf2tool.remake_localization import _require
from sf2tool.remake_promotion_appearances import read_json


def prepare(*, upstream, rom, library, donor, canonical, controlled_start, output):
    output = fresh_output(output, *(path.resolve(strict=True) for path in
                                    (upstream, rom, library, donor, canonical, controlled_start)))
    _require(0 < donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    # prepare_encounter authenticates the ROM, checkout and placement/scene sources.
    encounter = output / "encounter"
    retail = rom.read_bytes()
    transport = prepare_encounter(upstream, retail, 35, encounter)
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=ACCEPTED_UPSTREAM_COMMIT,
               romSha256=ACCEPTED_ROM_SHA256)
    subprocess.run(["git", "diff", "--quiet", pin["commit"], "--", "disasm/sf2enums.asm",
                    "disasm/data/stats/enemies/enemymapsprites.asm"], cwd=upstream, check=True)
    _, backgrounds = battle_scene_backdrops(
        lambda address, size: retail[address:address + size], 35
    )
    scene, enemies = mount_scene(
        library, read_json(donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), upstream, _equates(upstream / "disasm"), pin,
        battle=35, terrain_backgrounds=backgrounds,
    )
    scene_bytes = encoded(scene)
    _require(len(scene_bytes) <= 8 * 1024**2, "Battle35 scene reader budget exceeded")
    scene_path = output / "scenes/battle-scenes.json"
    scene_path.parent.mkdir()
    scene_path.write_bytes(scene_bytes)
    start_path = output / "start/controlled-start.json"
    start_path.parent.mkdir()
    shutil.copyfile(controlled_start, start_path)
    field = prepare_battlefield(
        argparse.Namespace(upstream=upstream, library=library, encounter=encounter,
                           battle_scenes=scene_path, canonical=canonical,
                           controlled_start=start_path, output=output / "field"),
        battle=35, code="TO_ROFT", map_id=76,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(scene_bytes),
                battlefield=field)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "rom", "library", "donor", "canonical", "controlled-start", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(**vars(parser.parse_args())), indent=2))


if __name__ == "__main__":
    main()
