# Battle03: Containing the First Flier Before Pushing North

[中文](../../zh-CN/synthesis/analyses/battle03-first-flier.md) ·
[Per-Battle Index](battle-design-index.md) ·
[Battle04: Same Terrain, Inverted Ambush](battle04-galam-ambush.md) ·
[Pre-Voyage Coverage](pre-voyage-battle-model-coverage.md)

**Player problem (Inferred):** On the road to Hawel's house, a small early party meets its **first
flying opponent**—a fast, hard-hitting Huge Bat that ignores ground movement penalties and can
inflict Sleep on critical hits—while three ground enemies already advance from the northwest and
two more wait behind a northern trigger line (`Y <= 15`). Even if the player spoke with Kazin in
Yeel, **Kazin only walks behind the party on the map and does not join this fight**. The core choice
is whether to hold south of `Y = 15` to remove the bat and approaching vanguard together, or push
north early into the central ground group at the risk of waking the northern pair and splitting
healing reach.

## 1. Battlefield Setup, Party Roster, and Stakes

**Confirmed:** from the original first-visit encounter setup
([Battle03 initialization/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md),
[Battle02→03 admission](../chapters/grans-opening/battle02-outcome-through-battle03.md),
[Battle03→04 outcome](../chapters/grans-opening/battle03-outcome-through-battle04.md)):

- **Arena and shared terrain:** The fight plays on a `22×30` battle area on the Grans overworld
  road (the same terrain layout later reused in reverse for [Battle04](battle04-galam-ambush.md)).
  All coordinates below are battle-local within that `22×30` grid.
- **Party size (Kazin does not fight):** Although the encounter reserves up to 12 southeast deploy
  tiles (`X15–18, Y19–24`), a standard pre-Hawel party brings at most **4 active allies** (Bowie,
  Sarah, Chester, Jaha; any ally already at `0 HP` stays out unless revived beforehand). Visiting
  Yeel lets Kazin follow the party on the field, but he does not enter battle until after Hawel's
  house.
