"""Compile empty Search tables for admitted campaign setups in the selected world."""

import argparse
import json
import os
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_search import compile_search
from sf2tool.remake_private_package import include_sources, relative_file

# The base lacks these tables. Map27's two populations share one description handler.
ADMISSIONS = {27: ("ms_map27", "ms_map27_flag523"), 68: ("ms_map68",)}


def prepare(base: Path, upstream: Path, canonical_path: Path, output: Path) -> dict:
    base = base.resolve(strict=True)
    output = output.resolve()
    local = repo_path("local")
    if not output.is_relative_to(local) or output.exists() or output.is_relative_to(base):
        raise ValueError("candidate requires a fresh directory in this checkout's local/")

    canonical = checked_canonical(canonical_path, upstream)
    package = load_json(relative_file(base, "world.json"))
    if (
        package["provenance"]["commit"] != canonical["upstream"]["commit"]
        or package["provenance"]["romSha256"] != canonical["romSha256"]
    ):
        raise ValueError("gameplay and canonical identities differ")
    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    if not ADMISSIONS.keys() <= set(selection["searchMaps"]):
        raise ValueError("campaign Search selection is missing an admission")

    compiler = map_compiler(canonical, upstream, selection, ADMISSIONS)
    resources = {
        key: {row["id"]: row for row in rows} for key, rows in canonical["resources"].items()
    }
    references = {row["id"]: row["references"] for row in canonical["maps"]}
    maps = {row["id"]: row for row in package["world"]["maps"]}
    compiler.sources.update(
        {
            "disasm/data/maps/mapsetups.asm",
            "disasm/code/common/menus/main/mainactions.asm",
            "disasm/code/gameflow/exploration/explorationvints.asm",
        }
    )
    attached = []
    for number, expected in ADMISSIONS.items():
        row = maps[f"map-{number}"]
        compiled = {row["setup"]["default"]: row}
        compiled.update({setup["id"]: setup for setup in row.get("setups", [])})
        if set(compiled) != {name.replace("_", "-") for name in expected}:
            raise ValueError("compiled setup selection differs for " + row["id"])

        refs = references[number]
        route = resources["setupRoutes"][refs["setupRoute"]]
        source_ids = (route["defaultSetup"], *(v["setup"] for v in route["flagVariants"]))
        if source_ids != expected:
            raise ValueError("source setup selection differs for " + row["id"])
        for name in expected:
            key = name.replace("_", "-")
            target = compiled[key]
            if target.get("search") is not None or target["input"] is not None:
                raise ValueError("expected a missing Search table at ordinary input: " + key)
            setup = resources["setupDefinitions"][name]
            search = compile_search(compiler, resources, refs, setup, number)
            if any(search[key] for key in ("descriptions", "chests", "otherItems")):
                raise ValueError("expected no local description or item records: " + name)
            target["search"] = search
            attached.append(name)
    # compile_search added only table provenance. No callback, text, or media is mounted.
    include_sources(package, upstream, compiler.sources)

    members = [
        path.relative_to(base).as_posix()
        for path in base.rglob("*")
        if path.is_file() and path != base / "world.json"
    ]
    output.mkdir(parents=True)
    for member in members:
        original = relative_file(base, member)
        target = output / member
        target.parent.mkdir(parents=True, exist_ok=True)
        os.link(original, target)
    world_file = output / "world.json"
    with world_file.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
    return {
        "searchSetups": attached,
        "linkedMembers": len(members),
        "worldBytes": world_file.stat().st_size,
    }


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "canonical", "output"):
        parser.add_argument(f"--{name}", type=Path, required=True)
    args = parser.parse_args()
    print(json.dumps(prepare(args.base, args.upstream, args.canonical, args.output)))


if __name__ == "__main__":
    main()
