"""Prepare the missing post-Creed setup in the selected private Fairy Woods world."""

import argparse
import json
import os
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_maps import compile_maps
from sf2tool.remake_private_package import include_sources, relative_file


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
    world = package["world"]
    maps = {row["id"]: row for row in world["maps"]}
    village = maps["map-23"]
    setup = next(row["setup"] for row in village["setup"]["variants"] if row["flag"] == 762)
    if "map-24" not in maps or village.get("setups") or "churchSavepoint" in village:
        raise ValueError("expected the unpatched Fairy Woods village")

    selection = load_json(repo_path("remake/content/private/pre-voyage-opening.json"))
    if 762 not in selection["setups"]["23"]:
        raise ValueError("post-Creed village source selection is missing")
    # Map24 is an installed destination even though the pre-voyage source selection ends
    # before the optional challenge. Compile the source warp without recompiling Map24.
    selection["maps"].append(24)
    compiler = map_compiler(canonical, upstream, selection, [23])
    source = compile_maps(
        compiler,
        canonical,
        selection,
        {},
        selected_setups={23: setup.replace("-", "_")},
        only_maps=[23],
    )[0]
    if any(
        village[key] != source[key] for key in ("layout", "layoutEvents", "entryFlags", "setup")
    ):
        raise ValueError("village setup does not share the selected map body")
    if [event for event in village["events"] if event["kind"] == "warp"] != [
        event for event in source["events"] if event["kind"] == "warp"
    ] or not any(event.get("map") == "map-24" for event in source["events"]):
        raise ValueError("village setup does not preserve the selected warps")

    village["churchSavepoint"] = source["churchSavepoint"]
    village["setups"] = [
        {
            "id": setup,
            **{key: source[key] for key in ("entities", "events", "onLoad", "input", "search")},
            # Promotion sprite closures have expanded since the initial map compilation.
            "population": village["population"],
        }
    ]
    programs = {row["id"]: row for row in world["programs"]}
    additions = []
    for program in compiler.programs.values():
        identity = program["id"]
        if identity in programs:
            if programs[identity] != program:
                raise ValueError("selected program differs from village source: " + identity)
        else:
            if any(op["op"] == "native-call" for op in program["instructions"]):
                raise ValueError("village callback needs implementation: " + identity)
            additions.append(program)
    world["programs"].extend(additions)
    include_sources(package, upstream, compiler.sources)

    # The production reader resolves dependencies relative to the world. Share the
    # predecessor's immutable members on the same volume, and write only the new world.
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
        "setup": setup,
        "programs": [row["id"] for row in additions],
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
