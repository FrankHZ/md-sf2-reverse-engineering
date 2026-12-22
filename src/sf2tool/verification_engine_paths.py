"""Affected public checks shared by the local planner and the Actions scope job."""

import argparse
import re
import subprocess
from pathlib import Path

WORKFLOW_PATH = ".github/workflows/public-checks.yml"
RESEARCH_DOCUMENT_PREFIXES = ("docs/research/", "docs/design/contracts/")

CI_OUTPUTS = {
    "engine": "engine-unit",
    "adapter": "adapter-build",
    "research": "research-public",
    "h4": "h4-comparison-build",
    "admission": "private-admission-build",
    "inspection": "live-inspection-build",
}

PRODUCT_READERS = ("engine-unit", "adapter-build")
PRODUCT_BUILDS = (*PRODUCT_READERS, "private-admission-build")

REMAKE_PRODUCER_PATHS = frozenset(
    {
        "src/sf2tool/remake_exploration_content.py",
        "src/sf2tool/remake_voyage_content.py",
        "src/sf2tool/remake_opening_scene.py",
        "src/sf2tool/remake_opening_hd.py",
        "src/sf2tool/remake_entry_content.py",
        "src/sf2tool/remake_witch_continue.py",
        "src/sf2tool/remake_localization.py",
        "src/sf2tool/remake_battle_scene_content.py",
        "src/sf2tool/remake_battle27_content.py",
        "src/sf2tool/remake_battle28_content.py",
        "src/sf2tool/remake_battle29_content.py",
        "src/sf2tool/remake_battle30_content.py",
        "src/sf2tool/remake_battle31_content.py",
        "src/sf2tool/remake_battle32_content.py",
        "src/sf2tool/remake_battle33_content.py",
        "src/sf2tool/remake_battle34_content.py",
        "src/sf2tool/remake_battle35_content.py",
        "src/sf2tool/remake_battle36_content.py",
        "src/sf2tool/remake_battle37_content.py",
        "src/sf2tool/remake_battle38_content.py",
        "src/sf2tool/remake_battle39_content.py",
        "src/sf2tool/remake_battle40_content.py",
        "src/sf2tool/remake_battle41_content.py",
        "src/sf2tool/remake_battle42_content.py",
        "src/sf2tool/remake_battle43_content.py",
        "src/sf2tool/remake_battle00_content.py",
        "src/sf2tool/remake_magic_tunnel_content.py",
        "src/sf2tool/remake_dwarven_village_content.py",
        "src/sf2tool/remake_candidate.py",
        "src/sf2tool/remake_epilogue_content.py",
        "src/sf2tool/remake_ending_content.py",
        "src/sf2tool/remake_ending_kiss.py",
        "src/sf2tool/remake_ending_credits.py",
        "src/sf2tool/remake_ending_finale.py",
        "src/sf2tool/remake_ending_witch.py",
        "src/sf2tool/remake_galam_return_content.py",
        "src/sf2tool/remake_yeel_return_content.py",
        "src/sf2tool/remake_fixed_battle_backdrops.py",
        "src/sf2tool/remake_audio.py",
        "src/sf2tool/remake_dojo_content.py",
        "src/sf2tool/remake_nazca_scenes.py",
        "src/sf2tool/remake_battle32_programs.py",
        "src/sf2tool/remake_battle33_programs.py",
        "src/sf2tool/remake_battle34_programs.py",
        "src/sf2tool/remake_tristan_content.py",
        "src/sf2tool/remake_mitula_return_content.py",
        "src/sf2tool/remake_authored_audio.py",
        "src/sf2tool/remake_retail_assets.py",
        "src/sf2tool/remake_retail_audio.py",
        "src/sf2tool/remake_private_package.py",
        "src/sf2tool/remake_windows_package.py",
        "src/sf2tool/remake_media_selection.py",
        "src/sf2tool/remake_media_metadata.py",
        "src/sf2tool/remake_media_pilot.py",
        "src/sf2tool/remake_equipment_assets.py",
        "src/sf2tool/remake_promotion_appearances.py",
        "src/sf2tool/remake_private_inventory.py",
        "src/sf2tool/remake_attack_spell_mount.py",
        "src/sf2tool/remake_desoul_mount.py",
        "src/sf2tool/remake_dao_mount.py",
        "src/sf2tool/remake_apollo_mount.py",
        "src/sf2tool/remake_neptun_mount.py",
        "src/sf2tool/remake_atlas_mount.py",
        "src/sf2tool/remake_aqua_mount.py",
        "src/sf2tool/remake_kiwi_mount.py",
        "src/sf2tool/remake_invocation_mount.py",
        "src/sf2tool/remake_enemy_healing.py",
        "src/sf2tool/remake_detox_art.py",
        "src/sf2tool/remake_dispel_art.py",
        "tools/Prepare-PrivateAssets.ps1",
        "tools/bizhawk/retail_audio.lua",
        "src/sf2tool/remake_command_menu.py",
        "src/sf2tool/remake_identity_icons.py",
        "src/sf2tool/remake_hd_identity_icons.py",
        "src/sf2tool/remake_hd_actors.py",
        "src/sf2tool/remake_hd_entry.py",
        "src/sf2tool/remake_hd_battle_rasters.py",
        "src/sf2tool/map3_painted_materials.py",
        "src/sf2tool/remake_map3_hd.py",
        "src/sf2tool/remake_map3_ramp.py",
        "src/sf2tool/remake_pre_voyage_terrain.py",
        "src/sf2tool/remake_terrain_layouts.py",
        "src/sf2tool/remake_exploration_battles.py",
        "src/sf2tool/remake_exploration_actions.py",
        "src/sf2tool/remake_exploration_items.py",
        "src/sf2tool/remake_exploration_joins.py",
        "src/sf2tool/remake_exploration_maps.py",
        "src/sf2tool/remake_exploration_search.py",
        "src/sf2tool/remake_exploration_services.py",
        "src/sf2tool/remake_exploration_programs.py",
        "src/sf2tool/remake_hassan_content.py",
        "src/sf2tool/remake_fairy_woods_content.py",
        "src/sf2tool/remake_elven_village_content.py",
        "src/sf2tool/remake_field_search_content.py",
        "src/sf2tool/remake_tactical_base_content.py",
        "src/sf2tool/remake_exploration_scene.py",
        "src/sf2tool/remake_exploration_view.py",
        "src/sf2tool/remake_exploration_visuals.py",
    }
)

