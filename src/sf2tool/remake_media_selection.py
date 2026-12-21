"""Resolve a single reviewed media selection relative to the configured private input root."""

import json
import os
import re
import subprocess
from pathlib import Path, PureWindowsPath

from sf2tool.paths import REPO_ROOT

OPENING_INPUTS = (
    "SF2_PRIVATE_BATTLE01_DATA",
    "SF2_PRIVATE_BATTLE01_SCENE",
    "SF2_PRIVATE_BATTLE01_TERRAIN",
    "SF2_PRIVATE_STATIC_DATA",
    "SF2_PRIVATE_ENEMY_DATA",
    "SF2_PRIVATE_ENEMY_GOLD",
)

METADATA = REPO_ROOT / "remake/docs/content/metadata"
DEFAULT_SELECTION = METADATA / "selection.json"
ROLES = ("gameplay", "opening", "entry", "display-catalog")

VOYAGE_BASE = "campaign-ending-epilogue-caravan-icons-v1"
VOYAGE_HD = "campaign-ending-hd-v1"
VOYAGE_ACCEPTED = "a836c6d3ae17c2c47044b336a636d962abe5a68d"


def voyage_predecessor():
    """The offline split and legacy builds consume the same reviewed four roles."""
    name = DEFAULT_SELECTION.relative_to(REPO_ROOT).as_posix()
    accepted = subprocess.run(
        ["git", "show", f"{VOYAGE_ACCEPTED}:{name}"], cwd=REPO_ROOT, capture_output=True
    )
    if accepted.returncode:
        raise ValueError("the reviewed voyage predecessor must be available")
    return json.loads(accepted.stdout, object_pairs_hook=unique_keys)


def village_predecessor():
    """Both village producers extend the marked tunnel world and its original catalog."""
    return voyage_predecessor() | {"gameplay": "media/gameplay/campaign-ending-tunnel-original-v1"}


def unique_keys(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"duplicate selection field {key}")
        result[key] = value
    return result


def read_selection(path=DEFAULT_SELECTION):
    roles = json.loads(Path(path).read_bytes(), object_pairs_hook=unique_keys)
    if not isinstance(roles, dict) or set(roles) != set(ROLES):
        raise ValueError("select exactly gameplay, opening, entry and display-catalog roots")
    for relative in roles.values():
        if not isinstance(relative, str) or not re.fullmatch(
            r"[a-zA-Z0-9_-]+(?:/[a-zA-Z0-9_-]+)+", relative
        ):
            raise ValueError("each role requires a portable shared-relative directory")
        if any(PureWindowsPath(part).is_reserved() for part in relative.split("/")):
            raise ValueError("reserved role path")
    return roles


def resolve_role_path(roles, locator: str) -> str:
    """Resolve one public role locator to a portable shared-relative path."""
    role, separator, relative = locator.partition("/")
    if role not in ROLES or role not in roles:
        raise ValueError("unknown resource role")
    if separator and (
        not re.fullmatch(r"[A-Za-z0-9_.-]+(?:/[A-Za-z0-9_.-]+)*", relative)
        or any(
            part.endswith(".") or PureWindowsPath(part).is_reserved()
            for part in relative.split("/")
        )
    ):
        raise ValueError("invalid role-relative resource path")
    return roles[role] + separator + relative


def shared_root(root=None):
    value = Path(root or os.environ.get("SF2_SHARED_INPUT_ROOT", ""))
    if not value.is_absolute() or not value.is_dir():
        raise ValueError("select an absolute, existing shared input root")
    return value


def package_arguments(roles, root):
    return {
        "campaign": root / roles["gameplay"],
        "entry": root / roles["entry"] / "entry.json",
        "opening": root / roles["opening"] / "opening/opening.json",
        "catalog": root / roles["display-catalog"] / "world.zh-CN.json",
    }


def debug_environment(roles, root):
    files = package_arguments(roles, root)
    campaign = files["campaign"]
    paths = {
        "SF2_PRIVATE_EXPLORATION_CONTENT": campaign / "world.json",
        "SF2_PRIVATE_BATTLE_SCENE_CONTENT": campaign / "main-scenes.json",
        "SF2_PRIVATE_ENTRY_CONTENT": files["entry"],
        "SF2_ENTRY_DISPLAY_CATALOG": files["entry"].with_name("entry.zh-CN.json"),
        "SF2_PRIVATE_OPENING_CONTENT": files["opening"],
        "SF2_DISPLAY_CATALOG": files["catalog"],
    }
    paths.update({key: campaign / "opening-inputs" / (key + ".json") for key in OPENING_INPUTS})
    return {key: str(value) for key, value in paths.items()}


def copy_gameplay(roles, root, destination):
    """Copy only gameplay dependencies from the existing four-role delivery mapping."""
    import shutil

    from sf2tool.remake_private_package import private_output, verify
    from sf2tool.remake_windows_package import inputs

    arguments = package_arguments(roles, root)
    campaign = arguments["campaign"].absolute()
    for role in ROLES[1:]:
        other = (root / roles[role]).resolve()
        if other.is_relative_to(campaign.resolve()) or campaign.resolve().is_relative_to(other):
            raise ValueError("select independent gameplay and other role directories")
    destination = private_output(destination)
    if destination.exists() or any(
        destination.is_relative_to((root / relative).resolve()) for relative in roles.values()
    ):
        raise ValueError("select a fresh gameplay destination outside input roles")
    files = {
        relative: source
        for relative, source in inputs(**arguments).items()
        if source.is_relative_to(campaign)
    }
    size = sum(source.stat().st_size for source in files.values())
    destination.parent.mkdir(parents=True, exist_ok=True)
    if shutil.disk_usage(destination.parent).free < size:
        raise OSError("insufficient free space for gameplay dependencies")
    destination.mkdir()
    for relative, source in files.items():
        target = destination / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
    verify(files, destination)
    return {"files": len(files), "bytes": size}


def main():
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--selection", type=Path, default=DEFAULT_SELECTION)
    parser.add_argument("--shared-root", type=Path)
    parser.add_argument(
        "--copy-gameplay", type=Path, help="Copy the gameplay closure to fresh scratch"
    )
    args = parser.parse_args()
    roles, root = read_selection(args.selection), shared_root(args.shared_root)
    result = (
        copy_gameplay(roles, root, args.copy_gameplay)
        if args.copy_gameplay is not None
        else debug_environment(roles, root)
    )
    print(json.dumps(result))


if __name__ == "__main__":
    main()
