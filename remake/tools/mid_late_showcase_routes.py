"""Independent field predecessors for the mid/late native showcase."""

import json
from pathlib import Path


def field(number, x, y, facing, party, flags):
    return {
        "start": {
            "map": f"map-{number}",
            "player": "entity-0",
            "position": {"x": x, "y": y},
            "facing": facing,
            "speed": 32,
            "flags": sorted({*party, *(i + 32 for i in party), *flags}),
        }
    }


NAZCA = [0, 6, 7, 15, 18, 19, 20, 21, 22, 23, 24]
LATE = [0, 1, 2, 3, 4, 7, 8, 20, 22, 25, 26, 27]
CRASH = [65, 67, 70, 76, 436, 440, 442, 443, 534, 836, 999]

STARTS = {
    "prism": {"start": {"showcase": "prism"}},
    "village": json.loads(
        Path(__file__)
        .with_name("showcase_starts")
        .joinpath("mid-late-campaign.json")
        .read_text(encoding="utf-8")
    ),
    "nazca": field(75, 48, 16, 2, NAZCA, [65, 67, 70, 76, 434, 484, 533, 830, 836]),
    "dojo": field(45, 6, 18, 1, [0, 7, 24], CRASH),
    "zeon": field(
        60,
        8,
        52,
        1,
        [0, 7, 21, 23, 25, 26, 27, 28, 29],
        [67, 70, 71, 384, 385, 443, 541, 542, 930, 999],
    ),
    "sword": field(42, 19, 20, 3, LATE, [65, 67, 70, 440, 442, 443, 508, 539, 999]),
    "tower": field(56, 43, 39, 2, [0, 7, 25, 26, 28], [67, 70, 71, 442, 443, 540, 930, 999]),
    "council": field(3, 42, 10, 1, LATE, [542, 543, 999]),
    "bedside": field(20, 19, 53, 0, LATE, [542, 543, 981, 982, 999]),
}
