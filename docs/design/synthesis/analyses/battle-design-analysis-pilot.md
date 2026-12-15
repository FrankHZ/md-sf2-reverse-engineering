# Battle Design Analysis: Battle01, Taros and Chessboard

A frontliner can reach the next enemy. Should the rest of the party follow?
In the tower, one ally can wake trouble for all three. At the shrine, nearly
everyone can help clear the way, but only Bowie can make the ordinary attack
that hurts Taros. On the chessboard even a glancing hit can bring another
piece into the fight.

**Inferred** from the pinned USA encounter rules. Assume living, active allies,
equipped weapons, and enough MP or items for the actions discussed. Use the
[Tactical Battle Loop](../themes/tactical-battle-loop.md) to check legal targets and
[Progression and Economy](../themes/progression-and-economy.md#party-development)
to check who can help. Actual paths, turn order, party growth and successful
timing are **Unknown**. The choices imply no fixed route or original author intent.

## Battle01: commit the small force together

Bowie, Sarah and Chester start side by side at `(8,18)`, `(9,18)` and `(7,18)`
in a 16×20 tower battle. All [six Gizmos](../../../research/chapters/grans-opening/battle01-placement.md)
hover and have base HP 5, ATT 7 and DEF, AGI and MOV 5. They look interchangeable,
but four use `ATTACKER1` and two `ATTACKER2`, with three overlapping regions
between them. No leader kill will spare you the task of defeating all six.

**Confirmed in a controlled test:** the three starting positions trigger no
region. [Moving Bowie directly to `(8,12)`](../../../../tests/fixtures/h3/battle01-region-activation-v1.json)
triggers all three and activates all six Gizmos. That relocation says what
can change when one ally advances. It gives no walking route or attack order.
Even waiting enemies can [enter the round](../../../../tests/fixtures/h3/battle01-turn-order-v1.json).

**Inferred:** before sending one attacker ahead, find a place the second can
attack from and one Sarah can reach to heal. If either is blocked, stop short
or spend an action on `HEAL 1` or a carried Medical Herb before going farther.
You give up an attack and spend MP or an item, but Bowie falling ends the
fight even if the others survive. If both can follow, concentrating attacks
can remove a Gizmo before it acts again. Staying together costs ground and
can crowd out the very tile you need.
[Opening battle and recovery](../chapters/grans-opening/opening-through-battle01.md#6-winning-battle-and-the-after-program) ·
[Movement and occupancy](../../contracts/battle/battlefield-navigation.md#movement-initialization-and-admission)

## Taros / Battle18: support an equipped specialist

In the tower either attacker could finish a wounded enemy. Here the first
question is **who has the sword equipped?** [Taking the Achilles Sword](../chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md)
puts it in someone's inventory. For the ordinary physical attack, Bowie himself
must [equip it](../themes/progression-and-economy.md#carried-gear-becomes-an-equipped-contribution).
At attack setup, Battle18 checks Bowie0, `ATTACK`, target `TAROS88` and
`GetEquippedWeapon(0)` returning Achilles61. A spell, item use or another
attacker cannot satisfy that check. Passing it still leaves the hit to resolve.
[Attack and damage rules](../../contracts/battle/combat-resolution.md)

The [26×32 shrine](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md)
has twelve possible allied starts at `X11–13, Y27–30` and Taros at `(12,8)`.
None of the starts hits the five regions. Yet Taros, his guards at `(11,9)`,
`(13,9)` and `(14,10)`, and enemies at `(5,24)`, `(19,21)` and `(16,19)`
can all act without those triggers. The thirteen supporting enemies include
two Master Mages with `BLAZE 2`, a Black Monk with `HEAL 2` and `BLAST 1`,
three flying Gargoyles, two Arrow Launchers that shoot at exactly two tiles,
three Golems and two Soulsowers that can stun. The Monk's healing check needs 5 MP but returns
`HEAL 1`. No particular cast or target is guaranteed.

**Inferred:** clear reachable threats first if they can cut Bowie off from
healing. This costs actions, and a detour may activate more enemies. Once
Bowie can attack with support, it may pay to leave guards alive. If Bowie
survives, [defeating Taros can clear them](../../../research/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md)
through the leader rule. Keep the healer close enough to help but check who
else could be caught in the same spell. Even at MOV 0 Taros gets two entries
per round, has physical range 1–2 and can use his sword for `BOLT 2` at range
1–3 with radius 2. Winning grants no guaranteed sword drop. Acquiring the
Caravan and boarding it are separate steps.

## Chessboard / Battle22: choose when to widen the fight

King at `(15,5)` offers another leader victory. But before committing to him,
check **which pieces your attacks will bring into play**. On the [30×30 board](../../../research/chapters/southern-travel-creed/battle22-initialization-and-roster.md)
the twelve allied starts span `X13–23, Y17–18`. All sixteen pieces are already
on `X9–23, Y5–6`. There are no activation regions. Seven can try ordinary
commands from the start. The other nine use [`SWARM`](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md).

| What changes | What the next waiting check sees |
| --- | --- |
| Wound a waiting piece | Below full HP it can act normally. Healing it to full can restore waiting. |
| Defeat the Pawn at `(13,6)` or any non-Pawn | The count rises. At 1, 3 and 6 counted defeats, further groups can act even at full HP. |
| Defeat any of the other five Pawns | One fewer threat, no increase. The check counts zero HP only in slots 128–138, omitting 139–143. |

**Inferred:** if only one wing is within reach, finish a local threat instead
of chipping several waiting pieces. A nearby uncounted Pawn can be worth more
than a distant target. But a Bishop can heal, and even a single counted defeat
can release other pieces. Check the range of the next threats before spreading out.

Six Pawns fight adjacent, two Knights reach 1–2 and two Rooks 2–3. Three Queens
have `FREEZE 2` and two Bishops have `BLAST 2` and up to `HEAL 3`. King has
`BLAZE 2` and two entries per round. If you can sustain a direct attack through
that coverage, [King's defeat with Bowie alive](../../../research/chapters/southern-travel-creed/battle22-outcomes-and-desktop-return.md)
can clear the rest. His starting point guarantees neither an open lane nor
a stationary target. Winning and actually receiving the Cotton Balloon are
separate events.

In the tower, wait for help if the lead attacker would be alone. At the shrine,
give Bowie the help he needs even if other enemies remain. On the board, check
who else will get to act as a result of the very attack you are supporting.

## Evidence review and what this pilot leaves open

Battle-local coordinates describe positions. Reach still depends on terrain,
movement type and occupancy. The linked encounter studies use USA SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`. The shared rules cover
[encounter data](../../contracts/battle/battle-encounter-definition.md#pre-contract-evidence-audit)
([formation fixture](../../../../tests/fixtures/h2/battle-spriteset-data-static-v1.json)),
[terrain](../../contracts/battle/battlefield-navigation.md#canonical-battlefield-state)
([decoding](../../../../tests/fixtures/h2/battle-terrain-decode-v1.json)) and
[fresh entry and scheduling](../../contracts/battle/battle-control-lifecycle.md#entry-and-round-scheduling)
([battle loop](../../../../tests/fixtures/h2/battle-loop-static-v1.json)).
The specific formations and waiting rules come from the individual battles above.
[Scope of the three examples](../../documentation-roadmap.md#bounded-battle-design-analysis-pilot)

[中文](../../zh-CN/synthesis/analyses/battle-design-analysis-pilot.md) ·
[Design index](../../../README.md#design) · [Chinese reading entry](../../../README.zh-CN.md)