# Shared presentation inputs also have a focused Python check in the local planner.
ASSET_INPUTS = frozenset(
    {
        "src/sf2tool/remake_assets.py",
        "src/sf2tool/remake_asset_build.py",
        "remake/presentation-toolchain.json",
    }
)

# These paths inspect, resolve or deliver existing payloads. Changes here need the
# public tooling checks and owner-specific private checks, not a C# rebuild.
PRODUCER_TOOLING_PATHS = frozenset(
    {
        "src/sf2tool/remake_windows_package.py",
        "src/sf2tool/remake_media_selection.py",
        "src/sf2tool/remake_media_metadata.py",
        "src/sf2tool/remake_private_inventory.py",
    }
)
GATE_WIRING_PATHS = frozenset(
    {
        "src/sf2tool/cli.py",
        "src/sf2tool/cli_rom.py",
        "src/sf2tool/harness.py",
        "src/sf2tool/verification_plan.py",
        "src/sf2tool/verification_engine_paths.py",
        "src/sf2tool/verification_partitions.py",
        "remake/reference/inputs/map3-programs.json",
        WORKFLOW_PATH,
    }
)
ENGINE_WIRING_PATHS = GATE_WIRING_PATHS | REMAKE_PRODUCER_PATHS
H4_WIRING_PATHS = frozenset(
    {
        "src/sf2tool/verification_plan.py",
        "src/sf2tool/verification_engine_paths.py",
        "src/sf2tool/verification_partitions.py",
        WORKFLOW_PATH,
    }
)
H4_TOOL_PATHS = frozenset(
    {
        "src/sf2tool/h4_dotnet.py",
        "src/sf2tool/remake_h4_comparison.py",
        "src/sf2tool/dotnet_environment.py",
    }
)
ENGINE_EVIDENCE_INPUTS = frozenset(
    {
        "tests/fixtures/h3/battlefield-movement-matrix-v1.json",
        "tests/fixtures/h2/map3-battle01-admission-static-v1.json",
        "tests/fixtures/h2/map3-battle01-victory-return-static-v1.json",
        "tests/fixtures/h2/map3-castle-battle-unlock-static-v1.json",
        "tests/fixtures/h3/battle-exp-level-up-v1.json",
        "tests/fixtures/h3/entity-movement-matrix-v1.json",
        "tests/fixtures/h3/map3-battle01-player-ready-v1.json",
        "tests/fixtures/h3/map3-admitted-start-v1.json",
        "tests/fixtures/h3/map3-battle01-natural-route-v1.json",
        "tests/fixtures/h3/map3-messenger-acceptance-v1.json",
    }
)
RETIRED_ENGINE_TEST_PATHS = frozenset(
    {
        "tests/python/test_dotnet_environment.py",
        "tests/python/test_godot_ai_probe.py",
        "tests/python/test_remake_architecture.py",
        "tests/python/test_remake_godot.py",
        "tests/python/test_verification_plan.py",
    }
)


