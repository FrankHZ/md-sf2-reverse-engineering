# Battle03: Containing the First Flier Before Pushing North

[中文](../../zh-CN/synthesis/analyses/battle03-first-flier.md) ·
[Per-Battle Index](battle-design-index.md) ·
[Battle04: Same Terrain, Inverted Ambush](battle04-galam-ambush.md) ·
[Pre-Voyage Coverage](pre-voyage-battle-model-coverage.md)

**Player problem (Inferred):** On the road to Hawel's house, a small early party meets its **first
flying opponent**—a `HUGE_BAT` with `Normal ATT 15`, `MOV 6`, `FLYING` movement, and
`CRITICAL_SLEEP` prowess—while three ground enemies sit immediately active to the northwest and two
more wait behind northern **Region 0 (`Y <= 15`)**. Even if the player spoke with Kazin in Yeel,
**Kazin is only a non-combat map follower (`F72`), not a battle-party member**. The central choice
is whether to hold south of `Y = 15` to remove the bat and immediate threats first, or push north
into the central ground group at the risk of waking Region 0 and splitting recovery reach.

## 1. Arena, Entry Conditions, and Roster Boundary

**Confirmed static** ([Battle03 initialization/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md),
[Battle02→03 admission](../chapters/grans-opening/battle02-outcome-through-battle03.md),
[Battle03→04 outcome](../chapters/grans-opening/battle03-outcome-through-battle04.md)):

- **Battle identity & coordinate domain:** Slot `03` (`BATTLE_TO_HAWEL_HOUSE`), `Map66`, battle-local
  operating area **`22×30`** at origin **`(0,0)`**, using `BattleTerrain03` (the same terrain
  payload later aliased by [Battle04](battle04-galam-ambush.md)). Coordinates below are
  **battle-local** (`offset = y * 48 + x` in the 48×48 terrain grid); because origin is `(0,0)`,
  they numerically match Map66 coordinates within `X0–21, Y0–29`, but battle-local rules still govern
  occupancy, movement cost, and reach.
- **Victory / defeat / egress:** `leaderPresence = 0`—all **6** living placed enemies must be
  defeated to win (no leader shortcut), and Bowie at `0 HP` forces defeat even if allies survive.
  No Battle01 half-EXP rule applies. On fresh unsuspended entry with `F453` clear, `bbcs_03` sets
  `EGRESS_MAP = MAP_YEEL` regardless of whether the player actually visited Yeel; defeat or paid
  `EGRESS` / `Angel Wing` uses the live egress map without marking `F503` complete.
