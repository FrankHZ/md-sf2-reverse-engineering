# L0 · Remake Vision

The Achilles Sword can sit in another party member's pack and still prompt an offer from Rohde.
Leave it there and Bowie cannot hurt Taros with an ordinary attack. **The remake aims to keep
that pleasure of discovery alive long after you open the chest.**

In Ribble, use the Wooden Panel from the right spot facing the tree and a passage opens.
The sword still lies in a chest. Someone needs a free slot to take it. When Rohde
first looks for the sword, any member of the force can be carrying it. You can turn down his
proposal. Accept and he travels with you, opening the way to the encounter with Taros.

Now the distinction between carrying and equipping the sword matters. Only Bowie with the
Achilles Sword equipped can damage Taros with an ordinary attack. Who will clear a path for
him? How far can he advance and still get help? The first victory brings the Caravan. Once
you board it, the reward for solving a puzzle in town is a new way to travel.
[Taros and the Caravan](synthesis/themes/story-progression.md#worked-example-taros-and-the-caravan) · [Supporting Bowie](synthesis/analyses/battle-design-analysis-pilot.md)

The [research project](../../README.md#project-goals) uses the remake to test how these rules fit
together. Try talking to Rohde while another member carries the sword, then compare Bowie's attacks
with and without it equipped. The original evidence decides which rule we document. Playing the
reconstruction helps us notice missing conditions.

## Fidelity and modernization

The USA retail game sets the reference for who can act, what it costs, what can go wrong and
where play resumes. For a choice like Bowie's, the remake should make it easy to see what he
has equipped and to survey the approach. Deciding when to send him in belongs to the player.
The [gameplay overview](synthesis/gameplay-overview.md) follows one such choice from town to battle and back.

**Finding your way.** Before boarding the ship, optional guidance can recall an objective
already disclosed and point to its destination when known. You can leave it off and explore.
When you act, localized labels accompany icons, the selection stays visible and the interface
explains costs and refusals. The documented scope supports English and Simplified Chinese.
The first private milestone uses default keyboard layout A with C as a supplemental option.
[Guidance](../../remake/docs/godot/objective-guidance.md) · [Visual design](../../remake/docs/godot/ui-design-language.md) · [Keyboard scope](../decisions/0010-map3-battle01-product-acceptance.md#current-keyboard-scope)

**Time to think.** During an ally's movement you can undo a tentative move and inspect terrain
and known units. Open the battle Map from empty ground for a wider view. Close inspection and
the same ally still has a turn. If you need a longer break, supported battles allow saving
when that ally is ready to move at the starting square. Continue returns to that choice.
In a supported field scene, save on foot when ready for input to keep the party's position
and the people present. Finish the scene, disembark or let an action resolve before saving.
[Inspection and Map](../../remake/docs/godot/presentation.md#battle-inspection-and-on-demand-map-1633) · [Battle continuation](../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary) · [Field snapshots](../../remake/docs/application/opening-session-lifecycle.md#unified-settled-field-snapshots)

**Setting the pace.** Reveal a line of dialogue and it still waits for acknowledgement.
Where battle-entry skip is available, required events still happen before you take control.
Battle Speed adjusts eligible messages while preserving combat results. Hold Accelerate
(default Shift) during eligible travel and battle for 1.5× speed by default, up to 3×.
Release to return to normal speed.
[Text and speech](../../remake/docs/godot/audio.md#accepted-fast-text-speech-policy) · [Battle entry](../../remake/docs/application/session-and-programs.md#battle-entry-skip-agreement) · [Battle Speed](../../remake/docs/godot/presentation.md#battle-speed-and-selective-messages-1650) · [Held acceleration](../../remake/docs/godot/modernization-design.md#held-15-acceleration-1619)

The [first milestone](../decisions/0010-map3-battle01-product-acceptance.md#current-acceptance-amendment)
follows Bowie through exploration, the first battle, its scenes and effects, and back to a
field where he can walk again. Exact hardware timing, pixels and audio fall outside that goal.
You can [wait at supported prompts](contracts/milestones/map3-battle01-continuous-scenario.md#evidenced-gameplay-waits).
A [music delay](contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy)
adds no gameplay time, so the random sequence can differ from the original.

## Open product decisions

Accessing town services remotely is a proposal. Whether to offer that shortcut remains **Unknown**.
Broader guidance, release scope and any intentional rebalance need their own decisions.
New HD artwork, palette expansion and a separate AI-led presentation layer are on hold.
Existing [graphics options](synthesis/themes/art-and-audio.md) remain available. Work on legibility,
input and feedback continues.

Private content is for local use. A public build requires project-authored or suitably licensed assets. [Proposed town access](../../remake/docs/godot/modernization-design.md#local-services-and-battle-overview-1543) · [HD scope](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1699) · [Content and redistribution](../../remake/docs/content/profiles-and-trust.md#redistribution)

The [design map](design-map.md) leads from the vision to individual rules. The [campaign agreement](../../remake/docs/application/remaining-campaign-risk-baseline.md)
and [capability status](../../remake/docs/capability-status.md) describe which parts of the journey the current remake supports.
