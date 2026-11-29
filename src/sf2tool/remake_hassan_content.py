"""Prepare a closed successor for the Hassan resident's Talk repair."""

from __future__ import annotations

import argparse
import json
import shutil
from pathlib import Path

from sf2tool.paths import repo_path
from sf2tool.remake_asset_build import ACCEPTED_UPSTREAM_COMMIT
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_private_package import include_sources, relative_file, verify

_SOURCE = "disasm/data/maps/entries/map09/mapsetups/s2_entityevents.asm"
_CALLBACK = "Map9_EntityEvent8"
_WORLD = Path("world.json")


def mount(base: Path, upstream: Path, output: Path) -> dict:
    base = base.resolve(strict=True)
    output = output.resolve()
    scratch = repo_path("local")
    if output == scratch or not output.is_relative_to(scratch) or output.exists():
        raise ValueError("Hassan candidate requires a fresh directory under checkout local/")
    if output.is_relative_to(base):
        raise ValueError("Hassan candidate and its read-only base must be separate")

    files = {
        path.relative_to(base): relative_file(base, path.relative_to(base).as_posix())
        for path in base.rglob("*")
        if path.is_file()
    }
    if sum(path.stat().st_size for path in files.values()) > 400 * 1024 * 1024:
        raise ValueError("base role exceeds the measured 400 MiB copy allowance")
    with files[_WORLD].open(encoding="utf-8") as stream:
        package = json.load(stream)
    provenance = package["provenance"]
    if provenance["commit"] != ACCEPTED_UPSTREAM_COMMIT:
        raise ValueError("Hassan candidate needs the pinned source revision")
    sources = (_SOURCE, "disasm/sf2enums.asm")
    if not set(sources) <= {row["path"] for row in provenance["sources"]}:
        raise ValueError("selected package is missing Hassan source provenance")
    include_sources(package, upstream, sources)

    compiler = OriginalPrograms(
        {"resources": {"standaloneScriptPrograms": [], "initSourcePrograms": []}}, upstream
    )
    compiler.register_file(_SOURCE)
    replacement = compiler.programs[compiler.compile(_CALLBACK)]
    programs = package["world"]["programs"]
    installed = {row["id"]: row for row in programs}
    (index,) = (i for i, row in enumerate(programs) if row["id"] == replacement["id"])
    original = programs[index]
    rows = original["instructions"]
    native, facing = rows[5:8], rows[8]
    if [(row["op"], row.get("symbol")) for row in native] != [
        ("native-call", "move.b"),
        ("native-call", "addq.w"),
        ("native-call", "andi.w"),
    ] or facing["op"] != "face":
        raise ValueError("installed Hassan callback differs from the observed frontier")
    expected = [
        *rows[:5],
        {"op": "face-interaction", "entity": facing["entity"]},
        *rows[9:],
    ]
    if replacement != {**original, "instructions": expected} or any(
        row != installed.get(row["id"])
        for symbol, row in compiler.programs.items()
        if symbol != _CALLBACK
    ):
        raise ValueError("Hassan recompile changes instructions outside the facing expression")
    programs[index] = replacement

    output.mkdir(parents=True)
    for relative, source in files.items():
        if relative == _WORLD:
            continue
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(source, target)
    world_path = output / _WORLD
    with world_path.open("w", encoding="utf-8") as stream:
        json.dump(package, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
    verify({**files, _WORLD: world_path}, output)
    return {"program": replacement["id"], "unchangedFiles": len(files) - 1}


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--upstream", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    print(json.dumps(mount(args.base, args.upstream, args.output)))


if __name__ == "__main__":
    main()
