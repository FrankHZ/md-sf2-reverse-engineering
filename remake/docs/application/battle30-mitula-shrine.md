# Battle30 and the Mitula shrine: implementation preflight

[Issue #2566](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2566) ·
[Campaign agreement](remaining-campaign-risk-baseline.md) ·
[Accepted predecessor](battle29-mitula-exterior.md) ·
[Objective guidance](../godot/objective-guidance.md)

## Agreement and decision boundary

**High:** battle admission, leader outcomes, three map areas, two recruitment entry points,
temporary followers, return population and saved progression share flags and production consumers.
A locally successful boss scene would not establish a usable campaign continuation.

Phase A is a static implementation preflight. Its accepted deliverable is this matrix and a bounded
Phase B proposal, not an implemented route. Only this document is changed. Research, production code,
selected media and registered inputs remain read-only. No candidate generation, managed gameplay,
Godot, screenshots, H3, normal/full research suite or publication belongs to Phase A.

The proposed player outcome is both real Map0 northern entrances → Battle30 → the entire Mitula
scene → ordinary Map1 exploration, including lore, Search, chests, optional Taya and reversible
south travel. F530 must remain set after victory. Rain-state Tristan/Skreech, Frayja/Pacalon,
Battle31 and later chapters must not become accidentally available.

**Decision required before B:** F530 changes the already visited town, not Map0 or Map35. The
smallest proposed playable closure is the complete shrine plus return through Map0 into Map35,
with an explicit, localized, recoverable campaign boundary on **all four** Map35→Map15 requests
when F530 is set. Keep the player on the cave side, able to turn back; retain all F530-clear
travel. This is a proposed remake progression boundary, not original behavior. It narrows south
travel after victory and must be accepted as such. A raw `Unsupported` result, clearing F530,
or loading the old town population is not an alternative. Do not describe this option as a
completed return to Tristan. Under this option, also stop a F430+F530 repeat request at either
Map0 northern entrance before battle admission, with a reversible message and neither flag changed;
F530-set/F430-clear shrine exploration remains open. This avoids admitting a repeat whose loss
could require the unavailable rain-town church. Ordinary first-battle defeat/Egress remains live.
If ordinary return into town or that repeat battle is required now, the scope must instead
include its F530 setup and Skreech dependency before opening the shrine; see [return closure](#return-closure).

## Evidence and reproducibility

The original evidence owners are
[initialization/opening](../../../docs/research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md),
[activation/turn dispatch](../../../docs/research/chapters/northern-travel-mitula/battle30-activation-and-first-turn-dispatch.md),
[outcomes/Mitula](../../../docs/research/chapters/northern-travel-mitula/battle30-outcomes-and-mitula-scene.md),
[exploration/Taya](../../../docs/research/chapters/northern-travel-mitula/mitula-shrine-exploration-and-taya-recruitment.md)
and [return/Skreech](../../../docs/research/chapters/northern-travel-mitula/mitula-return-and-skreech-recruitment.md).
They own original provenance and detailed command listings. Their historical remake-gap tables
are not current consumer inventories.

**Confirmed:** this preflight uses accepted repository base
`5ff9ba4f29ac32c612b229e4e69af421e8c8c5bd`, its selected four roles, fixed SF2DISASM
[`c834c652b6862bc5679fd7f69a38a7093206efc6`](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6),
the verified canonical map import, and the USA ROM: 2,097,152 bytes, SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`, header/computed checksum
`8921`. The pinned source checkout is clean. The canonical import is 12,000,595 bytes and passes
the existing `checked_canonical` identity check. No extracted asset or private absolute path belongs
in this document or its PR.

**Confirmed** below means named source, ROM data or directly inspected consumer/data structure.
**Inferred** means a bounded static consequence, especially geometric reach. **Unknown** covers
unexecuted production behavior, original natural timing/reach and hardware presentation. No static
lowering success is reported as game execution or natural recruitment.

Before any local repeat, load the checkout's ignored `local/private-inputs.ps1` in the same process,
select an existing task-owned TEMP, and run `uv sync --locked` and `uv run sf2 rom verify`.
Use the registered source checkout at the exact commit above, not a floating download. The selected
roles are resolved by `sf2tool.remake_media_selection.read_selection`, `shared_root` and
`package_arguments`; Debug/Windows dependencies use the existing resolvers, not guessed filenames.
The following bounded Python body, run through `uv run python -X utf8` with the source checkout
as its sole argument, reproduces the principal inventory and lowering checks without writing media:

```python
import json, sys
from pathlib import Path
from sf2tool.remake_media_selection import read_selection, shared_root, package_arguments
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.h2.map_layouts import decode_map_blocks, decode_map_layout

up = Path(sys.argv[1])
root = shared_root()
a = package_arguments(read_selection(), root)
canonical = checked_canonical(root / "derived/canonical-map-import.json", up)
p = json.loads((a["campaign"] / "world.json").read_bytes())
w = p["world"]
c = json.loads(a["catalog"].read_bytes())
print("world", len(w["maps"]), len(w["programs"]), len(w["texts"]))
print("catalog", len(c["texts"]), len(c["names"]), a["catalog"].stat().st_size)
needed = set(range(2760, 2811)) | set(range(3649, 3681)) | {4164}
print("missing English", sorted(needed - {r["id"] for r in w["texts"]}))
print("missing Chinese", sorted(needed - {r["id"] for r in c["texts"]}))
for key, idkey, wanted in [("sprites", "sprite", {63, 111, 155, 215}),
                           ("portraits", "portrait", {21, 31, 36, 43})]:
    print(key, sorted(wanted - {r[idkey] for r in w["presentation"][key]}))
for row in w["presentation"]["audio"]:
    if row["command"] in {19, 34, 35, 81, 82, 116, 118}:
        print("audio", row["command"], row["timerB"])
rom = (root / "roms/sf2-us.bin").read_bytes()
u32 = lambda offset: int.from_bytes(rom[offset:offset + 4], "big")
layouts = {r["id"]: r for r in canonical["resources"]["layouts"]}
for n in (0, 1, 35):
    h = u32(0x94B8A + n * 4)
    ba, la = u32(h + 6), u32(h + 10)
    blocks, _, _ = decode_map_blocks(rom[ba:ba + 8192])
    words, _, _, _ = decode_map_layout(rom[la:la + 4096], len(blocks) // 9)
    m = next(r for r in canonical["maps"] if r["id"] == n)
    assert words == layouts[m["references"]["layout"]]["words"]
    selected = next((r for r in w["maps"] if r["id"] == f"map-{n}"), None)
    if selected:
        assert words == [v for row in selected["layout"] for v in row]
    print("map", n, len(blocks) // 9, len(words), selected is not None)
compiler = OriginalPrograms(canonical, up, scene_maps=[0, 1, 15, 35])
for name in ("cs_beforebattle.asm", "cs_afterbattle.asm"):
    compiler.register_file("disasm/data/battles/entries/battle30/" + name)
for n in (1, 15):
    for f in (up / f"disasm/data/maps/entries/map{n:02}/mapsetups").glob("*.asm"):
        compiler.register_file(f.relative_to(up).as_posix())
for symbol in ("bbcs_30", "abcs_battle30", "cs_5E772", "cs_5D04E"):
    compiler.compile(symbol)
for name, program in compiler.programs.items():
    calls = [r["symbol"] for r in program["instructions"] if r["op"] == "native-call"]
    print(name, len(program["instructions"]), calls)
```

Keep projections to IDs/counts and missing sets, not entire `presentation`, atlas, audio or actor
objects. Initial reading budget was approximately 0.2 MiB of core prose plus selected source sections;
actual media inspections read the 110.5 MiB world and 85.7 MiB of scene files sequentially. JSON parsing
is O(input bytes) time/space per loaded document; do not claim streaming or measured peak memory.
An initial diagnostic accidentally serialized an 83,342,500-byte atlas-bearing JSON, exceeding the
16 MiB scratch budget. It was reduced to scalar evidence; subsequent projection has a 1 MiB guard.
This is an audit-output failure, not a game failure or reason to repeat a gameplay suite.

## Current selected consumer boundary

**Confirmed:** `selection.json` selects `media/gameplay/battle29-v1`,
`media/display-catalog/campaign-zh-cn-battle29-v1`, opening `hd-v1` and entry `witch-v1`.
All 12 Debug bindings and 215 Windows input keys resolve; delivery inputs total 463,347,875 bytes.
The world is 115,866,317 bytes: 60 maps, 1,436 programs, 4,273 English texts, 30 members,
59 growth records and 30 encounters including the separate root. The 250,092-byte Chinese catalog
has 2,509 texts and 211 names. Map1/Battle30 is absent.

Map0 northern steps at (14,11)/(15,11) still invoke `mitula-interior-chapter-boundary`, matching the
source warp cells. Its southern exits to Map35 remain live. Map15 declares a F530 setup reference
but the alternate body is not admitted. `MapTransfer.ValidateSetup` rejects that unresolved setup;
current code does not legally supply a rain-state town. Fourteen first-visit interaction/source-zone
events are F530-clear guarded. Existing English rows alone do not implement their future consumers.

`PrivateWorldEncounterReader.CampaignScenes` combines admitted ally appearance/equipment resources
and selected reusable spell families. It is not an arbitrary missing-enemy/scene fallback.
The root `main-scenes.json` is 1,772,101 bytes; the Battle29 encounter scene is 6,977,650 bytes
(Battle28: 6,918,479). Distinguish these files when estimating the 8 MiB per-scene reader bound.

## Admission, placement and complete enemy inventory

**Confirmed:** source Battle30 uses Map1, crop (0,0,24,34), trigger FF/FF. Map0's two requests land
at Map1 (10,31)/(12,31), facing Up. The accepted Map74 Y61 callback produces F430 together with
F429 only in its F527-clear arm. Battle29 victory and its door scene do not set F430. Do not
repair an entry fixture by inventing a flag write in Map0.

| State | Required original consequence / implementation implication |
| --- | --- |
| F430 clear | Ordinary Map1 exploration; no forced battle |
| F430 set, F530 clear | Admit Battle30; heal/initialize fresh party and enemies |
| F430 and F530 set | Clear F430, but admit this scan's Battle30; not a rearm loop |
| F480 clear | Run `bbcs_30`; then empty start script sets F480 before normal dispatch |
| F480 set | Skip opening; retain fresh battle initialization |
| Fresh activation | Clear region flags 90–105; no neutral group or random enemy upgrades |

The twelve ally slot positions are (11,28), (11,29), (10,29), (12,29), (11,30), (10,30),
(12,30), (11,31), (9,30), (13,30), (12,31), (10,31). Resolve live active force membership and
dead/empty slots through existing initialization; a named comparison party is not gameplay legality.

The enemy slot is 128 + ordinal. Every secondary order is NONE, every filler is zero. Regions
are primary/secondary; 15 is the sentinel, not a fifteenth geometric region. All rows start
normally with no item except the hidden final row.

| Ordinal | Enemy ID/name | Position | AI | Primary order | Regions | Start/item |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | 91 Zalbard | 11,7 | LEADER | MOVE_TO 0 | 3/15 | STARTING |
| 1 | 82 Master Monk | 12,6 | HEALER3 | FOLLOW_ENEMY 0 | 3/15 | STARTING |
| 2 | 21 Dark Knight | 12,8 | ATTACKER3 | FOLLOW_ENEMY 0 | 3/3 | STARTING |
| 3 | 43 Gargoyle | 8,7 | ATTACKER3 | FOLLOW_ENEMY 4 | 3/15 | STARTING |
| 4 | 21 Dark Knight | 9,10 | ATTACKER3 | FOLLOW_ENEMY 5 | 3/15 | STARTING |
| 5 | 22 Orc Lord | 7,12 | SENTRY | NONE | 15/15 | STARTING |
| 6 | 47 Harpy Queen | 11,11 | ATTACKER3 | MOVE_TO 0 | 15/15 | STARTING |
| 7 | 72 Wizard | 17,10 | ATTACKER3 | FOLLOW_ENEMY 8 | 15/15 | STARTING |
| 8 | 21 Dark Knight | 16,12 | SENTRY | NONE | 15/15 | STARTING |
| 9 | 47 Harpy Queen | 2,14 | ATTACKER1 | FOLLOW_TARGET 0 | 1/15 | STARTING |
| 10 | 46 Wyvern | 18,16 | ATTACKER1 | FOLLOW_TARGET 0 | 0/15 | STARTING |
| 11 | 21 Dark Knight | 7,18 | SENTRY | NONE | 15/15 | STARTING |
| 12 | 21 Dark Knight | 17,21 | SENTRY | NONE | 15/15 | STARTING |
| 13 | 22 Orc Lord | 5,22 | SENTRY | NONE | 15/15 | STARTING |
| 14 | 72 Wizard | 16,21 | ATTACKER3 | FOLLOW_ENEMY 12 | 15/15 | STARTING |
| 15 | 47 Harpy Queen | 19,15 | ATTACKER1 | NONE | 15/15 | HIDDEN; MITHRIL with unused drop bit |

Four ordered polygons use vertices: region 0 (0,0),(0,21),(23,30),(23,0); region 1
(0,0),(0,29),(23,20),(23,0); region 2 the rectangle from (0,0) to (23,18); region 3 the
rectangle to (23,16). Point 0 is (11,13). Fresh allies are outside them: flags 90–93 initially
clear. Inactive AI regions do not remove actors from turn order.

Hidden slot 143 initializes HP/maxHP=0, X=-1, trigger bytes FF and activation 0200. The ordinary
spawn path needs a non-sentinel region; Battle30 has no region script that supplies it. **Confirmed:**
do not synthesize a natural reinforcement from this row. A legal controlled reset/spawn state can
exercise generic behavior, but **Unknown** natural original activation remains separate.
Its Mithril drop is (battle 30, target 143, item 123, once-bit 27), not story flag 27. An eligible
ordinary ally lethal hit and item-bearing target are required. It is a qualifying once-only drop,
not a 1/32 random reward. Full/dead attacker inventory follows the existing rare-item/deals route.
Leader cleanup supplies no enemy drops. The shrine's Mithril chest is independent.

### Ability families and finite rules

Values below are source bases, before difficulty/equipment; A is numeric agility unless packed.
Difficulty applies floor(base ATT × 5/4), with SUPER applying that scaling again, then equipment.

| Kind | Level; HP/MP; ATT/DEF/A/MOV | Movement; equipment | Spells | Critical; double; counter |
| --- | --- | --- | --- | --- |
| Zalbard | 40; 80/65; 73/50/180/5 | MAGE; none | BOLT2 | 125% at 1/4; 1/8; 1/4 |
| Master Monk | 28; 47/39; 22/45/31/6 | HEALER; Brass Knuckles +39 | HEAL4, DISPEL1 | 125% at 1/4; 1/8; 1/16 |
| Dark Knight | 27; 50/0; 36/48/40/7 | CENTAUR; Chrome Lance +31 | none | 150% at 1/4; 1/32; 1/16 |
| Gargoyle | 15; 29/0; 31/23/21/6 | FLYING; none | none | 150% at 1/32; 1/32; 1/32 |
| Orc Lord | 27; 46/13; 40/44/37/5 | REGULAR; Heavy Lance +23 | DISPEL1 | 150% at 1/8; 1/32; 1/16 |
| Harpy Queen | 27; 53/20; 65/39/43/7 | FLYING; none | FREEZE2 | silence at 1/4; 1/32; 1/16 |
| Wizard | 26; 37/37; 32/40/44/5 | MAGE; Flail +19 | BLAZE3 | 150% at 1/32; 1/32; 1/32 |
| Wyvern | 26; 46/0; 58/39/36/7 | FLYING; none | FLAME1 | poison at 1/4; 1/32; 1/16 |

All equipped weapons here have range 1 and no item-use spell. Spell power is ENHANCED except
Gargoyle's REGULAR. Zalbard has minor wind/lightning, major fire resistance and status immunity;
Harpy Queen is weak to wind/fire; Wizard has minor fire resistance; Wyvern is weak to ice and has
major fire resistance. Retain source gold and all packed fields through `PrivateBattleDefinitionReader`.

**Confirmed:** Zalbard's raw agility 180 is 52 plus the extra-round-action bit. `PrivateBattleScenarioReader`
already splits these, and `TurnOrderRules` generates two entries: 52 + R6 − R6 + R3 − 1 and
floor(52×5/6) + R5 − R5, using five draws and stable signed-score sorting. This is distinct from
the 1/8 double attack and does not guarantee Zalbard acts first. Do not introduce a boss scheduler.
`PhysicalCriticalRule` lacks this exact 125%/1⁄4 critical, 1⁄8 double, 1⁄4 counter combination;
add the finite profile and its binding, reusing existing reaction arithmetic.

`SourceEnemyAi` supports the actual movement/leader/healer/attacker command sets. Existing spell
bindings cover BOLT2 (MP15, power 16, range 1–3, radius 2, animation 39), FREEZE2 (7,12,1–2,1,34),
BLAZE3 (10,15,1–2,1,65), FLAME1 (0,16,1,0,12; silence-independent), full HEAL4 and DISPEL1.
Existing status criticals, resistances, equipment and healing rules are reusable. No new spell family
is identified by this preflight. `createbattlesceneanimation.asm` only special-cases Hell Hound,
Cerberus, Devil Griffin and Odd Eye for enemy casting; the eight Battle30 kinds use ordinary attack
animation for casting, matching the current producer. Resource admission still needs actual B checks.

## Complete scene and result seam

**Confirmed:** direct in-memory lowering by the current `OriginalPrograms` yields 55 instructions
for `bbcs_30`, 341 for `abcs_battle30` and 140 for Taya `cs_5E772`, with zero `native-call`
instructions. Each lore callback lowers to five instructions; each Taya wrapper to four. Initialization
and its return lower normally. The referenced Init/Jump/DeactivateAutoFacing/Die/UpDown action
streams are recognized. These are compiler facts; playback, placement collisions and timing are
**Unknown** until the actual session consumes them.

| Stage | Full required action flow | Existing consumer / remaining binding |
| --- | --- | --- |
| Before | Five texts 2760–2764; main 11,26, Peter11,28, Zalbard 13,4; camera 7,21→7,0/follow boss; dialogue, movements/jumps, lightning 118 and white flash 40; finish boss 11,7, main 11,24, Peter11,26, Astral 12,24 | Existing scene interpreter/actions; use live followers. Bind scene and audio 118/BD, then rebuild combat placement |
| Start | Empty map script; set 480 before first ordinary dispatch | Existing pending entry/start lifecycle; do not run before twice on repeat |
| After: confrontation | Main10,13, Peter12,13, boss 128 at 11,10; Mitula129 and Orb 130 initially 63,63; approach, dialogue, shiver/quake | Bind full source program and all actor resources |
| After: defeat effect | Orb moves, entity flashes/white fades; boss Die action; Mitula arrival and camera changes | Generic entity motions/effects; Orb sprite 172 is scene presentation, not an inventory reward |
| After: explanation | Identity, Zeon and jewels; all texts 2765–2810 across the complete scene; W1/W2 waits and portrait commands, including Mitula mirrored after 2774 | Existing dialogue operations; missing Chinese rows and portraits 36/43 |
| After: instructions/tail | Storytellers and Holy Sword instructions; mosaic departure; restore follower chain/calls and return | Existing mosaic/slide effects; do not cut at apparent dialogue ending or replace captured return seed |

`flashScreenWhite` already lowers to `white-pulses`; operand 40 means 48 scene ticks, and each Taya
operand 30 means 32. Entity flash 60/50/30 means 16/13/8 cycles respectively. The historical assertion
that white-screen flashing is wholly unsupported is obsolete. These are remake interpreter timings,
not measured original wall-clock equivalence. Mosaic/slide visual transforms do not move logical cells.

| Result | Required state and next consumer |
| --- | --- |
| Boss killed with Bowie alive and other enemies alive | Source leader cleanup removes remaining eligible enemies from the battlefield; counters ignore removed X. Do not require every enemy HP to become zero, award cleanup loot or finish by force-clearing the roster |
| Ordinary victory | Heal living/immortal members; capture the first active member by ID, without a source HP/placement check, plus crop/facing before the after scene; execute full after scene when 530 clear; tail JoinForce0; clear 430/set 530, preserve 480 |
| Victory return | Fresh Map1 working layout/population and ordinary followers; use captured seed, not scripted 10,13; no scene Orb/boss/Mitula remnants. First ordinary Move/Search/Interact must resume |
| Defeat | Halve gold, revive Bowie, use actual Egress/church anchor; no new 530, Mitula scene or recruitment tail |
| Egress / Angel Wing | Pay spell MP8 / consume Wing before return; no victory tail. Retain actual church anchor and correct field state |
| Repeat victory with 530 held | Preserve source admission/result distinction and suppress one-shot after scene; ensure return restrictions remain coherent |

`Sf2OutcomeReturnPolicy`, `BattleOutcome` and the existing field return/program lifecycle are the
reuse points. The private outcome policy already chooses the first active member by ID, rather than
its initial generic living-actor fallback. It rejects a missing position; the source performs an
unchecked mapping/facing read for an unplaced member. Preserve that explicit unsupported-state
boundary rather than claiming equivalence for arbitrary corrupted/empty active lists. The usual
current Tristan anchor is Map15 (12,16) Up; a carried legal church anchor
can instead be Map2 (41,10) or Map36 (40,5). Source fallback (1,1) for Map1/0/35 is not permission
to invent a safe playable church. Validate the actual session's anchor. A F530-held repeat battle
can expose the alternate-town problem through outcome return as well as walking: a cave-only
closure must supply a coherent recoverable boundary before such a return is committed, or exclude
that re-entry by a truthful supported-content boundary. It must not make a legal loss strand the player.

## Map1 resources, working layout and reach

**Confirmed:** this is one 64×64 layout containing three areas, not three interchangeable copies
of Map0. ROM map header 0x95E9C selects palette 0 and tilesets [5,255,40,41,42]. Blocks at 0x95F92
decode from 1,620 bytes into 241 blocks; layout at 0x965E6 consumes 732 bytes for 4,096 words.
Map0/Map35 selected layouts, after flattening their 64 rows, equal both canonical and ROM words.
Map1 canonical words also equal the ROM. No missing split `.bin` file is needed for this bounded check.

| Area/resource | Source layout / consumer consequence |
| --- | --- |
| Main shrine | Bounds (0,0)–(23,33); battle uses only crop 24×34 and separate 48×48 terrain grid |
| Lore room | Bounds (25,0)–(50,20); accessed by CURRENT warp, not an explicit map reload |
| Taya room | Bounds (25,22)–(50,42); independent camera clamp and search targets |
| All three areas | Foreground/background origins 0; parallax 256; no autoscroll; layer 255 selects Plane A; SHRINE music 35 |
| Animated tiles | Animation 46, cache 64 tiles, rows (32,16,0x370,20) and (48,16,0x370,20); Map0's 32-tile phase is insufficient despite shared tilesets |
| Priority/palette | 57 high-priority tile words across 11 blocks; retain per-tile flags and palette 0, camera clipping and overlays |
| F430 copies | (2,12)→(2,13): C08B→C014; (20,12)→(20,13): C08E→C086. Blocked collision stays, graphics differ; these are not no-ops |
| Doors | (2,14)/(20,14) initially C48F; copy source (0,34)=10E9 produces an open warp marker. Existing door-before-collision/warp order is required |
| Other tables | No other-items or roof-copy rows; ordinary Search and chest handling still apply |

`OriginalMapTraversal.SelectActiveArea` currently returns no area outside all three bounds, whereas
the original has first-area fallback. Ordinary finite paths below stay inside defined areas. Keep
off-area malformed/forced positions **Unknown**; they do not justify a global camera rewrite now.

The finite geometry review follows current stair candidate selection, door opening before collision,
source warp order and area bounds, with state (x,y,two opened-door bits), starting (10,31).
It visits 1,422 such states /452 cells and reaches all three south-marker cells and at least one
adjacent cell for every listed interaction. **Inferred:** there is no static layout barrier in this
closure. The graph ignores actor occupancy, facing, dynamic followers, script timing and player
input; it does not prove natural accessibility. Reproduce it by applying the existing traversal
and door rules to the verified words, with the six ordered warp rows below; B must walk the routes.

| Source cell / order | Destination | Lifecycle |
| --- | --- | --- |
| 2,14 | CURRENT48,30 Up | Retain working layout/population/temp flags; rerun init |
| 20,14 | CURRENT27,8 Up | Same-map lifecycle |
| 48,31 | CURRENT2,15 Down | Same-map return |
| 27,9 | CURRENT20,15 Down | Same-map return |
| 10,32 | Map0 14,12 Down | Explicit fresh-map lifecycle |
| FF,32 | Map0 15,12 Down | Wildcard X after exact row; actual marker cells 11/12 use this row |

Explicit map entry clears temporary 256–383 and sets 80. CURRENT warps preserve temporary followers;
do not implement them by full reload. Fresh post-victory return rebuilds the map without re-admitting
the just-finished battle. Both entry columns, door sides and all three map areas need coverage.

## Lore, Search, Taya and membership

The setup has Taya 21 hidden at (63,63), eight BLANK lore entities 128–135 and object 136 at(44,26),
sprite 181. An invisible sprite does not erase the entity's motion/callback. The interaction operand
UP is face-on-interact flag 1, not an Up-only permission. The normal interaction query and source
counter reach should be reused.

| Entity | Cell | Texts | One geometry-only approach |
| --- | --- | --- | --- |
| 128 | 41,8 | 3665–3666 | 41,9 |
| 129 | 43,8 | 3667–3668 | 43,9 |
| 130 | 45,10 | 3669–3670 | 44,10 |
| 131 | 45,13 | 3671–3672 | 44,13 |
| 132 | 43,15 | 3673–3674 | 43,16 |
| 133 | 41,15 | 3675–3676 | 41,16 |
| 134 | 39,13 | 3677–3678 | 40,13 |
| 135 | 39,10 | 3679–3680 | 40,10 |

Each lore callback is repeatable with no flag guard. Statue description at(11,3) uses 432 and 4164;
an approach is(11,4). Taya's entity 136 callback and the description at(44,26) both check 841,
run `cs_5E772`, then set 841 only after return. Approach(44,27) is geometrically available. Neither
wrapper checks 530,21 or 53. Initialization checks membership flag 21 and hides object 136 far off-map
if already joined; this is independent of scene-completion 841. Do not collapse these flags.

The full Taya scene reveals her through three white flashes 30, moves object 136 to(63,62) and
Taya to(44,26), stages Peter/Astral, delivers 16 texts 3649–3664 and join service 446, joins member 21,
then restores Peter→Bowie and Astral 31→Peter and appends Taya to the actual follower tail.
Member21 is SORC level 11 with equipped Indra Staff92. The selected party/growth corpus, Taya field
sprite 50, portrait 21, name and class/weapon systems already exist.

JoinForce21 sets force membership 21; active membership 53 is set only when there is room below 12.
A full active force recruits her to reserve; a pre-held 53 is not silently normalized. Joining does
not reset her stats/inventory. Test both wrapper entry points, already joined vs 841 combinations,
capacity and interrupted/resumed scene state through actual supported save boundaries. Temporary
following and permanent force membership are different: CURRENT preserves the temporary chain;
explicit re-entry rebuilds it. Replay must not give a second member or starter inventory.

| Chest | Flag | Item | Geometry-only approach |
| --- | --- | --- | --- |
| 3,15 | 180 | Critical Sword65 | 3,16 or 2,15 |
| 19,15 | 204 | Mithril123 | 19,16 or 20,15 |
| 32,34 | 181 | Power Water9 | 32,35 |
| 34,34 | 182 | Healing Seed1 | 34,35 |

Reuse the source Search transaction: opened layout/flag and reward are coordinated, full-party
inventory failure restores closed state/clears the flag, and available joined-party capacity receives
the item. Empty/repeat Search uses existing services 397/417/423/412. Do not treat Orb dialogue,
hidden Harpy inventory and chest reward as one reward mechanism.

## Return closure

**Confirmed:** F530 has no alternate Map0 or Map35 population. Walking south through them is
structurally supported. The four Map35→Map15 exits are (15,31)→(18,6), (16,31)→(19,6),
(24,16)→(4,10) and (4,15)→(7,3), facing Down. All four must share the chosen F530 boundary;
blocking only the familiar southern pair leaves a hole.

The selected town has only its first-visit body. F530 chooses `ms-map15-flag530`; its setup and
population must be genuinely admitted to allow town return. This is not merely a missing greeting.
The rescue 724 plus not-yet-joined 820 condition can trigger Skreech at(24,18). His scene joins member 20
and latches 820 after completion. Current lowering of `cs_5D04E` produces 130 instructions with two
remaining native calls, both `fly` (operations 13 and 93); `setDest` is already supported. A full town
return therefore has a concrete movement consumer gap, not a reason to reopen every old script gap.

Going beyond that town opens further dependencies: Map15 south reaches Map74 (52,21); the battle
scan can involve 27/32, Map74 Y61 under 527/811 and not 532 sets 432, and its south transition to Map71
selects 78 under 530. Pacalon Map36 under 530 exposes Frayja's `cs_5DA28`, flag 811 and follower 82.
Do not silently enable these on the strength of a shrine victory.

Two viable implementation scopes, for main-gate to decide before dispatch:

1. **Recommended smallest B:** whole shrine/Battle30/Taya plus reversible Map0/Map35 travel;
   finite authored, localized cave-side cutoff on four F530 town exits. Add truthful read-only
   guidance for the cutoff. Stop F430+F530 repeat requests on both Map0 northern entries before
   admission; keep F430-clear return exploration open. This explicit repeat-content boundary is
   part of the proposed deviation and requires the same scope decision. Do not open Map1 with
   a known return-to-town refusal reachable through an admitted ordinary action.
2. **If town return is mandatory:** first prepare the actual rain-state Map15 body, its interactions,
   conditional Skreech and the two `fly` operations, with finite stops before unsupported southern
   dependencies. Then integrate shrine admission against that accepted return capability. This is a
   causal prerequisite, not permission to implement Frayja/Battle31. Its detailed inventory, catalog
   size and native budget require a separate bounded slice before acceptance; Phase A has not audited
   all rain-state dialogue/resources and does not certify them.

Splitting out Taya alone does not remove F530's return dependency. Prefer one complete shrine slice
over separate tickets per enemy or a platform rewrite. If return semantics force option 2, expand the
scope agreement explicitly; do not call option 1 a completed town-return implementation.

## Resource delta and predecessor preservation

**Confirmed:** the current field presentation contains 59 map payloads, 185 sprites, 47 portraits and
124 audio records. The following missing sets come from actual selected IDs, not historical research.

| Surface | Reuse | Required delta / acceptance |
| --- | --- | --- |
| English | All 51 opening/after rows 2760–2810,32 Taya/lore rows 3649–3680 and 4164 already present | Bind real programs; rows alone are not coverage |
| Chinese | Existing generic services and Taya name | Add 84 missing text rows from registered corpus; add enemy names 91 Zalbard and 47 Harpy Queen; preserve existing rows/order |
| Field sprites | Main party, Astral, Taya 50, EFFECT1 sprite 63, Orb 172, object 181 and the six other enemy kinds’ field sprites are present | Add 111 Harpy Queen, 155 Zalbard, 215 Mitula; no invented sprite 240 requirement |
| Portraits | Taya 21, Astral 31 and ordinary party | Add 36 Mitula and 43 Zalbard, including orientation |
| Battle bodies | Gargoyle 24/palette 0, Knight 3/2, Orc 10/2, Wizard 38/0, Monk 41/2, Wyvern 26/0 already occur in selected scenes | Add Zalbard 47/0 and Harpy 25/1; compose their actual frames/sequences, not substitute recolors |
| Battle scene | Existing ally appearances, equipment, spell icons and bolt/freeze/blaze/flame/heal/debuff families | Bind backdrop/ground 20, all live force combinations and actual enemy casting/impact; verify scene reader cap |
| Map1 | Shared tileset/palette family and existing map/area/priority readers | Own 241-block atlas, layout, three areas, animation 46 phases, flag/door/chest tables and population |
| Music | SHRINE35 and BATTLE_THEME_1 34 at timer BD; JOIN19 at C0 present | Preserve source transitions; battle area retains shrine music after before scene as specified by consumer lifecycle |
| Effects audio | Lightning 81/82 and battlefield death 116 at BD present | Intro lightning 118 is selected only at C2; before switches music 34 to BD, so 118/BD is missing. Do not substitute the wrong timer recording |
| Fonts/names/save label | Existing bilingual renderer and all 30 force definitions | Add authored shrine/guidance/save-location labels; currently map 1/battle 30 falls through to unknown location |

The 84 translated rows and two names project via the current catalog conversion to 258,675 bytes,
leaving 3,469 bytes under `DisplayCatalogReader`'s 256 KiB limit before any further catalog additions.
Keep authored guidance in its existing localization owner. Do not preemptively raise the limit or
claim the larger rain-town scope fits. Correct-timer 118 availability outside the selected package
is **Unknown**: inspect registered audio provenance before a separate bounded preparation/capture
decision. Phase A did not capture audio or judge listening quality.

`remake_battle29_content.py` expects the Tristan predecessor shape (59 maps and its older catalog).
It must not be rerun against the selected successor or used to recreate an earlier world and append
Map1, losing later services/setups. A new finite `remake_battle30_content.py` should consume the
accepted Battle29 four-role pair, preserve all existing program/map/catalog values and order except
declared boundary/guidance changes, and add only the shrine closure. Reuse its map/scene/audio helpers;
do not copy a complete old candidate and call that a fresh build.

`remake_battle_scene_content.py` currently permits battles 1–29 and 44; extend that finite admission.
`PrivateBattleEncounterReader` likewise lacks 30. `PrivateBattleScenarioReader` needs the private
drop tuple above; its private source-backed construction does not use the authored
`EnemyItemDropReader` whitelist, so adding 123 to that separate whitelist is not justified here.

## Proposed B ownership and acceptance

These are candidate paths, **not Phase A write authorization**. Main-gate must reserve shared paths
against current worktrees before implementation. All production changes consume accepted main;
publication/selection remains a later, separately authorized action.

| Candidate path, repository-relative | Purpose / credible failure addressed |
| --- | --- |
| `src/sf2tool/remake_battle30_content.py` (new) | Finite successor producer, Map1 scenes/setup/search/warps, all four return stops, new media/catalog closure; avoids dropping accepted predecessor content |
| `src/sf2tool/remake_battle_scene_content.py` | Admit30 and compose actual enemy/ground resources through existing machinery |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs` | Register pinned Battle30 inputs and geometry |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs` | Bind hidden-row drop without inventing spawn or changing authored format |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs` | Zalbard's exact physical prowess selection |
| `remake/src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs` | Finite missing critical/double/counter profile; reuse existing arithmetic |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivatePostVoyageGuidance.cs` | Capability-aware shrine, lore/Taya and current boundary targets, including 530-set south travel |
| `remake/game/src/Localization/GameText.Guidance.cs` | Paired English/Chinese objectives and next steps |
| `remake/game/src/Localization/SaveLocationNames.cs`; `remake/game/src/Localization/GameText.Keys.cs`; `remake/game/localization/en.po`; `remake/game/localization/zh_CN.po` | Map1/Battle30 product-save location and paired authored labels; retain existing PO conventions |
| `remake/tests/Sf2.Remake.Engine.Tests/Battle30RulesTests.cs` (new, bounded) | Actual rule/session behavior for missing prowess and coupled outcomes/join; no producer/report tests |
| `remake/tests/Sf2.Remake.Engine.Tests/PostVoyageGuidanceTests.cs` | Actual guidance query across old/new capabilities and live flags |
| This owner; `remake/docs/godot/objective-guidance.md`; `remake/docs/application/remaining-campaign-risk-baseline.md`; `remake/docs/capability-status.md` | Update only when implemented/accepted behavior changes; serialize shared owners |

The inspected base is `5ff9ba4f`; the preflight was subsequently updated onto accepted
`3a42f0a41d930f72330503afe4d05222baf4ab66`. The intervening UI specifications/observations do not
change the selected pair or the source, producer and gameplay consumers inspected here.

If a generic interpreter, schema, save wire or return-policy change proves necessary, stop to name
the observed failing state and add its exact owning path before editing; no such generic change is
established merely by source script shape. Option2 additionally needs a separately scoped rain-town
producer and the existing action-stream lowering/execution owners for `fly`, with real behavior
tests. This preflight does not authorize an unbounded support platform.

Guidance must keep old `battle29-v1` at its real northern stop. For the new pair, derive targets
from admitted maps/programs and live 430/530/841/21, not a second quest-state store. Hide during
battle/script, recompute after control resumes and after cold Continue. After victory, north-bound
old goals must not reappear during south travel. Taya is optional, and no instruction may point
through a locked return frontier or claim an invisible/unreachable interaction is the next step.
Use the existing query and localization mechanisms; no new UI mode is required.

### Independent acceptance sequence

1. **Fresh candidate and actual readers:** generate once into new ignored output from registered
   inputs; load the candidate itself with production map/scene/catalog/session readers. Compare all
   predecessor dependencies and only declared changes; retain failures. Read all 16 enemy rows,
   three areas, script/action closure, 84 translations, names and actual resource references. Preserve
   prior encounters, services, current saves and four-role selection independence.
2. **Real engine behavior:** run the dedicated affected unit project and adapter compile. Exercise
   legal active/dead/reserve party states; all ability families, AI commands and region transitions;
   packed two-turn boss ordering separate from doubles; hidden slot remains hidden in fresh state.
   Test the missing prowess combination rather than testing the reader's switch statement.
3. **Production GameSession controlled seams:** ordinary admissions from both Map0 cells; first/repeat
  480 arms; actual legal boss lethal action with living other enemies; defeat/Egress/consumed Wing;
   source return seed vs scene positions; fresh layout/population and first ordinary action. Use
   existing controlled scenario inputs for legal random conditions only where comparison needs them.
4. **Shrine behavior:** walk both doors/CURRENT loops and three areas; all eight lore callbacks,
   statue, both Taya entrances, four chest outcomes including full inventory/repeat; active-capacity
   and already-joined states; leave/re-enter to distinguish permanent members from temporary followers.
   Cover the four southern town requests and any admitted 530-held outcome return. No assertion of
   natural hidden reinforcement or Ground Orb reward is allowed.
5. **Product persistence:** current-format actual product Save → terminate that owned process →
   independent new-process Continue → next ordinary action, for battle and post-victory field/Taya
   state. Do not substitute JSON roundtrip or managed-only restore for this product evidence.
6. **Native representative scenes:** inspect running state/input/projection/errors; no screenshots.
   Separate natural predecessor entry from injected legal midbattle controls, and state playback from
   listening. Observe full Mitula conclusion and its first ordinary action, not only scene enqueue.
   Verify normal and near 4K actual client projection where area/palette/priority/camera changes matter.

Suggested native reservation: **six bounded scenarios**, scheduled after the other lane releases its
owned instance/port. (1) ordinary Map0 entry/opening/first turn ≤8 min; (2) controlled representative
boss BOLT2/two actions and Harpy silence/FREEZE2 ≤6 min; (3) lawful boss finish with survivors,
complete after scene/first move+interaction ≤15 min; (4) room loops/Taya/Search/return cutoff ≤12 min;
(5) battle Save/new-process Continue/next action ≤6 min; (6) field Save/new-process Continue/next
action and alternate viewport projection ≤8 min. Total ceiling 55 min, not six new installations.
Reuse the owned instance except the two persistence-required process boundaries. Managed checks
carry exhaustive ability/flag combinations; do not create an enemy×language×viewport native matrix.
If an observation fails, retain its exact state/error and rerun the affected seam after correction,
not the whole reservation. A new coupled dependency requires scope review before more runs.

### Resource and publication plan

These are **Inferred planning bounds**, not a generated candidate or measured peak. Current Windows
closure is 441.9 MiB. Map1's 241 blocks versus Map0's 505, two new enemy palettes/bodies, two portraits,
three field sprites, scene programs and correct-timer audio suggest roughly 5–15 MiB additional
delivery payload. Target a new closure ≤465 MiB, world ≤124 MiB (reader 128 MiB), each scene <8 MiB,
and catalog <256 KiB. The known translated projection leaves only 3,469 bytes catalog headroom;
measure exact compact serialization before further content. Exceeding a bound triggers a resource
review, not silent cap growth or asset omission.

Pilot the new map/scene scalar size inventory before the full candidate. Fresh generation is
O(retained bytes + new decoded pixels); base 64/JSON RGBA expansion and Python object overhead dominate
peak, not ROM size. Reserve2 GiB working memory initially and stop/replan above that measured peak.
Reserve at least 2 GiB free disk before generation/publication: one ≤465 MiB candidate, a second
published copy or staging copy, ≤465 MiB Windows staging, and ≥0.5 GiB margin. Existing canonical
predecessors remain outside that budget and immutable; do not count hardlinks as guaranteed savings.
One producer and one native owner at a time; no new downloaded tools or model/API generation costs
are required by this plan. Correct-timer audio preparation, if unavailable, gets its own measured
bounded budget before execution. CPU runtime is unmeasured; use the initial finite producer pilot
to set its ceiling before a full run rather than promising a fabricated duration.

Publication must retain a rollback-capable old four-role pair, verify new members through actual
Debug and Windows resolvers, and test from an output location independent of task scratch. A save
created in Map1/Battle30 cannot be promised to load in the older pair that lacks that content.
Selection is not changed by Phase A or by a merely passing private candidate.

## Phase A acceptance boundary

The static source/consumer/resource matrix is complete enough to dispatch a finite implementation
after deciding the explicit return boundary. Remaining **Unknown** items are production execution
of the new composition, original natural hidden-enemy reach, exact hardware visuals/timing/audio,
correct-timer 118 availability beyond the selected pair, and the separately scoped rain-town closure.
They are not automatic H3 or full-research work queues.

Phase A checks are direct UTF-8/LF, links/anchors, table structure, scope/private-boundary and diff
inspection; the clean committed dependency planner must select zero executable partitions. Actual
exact-head CI belongs in the PR/handoff. Phase B not having run is the agreed boundary, not a failed
Phase A gate. Source identities and reproduction above are durable; local diagnostic reports are
review scratch and are retained only until main-gate accepts and owns their cleanup.
