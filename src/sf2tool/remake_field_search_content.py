"""Compile source Search tables for a bounded set of missing campaign setups."""

import argparse
import json
import os
from pathlib import Path

from sf2tool.jsonio import load_json
from sf2tool.paths import repo_path
from sf2tool.remake_exploration_content import checked_canonical, map_compiler
from sf2tool.remake_exploration_search import compile_search
from sf2tool.remake_localization import _jsonl
from sf2tool.remake_private_package import include_sources, relative_file

# The base lacks these tables. Map27's two populations share one description handler.
ADMISSIONS = {27: ("ms_map27", "ms_map27_flag523"), 68: ("ms_map68",)}
LATE_ADMISSIONS = {53: (None,), 77: ("ms_map77",)}
ENDING_ADMISSIONS = {
    37: ("ms_map37", "ms_map37_flag999"),
    47: (None,),
    54: (None,),
    55: ("ms_map55",),
    59: ("ms_map59",),
    75: ("ms_map75",),
    76: ("ms_map76",),
    78: (None,),
}
VALKYRIE = {"position": {"x": 24, "y": 27}, "flag": 192, "itemWord": 80, "gold": None}


NAZCA_CANNON = {"position": {"x": 25, "y": 8}, "flag": 185, "itemWord": 51, "gold": None}


def _late_catalog(
    catalog_path: Path, names_path: Path, package: dict,
    item: int, source_name: str, *, allow_existing: bool,
) -> dict:
    catalog = load_json(catalog_path)
    source = {key: package["provenance"][key] for key in ("repository", "commit", "romSha256")}
    if (catalog["package"], catalog["locale"], catalog["source"]) != (
        package["package"], "zh-CN", source
    ):
        raise ValueError("gameplay and catalog identities differ")
    key = ("name.item", item)
    if any((row["namespace"], row["index"]) == key for row in catalog["names"]):
        if allow_existing:
            return catalog
        raise ValueError("expected a missing Valkyrie name in the base catalog")
    authority = _jsonl(names_path, lambda row: (row["namespace"], row["index"]))[key]
    text = authority["translation"]
    if (
        authority["source"] != source_name
        or not isinstance(text, str)
        or not 0 < len(text.strip()) <= 128
    ):
        raise ValueError(f"invalid item name authority for item {item}")
    catalog["names"].append({"namespace": key[0], "index": key[1], "text": text})
    return catalog


def prepare(
    base: Path, upstream: Path, canonical_path: Path, output: Path,
    *, catalog_path: Path | None = None, names_path: Path | None = None,
    ending_search: bool = False,
) -> dict:
    if (catalog_path is None) != (names_path is None):
        raise ValueError("late Search requires both the paired catalog and name authority")
    admissions = ADMISSIONS if catalog_path is None else LATE_ADMISSIONS
    if ending_search:
        if catalog_path is None:
            raise ValueError("ending Search requires the paired catalog and name authority")
        admissions = ENDING_ADMISSIONS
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
    # Map59 cannot be selected map-wide because its ending variant installs input.
    selected_maps = admissions.keys() - {59} if ending_search else admissions.keys()
    if not selected_maps <= set(selection["searchMaps"]):
        raise ValueError("campaign Search selection is missing an admission")

    compiler = map_compiler(canonical, upstream, selection, admissions)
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
    for number, expected in admissions.items():
        row = maps[f"map-{number}"]
        compiled = {(row["setup"] or {}).get("default"): row}
        compiled.update({setup["id"]: setup for setup in row.get("setups", [])})
        installed = (*expected, "ms_map59_flag543") if number == 59 else expected
        if set(compiled) != {name and name.replace("_", "-") for name in installed}:
            raise ValueError("compiled setup selection differs for " + row["id"])

        refs = references[number]
        route_id = refs["setupRoute"]
        source_ids = (None,)
        if route_id is not None:
            route = resources["setupRoutes"][route_id]
            source_ids = (route["defaultSetup"], *(v["setup"] for v in route["flagVariants"]))
        if source_ids != installed:
            raise ValueError("source setup selection differs for " + row["id"])
        for name in expected:
            key = name and name.replace("_", "-")
            target = compiled[key]
            if target.get("search") is not None or target["input"] is not None:
                raise ValueError("expected a missing Search table at ordinary input: " + row["id"])
            setup = resources["setupDefinitions"][name] if name is not None else None
            search = compile_search(compiler, resources, refs, setup, number)
            chest = {37: NAZCA_CANNON, 53: VALKYRIE}.get(number)
            chests = [chest] if chest is not None else []
            if search["chests"] != chests or search["descriptions"] or search["otherItems"]:
                raise ValueError("unexpected source Search records: " + row["id"])
            target["search"] = search
            attached.append(name or row["id"])
    # compile_search adds only table provenance for these targets.
    include_sources(package, upstream, compiler.sources)

    members = [
        path.relative_to(base).as_posix()
        for path in base.rglob("*")
        if path.is_file() and path != base / "world.json"
    ]
    catalog = None
    if catalog_path is not None and names_path is not None:
        if "world.zh-CN.json" in members:
            raise ValueError("late admission requires independent gameplay and catalog roles")
        item, source_name = (51, "Nazca\rCannon") if ending_search else (80, "Valkyrie")
        catalog = _late_catalog(
            catalog_path, names_path, package, item, source_name, allow_existing=ending_search,
        )
    output.mkdir(parents=True)
    for member in members:
        original = relative_file(base, member)
        target = output / member
        target.parent.mkdir(parents=True, exist_ok=True)
        os.link(original, target)
    world_file = output / "world.json"
    with world_file.open("x", encoding="utf-8", newline="\n") as stream:
        if catalog is None:
            json.dump(package, stream, ensure_ascii=False, indent=2)
            stream.write("\n")
        else:
            json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    receipt = {
        "searchSetups": attached,
        "linkedMembers": len(members),
        "worldBytes": world_file.stat().st_size,
    }
    if catalog is not None and catalog_path is not None:
        catalog_file = output / "world.zh-CN.json"
        with catalog_file.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(catalog, stream, ensure_ascii=False, separators=(",", ":"))
            stream.write("\n")
        growth = (
            world_file.stat().st_size - (base / "world.json").stat().st_size
            + catalog_file.stat().st_size - catalog_path.stat().st_size
        )
        if growth > 1024**2:
            raise ValueError("late Search candidate exceeds the 1 MiB growth budget")
        receipt.update(catalogBytes=catalog_file.stat().st_size, growthBytes=growth)
    return receipt


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "upstream", "canonical", "output"):
        parser.add_argument(f"--{name}", type=Path, required=True)
    parser.add_argument("--catalog", type=Path, help="selected zh-CN catalog for the late pair")
    parser.add_argument("--names", type=Path, help="registered zh-CN name authority")
    parser.add_argument("--ending-search", action="store_true", help="admit the nine ending setups")
    args = parser.parse_args()
    print(json.dumps(prepare(
        args.base, args.upstream, args.canonical, args.output,
        catalog_path=args.catalog, names_path=args.names, ending_search=args.ending_search,
    )))


if __name__ == "__main__":
    main()
