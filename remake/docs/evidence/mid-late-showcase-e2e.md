# Mid and late campaign showcase E2E

[Video preparation #2859](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2859)
uses short independent cases for the next video. The field cases start at a declared controlled
predecessor on the [accepted selection](../content/metadata/selection.json).
Drive ordinary player input to a local result and verify the following control or
transition. Standard rigor fits these bounded independent routes. Keep native ownership
and save isolation strict, and distinguish prepared history from live results.
The current request supersedes the long campaign plan. It requires neither
cross-case continuity nor grinding. Keep the earlier pilot and failures below
as separate evidence. No recording, UI changes, balance or original parity claims.

## Current filming starts

[Short replay check #3092](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3092)
for [#2810](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2810).
Use the [epilogue selection and matching reviewed pins](../application/campaign-ending-publication.md#resolved-content),
default original crossing and no Mod. The village and Nazca starts are **separate**
slot 1 records. Fairy Woods uses the existing #3087 pre-entry pair. Prism Flowers
uses the #3061 Title mount without a save.

### Manual entry

From the checkout root, use [controlled setup](../development-and-verification.md#locked-net-workflow)
with a fresh external `$run` per take. Set `$source` to the absolute root containing
the matching imported Debug game and tools. Set `$seed` to the chosen private pair
(`slot1.json`, `settings.json`) and choose an unused `$port`. The operator can run
this [launcher](../../tools/debug_dev.py) to copy both files into a new profile.

```powershell
& uv run --locked python (Join-Path $source 'remake/tools/debug_dev.py') `
    --entry --journey --foreground --port $port --run-dir (Join-Path $run 'take') `
    --fixture-slot (Join-Path $seed 'slot1.json') --settings (Join-Path $seed 'settings.json')
```

At the Witch choose Continue → slot 1 and confirm through the greeting.
Use the [default controls](../player-guide.md). Keep the original pair for retakes.

| Start | Short take |
| --- | --- |
| Village · 帕尔梅西亚西南部 | Map68 (55,27) Left. Left twice, Down three times, then Left five times. Hold on the Caravan crossing at (51,30), two steps into that last stretch. Finish at Map23 (22,29). |
| Nazca · 纳斯卡飞船 | Map37 (9,12) Right, already aboard after the crash. Left to (8,12), Right back, then Confirm facing Peter. Hold on 3363 “鲍伊，快来！” before advancing. |
| Fairy Woods · 精灵村 | Map23 (30,24). Right once, advance 60000 showing “最佳成绩　--:--”, Left and Confirm for Yes. Hold the first movement decision while the clock advances. |
| Prism Flowers · no slot | Use the [Title launch and manual cues](#replay-and-filming-cues) with animations on. Left four times, Confirm, Stay. Advance the first two attacks. Hold on “棱镜花发射棱镜光束。” then Confirm once for the beam. |

For a fresh **Prism** take without a setup playthrough, create the two inputs
for the [manual command](#replay-and-filming-cues) directly. Use a fresh
`$work` under the source copy's `local/`, set `$manual = $run` and keep this
`$work` when starting at the `$selected` line of that command.

```powershell
$work = Join-Path $source 'local/prism-take'
@"
import json, sys
from pathlib import Path
sys.path.insert(0, sys.argv[1])
from mid_late_showcase_journey import HOST, STARTS
work = Path(sys.argv[2])
work.mkdir(parents=True)
(work / "journey.gd").write_text(HOST, encoding="utf-8")
(work / "landing.json").write_text(json.dumps(STARTS["prism"]), encoding="utf-8")
"@ | & uv run --locked python -X utf8 - (Join-Path $source 'remake/tools') $work
```

### Preparation and observed boundaries

**Confirmed in the remake** on `75a06ddb508a4a29ec0a020ef189d2e5d9f64f89`
with local pre-session helpers in an isolated source copy. One Debug build,
Godot 4.7.2 Mono, SDK 10.0.405, loaded CoreCLR 10.0.16. Each v2 connection
checked the owned PID, deployed adapter MVID `e7128a83-d654-44e3-a314-5f4891d049b5`
and launch UUID bound to twelve selected paths and two empty overrides before
input. Unshown desktop, 1920×1080, Dummy audio, zh-CN instant text, Original
graphics, animations on. Manual foreground play and recording remain untested.

Read-only inspection found #2859 village slots 1 and 2 and Nazca slot 1 at
v6, profile `sf2-opening`, without composition. Leave those with the old build.
For both new starts the local [Title probe](../../game/probes/PreVoyageLocalizationObservation.cs)
used [NewGameSource](../../game/src/Entry/NewGameSetupHost.cs) with seeds
305441741/305397760 and the frozen empty Mod selection for the field read.
Use the probe's field construction with 60 gold, speed 32, step counter 0 and
no program override. The [original route driver](../../tools/mid_late_showcase_journey.py)
alone does not prepare these two current starts.

- **Village, 34864 → 10384.** Use the [village input](../../tools/showcase_starts/mid-late-campaign.json)
  unchanged, with Map3 refuge. One Left from (56,27) before saving.
- **Nazca, 40524 → 42924.** Use [field](../../tools/mid_late_showcase_routes.py)
  with Map37 (8,12) Down, joined and active 0, 6, 7, 15, 18–22 and 24,
  extra flags 65, 67, 70, 76, 80, 399, 436, 440, 442, 443, 484, 533, 534,
  830, 836 and 999. Set Map45 refuge and prepare Sky Orb 113 in Bowie's
  empty third slot in both actor and progress loadouts before session start. Leave F256
  clear for the [ship initializer](../application/battle34-nazca-voyage.md#post-crash-ship-and-nazca-overworld-return).
  Advance Peter's dialogue from 3359 until F256 is set and control returns.
  Right once, wait for camera scrolling to stop, then save.

Each used System → Save → slot 1 → Save and Quit. Both published v8
`sf2-opening-composed-v1` with base `campaign-ending-epilogue-original-v1`
and empty Mods. A fresh native process loaded a copy of just that slot and
its preferences via Witch Continue. New session IDs and equal [compared fields](../../tools/mid_late_showcase_journey.py)
(map, pose, flags, refuge, travel mode, raft berth, party, lists, custody,
gold and step counter) preceded the inputs above. Both routes reached the
listed stops. Nazca retained [199, 0, 113, 127]. No migration, save edits,
live overrides, Debug victory or claim of ordinary campaign history.

**Preserved failures.** With the old Nazca roster, 15412 pre-set F256 and
could not select Save. In 28704 Peter's scene ran. The first menu caught
the camera scrolling. After settlement the offer reported
`save-retained-enemy-missing`. [Field reconstruction](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldPartySnapshot.cs)
requires retained enemy 143 with F23. The new controlled roster omits
[Jaro](../application/battle32-jaro-moun-approach.md#retained143-implementation-authority)
and F23/F55 since this start has no preceding battle carry. Neither failed
attempt produced a slot. The first refusal's exact cause is **Unknown**.

**Reused cases.** PID 37772 showed round 1 with Bowie at 00:00, 00:06 and
00:07 (5, 365 and 462 steps). PID 37832 showed the first northbound
`fire` beam from (15,20), with `beamVisible=true`, followed by 13 and 16
damage and round 2 control. The [timed victory](#timed-victory-and-cold-continue)
and [compact presentation](#native-evidence-and-limits) retain their earlier
evidence. In 42924 and 37772 local client lookups for lowercase `visible`
and battle `flags` failed respectively. Both observations continued in place
using the saved `Visible` observation and the battle context label.
All three copied slots remained byte-identical. All eight native roots
exited 0 and Jobs drained.
ObjectDB exit warnings reported two instances each for both village processes
and the Nazca cold visit, eight for Prism. Cause **Unknown**.

## Battle42 Galam opening

[Native check #3117](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3117)
for [#2810](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2810).
Suggested caption — “From a prepared tower party, one step north starts Galam’s
battle. A Horseman hits Bowie for 8 HP and control passes to Higins.”
Keep the [separate Zeon start](#zeon) distinct. This run ends in round 1.

### Tower setup

Use `4392e02584445502ab78719e36c27164b70a55af` and the
[roles and pins at that revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/4392e02584445502ab78719e36c27164b70a55af/remake/docs/application/campaign-ending-publication.md#resolved-content),
original crossing, empty Mods. Reuse the [tower party](../application/ending-granseal-return.md#one-party-from-the-tower-through-credits)
on this epilogue world. The [Zeon shortcut](../../tools/mid_late_showcase_routes.py)
already holds F542 and skips Galam.

1. In a disposable tracked-source copy, expose just `Joined`, `Active` and
   `Tower` from [InheritedEndingJourneyTests](../../tests/Sf2.Remake.Engine.Tests/Ending/InheritedEndingJourneyTests.cs)
   in a temporary Content helper with a public `Tower` method. Use a Debug-only
   [Title mount](../../game/probes/PreVoyageLocalizationObservation.cs) in a
   partial GameRoot. Require an empty session, the epilogue base and zero Mods.
   Read `NewGameSource(123, 456)` once and pass its definition and `Tower(world)`
   through `LocalizationObservationSource` to `BeginSource`. Retain
   [controlled Normal 0](../application/enemy-difficulty.md#when-a-choice-takes-effect)
   (LegacyNormal). These are reader seeds. First Movement reported
   1538654331 / 1191182792.
2. Follow the [locked Debug build and import](../development-and-verification.md#locked-net-workflow)
   in that copy. Adapt the [short-case launcher](../../tools/mid_late_showcase_journey.py)
   to this one Title mount. Use a fresh profile, zh-CN, instant text, Original
   graphics, battle animations on, reduced flash off, 1920×1080, background
   clock and Dummy audio. Skip only the title intro. Verify
   [v2 identity](../verification/debug-port.md#verify-the-operating-connection)
   before input. This is a temporary observation driver, with no shipped start
   or save slot.
3. Check Map60 (8,52) Up, Map56 refuge, F999/F442/F443 set,
   F492/F542/F543 clear. Of 21 joined, deploy 0, 2, 3, 4, 5, 7, 8, 9, 10,
   11, 13 and 19. Keep all Tower overrides including 1,778 gold, Bowie’s
   63 HP / 2 MP and boosted stats, fallen Sarah, Peter’s extra item 67,
   reserve Lemon at 1 HP with item 113, drop bit 18, deal 97 ×1 and depot
   word 0 ×2. Earlier travel, growth and supplies are prepared.

### North to first contact

**Confirmed** in one hidden-desktop Godot 4.7.2 Mono Debug process (SDK
10.0.405, CoreCLR 10.0.16). PID 13588 matched the copy, deployed adapter
MVID `7bc512e2-54e8-4307-b8c0-e2ffa1320789` and launch with all twelve readers.
Use these cuts and ordinary inputs after admission.

1. **Stairs to the gate.** Press Up once. Confirm each of 3088–3105.
   All 18 had visible panels, portraits and fully revealed zh-CN text without
   fallback. Hold through 3094 for the stair party. At 3095 Galam names
   莱蒙. The logical camera changed from (8,29) to (8,13), with native draw
   origins (72,642) and (72,309). The second draw placed Galam (128, sprite
   164) at (13,18) and Elis (129, sprite 204) at (13,15) in view.
2. **Lightning and reveal.** Keep the pause after 3105. The
   [script](../application/battle42-galam.md#from-the-stairway-to-the-first-action)
   requests 30 ticks of white flash then 20 ticks of waiting. Native samples
   showed quake offsets ±3, four white opacity rises to 1 with returns to 0,
   completed FlashWhite, TickWait, fade out, BattleLoad and fade in.
   SessionAudio reported MUSIC_WITCH playing (TimerB C1), command 118
   starting SFX_INTRO_LIGHTNING_TIMER_C2 (C1 requested, C2 played), then
   MUSIC_FINAL_BATTLE playing on the board.
3. **First menu.** F492 was set on Map59, 28×38, with 12 deployed allies,
   15 placed enemies and four dormant. Terrain reported textured Galam
   and Blue Shaman sprites. The separate neutral Elis node was textured,
   visible in the tree at (13,15) and rotated −90° as the camera moved.
   Bowie had recovered to 80 HP / 8 MP, Lemon to 72 HP and Sarah remained
   down. Confirm at (13,32) opened the visible Main action menu. Back out.
4. **Contact and return.** Up three times to (13,29), Confirm, Stay.
   Let enemy turns play. Horseman (enemy-18, queue index 16) attacked from
   (12,27). The close-up showed the physical action, reaction and result.
   Confirm the two reading stops. Bowie went from 80 to 72 HP with 8 MP,
   Horseman stayed at 67 HP. At index 17 Higins (ally-19) had Movement at
   (11,34). Confirm opened visible Main / ActionChoice in the same session.
   Stop there. No assisted victory or in-session edits.

The first temporary helper extraction missed a method signature before build.
After correcting it, restore, build and import exited 0. During route discovery
a fourth Up was rejected (`movement-range`). The preview stayed at (13,29)
and the same turn continued with Confirm and Stay. Back and System → Quit
after the final menu exited 0 with an empty Job and released listener.
Godot warned of four leaked ObjectDB instances at exit. Cause **Unknown**.
These are live state, draw, node and player receipts. Audible output, pixel
fidelity, exact timing, uninterrupted travel and natural victory remain unverified.

## Galam to Zeon

[Native check #3118](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3118)
for [#2810](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2810).
Suggested caption — “Prepared tower party. One Debug victory over Galam.
The story carries the party into Zeon’s first action menu.”
Use a fresh take from the tower, separate from the [opening](#battle42-galam-opening).
The [Granseal return](#zeon) starts with Galam already cleared
and uses a separate Debug victory over Zeon.

### Reproduce the handoff

Use the [Tower setup](#tower-setup) at `792c9fdbba3bb175c0baa3ccd512684ad3f53e63`.
Both runs used `campaign-ending-epilogue-original-v1`, before the
[Caravan icon update](../application/campaign-ending-publication.md#marked-epilogue-build).
Keep the same four roles
and reviewed pins, original crossing, empty Mods, reader seeds 123 / 456,
Legacy Normal 0, zh-CN, instant text and battle animations on. Use a fresh
profile and process. From Map60 (8,52) Up, F999/F442/F443 held and
F492/F542/F543 clear, walk north once and confirm 3088–3105. On Map59,
F492 set, Bowie opened Main from (13,32) in round 1 at queue index 0
(seeds 1538654331 / 1191182792).

Back to Movement. Use the [short-case Settings toggle](../../tools/mid_late_showcase_journey.py)
once for Debug auto-victory. In the temporary Title driver, listen for
`SessionResultObserved` on submit. On the first `debug-battle-victory`,
immediately clear only the live `_input.Settings.DebugAutoVictory` in
the temporary GameRoot. Discard the profile after review. Waiting for field
control to disable it would risk winning the next battle. Three callbacks
reported the same session, revision 4223 and sequence 4219. Only the first
disarmed the setting. One distinct assisted win, no flag edits or second mount.

### Filming cues and observations

**Confirmed** in one hidden-desktop Godot 4.7.2 Mono Debug process
(SDK 10.0.405, CoreCLR 10.0.16). The v2 hello matched PID 20132, the
fresh adapter MVID `9bd8d9eb-e0a6-4543-ac02-9a6c35b645d5` and verified
launch for all twelve readers.

1. **Elis and the floor.** Confirm each visible panel with `story confirm`.
   Hold on Elis at 3115 (sprite 216), then follow her south to (13,16)
   by 3123. At 3130 the draw origin had moved from (72,309) to (72,69).
   Watch 3131–3134 for the rupture. Comparing the live 7×4 layout at (10,3)
   against Map59 column 12 gave source rows 39, 44, 49 and 54 in order.
   Native terrain draws continued and quake offsets reached magnitude 4.
2. **Zeon.** Keep the pause after 3134. The first white flash reached
   opacity 1. The camera drew a visible textured sprite 251 for entity 130.
   By 3135 Zeon was speaking at (13,6) with his portrait visible.
   SessionAudio reported three battlefield-death starts (116/BD), Demon
   Breath (117/BD) and lightning (118/C2). MUSIC_FINAL_BATTLE (36/CD)
   faded out and MUSIC_ZEON_ATTACK (7/CA) started. Keep the next lightning
   and second full white flash after 3138.
3. **Last nod and dark transition.** All 41 panels (3106–3146) showed
   portraits and fully revealed zh-CN text without fallback. After 3146
   Bowie's visible nod used a lowered texture at elapsed tick 14 and the
   normal texture again at 33. Let the scene run without input. F443 was
   already set at the tower and stayed set through the final flag write.
   Join 0, clear F442 and set F542 preceded the return fade. The Map59
   anchor was (13,32). The initializer cleared BASE and queued Map59 (13,34)
   Up. The field retained music and selected Battle43. Both FadeOut completions
   led into BattleLoad and FadeIn without an intervening field reveal. Field
   brightness was 0 during the second fade and load, then rose through 0.89.
   At revision 13704 SessionAudio stopped MUSIC_ZEON_ATTACK and started
   MUSIC_FINAL_BATTLE, still playing at the menu.
4. **First Zeon input.** F493 joined F443/F492/F542/F999 with F543 clear.
   The field BASE and CURRENT remained black. The visible 28×38 board and
   its canvas ancestors had white modulation. BackgroundLow reported 9,576
   draws. All 16 enemies were placed and initialized. Zeon had 500 HP at
   (13,6), outside the initial viewport. Bowie and Demon Master (enemy-10)
   were in view with valid textures. At round 1, index 0, Bowie had 80 HP /
   8 MP at (13,16). Confirm opened visible Main / ActionChoice with Attack,
   Magic, Item and Stay. Stop here.

The same session kept 21 joined, the same 12 active, all ally inventory
words including Peter’s 67 and Lemon’s 113, 1,778 gold, drop bit 18, deal
97 ×1, depot word 0 ×2 and Map56 refuge. Sarah stayed down. This checks
the [connected entry](../application/battle43-zeon.md#from-galams-victory-to-zeons-first-action)
with prepared supplies. No save attempt, Zeon victory, natural win or continuous
campaign. Draw and audio-player evidence with Dummy audio leaves pixel fidelity,
audibility and hardware timing unverified.

The temporary observer first failed to compile (CS1061 on the internal
program collection). Reading `Definition.Exploration.Programs` fixed it.
Locked restore, corrected build and import exited 0. Back and System → Quit
exited 0 with an empty Job, released listener and empty native stderr.

## Battle44 Fairy Woods

[Timed trial #3087](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3087)
uses the [journey clock](../application/fairy-woods.md#timing-and-records) on
`0f89ee37dbe66bfe46108c1a1db1ba1b93a158dd`. Godot 4.7.2 Mono, Debug,
SDK 10.0.405 and loaded CoreCLR 10.0.16. All three launches used the
[registered selection](../content/metadata/selection.json), original crossing,
empty Mods, zh-CN instant text, Original graphics, battle animations on,
1920×1080 on an unshown desktop and Dummy audio. Each v2 connection checked
the launcher PID, reader-bound UUID (12 selected paths and two empty overrides)
and deployed adapter MVID `5770ecfe-a33f-4689-b7f6-4ba73001b56b` before input.
A local observer read visible labels from Main. The v2 state also reports
`menu.layout.contextText`, `contextVisible`, `pacing.steps` and field `dialogue`. No image or audio capture.

### Controlled start and replay

Use the [early village flags](../application/battle19-village.md#return-after-creed)
with only F32–34 active. In a local managed fixture read the reviewed empty
`FrozenCampaignSelection` through `OpeningNewGameReader` with seeds
305441741/305397760. Keep its roster, gear, MP, spells and custody. Before
`GameSession.Start`, set Bowie, Sarah and Chester to level 20, HP and max HP 120,
base ATT 110, DEF 90, AGI 80. Use 2,000 gold, targeting 0, Map3 refuge, step
counter 0, Map23 (30,24) facing Up (1), speed 32 and no program override.
Service ordinary field ticks and pending `EntitySpriteReady` acknowledgements.
Earlier attempts to capture before settlement failed on pending actions and
sprites. After two ticks, `QueryFieldSnapshot` and `CaptureFieldSnapshot`
supplied a v8 record for `OpeningSaveJson.WriteRecord`. No save edits or live
state overrides. The first Witch Continue loaded that fixture. Ordinary System →
Save and Return then published the separate **pre-entry slot 1** for replay.

For [#2810](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2810),
use a copy of this numbered slot and its preferences on the same build. From
the checkout root after [controlled setup](../development-and-verification.md#locked-net-workflow),
set `$seed` to the retained directory and use a fresh run and unused port.
For manual play the operator can add `--foreground`.

```powershell
& uv run --locked python remake/tools/debug_dev.py --entry --journey --port 43087 --run-dir (Join-Path $run 'take') --fixture-slot (Join-Path $seed 'slot1.json') --settings (Join-Path $seed 'settings.json')
```

1. Continue slot 1 at the Witch. Step Right once. Let 60000 show `最佳成绩　--:--`,
   advance the dialogue and choose Yes (Left, Confirm). At the first movement
   decision keep the full width for two seconds. The round label can switch
   sides with the active unit. It advances while deciding and can disappear
   during combat scenes.
2. Move north using arrows, Confirm (`Enter`) and choose Stay (`Space`) at
   the end of each move. Advance combat readings with Confirm. In the observed
   fight Sarah went Left, Up ×3 to (10,26). One further Up exceeded her range.
   Confirm and Stay worked there. Bowie took the centre and Sarah the west.
   Chester's first five stops were (11,24), (14,20), (14,14), (15,8) and
   (13,3). Adjust for the live turn order, occupancy and leader position.
3. Keep the decision before the last attack, then the result after the fade.
   On round 6 Chester moved Left ×4 to (9,3) with Bubbling Ooze at (8,3).
   Confirm, Attack (`F`), select the Ooze and confirm. Advance the messages
   and hold 60003 before returning to the village. These are
   [default keys](../player-guide.md) for the semantic actions tested.

### Timed victory and cold Continue

**Confirmed in the remake.** PID 34264 entered with F444 set, F544 clear
and `回合 1 · 00:00`. The visible clock crossed 00:59 → 01:00 and showed
01:59 on the last approach. Chester dealt 77 damage against 32 HP and
received 49 EXP. The submit and field attach reported the same Victory
sequence 2675, revision 1598. Gold rose once from 2,000 to 2,330.
With only F544 of the pair set, 60003 read `本次用时　02:02` and
`刷新了最佳纪录！`. Confirm returned control at Map23 (30,24) Left,
both flags clear. System → Save → new slot → Save and Quit wrote **slot 3,
v18** with `registers.fairyWoodsBest = 122`.

After exit, PID 38760 used [entry with the same journey](../verification/debug-port.md#development-default)
(`--entry --continue-journey` with fresh sibling logs) and Witch Continue
(225 → slot 3 → 226 → 224). A new session matched the
[pre-save comparison](../../tools/mid_late_showcase_journey.py) on pose,
map, flags, refuge, raft, travel mode, step counter, party, lists, custody
and gold. Right produced 60000 with `最佳成绩　02:02`. Both invitations
and the result used zh-CN without fallback. Yes opened round 1 at 0 steps
(00:00), then 88 steps (00:01). Chester moved the preview to (12,30).
F444 was set, F544 clear, gold still 2,330 and Chester still had 49 EXP.
Both numbered files stayed byte-identical through the cold visit.

PID 14880 separately loaded the retained slot 1 alone in a fresh journey,
saw the blank record and reached 00:00 with Bowie first instead of Sarah.
Compare each run's result to its own save and next invitation. No fixed
duration, turn order, natural campaign history, battle v19 cold restore or
original timing claim. All three native Jobs drained with root exit 0.
Godot reported 2, 4 and 2 leaked ObjectDB instances respectively on exit.

## Battle36 Prism Flowers

[Video case #3061](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3061)
uses one independent battle start. **Confirmed** on the [village release](../application/campaign-ending-publication.md#resolved-content),
original crossing, empty Mod list, Godot 4.7.2 Mono, Debug, .NET SDK 10.0.405.
The [Title probe](../../game/probes/PreVoyageLocalizationObservation.cs) requires
the selected campaign identity and calls `NewGameSource(123, 456)` before mounting
`battle-36`. Only Bowie deploys. His prepared level is 30 with 80 HP, DEF 100,
AGI 100, no status and zero EXP, kills and defeats. The reader supplies his new-game
gear, MP and other stats. The start uses 60 gold, seeds 123/456 and
[controlled Normal 0](../application/enemy-difficulty.md#when-a-choice-takes-effect).
New Game's USA Normal uses a different targeting policy. Formation, enemies,
AI and battle scenes come from the campaign. There is no save, map approach,
before program, Debug victory, mid-session edit or forced completion.

### Replay and filming cues

Use the [controlled setup](../development-and-verification.md#locked-net-workflow)
and [two-terminal procedure](#reproduce-one-case) below with a fresh absolute
operator task directory `$runs` for this case, a unique final component under
`local/issue3061-prism-showcase` and an unused port. Read the module from
the built DLL in the same source copy. Run uv from the checkout root.
Set `$source` to the absolute root of the imported source copy. Keep its
`remake/tools`, `remake/docs/content/metadata` and `src/sf2tool` alongside
`remake/game`. Use NuGet caches beneath that copy's `local/`.

```powershell
$env:SF2_DEBUG_PORT = '43061'
$driver = Join-Path $source 'remake/tools/mid_late_showcase_journey.py'
$run = Join-Path $runs 'prism-on/prism-on'
$dll = Join-Path $source 'remake/game/.godot/mono/temp/bin/Debug/Sf2.Remake.Godot.dll'
$module = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path $dll))).ManifestModule.ModuleVersionId
# A, native background desktop
& uv run --locked python $driver $run first prism
# B, once the opening is ready
& uv run --locked python $driver $run play prism --module $module
```

For the map version use a new pair of directories and append `--compact` to
both commands. The [client](../../tools/mid_late_showcase_prism.py) checks the
turn queue, presenter, ordered HP and next input. Both modes use instant Chinese
text, original graphics and Dummy audio. The v2 client checks PID, deployed MVID
and reader-bound launch UUID before input.

For **human foreground play** use a fresh controlled shell and disposable
profile. Reuse the generated close-up driver and input from the first command
after that process exits. The following uses the same source copy and a fresh
`$manual` run directory configured by the worktree helper. Keep the controlled
SDK selection. Only the operator starts this visible window. No recording or
foreground check was performed here.

```powershell
$work = Join-Path $source 'local/issue3061-prism-showcase/prism-on'
$selected = & uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($key in $selected.Keys) { [Environment]::SetEnvironmentVariable($key, $selected[$key], 'Process') }
$env:SF2_DEBUG_PORT = $null
$env:SF2_PRIVATE_CONTROLLED_START = $null
$env:SF2_PRIVATE_BATTLEFIELD_CONTENT = $null
$env:SF2_HOST_UI_START = Join-Path $work 'landing.json'
$env:SF2_SHOWCASE_SETTING = Join-Path $manual 'unused'
$prefs = Join-Path $manual 'input.json'
'{"formatVersion":1,"language":"zh-CN","textMode":"instant","battleAnimations":true}' | Set-Content -Encoding utf8 $prefs
& $env:GODOT_BIN --path (Join-Path $source remake/game) --audio-driver Dummy --resolution 1920x1080 `
    --script (Join-Path $work 'journey.gd') -- --input-settings $prefs
```

1. Skip the opening to Title. The host mounts the formation once. At (19,5)
   tap Left four times, waiting for each step, then Confirm and Stay (Space)
   at (15,5). Wait for ordinary enemy movement.
2. Confirm the Griffin and Dragonewt attacks and their one-point results.
   **Hold here by leaving “棱镜花发射棱镜光束。” awaiting Confirm.** No pause
   command is needed. Start the shot with one Confirm. The project-drawn
   [ray](../godot/battle-scenes.md#authored-prism-laser) charges, fires north
   and fades. The beam lasts about 0.30 s at normal speed.
3. Confirm “鲍伊受到13点伤害。” then “龙蜥人受到16点伤害。” separately.
   Confirm the Bow Knight attack and its one-point result. On round 2 Confirm
   opens Bowie's Main action menu. Back returns to Movement. Quit via System.
   With animations off, confirm only attack announcements. Damage numbers
   play over the board and advance automatically.

### Native evidence and limits

**Confirmed** with the adapter built from the #3061 changes over `ca405e1f`.
Both visits used module `7b14c9a8-3c2f-42ee-8847-6aab278ddd8a`.
Round 1 queue cursor 9 selected enemy-6 (flower 134). Bowie was at (15,5).
Enemy-11 (Dragonewt 139) moved from (14,10) to (15,6).

| Visit | Projection | HP at the two results | Next control |
| --- | --- | --- | --- |
| Close-up, PID 10752 | Visible canvas, `fire`, `beamVisible=true`, origin (15,20), direction 1, focus ally-0, targets ally-0 then enemy-11 | (78,60) → (65,60) → (65,44), each message awaited Confirm | Round 2 Main and Back |
| Compact, PID 26552 | No close-up or beam. Visible −13 at (15,5) and −16 at (15,6), both sampled at alpha 1 | (78,60) → (65,60) → (65,44) | Round 2 Main and Back |

**Preserved failures.** With the same preparation before the presenter fix,
PID 38656 (module `e861a5b2-4c28-478e-9e4d-ad72bf2d00a1`) reached
`prism-private-presentation-unsupported` at Initialize, HP (78,60), beam hidden.
Menu open was unavailable. The owned process was stopped (−1). On the corrected
close-up run the old Quit helper failed after Back, targeting menu index 4.
Selecting Quit at 5 on the same process worked. The compact run used the corrected
exit path. Both corrected processes exited 0. Close-up stderr warned of six
leaked ObjectDB instances at exit, cause **Unknown**. Compact stderr was empty.
All three Jobs ended empty. Evidence is from live state and presenter observations.
The [managed cases](../application/battle36-prism-galam.md#standalone-encounter)
own the independent rule checks. Full victory, original audiovisual fidelity,
physical input and uninterrupted campaign progress remain **Unknown** here.

## Short cases

For the original eight field cases, the [case inputs](../../tools/mid_late_showcase_routes.py) generate one existing
pre-session input per process. Each case uses its own empty disposable profile,
zh-CN, instant text, original graphics, Dummy audio and a single empty-host mount
at Title. Joined and active lists are explicit. Other than the village JSON,
only flags needed to stage the scene are supplied. Omitted history is **Unknown**.
The reader supplies initial stats, loadouts, custody, seeds, 60 gold and Map3
refuge. No inventory override, intermediate injection, shared player save or
battle skip before command input. See [chapter owners](../application/remaining-campaign-risk-baseline.md#chapter-handoffs).

### Results on the selected build

**Confirmed:** On `d1a32b4d` seven local outcomes reached input. The eighth
stopped at the bonus request. The later scoped fix is recorded separately below. Approximate wall seconds run from private process directory
creation to exit receipt, including startup, idle and investigation. Identity
comes from hello and PE/PDB. Each row has a separate profile. A second PID
denotes a cold resume of that case only. Sequences reset per session.

| Case | Native PID | Wall s | Endpoint | Debug victory |
| --- | --- | ---: | --- | --- |
| `village` | 34820 → 18156 | 8 + 59 | Cold Continue, Caravan, Record, EGRESS, Battle19 return | 19 after re-entry, seq 3269 |
| `nazca` | 11648 → 29204 | 308 + 21 | Sky Orb, crash, Save, cold Continue and next step | 34, seq 432 |
| `dojo` | 44588 | 73 | Sheela, Vigor Ball and next step | None |
| `sword` | 35084 | 75 | Force Sword, Lemon, open head and labyrinth | None |
| `tower` | 37480 | 40 | Creed, church and encounter guard | None |
| `zeon` | 31108 | 266 | Battle43 outcome through Granseal walking | 43, seq 184 |
| `council` | 43180 | 505 incl. idle | Decline, accept, council and next step | None |
| `bedside` | 9640 | 617 incl. investigation | No then Yes, credits, Witch, completion marker, **blocked** after 465 | None |

All Jobs ended empty. The nine non-bedside process visits exited 0. The tower
exit warned of four leaked ObjectDB instances, both village exits and the dojo,
sword, council and Zeon exits warned of two each. Nazca had empty stderr.
For assisted rows only, the actual battle animation preference was turned Off.
Each used ordinary Confirm at Movement, verified ActionChoice, Back, enabled
Debug victory and disabled it at the returned field. **Unknown:** natural
victories, rewards, combat balance, an uninterrupted campaign, pixel and
audio fidelity. No dedicated managed session or original-game run here.

### [Caravan and village](../application/caravan-travel.md)

**Confirmed:** Map68 (56,27) Left. One Left, Save and Quit, cold Continue
at (55,27) on a new session with the compared fields unchanged. Left twice,
Down three and Left five crossed the dry bed, riding at (51,30). Use the
village stairs and priest as in the pilot. Record saved slot 2, returned and
selected Map23. After leaving, Settings → Display → Language showed the English
Creed objective and dry riverbed instruction. Switch back to Chinese.
Both applies preserved field state. Right, Up twice and Left twice.
Stay until Bowie's turn. EGRESS paid 8 MP, recovered at Map23 with 8 MP
and 60 gold. On re-entry Luke opened the menu before assistance.
After settlement Map68 (45,31) showed guidance.head-for-creed.

### [Council](../application/ending-granseal-return.md#the-royal-council)

**Confirmed:** Map3 (42,10) Up, F543 held. Talk, decline and verify F981
clear. Talk again and accept. The escort led to the audience. F981/F982
held at (29,10). Down reached Map19 (29,11), retaining the twelve-member
roster and showing guidance.visit-royal-chamber. The process was already
waiting for input while other work completed. The client route took about
a minute and a half.

### [Nazca](../application/battle34-nazca-voyage.md)

**Confirmed:** PID 11648. Map75 (48,16) Left with F434/F484 and F836.
Animations Off. Left entered Battle34 with the intro already latched. Ally 21
opened ActionChoice in round 1. Back, Debug On, assisted sequence 432. The
first 125-second wait stopped on MandatoryItemWait at Map55 (7,11). The Orb
was present in slot three. Menu Confirm continued the receipt in place. The
driver now acknowledges that prompt. F534 set and F434 clear at (28,29),
Debug Off. Walk to (7,7) to board, then to Map37 (8,11). Up and Talk to Zynk
showed Chinese 3376. Right, Left, Item → Bowie → Use → 天空宝珠. Observed
3375 and 3377–3387 in Chinese, the Map75, 59, 53 and 73 scenes, then Map37
(8,12) after 3359–3363. F999, F436, F440, F442 and F443 held. Bowie retained
[199,0,113,127]. Refuge changed to Map45. Right reached (9,12). Save and Quit
offered slot 1 with location “地点未知” despite the current Map37. The
[save location switch](../../game/src/Localization/SaveLocationNames.cs)
has no Map37 arm and falls through to the unknown key. PID 29204 cold
continued that record. The full compared state matched and Left reached
(8,12). An absent name did not prevent restore.

### [Bedside](../application/ending-granseal-return.md#the-bedside-choice-and-picture) and [Witch](../application/ending-witch-design.md)

**Confirmed:** PID 9640, no assistance. Map20 (19,53) Right with F542/F543,
F981/F982 and F999. An early Up during presentation was refused. Wait for field
control. Up opened Chinese choice 4014. Right and Confirm declined, restoring
(19,52). Down, Up, Left and Confirm took Yes on the next visit. From the
second Up the client observed the kiss draw at 8 s, credits at 33 s, full fade
at 157 s, castle entity and nod waits at 159/163 s, old Witch at 193 s, Chinese
238 and 239 at 194/212 s and Chinese 465 at 420 s. The empty profile gained
`sf2-completion/ending.json` with version 1 and endingCompleted true. This
covers the natural duration to that boundary. No frame count or visual review.

**Confirmed failure — Refs [#2863](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2863).**
After 465 the adapter repeatedly logged KeyNotFoundException for entity-0.
[BonusBattleEntry.Consume](../../src/Sf2.Remake.Application/Runtime/Exploration/BonusBattleEntry.cs#L42)
committed battle-selected after clearing the logical view. ProgramRunner.Commit
line 924 called [ExplorationMusicRunner.InvalidateContext](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationMusicRunner.cs#L137),
then ExplorationViewContext.Require / Resolve and ExplorationState.PlayerEntity
line 329. **Inferred:** music context resolution still attempts to read the
missing field player during the handoff. The preexisting ending state did not
expose this as a wire failure. The operator stopped only this process after
ordinary control failed to return. Sandbox Stop-Process was denied, the approved
stop exited −1, Job empty. The client connection reset and the serial launcher
stopped. Retain the 6,501,829-byte error log and marker. **Unknown:** Battle00
control, terminal, Title return and continuing after that return on this build.
Do not substitute an independent bonus start.

**Confirmed separately:** [#2871](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2871)
merged as `8b7aa8f1e664c49683e49f5689ca7f5e9101a980`. The
[accepted music handoff evidence](ending-castle-music.md#farewell-to-battle00)
reproduced the failing delivery and retired field music at bonus selection.
Its distinct controlled visit prepared a bound Piano context and mounted before
BlackDraw delivery. The same session reached Battle00, walked Left and opened
ActionChoice with the profile unchanged. That observation excludes the earlier
bedside and uninterrupted Piano playback. The original failure above stands.

**Confirmed on a later build.** A [single native bedside session](ending-castle-music.md#bedside-to-battle00-in-one-native-session)
carried Piano through the castle and Witch farewell, delivered the final black
draw and reached Battle00 movement and ActionChoice. It stopped before combat
resolution. [Outcomes and Title](../application/battle00-terminal-design.md#connected-verification)
remain separate observations.

### Recruitment, Search and the tower

**Confirmed:** The [Dojo](../application/battle34-nazca-voyage.md#dojo-refuge-and-sheela-recruitment)
case at Map45 (6,18) Up crossed Y17. Sheela joined at (7,11) with 55 HP,
48 MP and F25/F57. An initial client assertion expected 25 in the counted
Active list immediately. The panel still reported Reserve. This matches
[JoinForce order](../../src/Sf2.Remake.Domain/Maps/MapPartyMembership.cs#L65):
the count is taken before writing F57. The check now verifies joined list
and both flags. Continue in place to (6,19), Left, field Search. F186 gave
Bowie Vigor Ball 122 in slot three. Up reached (6,18). Guidance was hidden
at the post-join stop. No inferred objective.

**Confirmed:** On [Map42](../application/battle39-ancient-shrine.md#the-force-sword-and-devils-head)
start at (19,20) Down. Down ran attraction (F901), Up at (26,19) opened the
passage. At (39,3) interact, then use menu Search. The Chinese mandatory
receipt named Bowie and 神力之剑. Acknowledge, verify F902 and actual
custody. Walk via (39,9), (19,16), (7,15), Map41 (23,15) and Map66 (35,28)
to the head. At Map41 (6,8) Up use item 67. The opening set F930 and
F71. Lemon joined reserve behind the full twelve, and the sword remained
in the party. Up entered Map28 (16,30) with guidance.find-beyond-head.

**Confirmed:** At [the tower](../application/battle41-ancient-tower.md)
Map56 (43,39) Left, Talk reached Creed's church services with F903. Back,
then Down reached (43,40), F441/F904 and guidance.climb-final-tower.
These three cases used no Debug victory.

### [Zeon](../application/battle43-zeon.md)

**Confirmed:** PID 31108, Map60 (8,52) Up, F542/F443 supplied, F442/F543 clear.
Animations Off. Up entered map59 and gave ally 28 ordinary Movement. Confirm
opened ActionChoice, Back, Debug On. Distinct assisted sequence 184. The
outcome continued through the sealing and evacuation to Map3 (56,3), F543
set, F443 clear, 60 gold. Debug Off. Down reached (56,4) with the same nine
members and guidance.visit-epilogue-granseal. This checks the connected
return, not a natural defeat of Zeon or a line-by-line script comparison.

### Revised execution estimate

On the same build, budget about 1–4 minutes of native playback per short case,
plus route discovery and a longer separate ending (up to 20 minutes in the
client). The pilot used about 256 MiB worktree space. Each new case adds a small
text fixture and log, and only the persistence cases need numbered records.
Keep the 1 GiB worktree and 256 MiB external caps and serial Jobs below. Space
is checked again at handoff. End a failed case at the first unexplained
transition. Do not grind to bridge cases.

### Reproduce one case

From the assigned checkout in PowerShell 7, dot-source `./local/private-inputs.ps1`
in both terminals. Confirm absolute selections, use a dedicated worktree-local
environment/cache for `uv sync --locked`, set the CLI opt-out and isolate every
writable directory as below **before** restore, build, import or client startup.
Set TEMP/TMP, APPDATA, LOCALAPPDATA, NUGET_PACKAGES, NUGET_HTTP_CACHE_PATH,
NUGET_SCRATCH, NUGET_PLUGINS_CACHE_PATH, UV_PROJECT_ENVIRONMENT and
UV_CACHE_DIR beneath the assigned scratch. Use PYTHONDONTWRITEBYTECODE=1,
PYTHONUTF8=1 and DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false. Use the directory
of DOTNET_BIN as DOTNET_ROOT and prepend it to process PATH only.
The actual serial Job commands under `remake/` were

```powershell
& $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode --disable-parallel -m:1 -p:NuGetAudit=false
& $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore -m:1 -p:UseSharedCompilation=false -nodeReuse:false
& $env:GODOT_BIN --headless --path game --editor --import --quit
```

All three exited 0 with zero active Job processes. Import reported a certificate
store read error. Keep the existing import and binaries when still valid.

From the checkout root set `$runs` to the absolute assigned external
`local/runs/issue2859-mid-late-showcase-e2e` directory. Choose a fresh case
directory and a unique fresh process name, including under the worktree scratch
`local/issue2859-mid-late-showcase-e2e`. Use the same values in both terminals.
Use `$module` from the built Godot PE, not the historical value below. Verify
no other owner has the installed editor, adapter or port.

```powershell
$env:SF2_DEBUG_PORT = '42859'
$driver = 'remake/tools/mid_late_showcase_journey.py'
$case = 'nazca'
$run = Join-Path $runs 'sample-nazca/sample-nazca-1'
# Terminal A holds the Job
& uv run --no-sync python $driver $run first $case
# Terminal B after the native PID and opening appear
& uv run --no-sync python $driver $run play $case --module $module
```

For `nazca` and `village` wait for Save and Quit, exit code 0 and an empty Job
in `exit.json`. Change just the final path component to a new process name,
use `cold` in place of `first`, then repeat `play` for that process. Cold
uses the same profile. Keep other cases separate. Review private stdout for
distinct ASSIST sequences and stderr for native diagnostics. Do not rerun
`play` over a partial visit. The observations here were collected interactively
through the same v2 client while building these routes. The command lines
consolidate those inputs for replay. No claim of a second uninterrupted batch.


The client now checks the identified #2863 exception in the bedside native
log to stop that Job early. The later bedside visit used the campaign-field
entry and a separate observer. Execution of this driver's exception guard
and post-admission commands remains **Unknown**. Keep the failing process
receipts intact.

### Retention and checks

The operator run contained 6,752,443 bytes. Scratch, imports and build outputs
totaled about 286 MiB including the preserved untracked generated UID files.
Retain the `v1` and `n1` profile directories for the #2810 video owner until
the scenes are selected or replaced. Keep `b1` for #2863 comparison through
independent verification. Keep the earlier pilot profile and build receipts
through review. Main-gate owns deletion after acceptance and consumer release.
Run Ruff check and format check without caching on the two scripts, parse
Python and the JSON, inspect the relative links and the five-file diff, and run
`uv run sf2 verify plan --base origin/main --head HEAD` on a clean commit.
The native cases are the consumer check. No test-of-driver suite is needed.

## Historical connected pilot

### One starting state

**Confirmed:** The registered fixtures, retained directories and shared handoffs on this
host provided no ordinary post-Taros or landing seed. The historical #1808 and #1834
handoffs were unavailable. No player profile was opened. The [old witness](../application/caravan-travel.md)
had 9,174 gold, three survivors, an equipped Achilles Sword, a Map6 refuge and a known raft berth.
Its current reader compatibility is **Unknown**.

Use the [single controlled predecessor](../../tools/showcase_starts/mid-late-campaign.json)
at Map68 (56,27), facing Left. It selects eleven joined and active members, Caravan and raft
ownership, Oddler and the completed southern approach, before the village fork and first
Battle19. The [pre-session helper](../../game/probes/PreVoyageLocalizationObservation.cs)
reads the selected campaign and initializes the party, equipment, custody and text settings,
60 gold, opening refuge, step counter zero and seeds 305441741/305397760. The approach follows
the [village recipe](../application/battle19-village.md) and
[Parmecia flags](../content/campaign-flags-parmecia.md). This synthetic history makes no
claim about prior combat, learned spells, earlier receipts, names or the old berth.
Only the empty host at Title may mount it. All later processes use this journey's own records.

### Original execution boundary

The [debug port](../verification/debug-port.md#preparing-a-progression-start) supports the
ordinary controls and observations. The diagnostic campaign launch cannot publish v6.
The pre-voyage client assumes English slot labels and its own encounters. The
[settings handler](../../game/src/UI/SettingsView.cs) accepts only Root and Display on v2.
Use the existing unshown desktop, Main scene and host keyboard helper for the initial
mount and ordinary Assist/Debug choices. Check admission and player control before
enabling automatic victory, and disable it before another encounter. Identify each use.
Assistance skips natural victory, drops, growth and economy coverage. Never repair a
shortfall by modifying the party, flags, positions or saves. Preserve the first failing
input and name the affected consumer.

Read the four private roles in place. Estimate 2–6 hours including route work for about
26 encounters, several thousand one-tile commands, dialogue and menu choices. Process
one reply at a time (1 MiB wire limit), retaining only checkpoint summaries, errors,
logs and ordinary saves. Per-step route search covers at most 64×64 cells. Allow tens
of MiB for receipts and saves within 256 MiB in one external run. Cap worktree scratch,
build and caches at 1 GiB. Use one 2 GiB SDK/reader Job or one 4 GiB native Job, serially.
No media copies, capture or external inference service. Check Save eligibility first and
reassess cost and route feasibility through Creed. Stop for a missing required resource,
a broken transition or a need to expand scope. Main-gate owns independent review and cleanup.

### Native baseline and persistence pilot

**Confirmed:** Clean production inputs at `d1a32b4daa3c4c6d2ca44c962cd87d59013a7da6`
(tree `e286f753b15f4d073501e9763460dde20932537e` abbreviated below by commit)
used gameplay `campaign-ending-peter-staged-v1`, catalog
`campaign-zh-cn-ending-late-search-v1`, opening `hd-staged-v1` and entry `witch-v1`.
Use the [locked Debug commands and first import](../development-and-verification.md#locked-net-workflow),
single build worker, no compiler server and the [local selections](../../../docs/operations/local-private-inputs.md).
Set absolute DOTNET_BIN and DOTNET_CLI_HOME, DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false,
worktree-local NuGet, uv, TEMP/TMP, APPDATA and LOCALAPPDATA before launching anything.
The installed 4.7.2 Mono native process uses Dummy audio on an unshown desktop.
For each deployed project, read the PE metadata MVID and CodeView directory with
System.Reflection.Metadata, match CodeView GUID and stamp to the portable PDB ID,
and compare each on-disk document to its PDB checksum. Generated virtual documents
without files are excluded. Require the held native PID, v2 hello module and unexported mode.

| Debug module | MVID | PDB GUID | Checked / total documents |
| --- | --- | --- | --- |
| Application | `7ef93415-ac71-4db3-bef2-fdc814adb24b` | `5cccd283-b476-4b3c-b0d3-0e3ae743697b` | 137/137 |
| Content | `582c105a-ddce-4afe-bae0-35a11b0a63d9` | `e0e4ae9c-9815-42da-8ed8-22dfee6da8d6` | 71/71 |
| Domain | `ae5cc9d2-5e05-4098-9f63-6bbde071be59` | `cfc80df8-0ab0-49bc-8998-48ee995f93a5` | 108/108 |
| Godot | `b57440fb-6de5-4210-bf86-c252e106d47f` | `add2c340-c416-404f-bda7-a4a20727ebc0` | 182/688 |

Initial sandbox uv sync failed with 10061. The first locked restore exited 1 without
child diagnostics. Approved network retries succeeded and Debug built with zero warnings
and errors. The first two game processes reported certificate-store read errors on startup
and two leaked ObjectDB instances each on exit. Both returned 0 with empty Jobs.

1. PID 16708 mounted the single start after opening Skip. Guidance showed the Creed
   objective and dry riverbed step in Chinese. Left reached (55,27). Ordinary Save and
   Quit published slot 1. A first client connection to the next process compared against
   the prior PID and stopped before input. PID 34572 continued slot 1 through Witch
   225/226/224 with a distinct session. Live pose, map, flags, both party lists and full
   ally rows, custody, gold, refuge, step counter, travel mode and null raft berth matched.
2. Left twice, Down three, Left five. At (51,30) the Caravan carried the party, at
   (50,30) walking resumed, then Map23 (22,29). Take the stair (21,8), approach
   (61,5) and face Up. Church Record published v6 slot 2 and selected F399 / Map23.
   Assist → Battle animations Off changed the draft but Apply kept the old preference
   and reported a storage failure. An independent same-directory File.Replace on two
   disposable text files returned access denied. Cancel and Quit preserved slot 2.
3. PID 42624 continued slot 2 outside the restrictive sandbox. The same Settings
   operation succeeded. Return via (57,3) and (22,29) Down. Up at (48,31) reentered
   the village during route discovery. From the exit use Right, Up twice, Left twice.
   Nine ordinary Stay decisions reached Bowie. One premature Confirm on an unavailable
   attack was rejected. Select Magic → EGRESS 1 → self. The visible Chinese retreat
   showed payment of 8 MP (8 → 0). Map23 (61,4) restored 8 MP, retained 60 gold and
   F419/F469 without F519, and moved the raft to Map69 (42,15). Leaving the village
   readmitted Battle19.

### Assisted battles and onward inputs

**Confirmed:** PID 42624. Each row reached ordinary Movement, opened ActionChoice
and returned with Back before Settings → Debug → auto-win → Apply. Close the menu
to release battle input. After settlement, switch the same setting Off on the
returned field. Count distinct observation sequences within the process. The
session signal can deliver the same event to multiple views. Gold remained 60.

| Battle | First observed actor | Victory sequence | Returned field and next consumer |
| --- | --- | --- | --- |
| [19](../application/battle19-village.md) | Luke | 2996 | Map68 (45,31). Walk to X0 at Y30, then Map67 (57,26) into the pond. From (10,9) step Left. |
| [20](../application/battle20-elric.md) | Luke | 11319 | Map51 (6,8). Elric joined as the twelfth active ally. South exit (10,25), Up at (57,26) opened Fairy Cave (F751). Search north of (23,16) placed Angel Wing in Bowie's third slot (F160). Take the (2,3) stair and walk Left. |
| [21](../application/battle21-devils-tail.md) | Elric | 20904 | Map67 (26,23). Up into the mansion, north to the Goliath scene and Up from (12,15) through the magic door. Follow the [Desktop](../application/desktop-arrival.md) stairs and talk to Ponpei. F777 enabled Y16. |
| [22](../application/desktop-battle22.md) | Elric | 40044 | Map22 (25,12). After F778, Search (25,10) for F212. Guidance changed from claiming the reward to using Cotton Balloon. Pass the guard and use item 125 from slot four at (35,24). The pack changed from [199,0,4,125] to [199,0,4,127]. Map26 (26,14) became the refuge map. Walk through (14,21), then (59,3). |
| [23](../application/willard-burrow-battle23.md) | Elric | 51446 | Map27 (27,19). The (33,13) passage led to (12,15). Go Right from (20,15). |

The earlier showcase wait expired at Battle20's join notice 446, token 14516,
`abcs-battle20` instruction 74. The visible translated DialogueWait accepted one
ordinary story Confirm despite canWaitForText being false. An early Confirm at the
Wing chest returned action-unavailable. The revealed FieldSearchWait accepted it.
Both recovered in place. The dedicated client handles these waits. Route discovery
also met a blocked Desktop row, backed out of a Magic confirmation without payment,
and found no direct walk to (30,8) in Map27. The actual stair is (11,10).
The selected route uses the observed secondary stair and chooses Item by index.

### Creed and the first middle checkpoint

**Confirmed:** Return through the mansion’s (9,5) warp and the shrine’s (22,29)
passage. Up from (7,14) started the [consultation](../application/evil-spirit-consultation.md).
Control returned at (7,9) with F784/F802. Exit via (24,2), then (26,28). Speak
south from (17,9) to the Fairy, then east from (18,14) to Karna and accept.
[Karna](../application/creed-recruitment.md) joined in reserve. Cross (15,21).
F786/F69 were set, F68 cleared and the Chinese guidance directed the party north
with the Fairy. The return through Fairy Cave reached Map68 (1,30). The pedestrian
planner could not cross the riverbed. From (50,30) use Right three, Up three,
Right four, Up twice. Save and Quit at the mine exterior published slot 3.
PID 42624 exited 0, Job empty, with four leaked ObjectDB instances.

Pilot reassessment: landing through the mine exterior took about 20 minutes of
interactive native work including route discovery. The scratch/build sample was
about 256 MiB and external receipts under 1 MiB. Continue serially within the
initial estimate. No consumable or required progression item had to be fabricated.

PID 37548 continued slot 3, restoring Map68 (57,25) Up with the same compared fields,
including thirteen joined, twelve active, Karna in reserve, 60 gold, Map9 refuge
and Map69 (42,15) berth. In Settings the animation and auto-win options were both
Off. Change Language to English and Apply. Guidance said “Go north with the Fairy
to help the dwarves.” Up entered Map30 at (8,20). Switch back to Chinese.
Both Apply operations preserved the compared field values.
The [mine](../application/dwarven-mine-cannon.md) recovery on the approach to
(10,11) left F760/F761 set, F69 clear and Cannon 114 in Bowie's last slot after
the Wing. The party exited south and crossed the north scroll riding the Caravan,
then landed on Map73 (55,60) and entered town at (29,52).

### Northern road and defeat recovery

**Confirmed:** PID 37548. Audience on Map7 approaching (11,8) set F805.
A direct route to the inventor failed across the bridge. From Map6 (27,18)
walk Up eight times, reach (24,8), face Up and Talk. Sarah received Dynamite
116 (F804). Janet joined reserve before the south exit. Scroll east at Y47.

| Battle | Actor before assistance | Victory sequence | Onward evidence |
| --- | --- | --- | --- |
| [24](../application/battle24-north-parmecia.md) | Elric | 31603 | Map72 (5,50). Up from (27,38) spent Cannon and Dynamite. Both disappeared, F750 set, Rohde joined reserve and control returned at (25,37). |
| [25](../application/battle25-north-cave.md) | Elric | 38141 | Map48 (53,26), 60 gold. Exit at (52,13), visit Ketto at (31,26) and leave south. |
| [26](../application/battle26-higins.md), first attempt | None reached | No assistance | Right from Map72 (31,27). After the confrontation the party lost before the client observed player control. F426/F476 held without F526. Hassan (8,9), Map69 berth (28,55), 30 gold. Bowie 12 HP, Sarah 0 HP, one defeat each. |

In Hassan face the priest and Talk. The Chinese Raise offer cost 10. Confirming it
restored Sarah to 11 HP and left 20 gold. Leave through (13,0). At Map69 (26,54)
interact with the aligned Caravan. The greeting advanced without another story
Confirm (rejected during CaravanWait). Use Join and Relief to deploy Karna for
Sarah and Janet for Jaha. Both recruits had AGI 28. This used the existing roster
and left Sarah, Jaha and Rohde in reserve. Exploring the west scroll at Y54
revealed a disconnected bank, so return east. Walk to (9,32), Up and Left nine
times to ride back into Map68 at (62,31).

From (62,31) use Left twice, Up three, Left, Up nineteen, Left, Up twice, Left,
Up twice, Left twice, Up seven. Scroll east from Map73 at Y47. North Cave is
(27,33). The adjacent (52,14) approach inside is blocked. Walk to (52,12)
instead. Down to (52,13) requests a fresh Map72. With F426 held, admission
precedes Ketto. The same order also matters for the reverse raft trip.

| Attempt | Observed input and result |
| --- | --- |
| 2 | First cave return after Relief. Defeat before Movement, 20 → 10 gold. Chester fell. |
| 3 | Same return without the Y54 detour. Ordinary Save and Return published slot 4 at (52,12). Down entered map72 with Bowie at local (7,25). Defeat, 10 → 5. Kazin fell. |
| 4 | An unexpected map72 battle interrupted the walk to the north cave. This was a **Battle24 repeat** with F524, F426 held, leader at (4,18). Karna opened ActionChoice, assisted sequence 69431, Off at Map72 (5,50). After the cave, enemy-12 scored 31 ahead of Janet 28 and Karna 26. Bowie 12 → 0 during an attack spell. Slade fell. Defeat, 5 → 2. |
| 5 | Tried returning to Bedoe for the [Quick Ring](../content/campaign-items.md). From (26,54) Right, Down, Right boarded at (28,55). After several shore corrections the raft reached (41,44), then (41,16). Up at the fixed reverse [river warp](../application/south-parmecia-raft.md) admitted Battle26 before Polca. Enemy-12 31, Janet 30, Karna 27. Bowie 12 → 0. Kiwi fell. Defeat, 2 → 1. No Search or Equip claim. |

All five failures left F526 clear. No automatic victory was enabled in those
encounters. This is a constraint on the level-one leader and bypassed growth
and rewards of this run. It does not establish a balance defect in ordinary play.

The west scroll reached Map72 (1,47), where live pathfinding found no walk
to (43,46) or (58,49). This is a local routing result only. Caravan Relief
returned Sarah, Jaha and Rohde for Chester, Kazin and Slade. A single Battle24
training repeat reached round 4. Four actual BOOST casts centered on Rohde,
Janet, Luke and Rohde spent 8 MP and earned Karna 20, 10, 15 and 15 EXP.
An out-of-range Bowie selection had no payment. A second preview step before
movement settled was refused. Three paced Left steps moved Bowie to (1,18).
After the leader moved, the first repeat check wrongly assumed the original
tile. Rechecking the board allowed Rohde to open the menu before sequence
119258. Off at (2,50), Karna had 60 EXP, 50 MP and base AGI 28 at level 24.
Jaha fell. The next 150-step attempt found no encounter. The revised scope
ended training there. PID 37548 quit normally at (6,50) with one gold, an
empty Job and no stderr. Slots 1–4 retain their actual earlier states.
