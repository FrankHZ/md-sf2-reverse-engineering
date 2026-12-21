# L2 · Art, Audio, and Original/HD Experience

Kazin chooses **BLAZE 1**. You hear the menu click, then the spell and the hit.
If you turn off the music, switch to Original artwork or skip the close-up altogether,
**how can you still tell who cast the spell, who took the hit and what it cost?**

<a id="1-visual-identity-and-accepted-modernizations"></a>

## Follow the action from the board to the result

Before the cast, the cursor and [target card](ui-and-modernization.md) tell you who is
in reach. During a close-up, the caster's pose and the flame on the recipient's side connect
the two characters. The result text and changing gauges settle the question of damage.

In one [Battle06 example](../../../../remake/docs/godot/audio.md#volume-boundary-observations) with Music at
0%, Kazin's MP went from **17 to 15** and the enemy's HP from **16 to 10**. Those six points
belong to that particular cast. The flame alone cannot tell you how much damage to expect.

To soften bright effects, **Reduced flash** dampens supported flashes while preserving the
action's timing. To stay on the board, turn **Battle animations** off. Starting with the
next action, the cards and result reader stay in view, the battlefield music continues if
audible and result sounds still follow Battle effects.
[Battle animation controls](../../../../remake/docs/godot/battle-ui-composition.md#battle-animations-setting-2439) ·
[Spell presentation](../../../../remake/docs/godot/spell-presentation.md)

<a id="2-original-vs-hd-mode-resolution-density-and-graceful-fallback"></a>
<a id="3-representative-examples-of-current-presentation-and-boundaries"></a>

## What should change when you switch to HD?

The [current scope](../../../../README.md#project-goals) preserves both graphics modes.
New HD artwork and palette expansion are on hold. Missing HD coverage still falls back to Original.

Look at the same figures on the same squares. **Original** and **HD** choose the density
of available artwork. Window size determines how much screen space the game uses. Menus,
gauges and English or Chinese text have their own layout. A denser sprite has the same
facing, footprint and reach. The point is to keep the action recognizable even where
coverage changes. [Remake vision](../../game-vision.md#fidelity-and-modernization)

In [battle close-ups](../../../../remake/docs/godot/battle-scenes.md#graphics-variants), a body needs
a complete group of frames to switch to HD. Its weapon has a group of its own. If the weapon
lacks an optional HD set, it can use Original while the body stays HD. The weapon still
passes in front of or behind the wielder as the pose calls for.

The same principle explains two very different views outside battle.

- The [Title and Witch](../../../../remake/docs/content/hd-rollout.md#entry-layers-2179) share six layers,
  including the Witch's blinking and speaking expressions. If even one optional HD layer is
  absent, all six use Original.
- On the [world map](../../../../remake/docs/content/hd-rollout.md), terrain and portraits can switch
  independently. You may see HD water before the voyage and an HD portrait over Original
  terrain elsewhere. The opening storm also uses Original where optional HD art is absent.

**A missing flame is a different question.** Use a Shining Ball and you get the item gesture
without the BLAZE overlay, even with animations on. Medical Herb, Blizzard, Fairy Powder and
Fairy Tear also deliberately use the item gesture alone. Enemy breath depends on the spell.
[Battle27's Wyvern](../../../../remake/docs/application/battle27-tristan-approach.md) has shown FLAME 1 in
play. Enemy SNOW 1–3 remain unavailable. Changing graphics mode cannot add those actions.
[Spell and item effects](../../../../remake/docs/godot/spell-presentation.md)

<a id="4-three-bus-audio-muting-and-recording"></a>

## Which sound would you miss?

Try following Kazin's cast by ear. In that example, the menu remained audible
with only system effects enabled. With only battle effects enabled, the spell and impact
came through. Muting all three silenced the output while the game still registered the cast
and hit. The menu and the attack are separate parts of the same decision.

| In Settings → Audio | What you turn down |
| --- | --- |
| Music | Background music and short musical cues, including joining the party and promotion |
| System & exploration effects | Menu confirmation and return, even in battle, plus speech syllables, doors and warps |
| Battle effects | Battlefield movement, strikes, spells, level-up sounds, defeats and retreat |

Adjust each row in 10-point steps from 0% to 100%. Back keeps the draft. Choose **Apply**
on the Settings page to hear the new mix. For an [effects-only recording](../../../../remake/docs/godot/audio.md#effects-only-recording),
put Music at 0% and leave both effects rows audible. A silent fanfare still takes its usual
time before the story continues. Fast text works differently. Skipped letters lose their
speech sounds while a syllable already playing can finish.
[Audio delivery](../../../../remake/docs/godot/audio.md) ·
[Recording setup](engine-content-and-debug.md#record-a-video-with-only-sound-effects)

<a id="5-preserving-original-style-vs-content-adaptations-vs-engine-fixes"></a>

## Can you tell where the voyage ends?

The same test works for a story scene. Even if you skip the dialogue, you should be able to
see why everyone goes ashore. The campaign defaults to the original crossing.
The optional `continuous-voyage@4` Mod joins the middle of the crossing from Grans to
Parmecia into one continuous passage, keeping the dock departure and the transition to
the damaged ship's hold. The following observations concern the adaptation. In [two HD runs](../../../../remake/docs/application/continuous-voyage-design.md),
one read normally and one using Cancel, the bow reached land before the view changed.
The coast was still empty where New Granseal would later stand.

A year later, seeing everyone inside the castle depends on a different cue. The map hides
the roof as the interior loads so the gathering is visible from the start. The
[castle assembly](../../../../remake/docs/application/new-granseal-east-shrine.md#year-later-assembly-display)
shows this shared rule at work in one scene. These observations establish what was visible.
How well the crossing flows or how comfortable the mix feels to players remains **Unknown**.

<a id="6-basis-technical-boundaries-and-contributor-links"></a>

## If your copy looks or sounds different

Check which artwork and cues your installation uses. Prepared tracks may have no active
scene, and an authored cue such as `SFX_BOOST` has a different origin from an original
silent slot. A new media selection affects development runs that use it and future exports.
It leaves existing installations, running games and pinned older launchers alone.
[Asset production guide](../../../../remake/docs/content/asset-production-guide.md) ·
[Media workflow](../../../../remake/docs/content/asset-pipeline-workflow.md) · [Presentation](../../../../remake/docs/godot/presentation.md)

Source-derived art and audio stay private. Public builds require project-authored or suitably
licensed assets. [Profiles and trust](../../../../remake/docs/content/profiles-and-trust.md#redistribution) ·
[Distribution limits](../../../../remake/docs/content/presentation-assets.md#product-design-and-distribution-limit) ·
[Original graphics](../../../research/presentation/technical-graphics.md) ·
[Design boundaries](../../documentation-roadmap.md#three-layer-boundary)

[Design map](../../design-map.md) · [简体中文](../../zh-CN/synthesis/themes/art-and-audio.md)
