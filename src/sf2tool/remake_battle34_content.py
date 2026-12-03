"""Bind one Battle34 scene from prepared resources and the admitted Battle33 scene."""

import argparse
import json
import subprocess
from pathlib import Path

from sf2tool.h2.battle_ai import _equates
from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import (
    ACCEPTED_ROM_SHA256,
    ACCEPTED_UPSTREAM_COMMIT,
    ACCEPTED_UPSTREAM_REPOSITORY,
)
from sf2tool.remake_battle33_content import encoded, mount_scene
from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import relative_file
from sf2tool.remake_promotion_appearances import read_json


def prepare(args):
    """No world, canonical map import, raw ROM, media decode, or formal selection."""
    upstream = args.upstream.resolve(strict=True)
    library = args.library.resolve(strict=True)
    donor_path = args.donor.resolve(strict=True)
    encounter = args.encounter.resolve(strict=True)
    output = args.output.resolve()
    root = repo_path("").resolve()
    _require(output.is_relative_to(root / "local") and not output.exists()
             and not any(output.is_relative_to(path)
                         for path in (upstream, library, donor_path.parent, encounter)),
             "output must be a fresh isolated worktree-local directory")
    subprocess.run(["git", "check-ignore", "--quiet", str(output)], cwd=root, check=True)
    commit = subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=upstream, text=True).strip()
    _require(commit == ACCEPTED_UPSTREAM_COMMIT, "selected source commit drift")
    sources = ("disasm/sf2enums.asm", "disasm/data/stats/enemies/enemymapsprites.asm")
    for source in sources:
        raw = (upstream / source).read_bytes()
        pinned = subprocess.check_output(["git", "show", f"{commit}:{source}"], cwd=upstream)
        _require(raw.replace(b"\r\n", b"\n") == pinned.replace(b"\r\n", b"\n"),
                 "selected source has local changes: " + source)
    pin = dict(repository=ACCEPTED_UPSTREAM_REPOSITORY, commit=commit,
               romSha256=ACCEPTED_ROM_SHA256)
    _require(0 < donor_path.stat().st_size <= 8 * 1024**2, "scene donor reader budget")
    placement = read_json(relative_file(encounter, "placement.json"))
    transport = read_json(relative_file(encounter, "scene.json"))
    for document in (placement, transport):
        _require(all(document["provenance"][key] == pin[key] for key in ("repository", "commit")),
                 "selected transport source identity")
    scene, enemies = mount_scene(library, read_json(donor_path), placement, transport,
                                 upstream, _equates(upstream / "disasm"), pin, battle=34)
    data = encoded(scene)
    _require(len(data) <= 8 * 1024**2, "Battle34 scene reader budget exceeded")
    output.mkdir(parents=True)
    (output / "battle-scenes.json").write_bytes(data)
    return dict(battle=34, sceneBytes=len(data), enemySpecies=sorted(enemies),
                background=scene["background"], ground=scene["ground"],
                sourceFiles=list(sources), source=pin)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("upstream", "library", "donor", "encounter", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    print(json.dumps(prepare(parser.parse_args()), indent=2))


if __name__ == "__main__":
    main()
