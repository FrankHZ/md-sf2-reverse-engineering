"""Keep private reader expectations inside the launch environment."""

import json
import sys
from pathlib import Path
from uuid import uuid4

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "src"))
from sf2tool import remake_media_selection as media  # noqa: E402


def reader_environment(selection=None, root=None, *, public=False):
    if public and not (selection or root):
        return dict.fromkeys(export_readers(Path()), "")
    return media.debug_environment(
        media.read_selection(selection or media.DEFAULT_SELECTION), media.shared_root(root)
    )


def export_readers(content):
    # The export places all roles at content/ except for the entry subdirectory.
    roles = {"gameplay": "", "opening": "", "entry": "entry", "display-catalog": ""}
    return media.debug_environment(roles, content)


def bind_readers(environment, readers):
    expected = {
        "SF2_PRIVATE_CONTROLLED_START": "",
        "SF2_PRIVATE_BATTLEFIELD_CONTENT": "",
        **readers,
    }
    environment.update(expected)
    environment["SF2_DEBUG_READERS"] = json.dumps(expected)
    environment["SF2_DEBUG_LAUNCH"] = str(uuid4())
