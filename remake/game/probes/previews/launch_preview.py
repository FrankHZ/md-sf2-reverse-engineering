"""Launch DesignPreview or a bounded UI preview probe with the registered media selection."""

import argparse
import json
import os
import re
import subprocess
import sys
import tempfile
import uuid
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[4]
GAME_DIR = REPO_ROOT / "remake" / "game"
DEFAULT_SCENE = "res://probes/previews/DesignPreview.tscn"

TAB_FLAGS = {
    "witch": None,
    "dialogue": "--dialogue",
    "dialogue-choice": "--dialogue-choice",
    "mandatory-item": "--mandatory-item",
    "church": "--church",
    "battle": "--battle",
    "battle-full": "--battle-full",
    "magic-flat": "--magic-flat",
    "magic-grouped": "--magic-grouped",
    "gauges": "--gauges",
    "fairy-trial": "--fairy-trial",
    "members": "--members",
    "prepare": "--prepare",
    "shop": "--shop",
    "field": "--field",
    "caravan": "--caravan",
    "smith": "--smith",
    "smith-ready": "--smith-ready",
    "inspect": "--inspect",
    "results": "--results",
    "defeat": "--defeat",
    "retreat": "--retreat",
    "ending-witch": "--ending-witch",
    "completion-failed": "--completion-failed",
    "completion-check": "--completion-check",
    "bonus-terminal": "--bonus-terminal",
    "bonus-no-destination": "--bonus-no-destination",
    "system": "--system",
    "settings": "--settings",
}


def dimensions(value: str) -> str:
    if re.fullmatch(r"[1-9][0-9]*x[1-9][0-9]*", value) is None:
        raise argparse.ArgumentTypeError("dimensions must be positive WIDTHxHEIGHT")
    return value


def canvas_dimensions(value: str) -> str:
    dimensions(value)
    width, height = (int(part) for part in value.split("x", 1))
    if not (1600 <= width <= 7680 and 900 <= height <= 4320):
        raise argparse.ArgumentTypeError("canvas dimensions must be within 1600x900..7680x4320")
    return value


def resolve_environment(args: argparse.Namespace, run_dir: Path) -> dict[str, str]:
    env = os.environ.copy()
    # Keep both preview modes isolated from operator saves and preferences.
    env.pop("SF2_SAVE_ROOT", None)
    env.pop("SF2_SAVE_NAMESPACE", None)
    if not args.authored_only and (
        args.selection or args.shared_root or env.get("SF2_SHARED_INPUT_ROOT")
    ):
        from sf2tool.remake_media_selection import (
            DEFAULT_SELECTION,
            debug_environment,
            read_selection,
            shared_root,
        )

        selected = debug_environment(
            read_selection(args.selection or DEFAULT_SELECTION),
            shared_root(args.shared_root),
        )
        for key, value in selected.items():
            if args.selection or args.shared_root:
                env[key] = value
            else:
                env.setdefault(key, value)

    if args.caravan_start:
        env["SF2_CARAVAN_PREVIEW_START"] = str(args.caravan_start.resolve())

    if args.report:
        env["SF2_UI_PREVIEW_REPORT"] = str(args.report.resolve())
    if args.still_dir:
        env["SF2_PREVIEW_STILL_DIR"] = str(args.still_dir.resolve())
    if args.probe_mode:
        env["SF2_UI_PREVIEW_MODE"] = args.probe_mode
    elif (
        not args.authored_only
        and args.script
        and args.script.replace("\\", "/").endswith("ui_preview_geometry_observation.gd")
    ):
        env.setdefault("SF2_UI_PREVIEW_MODE", "preview")
    if args.strict_layout:
        env["SF2_UI_PREVIEW_STRICT_LAYOUT"] = "1"

    env["DOTNET_ADD_GLOBAL_TOOLS_TO_PATH"] = "false"
    appdata = run_dir / "appdata"
    localappdata = run_dir / "localappdata"
    temp_dir = run_dir / "temp"
    if not args.dry_run:
        for directory in (run_dir, appdata, localappdata, temp_dir):
            directory.mkdir(parents=True, exist_ok=True)
    env["APPDATA"] = str(appdata)
    env["LOCALAPPDATA"] = str(localappdata)
    env["TEMP"] = str(temp_dir)
    env["TMP"] = str(temp_dir)
    return env


def prepare_native_input_settings(args: argparse.Namespace, run_dir: Path) -> Path | None:
    if args.probe_mode != "native-main" or "--input-settings" in args.extra_args:
        return None
    settings_path = run_dir / "input-settings.json"
    if not args.dry_run:
        payload: dict[str, object] = {"formatVersion": 1}
        if args.lang:
            payload["language"] = args.lang
        settings_path.write_text(json.dumps(payload, indent=2) + "\n", encoding="utf-8")
    return settings_path


def build_command(
    args: argparse.Namespace,
    godot_bin: str,
    log_file: Path,
    input_settings: Path | None = None,
) -> list[str]:
    command = [godot_bin, "--path", str(GAME_DIR)]
    if not args.audio:
        command += ["--audio-driver", "Dummy"]
    if args.headless:
        command.append("--headless")
    if args.resolution:
        command += ["--resolution", args.resolution]
    command += ["--log-file", str(log_file)]

    if args.script:
        command += ["--script", args.script]
    else:
        command.append(DEFAULT_SCENE)

    user_args: list[str] = []
    if args.authored_only:
        user_args.append("--authored-only")
    if args.tab:
        flag = TAB_FLAGS[args.tab]
        if flag:
            user_args.append(flag)
    if args.canvas:
        user_args += ["--canvas", args.canvas]
    if args.lang:
        user_args += ["--lang", args.lang]
    if args.caravan_start:
        user_args += ["--caravan-start", str(args.caravan_start.resolve())]
    if input_settings is not None:
        user_args += ["--input-settings", str(input_settings)]
    if args.extra_args:
        user_args.extend(args.extra_args)
    if user_args:
        command.append("--")
        command.extend(user_args)
    return command