- **Clear and retreat stakes:** There is no enemy leader shortcut—all **6** enemies must be
  defeated to win, and Bowie reaching `0 HP` ends the fight in defeat. Ordinary full battle EXP
  applies (unlike Battle01's half-EXP rule). Fresh entry sets Yeel as the return point even if the
  player skipped visiting Yeel first; retreating with `EGRESS` or an `Angel Wing`, or losing,
  returns to the current retreat town without clearing the encounter.

## 2. Enemy Roles, Directions, and Activation Pressure

**Confirmed** on Normal difficulty (first visit): none of the six enemies cast spells, and all attack
at melee range (`1–1`), but their starting directions and trigger boundary split the map into two
waves:

| Role | Count & start area | HP | Normal ATT | DEF / AGI / MOV | Key tactical traits | When they engage |
| --- | --- | ---: | ---: | --- | --- | --- |
| **Huge Bat** (flier) | 1 — southwest `(8,26)` | 11 | **15** | `8 / 8 / 6` | Flying movement (ignores ground slowdowns); wind weakness; critical hit can inflict Sleep; held Herb cannot be used to heal itself | Active from Round 1 |
| **Huge Rat** (fast ground) | 1 active — northwest `(13,12)`<br>1 reserve — far north `(6,7)` | 10 | 12 | `8 / 7 / 6` | Fast ground movement (`MOV 6`) | Central rat active Round 1; northern rat wakes when any ally reaches `Y <= 15` |
| **Ooze** (slow ground) | 2 active — center-west `(9,14)`, `(14,16)`<br>1 reserve — far north `(5,8)` | 9 | 11 | `6 / 5 / 4` | Slow ground mover; resists ice, weak to fire | Two central oozes active Round 1; northern ooze wakes when any ally reaches `Y <= 15` |

Three layout facts drive the tactical tension:

1. **Two-angle opening pressure:** Four enemies move from Round 1—the **Huge Bat** sweeps in from
   the **southwest** unrestricted by rough ground, while two **Oozes** and a **Huge Rat** close from
   the **northwest**.
2. **The `Y = 15` northern line:** The two far-north reserves (`(6,7)` and `(5,8)`) stay on local
   standby around their anchors until any ally steps into `X0–19, Y0–15`. Because every ally starts
   at `Y19–24`, **the northern pair starts dormant**. Advancing past the nearer Ooze at `(14,16)`
   toward the northwest Rat crosses `Y = 15` and adds both reserves to the fight.
3. **No self-healing from the Bat's Herb:** The Huge Bat's item entry is stored as an ordinary
   unequipped Herb that enemy AI cannot use, so the player does **not** need to play around an enemy
   self-heal (nor expect a guaranteed Herb drop).

## 3. Decision-Changing Numbers: Why the Bat Shifts Risk

**Bounded assumption:** Normal difficulty, first entry, Bowie/Sarah/Chester/Jaha alive, ordinary
single physical hits under the
[combat resolution contract](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline)
(`max(ATT − DEF, 1)`, truncated by `256/256` on `0%` land effect or `230/256` on `10%` land effect,
then two downward random draws of `0..floor(damage/8)`). Because natural player levels arriving from
Battle02 are **Unknown**, compare two explicit reference loadouts rather than inventing a "typical"
party:

- **Level 1 floor** (controlled baseline [`battle01-to-battle02-party.json`](../../../../remake/reference/inputs/battle01-to-battle02-party.json)):
  Bowie `12 HP / DEF 4 / ATT 9`, Sarah `11 HP / DEF 5`, Jaha `9 HP / DEF 7 / ATT 14`.
- **Carried post-Battle02 snapshot** ([`yeel-to-battle03-return-v1`](../../../../remake/reference/inputs/yeel-to-battle03-party.json)):
  Bowie Lv3 `16 HP / DEF 6 / ATT 11 / AGI 7`, Sarah Lv2 `12 HP / DEF 6 / MP 11 / AGI 6`, Jaha Lv3
  `12 HP / DEF 10 / ATT 16 / AGI 6`.

| Conditional exchange (Huge Bat: Normal `ATT 15`, `11 HP`, `DEF 8`) | `0%` land effect | `10%` land effect | Tactical consequence (**Inferred**) |
| --- | --- | --- | --- |
| Bat → Lv1 Bowie (`DEF 4`, `12 HP`) | **`9–11`** | **`7–9`** | One hit puts Bowie in lethal range of any Ooze/Rat follow-up; two Bat hits defeat him. |
| Bat → Lv1 Jaha (`DEF 7`, `9 HP`) | **`6–8`** | **`7`** | Two ordinary Bat hits defeat even the highest-DEF Level 1 frontliner. |
| Bat → Lv3 Jaha (`DEF 10`, `12 HP`) | **`5`** | **`4`** | Survives two Bat hits (`12 → 7 → 2` or `12 → 8 → 4`), **unless** stacked with central enemies or Sleep removes a turn. |
| Lv3 Jaha (`ATT 16`) → Bat (`DEF 8`, `11 HP`) | **`6–8`** | **`7`** | Even a grown Jaha cannot one-shot the Bat; finishing it in one round takes multiple attackers. |

- **Initiative and Sleep risk:** With `AGI 8` (turn-order score `7..9`), the Bat outruns Oozes
  (`4..6`) and frequently acts before early allies. A Sleep critical removes an ally's turns until
  recovery—which either strips Sarah's `HEAL 1` (`3 MP`, range `0–1`) or strands a damaged
  frontliner. Exact Bat flying-dodge and Sleep-critical odds beyond the committed contracts remain
  **Unknown**.

## 4. Two Conditional Responses and Tradeoffs

1. **Inferred response — hold south of `Y = 15` to isolate and remove the Bat and approaching vanguard first.**
   Keep every ally at `Y >= 16` so the northern pair stays dormant while letting the Huge Bat and
   the three active ground enemies close into a compact formation. Sarah stays within range of
   `HEAL 1` (`3 MP`), and multiple attackers can focus the 11-HP Bat down in one round before it
   lands a second swing or a Sleep critical.
   - *Tradeoff:* Slower tempo; if the southwest Bat and northwest ground enemies arrive in the same
     round from opposite angles, melee units cannot rely on terrain bottlenecks to block a flier and
     must actively screen Bowie and Sarah.
2. **Inferred response — push northwest early to thin the central ground group before the Bat arrives.**
   Send durable frontliners northwest early to cut down an Ooze or the central Huge Rat before the
   Bat crosses from `(8,26)`, reducing simultaneous incoming attacks when it reaches contact.
   - *Tradeoff:* Stepping onto `Y <= 15` immediately wakes the northern Rat and Ooze; if the Bat
     catches an isolated backliner (especially Bowie or Sarah) or puts an overextended frontliner to
     Sleep, the party loses healing cover and faces all six enemies at once.

## 5. Remake Status, Evidence Boundaries, and Open Unknowns

- **Confirmed in the remake (separate from original evidence):** In the current local private
  campaign ([pre-voyage campaign](../../../../remake/docs/application/pre-voyage-campaign.md#ordinary-new-game-through-the-battle03-return),
  [capability status](../../../../remake/docs/capability-status.md#campaign-feature-trace)),
  Battle03 is playable from ordinary New Game through Yeel (Kazin following without fighting) or
  direct overworld entry, including `EGRESS` (`8 MP`) and defeat returning to Yeel, Sleep clearing
  on living allies after battle, and victory continuing toward Hawel's house. Completed-repeat
  random enemy upgrades from the original game are **not** implemented in the remake.
- **Evidence boundary & open Unknowns:** This analysis covers **first entry on Normal difficulty**;
  original completed-repeat enemy substitution rules (including an unverified airborne-upgrade edge
  case) stay outside scope in the linked research owner. Natural player levels/equipment from
  Battle02, exact cell-by-cell AI routing on this terrain, exact Bat Sleep-critical and flying-dodge
  probabilities, and original hardware timing/save durability remain **Unknown** and do not block
  the south-hold vs. early-push choice above.

**English L3 owners:**
[Battle03 initialization/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) ·
[Battle02→03 admission](../chapters/grans-opening/battle02-outcome-through-battle03.md) ·
[Battle03→04 outcome](../chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[Combat resolution](../../contracts/battle/combat-resolution.md) ·
[Battlefield navigation](../../contracts/battle/battlefield-navigation.md) ·
[Battle control lifecycle](../../contracts/battle/battle-control-lifecycle.md)
