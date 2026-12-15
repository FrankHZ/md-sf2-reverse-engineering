"""Copy a prepared campaign candidate and write its replacement world and catalog."""

import json
import shutil

from sf2tool.remake_localization import _require
from sf2tool.remake_private_package import relative_file


def copy_candidate(base, output):
    """Copy dependencies and return the full base size, including files being replaced."""
    output.mkdir(parents=True)
    previous = 0
    for source in base.rglob("*"):
        if not source.is_file():
            continue
        previous += source.stat().st_size
        relative = source.relative_to(base)
        if relative.as_posix() in ("world.json", "world.zh-CN.json"):
            continue
        target = output / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(relative_file(base, relative.as_posix()), target)
    return previous


def write_candidate(output, package, catalog, programs, previous, *, growth_budget=16 * 1024**2):
    (output / "world.zh-CN.json").write_bytes(catalog)
    with (output / "world.json").open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(package, stream, ensure_ascii=False, separators=(",", ":"))
    total = sum(path.stat().st_size for path in output.rglob("*") if path.is_file())
    _require(total - previous <= growth_budget, "approach candidate growth budget exceeded")
    return dict(
        newPrograms=len(programs),
        candidateBytes=total,
        growthBytes=total - previous,
        worldBytes=(output / "world.json").stat().st_size,
        catalogBytes=len(catalog),
    )
