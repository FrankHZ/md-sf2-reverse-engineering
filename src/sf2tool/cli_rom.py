"""Defer the registered ROM lookup until a command reads its input."""

import argparse
import os
from pathlib import Path

from sf2tool.paths import REPO_ROOT
from sf2tool.private_inputs import (
    ROM_FALLBACK,
    ROM_INPUT_IDENTITY,
    SHARED_INPUT_ROOT_ENV,
    private_input_path,
)


class _CommandArguments(argparse.Namespace):
    def __getattr__(self, name: str) -> Path:
        # Explicit paths are ordinary attributes and never reach this fallback.
        if name == "rom_path" and "_rom_environment" in vars(self):
            return private_input_path(ROM_INPUT_IDENTITY, environment=self._rom_environment)
        raise AttributeError(name)


class CommandParser(argparse.ArgumentParser):
    def parse_args(self, args=None, namespace=None):
        if namespace is None:
            namespace = _CommandArguments()
        return super().parse_args(args, namespace)


def add_rom_path(parser: argparse.ArgumentParser) -> None:
    # Preserve the per-parser selection without checking the root or the file.
    key = SHARED_INPUT_ROOT_ENV
    selection = {key: os.environ[key]} if key in os.environ else {}
    parser.set_defaults(_rom_environment=selection)
    parser.add_argument("--rom-path", type=Path, default=argparse.SUPPRESS)


def nondefault_rom_requested(args: argparse.Namespace) -> bool:
    """Only an explicit path needs comparison in plan, engine or adapter mode."""
    if "rom_path" not in vars(args):
        return False
    root = args._rom_environment.get(SHARED_INPUT_ROOT_ENV)
    if root is None:
        default = REPO_ROOT / ROM_FALLBACK
    elif Path(root).is_absolute():
        default = Path(root) / ROM_INPUT_IDENTITY
    else:
        return True
    return args.rom_path.resolve() != default.resolve()
