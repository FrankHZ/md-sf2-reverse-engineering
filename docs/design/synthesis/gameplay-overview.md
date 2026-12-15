# Gameplay Overview and System Boundaries

Why put a Medical Herb in Jaha's pack? He can patch himself up when
Sarah cannot reach him in time. But if he uses it, who will finish off the enemy? That
decision starts in town and can put a replacement herb or a visit to the church at the top
of your list when you get back.

## Follow the loop and choose a reading depth

### Exploration: moving, facing and discovering a result

Face a resident to speak, or face a chest to search it. If Bowie's four slots are full,
another eligible member can take the item. If nobody has room, the chest closes and you can
try again after making space. Buying supplies costs gold as well as pack space. Which shops
and services are open depends on the place and the story so far.
[Map Design Principles](themes/map-design-principles.md) · [Items and services](themes/progression-and-economy.md)

### Who will have the herb when it matters?

Getting the herb into somebody's pack solves only half the problem. Someone following Bowie
may be a travelling companion, and a member of the force can be in reserve. Check who will
actually fight. An active Jaha can carry the herb and keep his Short Axe equipped. He can
then decide between healing himself and swinging the axe when he sees how the fight develops.
[Party and roster](../contracts/party/party-roster-state.md)

### When Jaha misses, should he heal or swing again?

Take the [Battle02 example](analyses/battle02-first-contact.md) on Normal with its
[four healthy level 1 allies](../../../remake/reference/inputs/battle01-to-battle02-party.json).
What follows is an **Inferred** exchange under **Confirmed** rules. Suppose the southern
Huge Rat advances to `(10,13)`. Jaha steps onto the plains and misses. Sarah acts
while he is still at full HP. Then the rat hits him for 4, leaving him at **5 of 9 HP**.
Assume ordinary single hits, unchanged stats, no counters and no other damage.

The rat still has all 10 HP. When Jaha acts again, even a successful ordinary attack will
only take off 5. What can he afford to do before the rat strikes again?

- **Use the herb.** Jaha recovers the missing 4 HP without spending MP. He uses up the herb
  and his action. The rat still has 10 HP.
- **Attack.** If he hits, one more such hit could finish the rat. Another ordinary hit from
  the rat would leave Jaha at 1 HP, still alive for Sarah to heal. Had he fought on the path,
  two such blows would have brought him from 9 to 4 to 0. Sarah would have to act sooner.

From her starting square Sarah is out of range. On her turn, if Jaha is alive and the way
is clear, she can move alongside him and cast HEAL 1 for 3 MP.
If she gets there between the blows, Jaha can keep attacking on either terrain and save
the herb. The rat might also go after Sarah. Check the actual positions and turn order
before counting on her help.
[Medical Herb rules](../../../remake/docs/domain/gameplay-rules.md#ordinary-medical-herb-battle-action) · [Tactical Battle Loop](themes/tactical-battle-loop.md)

### Back in town, what needs replacing?

Even if the rest of the force wins, check on Jaha. Victory restores HP and MP for eligible
allies. It won't replace a spent herb or revive a fallen Jaha. If he fell, paying the church to
raise him leaves less gold for supplies. If he survived and kept the herb, he can carry it
into the next fight. While the battle is still underway, even a level gain may leave him
needing that herb. A level can unlock a spell or raise maximum HP or MP, but the increase
itself leaves current HP and MP unchanged.
[Church services](themes/progression-and-economy.md#church-recovery-promotion-and-saving) · [Level-up rules](../contracts/party/level-up.md)

If victory looks unlikely, the cost of trying again matters. Ordinary defeat restores
Bowie's HP and halves gold, rounded down. When retreat is available, EGRESS costs MP or
an Angel Wing is consumed. You keep the gold that defeat would cost, but still have to
earn the victory reward. Special battles can have their own aftermath.
[Outcomes and exceptions](themes/tactical-battle-loop.md#victory-defeat-and-admitted-retreat-leave-different-state)

Walking again after a battle tells you where the party is *now*. Resuming later depends on
what you saved. The original has two save slots and separate rules for suspended battles.
Survival across power loss remains **Unknown** here. In the remake, an eligible save on foot
records this visit, including Bowie's position. An eligible battle save returns to the ally
who was ready to move.
[Original save rules](../contracts/system/save-system.md) · [Field save](../../../remake/docs/application/opening-session-lifecycle.md#unified-settled-field-snapshots) · [Battle continuation](../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary)

For a longer journey, [Taros and the Caravan](themes/story-progression.md#worked-example-taros-and-the-caravan)
follows a discovery through a conversation, a weapon choice and a new way to travel.
Other chapters follow the [world and story](themes/story-progression.md#read-story-content-in-segments).

## The first journey you can play in the remake

The [first private remake milestone](milestones/map3-battle01-readiness.md#accepted-current-milestone)
follows a specific route from Map 3 through the story scenes and Battle01 victory until
Bowie can walk again. It begins at a controlled starting point. The
[original winning route](../../research/chapters/grans-opening/map3-messenger-acceptance.md#native-victory-and-stable-field-readiness)
and [return to movement](milestones/map3-battle01-readiness.md#accepted-original-frontier)
have separate [evidence limits](../../../remake/docs/evidence/retained-comparisons.md#accepted-composition-review).
See the [coverage guide](../../research/story-content-coverage.md#four-different-frontiers)
and [current remake](../../../remake/docs/capability-status.md#campaign-feature-trace) for later play.

The [vision](../game-vision.md#fidelity-and-modernization) explains how controls, pacing and
guidance fit this loop. Its [open product decisions](../game-vision.md#open-product-decisions)
cover proposals. The [design map](../design-map.md) leads to individual rules.
