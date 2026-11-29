# L2 · Art, Audio, and Original/HD Experience

This page explains the visual and audio experience the remake aims to deliver—how **Original** and
**HD** artwork coexist cleanly, what each **Audio** volume slider controls, how presentation
preservation differs from modern content adaptations and engine fixes, and where current coverage
or human review still stops. For asset dimensions, file bindings, and producer commands, see the
[Asset Production Guide](../../../../remake/docs/content/asset-production-guide.md).

## 1. Visual Identity and Accepted Modernizations

The remake aims to keep the recognizable silhouette and atmosphere of *Shining Force II*: legible
character sprites on tactical grids, expressive talking portraits, dramatic battle close-ups with
distinct weapons and spells, and moody story framing from the opening storm through the Witch
menu and Grans departure.

At the same time, accepted modernizations improve comfort and readability on desktop displays
without altering core gameplay rules ([Remake Vision](../../game-vision.md#fidelity-and-modernization)):

- **Crisp desktop framing and readable text:** Modern window scaling and localized UI typography
  keep menus, stat panels, and English/Simplified Chinese dialogue clear regardless of which pixel
  art mode is chosen.
- **Optional HD artwork:** Supported scenes, terrain banks, characters, portraits, icons, and
  battle frames can be viewed in higher-density HD art while preserving original logical positions,
  facing, and hit geometry.
- **Reduced Flash (`Reduced flash`):** Softens flashing overlays on supported spell, summon, and
  appearance animations while keeping timing and combat results unchanged.
- **Independent three-bus audio control:** Separates music from system/exploration effects and
  battle effects so players can tune the mix or record gameplay without background music.
- **Smoother sea-crossing continuity:** Replaces the original multi-map voyage break between Grans
  and Parmecia with one continuous authored sea crossing while keeping the dock departure and
  ship-hold arrival transitions intact.

> **Goal vs. implementation vs. human acceptance:** Throughout this page, **design goals** describe
> what the remake aims to feel like, **implemented behavior** describes what accepted code and
> content actually run today, and **human acceptance** (whether art density, typography, scene
> composition, or audio mix feel good to players) remains **Unknown** unless explicitly recorded.

## 2. Original vs. HD Mode: Resolution, Density, and Graceful Fallback

In **Settings**, players switch between **Graphics: Original** and **Graphics: HD** (with the
on-screen note that HD uses installed artwork for supported scenes and items while everything else
uses Original). Selecting **HD** is **not** a one-click 4K redraw of the entire game.

Three separate settings and properties work independently:

1. **Display resolution & window size:** How large the game window is on your monitor. Both
   Original and HD scale cleanly to modern desktop screens.
2. **Asset density (Original vs. HD):** Whether a supported art family uses classic source-derived
   artwork or higher-density HD artwork. Switching modes never changes logical tile size, movement
   reach, collision, or combat outcomes.
3. **UI clarity & text legibility:** Menus, gauges, and localized English/Chinese dialogue fonts
   are rendered cleanly at modern screen resolution rather than being tied to Original vs. HD pixel
   art.

**Mixed artwork is expected and intentional:** HD coverage grows family by family and chapter by
chapter. When HD is chosen, any scene, map, sprite, or effect group without installed HD artwork
falls back cleanly to Original without blocking play or breaking layout. Selecting HD therefore
never implies that every frame or every layer on screen is HD.

## 3. Representative Examples of Current Presentation and Boundaries

Four everyday examples illustrate how presentation works today—and where boundaries sit:

- **Title & Witch entry (whole-scene fallback):** The Title screen and Witch menu are composed as
  a six-layer visual set. Although the content loader can read partial optional HD layers, the
  entry presenter chooses HD only when all six HD layers are present; otherwise it keeps the entire
  screen in Original so crisp HD layers and classic pixel layers never clash on the same backdrop.
- **Opening storm & world-map terrain boundaries:** The pre-title opening ships in its own
  independent media role, pairing classic opening palette scenes with HD storm-palette banks and
  effect strips where installed—falling back to Original for any bank without an HD variant. On the
  campaign world map, early pre-voyage Grans towns, overworld regions, and animated water banks
  have HD artwork, whereas later Parmecia maps outside the pre-voyage HD rollout cleanly render in
  Original.
- **Battle close-ups, weapons, spells & deliberate `NONE` items:** In battle close-ups, attacker
  and target bodies, equipped weapons, backdrops, and spell effects switch in compatible frame
  groups so an incomplete HD group falls back cleanly as a unit to Original. Equally important,
  **an absent spell animation is not always a missing asset:** following the original game,
  non-equipment consumables such as `Shining Ball`, `Blizzard`, `Medical Herb`, `Fairy Powder`, and
  `Fairy Tear` deliberately play the original Item gesture with no spell overlay (`NONE`). By
  contrast, genuinely un-admitted enemy breath or late-campaign spell effects (such as enemy
  `FLAME`/`SNOW`/`DEMON` breath rows or `ODDEYE`) remain unavailable in the current campaign rather
  than being masked with placeholder visuals.
- **Visual readability vs. audio cues:** Visuals carry spatial legality, actor identity, equipped
  gear, spell recognition, menu focus, and dialogue text; audio reinforces pacing, atmosphere, menu
  confirmation/rejection, dialogue syllable cadence, and distinct battle impacts without hiding
  undocumented gameplay rules exclusively behind sound.

## 4. Three-Bus Audio, Muting, and Recording

Open **Settings → Audio** to adjust three independent categories in 10% steps from `0%` to `100%`
(`0%` mutes that category):

| Settings label | What it controls | Everyday use |
| --- | --- | --- |
| **Music** | Title, opening, Witch, field, and battle BGM—**plus finite musical cues** such as ally-join, promotion, and item fanfares (a story or battle origin never moves a music cue off the Music bus). | Lower or mute BGM while keeping gameplay audio responsive. |
| **System & exploration effects** | Menu confirm/cancel sounds in both field and battle menus, dialogue speech syllables, doors, warps, and scripted field effects. | Keep UI feedback and world interactions audible during exploration and menus. |
| **Battle effects** | Battlefield movement, weapon strikes, spell effects, level-up cues, battlefield defeats, and retreat cues. | Balance combat impact volume separately from town/menu sound. |

- **Effects-only video recording:** Set **Music** to `0%` while leaving **System & exploration
  effects** and **Battle effects** at `100%` to capture footage with full UI and combat audio and
  no background music (see [Engine, Content & Debug](engine-content-and-debug.md#15-recording-an-effects-only-video-sfx-audible-bgm-muted)).
- **Zero volume does not skip story or music waits:** Muting a bus silences speaker output without
  stopping playback or skipping finite musical cues. Story beats that wait for a fanfare or restore
  previous BGM behave identically at `0%` and `100%`. Fast-text reveal skips speech for skipped
  letters while letting any active syllable finish cleanly.
- **Honest audio coverage boundary:** Not every original track is bound into active play, and
  human listening acceptance across the full soundtrack and SFX set remains **Unknown**. Keep five
  categories distinct: active bound cues, silent original slots, modern authored cues (such as the
  `SFX_BOOST` encounter cue, whose original waveform remains **Unknown**), prepared-but-unbound
  retail music tracks, and arbitrary SFX timer combinations (still **Unknown**).

## 5. Preserving Original Style vs. Content Adaptations vs. Engine Fixes

Not every presentation improvement belongs in the same bucket. Separating three kinds of work keeps
the remake faithful and maintainable:

- **Preserving original style:** Keeping Original mode available, retaining classic tactical
  readability and battle close-up framing, honoring deliberate `NONE` consumable item gestures, and
  keeping original BGM/SFX roles intact.
- **Modern content adaptation — Continuous Sea Voyage:** Between Grans docks and Parmecia's damaged
  ship hold, the remake replaces the original multi-map voyage break with one authored sea map and
  story script rather than adding a special-purpose cutscene renderer. Only the middle sea crossing
  is made continuous; the established dock-departure and hold-arrival endpoint transitions remain
  preserved. The two earlier arrival gaps reported on `voyage-v1` (the `Cancel`/`Esc` landing pause
  and the preconstruction coast appearance) now have bounded normal and Cancel native observations
  and independent acceptance in the currently selected `voyage-v2` gameplay role—while subjective
  composition judgment remains **Unknown** (pending human review).
- **General mechanism fixes — Roof visibility on scripted map loads:** When a story script loads
  directly into an interior (such as New Granseal's East Shrine), the engine's general map-load
  roof rule now runs before presenting the scene so interior characters are no longer obscured by
  roof tiles. Fixing the shared rule solves the class of scripted interior loads without hand-editing
  individual cutscenes or map art.

> **Selected vs. installed vs. observed vs. accepted:** Updating the repository's tracked media
> selection (`selection.json`, currently `media/gameplay/voyage-v2`) governs current four-role
> development consumers and future Windows exports; it does **not** automatically rebuild an
> already-exported Windows installation or change running sessions and explicitly pinned older
> launchers. Similarly, prepared media, selected bindings, bounded runtime observations, and human
> visual/listening acceptance are four separate milestones.

## 6. Basis, Boundaries, and Contributor Links

- **For asset maintainers and producers:** Start with the English
  [Asset Production Guide](../../../../remake/docs/content/asset-production-guide.md) for current
  four-role selections, per-family technical rules, coverage lookup (`current-media.tsv`), and
  supported edit workflows.
- **Authoritative technical owners:**
  [Godot Presentation](../../../../remake/docs/godot/presentation.md) ·
  [Audio Delivery](../../../../remake/docs/godot/audio.md) ·
  [HD Rollout](../../../../remake/docs/content/hd-rollout.md) ·
  [Battle Scenes](../../../../remake/docs/godot/battle-scenes.md) ·
  [Spell Presentation](../../../../remake/docs/godot/spell-presentation.md) ·
  [Asset Pipeline Workflow](../../../../remake/docs/content/asset-pipeline-workflow.md) ·
  [Continuous Voyage Design](../../../../remake/docs/application/continuous-voyage-design.md) ·
  [Original Technical Graphics](../../../research/presentation/technical-graphics.md).
- **Rights and redistribution boundary:** Source-derived Original and HD art and audio are private
  local inputs with no public redistribution right; public builds use project-authored or properly
  licensed assets ([Profiles and Trust](../../../../remake/docs/content/profiles-and-trust.md#redistribution) ·
  [Presentation Assets](../../../../remake/docs/content/presentation-assets.md#product-design-and-distribution-limit)).
- **Evidence and publication boundary:** Original-game facts stay separate from accepted remake
  choices, and unresolved aesthetic/hardware questions remain **Unknown**
  ([Three-Layer Boundary](../../documentation-roadmap.md#three-layer-boundary)). This L2 entry is
  maintained in the repository first (`#2384` Phase B; live Wiki untouched) and does not replace
  the separate UI/UX modernization overview (`#2386`). Return to the
  [Remake Design Map](../../design-map.md).