- **Ally templates vs. live party (Kazin does not fight):** `BattleSpriteset03` declares **12**
  ally placement templates clustered in the southeast (`X15–18, Y19–24`; templates 0–3 are
  `(17,20)`, `(18,20)`, `(17,21)`, `(18,21)`). Twelve templates are capacity, not 12 allies: on a
  standard pre-Hawel progression, up to **4** allies are joined (Bowie, Sarah, Chester, Jaha).
  Visiting Yeel and letting Kazin follow sets `F72` only—it does **not** set joined flag `F4` or
  put Kazin in the battle roster (he joins later in Hawel's house, `Map43`). Dead ordinary active
  allies stay dead on fresh entry and consume a scan iteration without being placed.

## 2. Enemy Roles, ATT Derivation, and Region Pressure

**Confirmed static** for first entry (`F503` clear; Normal `difficulty 0`). All six enemies use
`ATTACKER1` (commandset 6), `NONE/NONE` orders, `STARTING` spawn mode, and no spells. Source base
ATT is multiplied by `floor(baseATT × 5 / 4)` once on Normal (and twice on `SUPER`, with integer
truncation each step):

| Slot / ID | Enemy | Start `(x,y)` | HP | Base ATT → Normal (SUPER) | DEF / AGI / MOV | Movement & key traits | Activation |
| --- | --- | --- | ---: | --- | --- | --- | --- |
| 2 / `130` | `HUGE_BAT` | `(8,26)` | 11 | `12` → **15** (`18`) | `8 / 8 / 6` | `FLYING`; wind weakness; `CRITICAL_SLEEP`; held `Herb 0` unusable by AI | `15/15` (immediate) |
| 3 / `131` | `HUGE_RAT` | `(13,12)` | 10 | `10` → **12** (`15`) | `8 / 7 / 6` | `STEALTH` | `15/15` (immediate) |
| 4 / `132` | `OOZE` | `(9,14)` | 9 | `9` → **11** (`13`) | `6 / 5 / 4` | `REGULAR`; ice resist / fire weakness | `15/15` (immediate) |
| 5 / `133` | `OOZE` | `(14,16)` | 9 | `9` → **11** (`13`) | `6 / 5 / 4` | `REGULAR`; ice resist / fire weakness | `15/15` (immediate) |
| 0 / `128` | `HUGE_RAT` | `(6,7)` | 10 | `10` → **12** (`15`) | `8 / 7 / 6` | `STEALTH` | Region 0 (`0/15`) |
| 1 / `129` | `OOZE` | `(5,8)` | 9 | `9` → **11** (`13`) | `6 / 5 / 4` | `REGULAR`; ice resist / fire weakness | Region 0 (`0/15`) |

Three structural details shape the encounter's real pressure:

1. **Immediate pincer geometry:** The four `15/15` enemies bypass region standby from Round 1:
   `HUGE_BAT 130` approaches from the **southwest `(8,26)`** with `FLYING` movement (ignoring ground
   movement penalties that slow `REGULAR` movers), while `OOZE 133/132` and `HUGE_RAT 131` sit to
   the **northwest (`Y12–16`)**.
2. **Region 0 (`F90`) boundary:** Region 0 is the inclusive rectangle **`X0–19, Y0–15`**. Every
   fresh ally template has `Y19–24`, so **zero regions trigger at fresh entry**. Stepping north onto
   `Y <= 15` (for instance moving past `OOZE 133` at `(14,16)` toward `HUGE_RAT 131`) wakes
   `HUGE_RAT 128` and `OOZE 129`. Even before activation, `NONE` orders with a primary region allow
   `128`/`129` local standby movement around their starting anchors (`STAY` is not a total freeze).
3. **Masked Bat Herb (do not assume self-healing or a guaranteed drop):** `HUGE_BAT 130`'s source
   placement declares `MEDICAL_HERB|USABLE_BY_AI|UNUSED_ITEM_DROP` (`0x6000`), but `AddItem` masks
   with `0x807F`, storing ordinary unequipped `Herb 0`. Neither the attack-item nor healing-item AI
   getter can select unequipped `Herb 0`, so **the Bat cannot heal itself with that Herb**, and the
   cleared drop bit does not guarantee an item drop.
4. **Completed-repeat warning (separate case):** Battle03 is in `list_RandomBattles`. On completed
   repeats (`F503` set) once Bowie reaches effective level `>= 13`, melee and airborne substitutions
   can run—and the original airborne exclusion table has a confirmed count-0 scan defect (`65,536`-byte
   overread). Repeat Bat substitutions are **Unknown** and outside this first-entry analysis.

## 3. Narrow Conditional Arithmetic: Why the Bat Changes Risk

**Explicit bounded assumption:** Normal (`difficulty 0`), first entry (`F503` clear), Bowie/Sarah/
Chester/Jaha alive and active, ordinary single landed physical hits under the
[combat resolution contract](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline)
(`max(ATT − DEF, 1)` → target land-effect truncation `256/256` at setting `0` or `230/256` at
setting `1` → two `RNG(floor(damage/8)+1)` downward draws). Because natural player growth out of
Battle01–02 is **Unknown**, compare two explicitly named reference loadouts—neither is claimed as a
"normal player level":

- **Floor reference (Level 1 controlled rows from [`battle01-to-battle02-party.json`](../../../../remake/reference/inputs/battle01-to-battle02-party.json)):**
  Bowie `12 HP / DEF 4 / ATT 9`, Sarah `11 HP / DEF 5`, Jaha `9 HP / DEF 7 / ATT 14` (already
  equipped).
- **Carried reference (controlled post-Battle02 snapshot [`yeel-to-battle03-return-v1`](../../../../remake/reference/inputs/yeel-to-battle03-party.json)):**
  Bowie Lv3 `16 HP / DEF 6 / ATT 11 / AGI 7`, Sarah Lv2 `12 HP / DEF 6 / MP 11 / AGI 6`, Jaha Lv3
  `12 HP / DEF 10 / ATT 16 / AGI 6` (Chester starts at `0 HP` in that snapshot unless revived).

| Conditional exchange (`HUGE_BAT` Normal ATT `15`, HP `11`, DEF `8`) | Setting `0` (`256/256`) | Setting `1` (`230/256`) | Tactical consequence (**Inferred**) |
| --- | --- | --- | --- |
| Bat → Lv1 Bowie (`DEF 4`, `12 HP`) | `11` → spread `range 2` → **`9–11`** | `floor(11×230/256)=9` → **`7–9`** | One hit puts Bowie in lethal range of any follow-up Ooze/Rat hit; two Bat hits defeat him. |
| Bat → Lv1 Jaha (`DEF 7`, `9 HP`) | `8` → spread `range 2` → **`6–8`** | `floor(8×230/256)=7` → **`7`** | Two ordinary Bat hits defeat even the highest-DEF Level 1 frontliner. |
| Bat → Lv3 Jaha (`DEF 10`, `12 HP`) | `5` → spread `range 1` → **`5`** | `floor(5×230/256)=4` → **`4`** | Survives two Bat hits (`12 → 7 → 2` or `12 → 8 → 4`), **unless** stacked with central enemies or `SLEEP` removes a turn. |
| Lv3 Jaha (`ATT 16`) → Bat (`DEF 8`, `11 HP`) | `8` → spread `range 2` → **`6–8`** | `floor(8×230/256)=7` → **`7`** | Even a grown Jaha needs **two landed hits** (or a second attacker) to finish the Bat. |

- **Turn order & `SLEEP` compounding:** `HUGE_BAT` has `AGI 8` (`spread = floor(8/8) = 1`, so score
  `8 + RNG(3) − 1 = 7..9`), beating `OOZE` (`4..6`) and often acting **before** early allies (`AGI 4–8`).
  When `CRITICAL_SLEEP` inflicts `SLEEP`, `ExecuteIndividualTurn` routes the victim to `NoAction`
  until recovery—removing either a damage dealer or Sarah's `HEAL 1` (`3 MP`, `range 0–1`) for one
  or more individual turns. Exact `HUGE_BAT` physical-dodge and `CRITICAL_SLEEP` trigger odds beyond
  the confirmed hovering-dodge (`RNG(8)==0`) and `SLEEP 1` spell contracts remain **Unknown**.

## 4. Two Conditional Responses and Tradeoffs

1. **Inferred response — hold south of `Y = 15` and neutralize the Bat + approaching `15/15` vanguard first.**
   Keep all four allies at `Y >= 16` so Region 0 (`X0–19, Y0–15`) stays uncrossed while letting
   `HUGE_BAT 130` and the central `15/15` enemies close toward a compact formation where Sarah can
   reach the front line with `HEAL 1` (`3 MP`) and multiple attackers can finish the 11-HP Bat in
   one round before a second `CRITICAL_SLEEP` swing.
   - *Tradeoff:* Slower advance; if `HUGE_BAT 130` and `OOZE 133` / `HUGE_RAT 131` arrive in the
     same round from opposite quadrants (southwest vs. northwest), the party must screen Sarah and
     Bowie against `FLYING` reach rather than assuming terrain bottlenecks hold the Bat back.
2. **Inferred response — push northwest early to thin `OOZE 133`/`132` and `HUGE_RAT 131` before the Bat joins.**
   Commit frontliners toward `(14,16)` and `(13,12)` early to eliminate one or two ground enemies
   before the Bat crosses from `(8,26)`, reducing simultaneous incoming attacks.
   - *Tradeoff:* Crossing onto `Y <= 15` triggers **Region 0 (`F90`)**, activating northern
     `HUGE_RAT 128` and `OOZE 129`; if the Bat catches an isolated rear ally (especially Sarah or
     Bowie) or inflicts `SLEEP` on an overextended frontliner, recovery reach breaks down.

## 5. Remake Status, Evidence Boundaries, and Open Unknowns

- **Confirmed in the remake (separate from original evidence):** In the current local private
  campaign ([pre-voyage campaign](../../../../remake/docs/application/pre-voyage-campaign.md#ordinary-new-game-through-the-battle03-return),
  [capability status](../../../../remake/docs/capability-status.md#campaign-feature-trace)),
  Battle03 is playable from ordinary New Game through Yeel (`F72` follower) or direct Map66 zone
  entry, with `EGRESS` (`8 MP`) and defeat returning to Yeel (`Map5`), sleep clearing on living
  allies at return, and victory returning to `Map66` toward Hawel's house. The remake does **not**
  implement original `F503` completed-repeat enemy upgrade substitutions.
- **Unresolved Unknowns (non-blocking for this L2 reading):** Natural player levels/equipment/HP
  arriving from Battle02; exact terrain-cell movement paths on `BattleTerrain03` chosen by AI
  `MOVE1` across turns; exact `CRITICAL_SLEEP` and flying-target dodge probability branches for
  `HUGE_BAT`; completed-repeat airborne overread outcomes; and original hardware timing/save
  durability. None requires a new simulator or capture run to guide the player's south-hold vs.
  early-push choice.

**Primary English L3 owners:**
[Battle03 initialization/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) ·
[Battle02→03 admission](../chapters/grans-opening/battle02-outcome-through-battle03.md) ·
[Battle03→04 outcome](../chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[Combat resolution](../../contracts/battle/combat-resolution.md) ·
[Battlefield navigation](../../contracts/battle/battlefield-navigation.md) ·
[Battle control lifecycle](../../contracts/battle/battle-control-lifecycle.md)
