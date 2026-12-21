"""Build a private local Windows candidate from already prepared runtime inputs."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import re
import shutil
import subprocess
import time
import zipfile
from pathlib import Path

from sf2tool.dotnet_environment import shared_dotnet_environment
from sf2tool.paths import REPO_ROOT
from sf2tool.remake_command_menu import world_dependencies
from sf2tool.remake_media_selection import (
    DEFAULT_SELECTION,
    VOYAGE_BASE,
    VOYAGE_HD,
    package_arguments,
    read_selection,
    shared_root,
    unique_keys,
    voyage_predecessor,
)
from sf2tool.remake_private_package import (
    OPENING_INPUTS,
    package_files,
    private_output,
    relative_file,
    verify,
)


def inputs(campaign: Path, entry: Path, opening: Path, catalog: Path) -> dict[Path, Path]:
    # Delivery keys are package-relative. Source values retain the caller's logical roots.
    campaign, entry, opening, catalog = (p.absolute() for p in (campaign, entry, opening, catalog))
    opening = relative_file(opening.parent, opening.name)
    encounter = campaign / "opening-inputs"
    if not encounter.resolve(strict=True).is_relative_to(campaign.resolve(strict=True)):
        raise ValueError("encounter inputs escape the gameplay role")
    files = package_files(campaign / "world.json", campaign / "main-scenes.json", entry, encounter)
    files[Path("entry/entry.zh-CN.json")] = relative_file(entry.parent, "entry.zh-CN.json")
    files[Path("world.zh-CN.json")] = relative_file(catalog.parent, catalog.name)
    selection = json.loads(opening.read_text(encoding="utf-8"))
    base = opening.parent
    selected = {"opening.json": opening}
    for key in ("world", "start", "party", "catalog"):
        name = selection[key]
        selected[name] = relative_file(base, name)
    world = selected[selection["world"]]
    for name in world_dependencies(json.loads(world.read_text(encoding="utf-8")), world):
        selected[(world.parent / name).relative_to(base).as_posix()] = relative_file(
            world.parent, name
        )
    for name in OPENING_INPUTS:
        relative = "opening-inputs/" + name + ".json"
        selected[relative] = relative_file(base, relative)
    files.update({Path("opening") / name: source for name, source in selected.items()})
    for source in files.values():
        if not source.is_file() or source.stat().st_size == 0:
            raise ValueError("missing or empty required runtime input")
    return files


WORLD = Path("content/world.json")
MOD = Path("mods/continuous-voyage-4.json")


def read_pins(document) -> tuple[str, str]:
    keys = ("baseSha256", "modSha256")
    if (
        not isinstance(document, dict)
        or set(document) != set(keys)
        or any(
            not isinstance(value, str) or not re.fullmatch("[A-Fa-f0-9]{64}", value)
            for value in document.values()
        )
    ):
        raise ValueError("expected both reviewed campaign identities")
    return document["baseSha256"].lower(), document["modSha256"].lower()


def reviewed_inputs(review: Path | None, files: dict[Path, Path], gameplay: str) -> tuple[str, str]:
    # Only the registered publication supplies authority, including for an offline rebuild.
    media = shared_root() / "media"
    receipt = relative_file(media, f"reviews/{gameplay}/pins.json")
    expected = read_pins(json.loads(receipt.read_bytes(), object_pairs_hook=unique_keys))
    if review is None:
        files[MOD] = relative_file(media, f"mods/{MOD.stem}/{MOD.name}")
        verify_review(files, expected)
        return expected

    if gameplay != VOYAGE_BASE:
        raise ValueError("the offline review belongs to the epilogue publication")

    receipt = relative_file(review, "reviewed-inputs.json")
    pins = json.loads(receipt.read_bytes(), object_pairs_hook=unique_keys)
    if (
        not isinstance(pins, dict)
        or set(pins) != {"accepted", "base", "mod", "version", "baseSha256", "modSha256"}
        or pins["accepted"] != "4392e02584445502ab78719e36c27164b70a55af"
        or pins["base"] != VOYAGE_BASE
        or pins["mod"] != "continuous-voyage"
        or type(pins["version"]) is not int
        or pins["version"] != 4
        or read_pins({key: pins[key] for key in ("baseSha256", "modSha256")}) != expected
    ):
        raise ValueError("offline review differs from the registered publication")

    # The epilogue review contains the script only. Its world is already the selected role.
    files[MOD] = relative_file(review, MOD.as_posix())
    verify_review(files, expected)
    return expected


def verify_review(files: dict[Path, Path], expected: tuple[str, str]) -> None:
    mod_size = files[MOD].stat().st_size
    if not 0 < mod_size <= 256 * 1024 or not (
        0 < files[WORLD].stat().st_size <= 128 * 1024**2 - mod_size
    ):
        raise ValueError("campaign inputs exceed reader limits")
    for relative, digest in zip((WORLD, MOD), expected, strict=True):
        with files[relative].open("rb") as source:
            if hashlib.file_digest(source, "sha256").hexdigest() != digest.lower():
                raise ValueError(f"independent review mismatch for {relative.as_posix()}")


def build(args: argparse.Namespace, review: Path | None = None) -> None:
    started = time.monotonic()
    if any(not value.is_absolute() for value in vars(args).values()) or (
        review is not None and not review.is_absolute()
    ):
        raise ValueError("all input and output paths must be absolute")
    destination = private_output(args.output)
    zip_path = Path(str(destination) + ".zip")
    if destination.exists() or zip_path.exists():
        raise ValueError("candidate directory and ZIP must be fresh")
    log_root = REPO_ROOT / "local/windows-package" / (destination.name + "-logs")
    if log_root.exists():
        raise ValueError("candidate name already has retained build logs; choose a new name")
    # Classify the resolved inputs, never the spelling of --selection or its overrides.
    previous = voyage_predecessor()
    selected = dict(
        campaign=args.campaign, entry=args.entry, opening=args.opening, catalog=args.catalog
    )
    root = shared_root()
    current = previous | {
        "display-catalog": "media/display-catalog/campaign-zh-cn-ending-village-v1",
    }
    registered_gameplay = next(
        (
            role
            for role in (VOYAGE_HD, VOYAGE_BASE)
            if selected == package_arguments(current | {"gameplay": f"media/gameplay/{role}"}, root)
        ),
        None,
    )
    composed = registered_gameplay is not None
    if not composed and (review or selected != package_arguments(previous, root)):
        raise ValueError("select the registered campaign or its complete predecessor")
    content = inputs(**selected)
    files = {Path("content") / name: source for name, source in content.items()}
    expected = reviewed_inputs(review, files, registered_gameplay) if registered_gameplay else None
    environment = shared_dotnet_environment(os.environ, REPO_ROOT)
    godot = Path(environment.get("GODOT_BIN", ""))
    if not godot.is_absolute() or not godot.is_file():
        raise ValueError("GODOT_BIN must select the owned Godot .NET editor")
    if godot.name.endswith("_console.exe"):
        godot = godot.with_name(godot.name.replace("_console.exe", ".exe"))
        if not godot.is_file():
            raise ValueError("owned Godot installation lacks its actual editor executable")
    template_names = ["windows_release_x86_64.exe", "windows_release_x86_64_console.exe"]
    with zipfile.ZipFile(args.templates) as archive:
        version = archive.read("templates/version.txt").decode().strip()
        if version != "4.7.2.stable.mono":
            raise ValueError("requires matching Godot 4.7.2 stable mono templates")
        template_bytes = sum(
            archive.getinfo("templates/" + name).file_size for name in template_names
        )
        input_bytes = sum(path.stat().st_size for path in files.values())
        # Candidate, incompressible ZIP, validation copy, templates plus build/cache headroom.
        budget = 3 * (input_bytes + 400 * 1024**2) + template_bytes + 2 * 1024**3
        if (
            shutil.disk_usage(destination.parent if destination.parent.exists() else REPO_ROOT).free
            < budget
        ):
            raise ValueError("insufficient free space for candidate, ZIP and validation budget")
        print(
            json.dumps(
                {
                    "inputFiles": len(files),
                    "inputBytes": input_bytes,
                    "templateBytes": template_bytes,
                    "peakDiskBudgetBytes": budget,
                }
            ),
            flush=True,
        )
        profile = log_root / "godot-profile"
        templates = profile / "Godot/export_templates" / version
        templates.mkdir(parents=True, exist_ok=True)
        for name in template_names:
            with (
                archive.open("templates/" + name) as source,
                (templates / name).open("wb") as target,
            ):
                shutil.copyfileobj(source, target)
        (templates / "version.txt").write_text(version, encoding="utf-8")
    environment["APPDATA"] = str(profile)
    destination.mkdir(parents=True)
    for relative, source in files.items():
        target = destination / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
    verify(files, destination)
    if expected:
        verify_review({name: destination / name for name in (WORLD, MOD)}, expected)
    # Godot publish rewrites RID-specific NuGet locks and creates import UIDs.
    # A disposable source copy keeps those export side effects out of the checkout.
    source_root = log_root / "source"
    names = (
        subprocess.check_output(["git", "ls-files", "-z", "--", "remake"], cwd=REPO_ROOT)
        .decode()
        .split("\0")
    )
    for name in names:
        if not name or not (REPO_ROOT / name).is_file():
            continue
        target = source_root / name
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(REPO_ROOT / name, target)
    project = source_root / "remake/game"
    if expected:
        # Removing PDB files alone leaves absolute CodeView paths in the assemblies.
        environment.update(DebugType="none", DebugSymbols="false")
        # Only fixed-length hex reaches C# in this disposable project.
        (project / "src/Entry/ReviewedCampaign.cs").write_text(
            "namespace Sf2.Remake.GodotAdapter.Entry;\n"
            "internal static partial class CampaignLaunch\n{\n"
            "    static partial void Bind(ref (string Base, string Mod)? pins) =>\n"
            f'        pins = ("{expected[0]}", "{expected[1]}");\n'
            "}\n",
            encoding="utf-8",
        )

    def run(name: str, command: list[str]) -> None:
        with (log_root / name).open("wb") as log:
            result = subprocess.run(
                command,
                cwd=project,
                env=environment,
                stdout=log,
                stderr=subprocess.STDOUT,
                timeout=300,
            )
        if result.returncode:
            raise ValueError(
                f"{name} failed with exit {result.returncode}; "
                f"retain local/windows-package/{destination.name}-logs"
            )

    run("editor-version.log", [str(godot), "--version"])
    editor_version = (log_root / "editor-version.log").read_text(encoding="utf-8").strip()
    if editor_version != "4.7.2.stable.mono.official.ed1daf0bf":
        raise ValueError("GODOT_BIN differs from the owned Godot 4.7.2 mono revision")
    run(
        "restore.log",
        [environment["DOTNET_BIN"], "restore", "Sf2.Remake.Godot.csproj", "--locked-mode"],
    )
    run("import.log", [str(godot), "--headless", "--path", str(project), "--editor", "--import"])
    run(
        "export.log",
        [
            str(godot),
            "--headless",
            "--path",
            str(project),
            "--export-release",
            "Common Game Windows",
            str(destination / "Sf2Remake.exe"),
        ],
    )
    if (
        not (destination / "Sf2Remake.exe").is_file()
        or not (destination / "Sf2Remake.pck").is_file()
    ):
        raise ValueError("export did not produce the executable and separate PCK")
    # Portable debug symbols contain build paths and are not runtime dependencies.
    for symbols in destination.rglob("*.pdb"):
        symbols.unlink()
    if expected:
        for assembly in destination.rglob("Sf2.Remake.*.dll"):
            if str(source_root).encode() in assembly.read_bytes():
                raise ValueError("production assembly retains a local build path")
    inventory = [
        {"path": path.relative_to(destination).as_posix(), "bytes": path.stat().st_size}
        for path in sorted(destination.rglob("*"))
        if path.is_file()
    ]
    report = {
        "sourceCommit": subprocess.check_output(
            ["git", "rev-parse", "HEAD"], cwd=REPO_ROOT, text=True
        ).strip(),
        "sourceDirty": bool(
            subprocess.check_output(
                [
                    "git",
                    "status",
                    "--porcelain",
                    "--",
                    "remake",
                    "src/sf2tool/remake_windows_package.py",
                ],
                cwd=REPO_ROOT,
            )
        ),
        "templateVersion": version,
        "editorVersion": editor_version,
        "inputBytes": input_bytes,
        "files": inventory,
        "candidateBytes": sum(row["bytes"] for row in inventory),
        "buildSeconds": round(time.monotonic() - started, 2),
    }
    (destination / "candidate.json").write_text(
        json.dumps(report, indent=2) + "\n", encoding="utf-8"
    )
    shutil.make_archive(str(destination), "zip", destination)
    print(json.dumps({key: value for key, value in report.items() if key != "files"}), flush=True)
    print(
        json.dumps(
            {
                "zipBytes": zip_path.stat().st_size,
                "totalSeconds": round(time.monotonic() - started, 2),
            }
        ),
        flush=True,
    )


def runtime_arguments(selection, root, campaign=None, entry=None, opening=None, catalog=None):
    paths = dict(campaign=campaign, entry=entry, opening=opening, catalog=catalog)
    if any(value is None for value in paths.values()):
        defaults = package_arguments(read_selection(selection), shared_root(root))
        paths = {key: defaults[key] if value is None else value for key, value in paths.items()}
    return paths


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--selection", type=Path, default=DEFAULT_SELECTION)
    parser.add_argument("--shared-root", type=Path)
    parser.add_argument(
        "--reviewed-campaign", type=Path, help="absolute offline review directory for composition"
    )
    for name in ("campaign", "entry", "opening", "catalog"):
        parser.add_argument("--" + name, type=Path, help="explicit override for this role")
    for name in ("templates", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    try:
        args = parser.parse_args()
        if args.reviewed_campaign is not None and (
            args.selection != DEFAULT_SELECTION
            or args.shared_root
            or args.campaign
            or args.entry
            or args.opening
            or args.catalog
        ):
            raise ValueError("reviewed campaigns require the tracked four roles without overrides")
        paths = runtime_arguments(
            args.selection, args.shared_root, args.campaign, args.entry, args.opening, args.catalog
        )
        build(
            argparse.Namespace(**paths, templates=args.templates, output=args.output),
            args.reviewed_campaign,
        )
    except (ValueError, OSError, KeyError, zipfile.BadZipFile, subprocess.TimeoutExpired) as error:
        parser.exit(1, f"Windows candidate failed: {error}\n")


if __name__ == "__main__":
    main()