def build_preview(env: dict[str, str]) -> int:
    # MSBuild tracks project references, changed source lists and missing outputs.
    from sf2tool.dotnet_environment import shared_dotnet_environment

    build_env = shared_dotnet_environment(env, REPO_ROOT)
    command = [
        build_env["DOTNET_BIN"],
        "build",
        "game/Sf2.Remake.Godot.csproj",
        "--configuration",
        "Debug",
        "-p:RestoreLockedMode=true",
        "--disable-build-servers",
        "-m:1",
        "--verbosity",
        "quiet",
    ]
    return subprocess.run(command, cwd=REPO_ROOT / "remake", env=build_env, check=False).returncode


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--tab",
        choices=list(TAB_FLAGS),
        help="preview tab/sample to open directly in DesignPreview",
    )
    parser.add_argument(
        "--canvas",
        type=canvas_dimensions,
        help="production canvas preset or WIDTHxHEIGHT within 1600x900..7680x4320 "
        "(e.g. 1600x900, 1920x1080, 3560x2089)",
    )
    parser.add_argument("--lang", choices=("zh-CN", "en"), help="initial preview UI language")
    parser.add_argument(
        "--resolution",
        type=dimensions,
        default="1600x900",
        help="host window client WIDTHxHEIGHT (default: 1600x900)",
    )
    parser.add_argument(
        "--caravan-start",
        type=Path,
        help="override controlled Map26 Caravan start JSON (default: caravan-map26-start.json)",
    )
    parser.add_argument("--selection", type=Path, help="explicit four-role media selection.json")
    parser.add_argument("--shared-root", type=Path, help="explicit shared input root directory")
    parser.add_argument(
        "--authored-only",
        action="store_true",
        help="skip loading private campaign media selection (public authored tabs only)",
    )
    parser.add_argument("--audio", action="store_true", help="enable real audio output")
    parser.add_argument("--headless", action="store_true", help="run Godot with --headless")
    parser.add_argument("--script", help="run a Godot probe in place of the interactive scene")
    parser.add_argument("--probe-mode", help="value for SF2_UI_PREVIEW_MODE when running a probe")
    parser.add_argument(
        "--strict-layout",
        action="store_true",
        help="fail probe on wide-screen Menu-reservation layout findings",
    )
    parser.add_argument("--report", type=Path, help="JSON report output path for a probe run")
    parser.add_argument(
        "--still-dir",
        type=Path,
        help="explicit ignored directory for necessary local UI demo review PNG stills",
    )
    parser.add_argument(
        "--run-dir",
        type=Path,
        help="isolated run directory for appdata/temp/logs (default: system temp/sf2-preview-<id>)",
    )
    parser.add_argument(
        "--dry-run", action="store_true", help="print the launch plan without building or running"
    )
    parser.add_argument(
        "extra_args",
        nargs=argparse.REMAINDER,
        help="additional arguments forwarded after '--'",
    )
    args = parser.parse_args()
    if args.extra_args and args.extra_args[0] == "--":
        args.extra_args = args.extra_args[1:]

    godot_bin = os.environ.get("GODOT_BIN", "")
    if not godot_bin:
        parser.error("GODOT_BIN is not set; load ./local/private-inputs.ps1 first")

    if args.run_dir:
        run_dir = args.run_dir.resolve()
    else:
        # The numbered profile used at the ending rejects paths inside a checkout.
        # worktree.ps1 without -RunDirectory points TEMP back into that checkout.
        temp = Path(tempfile.gettempdir()).resolve()
        if temp.is_relative_to(REPO_ROOT) and os.environ.get("LOCALAPPDATA"):
            temp = Path(os.environ["LOCALAPPDATA"]) / "Temp"
        run_dir = (temp / f"sf2-preview-{uuid.uuid4().hex}").resolve()
    sys.path.insert(0, str(REPO_ROOT / "src"))
    log_file = run_dir / "godot.log"
    env = resolve_environment(args, run_dir)
    input_settings = prepare_native_input_settings(args, run_dir)
    command = build_command(args, godot_bin, log_file, input_settings=input_settings)

    if args.dry_run:
        print("RUN_DIR:", run_dir)
        print("COMMAND:", " ".join(command))
        print(
            "MEDIA_ROLES:",
            {
                key: env.get(key)
                for key in (
                    "SF2_PRIVATE_EXPLORATION_CONTENT",
                    "SF2_PRIVATE_BATTLE_SCENE_CONTENT",
                    "SF2_DISPLAY_CATALOG",
                    "SF2_CARAVAN_PREVIEW_START",
                )
                if env.get(key)
            },
        )
        return 0

    try:
        status = build_preview(env)
    except (OSError, ValueError) as error:
        parser.error(f"Cannot build the preview: {error}")
    if status:
        print("Preview build failed. Godot was not started.", file=sys.stderr)
        return status

    completed = subprocess.run(command, env=env, cwd=REPO_ROOT, check=False)
    return completed.returncode


if __name__ == "__main__":
    raise SystemExit(main())
