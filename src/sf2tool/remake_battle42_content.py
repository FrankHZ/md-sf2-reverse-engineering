"""Prepare the standalone Galam encounter from registered private inputs."""

import argparse
import json
import shutil
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.remake_asset_build import ACCEPTED_ROM_SHA256, ACCEPTED_UPSTREAM_COMMIT
from sf2tool.remake_battle33_content import encoded, mount_scene
from sf2tool.remake_battle34_content import fresh_output, prepare_battlefield
from sf2tool.remake_exploration_battles import prepare_encounter
from sf2tool.remake_localization import _require
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    output = fresh_output(args.output, *(path.resolve(strict=True) for path in (
        args.upstream, args.rom, args.library, args.canonical, args.donor, args.controlled_start
    )))
    _require(0 < args.donor.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    encounter = output / "encounter"
    transport = prepare_encounter(args.upstream, args.rom.read_bytes(), 42, encounter)
    neutral_table = "disasm/data/battles/global/battleneutralentities.asm"
    subprocess.run(["git", "diff", "--quiet", ACCEPTED_UPSTREAM_COMMIT, "--", neutral_table,
                    "disasm/sf2enums.asm", "disasm/data/stats/enemies/enemymapsprites.asm"],
                   cwd=args.upstream, check=True)
    equates = _equates(args.upstream / "disasm")
    scene, enemies = mount_scene(
        args.library, read_json(args.donor), read_json(encounter / "placement.json"),
        read_json(encounter / "scene.json"), args.upstream, equates,
        dict(commit=ACCEPTED_UPSTREAM_COMMIT, romSha256=ACCEPTED_ROM_SHA256), battle=42,
    )
    neutral = (args.upstream / neutral_table).read_text(encoding="utf-8").split(
        "battle.w VERSUS_GALAM", 1)[1].split("dc.w TERMINATOR_WORD", 1)[0]
    _require(neutral.split() == ["position", "13,15", "facing", "DOWN", "mapsprite", "ELIS",
                                 "dc.l", "eas_LyingLeft"], "expected the Galam field neutral")
    scene["fieldDeath"]["neutrals"] = [
        dict(sprite=equates["MAPSPRITE_ELIS"], x=13, y=15, facing=equates["DOWN"],
             completedFlag=542, lyingLeft=True)
    ]
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle42 scene reader budget exceeded")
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
        battle=42, code="VERSUS_GALAM", map_id=59,
    )
    return dict(transport=transport, enemySpecies=sorted(enemies), sceneBytes=len(data),
                battlefield=field)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "rom", "library", "canonical", "donor", "controlled-start", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(parser.parse_args()), indent=2))
