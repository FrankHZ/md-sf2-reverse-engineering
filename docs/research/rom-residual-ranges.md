# USA ROM residual ranges

**Confirmed** for the [USA image and 18 pinned layouts](rom-block-ledger.md#physical-sections). At [3856d967](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/3856d9671cc6a5985e66d4ba839727a2f3556502) the [ledger](rom-block-ledger.md#coverage-by-evidence) leaves 244,296 bytes after splits and children. This is the [earlier subtraction](rom-block-ledger.md#consumers-of-previously-undivided-ranges) of 361,202 less 116,906 in nine children. For each section below, `Snn-R` means its half-open interval minus those two sets. This yields **161** maximal runs when cut at section boundaries. All sizes count stored bytes. `68k` counts instruction encodings in H1. Data covers tables, scripts, strings and operands emitted by `dc` and non-alignment `dcb` directives. Each tail extends from the given hex offset to the section end.

| ID | Runs | 68k | Data | Internal align | Tail start | Tail bytes | Total | Example or owner |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| S01-R | 3 | 28,658 | 2,835 | 1 | 007FA6 | 90 | 31,584 | [Vectors, header and special modes](system/remaining-core.md) |
| S02-R | 1 | 29,312 | 3,332 | 3 | 00FF87 | 121 | 32,768 | [Enemy gold, drops and names](party/enemy-promotions.md#rom-tables) |
| S03-R | 8 | 21,688 | 7,194 | 5 | 017FDA | 38 | 28,925 | [Windows and menus](presentation/common-menus.md) |
| S04-R | 2 | 27,182 | 5,019 | 1 | 01FDEA | 534 | 32,736 | [Battle scene routines and selectors](battle/battle-scene-engine.md) |
| S05-R | 3 | 22,966 | 2,178 | 0 | 027D8E | 626 | 25,770 | [Services and promotions](rom-engine-consumers.md#engine-groups) |
| S06-R | 6 | 1,266 | 1,180 | 4 | 0425E8 | 6,680 | 9,130 | `pt_TextBanks` at `041FDA`, 17 longwords before [staff](rom-block-ledger.md#s06-staff) |
| S07-R | 3 | 11,404 | 11,677 | 1 | 06348C | 2,932 | 26,014 | [Setup selectors](world/map-data-inventory.md#setup-selection-and-rom-parity) at `04F6E2` through `04FA70` exclusive |
| S08-R | 80 | 6 | 16,582 | 0 | 0C7ECC | 308 | 16,896 | [Pointers, headers and events](rom-story-data-consumers.md#maps-and-events) |
| S09-R | 2 | 0 | 2,880 | 0 | 0FFC48 | 952 | 3,832 | [Map sprite pointers](rom-split-families.md#map-sprites) |
| S10-R | 4 | 694 | 144 | 0 | 12FADE | 1,314 | 2,152 | [Title code](presentation/special-screens.md#logo-and-title) and graphics pointers |
| S11-R | 2 | 0 | 220 | 0 | 17FE50 | 432 | 652 | [Enemy sprite pointers](rom-split-families.md#battle-sprites) |
| S12-R | 5 | 0 | 1,876 | 0 | 1ABE52 | 430 | 2,306 | [Animation pointers](rom-split-families.md#sprite-animation) and `boltanimdata.asm` at `1AA8CA` |
| S13-R | 4 | 6,322 | 21,351 | 1 | 1B7C9A | 870 | 28,544 | [Terrain selectors and formations](battle/battle-routing-data.md), enemy definitions |
| S14-R | 31 | 0 | 398 | 0 | 1C7F7C | 132 | 530 | [Ground, weapon and effect tables](presentation/auxiliary-data-inventory.md) |
| S15-R | 2 | 0 | 4 | 0 | 1D7E26 | 474 | 478 | Pointer to [portrait table](rom-block-ledger.md#s15-table) |
| S16-R | 2 | 0 | 4 | 0 | 1DFA44 | 1,468 | 1,472 | `p_Icons` before [icon storage](rom-split-families.md#icons) |
| S17-R | 3 | 0 | 44 | 1 | 1EFE32 | 462 | 507 | `s17_pointers.asm` at `1EE000` before [growth curves](rom-block-ledger.md#s17-growth-curves) |
| S18-R | 0 | 0 | 0 | 0 | — | 0 | 0 | Both [banks](rom-split-families.md#music) are splits |
| Total | 161 | 149,498 | 76,918 | 17 | | 17,863 | 244,296 | |

## Lookup and reproduction

First use the [split and child lookup](rom-block-ledger.md#look-up-a-split-file). For a section-only result, cite `Snn-R` plus the six-digit start of the H1 emission. For example, `S08-R-099756` contains `099757`. The next byte starts Map05 blocks. All six-digit offsets here are hexadecimal. Use the enclosing layout's direct path and search the listing at the reported start for nested includes, labels and macro expansions. The path identifies the container. Its contents can mix code and tables.

After [setup](../operations/local-private-inputs.md#fresh-worktree-setup), check `uv run --locked sf2 rom verify` and the clean [pinned source](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm) at the manifest location. Set `$listing` to the [vanilla H1 listing](indexing.md#validation-contract). The last source line at each advancing address gives the expanded operation. Use the next distinct address as the exclusive end. In this image all 91,354 residual emissions fit wholly inside the subtraction. The `dc` and `dcb` forms account for 75,142 and 1,776 data bytes respectively. All other non-alignment operations here are 68000 mnemonics.

```powershell
@'
from collections import Counter
from itertools import pairwise
from pathlib import Path
import re, sys
from sf2tool.rom_split_lookup import read_splits, read_ledger

listing, target = sys.argv[1], int(sys.argv[2], 0)
splits = read_splits(None)
_, children = read_ledger(splits)
excluded = bytearray(0x200000)
for r in [*splits.values(), *children]:
    excluded[r.start:r.end] = b"x" * (r.end - r.start)
assert 0 <= target < len(excluded) and not excluded[target]

layout = Path("local/upstream/SF2DISASM/disasm/layout")
directive = re.compile(r'\b(?:include|incbin)\s+"([^"]+)"', re.I)
def source(line):
    return line.partition(";")[0].strip().replace("\\", "/")
paths = {m[1] for f in layout.glob("sf2-??-0x*-0x*.asm")
         for line in f.read_text("latin1").splitlines() if (m := directive.search(source(line)))}
assert len(paths) == 519
rows, alignment, owner = {}, {}, None
for line in open(listing, encoding="latin1"):
    if not re.match(r"^[0-9A-F]{8} ", line):
        continue
    text = source(line[36:])
    if match := directive.search(text):
        if match[1] in paths:
            owner = match[1]
    if owner and text:
        a = int(line[:8], 16)
        rows[a] = owner, text
        if text.startswith("align"):
            alignment[a] = "align" if text == "align" else "tail"

totals = Counter()
for a, b in pairwise(rows):
    if excluded[a]:
        continue
    path, text = rows[a]
    op = re.match(r"(?:\w+:\s*)?(\w+)", text)[1].lower()
    kind = op if op in ("dc", "dcb") else "68k"
    if op == "dcb" and a in alignment:
        kind, path = alignment[a], "align"
    totals[kind] += b - a
    if a <= target < b:
        print(f"[{a:06X},{b:06X})", kind, op, path)
assert totals.total() == excluded.count(0) == 244296
print(totals)
'@ | uv run --locked python -X utf8 - $listing 0x099757
```

[Engine grouping](rom-engine-consumers.md#reproduce-the-counts) assigns 160,000 bytes to direct `code/` spans, including 10,688 data and six alignment bytes. Of 66,433 under `data/`, 192 are instructions in the intro routines, debug scripts and map entries. The 17 terminal fills are separate. All 17,880 alignment bytes compare equal to `FF` in retail. Require the expanded `dcb` at an alignment site. At `007BDE` the alignment emits nothing and the following operation owns the address. For example, `0425E6` ends staff, `0425E7` aligns it and `0425E8` begins the section tail. Conversely, the `dcb` in `displaydata.asm` at `002F6A` and four repeats per [enemy record](../design/contracts/party/enemy-definition-data.md#fixed-spawn-baseline-record) contribute 128 and 1,648 data bytes.

## Debug, unused and open meanings

These are overlapping descriptions of the rows above. Match direct filenames case-insensitively and intersect with the residual set before summing.

- `debug|printdefcons|battletest|configurationmode` selects 12 spans and 2,185 bytes, including three alignment bytes. [Special modes](system/remaining-core.md#development-and-debug-flows) have separate entry conditions. `battledebugfunction1B120A.asm` itself is marked unused. In `debugscripts.asm` the 296 residual bytes include the 14-byte `sub_493EC`. The next 120 bytes at `049444` belong to the [opaque split](rom-split-families.md#debug-script), ending at [battle cutscenes](rom-block-ledger.md#s07-battle-cutscenes).
- `unused|nullsub|afterbattlejoins` selects 20 spans and 1,704 bytes, including the [52 zero join slots](battle/battle-routing-data.md#static-shape) at `047D6A`. A filename alone cannot prove unreachability. Separately, the [69 unused gold words](party/enemy-promotions.md#confirmed-enemy-gold-table-and-unused-tail) at `[00BF9A,00C024)` include nonzero data.
- **Unknown** in this subtraction are an ordinary purpose for the [288 unlabeled bytes](rom-engine-consumers.md#six-exceptions) at `006D74`, callers for three two-byte `rts` after Map05/10/64 `8-other-items.asm` terminators (`099756`, `09D856`, `0BB70C`), and the role of byte zero at `1B1A66 + 56 × i` for [103 enemies](party/enemy-promotions.md#rom-tables). These questions identify 397 disjoint bytes with known storage. The `table_1D4C8` comment is less decisive. At `01D426` the caller passes that table to `sub_1B884`, which compares the first word of each six-byte row to `(a5)` before applying size and tile operands.