def _engine_or_document_path(path: str) -> bool:
    if path.endswith(".md"):
        return not path.startswith(RESEARCH_DOCUMENT_PREFIXES)
    return path.startswith("remake/") or path in RETIRED_ENGINE_TEST_PATHS or path == WORKFLOW_PATH


def public_partitions_for_path(path: str) -> tuple[str, ...]:
    """Select only checks runnable in public CI for one repository-relative path."""
    if path == "docs/README.md" or path.startswith("remake/docs/content/metadata/"):
        return ("research-public",)
    if path in RETIRED_ENGINE_TEST_PATHS:
        return ()
    if path.endswith(".md"):
        return ("research-public",) if path.startswith(RESEARCH_DOCUMENT_PREFIXES) else ()
    if path in GATE_WIRING_PATHS:
        builds = (*PRODUCT_BUILDS, "research-public", "live-inspection-build")
        return (*builds, "h4-comparison-build") if path in H4_WIRING_PATHS else builds
    if path.startswith("tools/h4-comparison/") or path in H4_TOOL_PATHS:
        return ("h4-comparison-build", "research-public")
    if path in PRODUCER_TOOLING_PATHS:
        return ("research-public",)
    if path in REMAKE_PRODUCER_PATHS or path in ASSET_INPUTS:
        return (*PRODUCT_READERS, "research-public")
    if path in ENGINE_EVIDENCE_INPUTS:
        return ("engine-unit", "research-public")
    if path.startswith("remake/tools/Sf2.Remake.PrivateAdmission/"):
        return ("private-admission-build",)
    if path.startswith("remake/tools/Sf2.Remake.LiveInspection/"):
        return ("live-inspection-build",)
    if path == "remake/tools/debug_dev.py" or re.fullmatch(
        r"remake/tools/showcase_starts/[^/]+\.json", path
    ):
        # Direct launcher / start checks. No managed project reads these files.
        return ()
    if path.startswith("remake/diagnostics/input-quit/"):
        # Standalone incident reduction, verified directly under its own workflow.
        return ()
    if path == "remake/tests/Shared/PrivateInputFactAttribute.cs" or path.startswith(
        ("remake/tests/Sf2.Remake.Engine.Tests/", "remake/reference/inputs/")
    ):
        return ("engine-unit",)
    if path.startswith("remake/tests/"):
        return ()  # Retired projects do not run the old solution.
    if path.startswith("remake/game/"):
        return ("adapter-build",)
    if path.startswith(("remake/src/", "remake/content/")):
        return PRODUCT_BUILDS
    if path.startswith("remake/"):
        return (*PRODUCT_BUILDS, "live-inspection-build")
    return ("research-public",)


def changed_paths(root: Path, base: str, head: str) -> tuple[str, ...]:
    output = subprocess.run(
        [
            "git",
            "diff",
            "--no-renames",
            "--name-only",
            "--diff-filter=ACDMRTUXB",
            "-z",
            base,
            head,
            "--",
        ],
        cwd=root,
        check=True,
        capture_output=True,
        encoding="utf-8",
    ).stdout
    return tuple(sorted(path.replace("\\", "/") for path in output.split("\0") if path))


def main() -> None:
    """Emit the existing Actions scope outputs for the two event commits."""
    parser = argparse.ArgumentParser(description=main.__doc__)
    parser.add_argument("base")
    parser.add_argument("head")
    args = parser.parse_args()
    try:
        for revision in (args.base, args.head):
            if not re.fullmatch(r"[0-9a-fA-F]{40}", revision) or int(revision, 16) == 0:
                raise ValueError("Cannot determine a valid event comparison range")
            commit = subprocess.run(
                ["git", "rev-parse", "--verify", "--end-of-options", f"{revision}^{{commit}}"],
                check=True,
                capture_output=True,
                encoding="utf-8",
            ).stdout.strip()
            if commit.lower() != revision.lower():
                raise ValueError("Event comparison endpoints must be commit IDs")
        paths = changed_paths(Path.cwd(), args.base, args.head)
    except ValueError as error:
        parser.error(str(error))
    except subprocess.CalledProcessError as error:
        parser.error(f"Git path comparison failed: {error.stderr.strip()}")
    selected = {partition for path in paths for partition in public_partitions_for_path(path)}
    for output, partition in CI_OUTPUTS.items():
        print(f"{output}={str(partition in selected).lower()}")


if __name__ == "__main__":
    main()
