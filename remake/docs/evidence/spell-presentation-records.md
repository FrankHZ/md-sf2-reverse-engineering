# Battle Spell Presentation — Historical Observation & Publication Records

> - **Current spell presentation & 89-rank/44-family owner:** [`../godot/spell-presentation.md`](../godot/spell-presentation.md)
> - **Current canonical media pipeline & Debug port:** [`../content/asset-pipeline-workflow.md`](../content/asset-pipeline-workflow.md) · [`../verification/debug-port.md`](../verification/debug-port.md)
> - **Pre-split verbatim source:** [`remake/docs/godot/spell-presentation.md` at `1839bd57`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1839bd5742665d464a14058b9b1abf09abb50fa2/remake/docs/godot/spell-presentation.md)

This page preserves historical per-slice spell-presentation verification receipts, controlled seed
recipes, budget measurements, completed failures, and superseded `derived/issue2xxx/review-v1`
launchers moved out of [`godot/spell-presentation.md`](../godot/spell-presentation.md) during
`#2383` Phase C1. **Do not append future unrelated tickets here**—record new slice observations in
their owning feature doc or PR handoff.

## Historical Provenance vs. Current Workflow Boundary

- **Historical review kits vs. current canonical selection:** The `derived/issue2xxx/review-v1`
  `Verify.ps1` / `Boot.ps1` launchers and incremental `sf2tool.remake_retail_assets` mount commands
  below record how each historical slice was verified against its own immutable successor package
  (`pre-voyage-spells-v2`, `equipment-v2`, `buff-v1`, `flame-v1`, `freeze-v1`, `bolt-v1`,
  `blast-v1`, `desoul-v1`, `dao-v2`, `apollo-v1`, `neptun-v1`, `atlas-v1`, `aqua-v1`, `kiwi-v1`).
  Today's active runtime and publication flow uses the canonical four-role selection in
  [`selection.json`](../content/metadata/selection.json) (`media/gameplay/kiwi-v1`) and
  [Private Media Pipeline](../content/asset-pipeline-workflow.md). Never rename a legacy package or
  wrapper and claim it was rerun under current defaults.
- **Closed dispositions & retained Unknowns:** `#1716` (`not_planned`) and `#1456` (`completed` with
  explicit gap dispositions) were closed by user decision—intermittent ObjectDB exit warnings
  (0–10 instances) / finalizer access violations (`0xC0000005`) and human foreground visual /
  hardware audiovisual acceptance remain **Unknown**, not confirmed fixes. Verify exact original
  source tables, seed JSONs, and verbatim prose at
  [`1839bd57`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1839bd5742665d464a14058b9b1abf09abb50fa2/remake/docs/godot/spell-presentation.md).

---

## Separate comparison boundaries

Historical `#523` HEAL kernel vs. continuous-cursor evidence (pinned SF2DISASM `c834c652`, PR550
`prepared-04` execution `3e69c2d49c8105c0e485dcbea70c688b57a86902` on Issue 515 `prepared-11`):

- **Confirmed — function comparison (`local/issue523/heal-scene/comparison/Compare.csproj`):**
  Calling `HealingFairy` with HEAL 1 and post-award seed `5C0D0000` (setup seed `00920000`) under
  trace-supplied `heal:fairy:after` / control-2 schedule matched all 244 returns (including 29
  conditional update draws). Proves the update kernel under an external schedule, not application
  schedule admission.
- **Confirmed — completed continuous-cursor comparison FAIL (`local/issue523/heal-scene/cursor-comparison/Compare.csproj`):**
  Running `HealingSceneCursor` from the same post-award seed (`Sarah recovered\n6 hit points.`)
  diverged first at recovery `bsc0B` (CP2059–2091, frames 32364–32367): cursor finished after 2
  opportunities (`lifetime FFFC`, age 4, delay 21) vs. 3 observed (`FFFB`, age 5, delay 20;
  `OpenAllyBattlesceneMiniStatusWindow` explicit move/VInt + wait). Recovery text return diverged in
  RNG (`43EE0000/FF80` vs. `D8800000/FF7F`); `bsc05` make-idle had 26 observed VInts vs. 2 DMA waits
  + Sleep(20), yielding 149 active opportunities vs. 154 observed (superseding an earlier
  hand-calculated 153 vs. 154 estimate). Endpoint seed coincidence (`8E2D0000`, HP `5->11`, MP
  `10->7`, EXP `+13`) does not waive the intermediate RNG divergence; the completed continuous-cursor
  **FAIL** remains unchanged across `8e6881ea` and PR557 `bfcb819fe61cf6b7f2a3a45822f6de51e411e559`.
- **Inferred / Unknown:** Extra recovery (+1) and make-idle (+4) VInts are inferred as CPU-work
  interruptions during numeric window construction and decompression; exact interrupted PCs and
  general gameplay-opportunity admission remain **Unknown**.
- **Confirmed — separate native settings comparison (`native-timeout-normal-01` / `native-timeout-reduced-01`):**
  Matched all 2,311 ordered semantic events across 6 scenes (HEAL 3 full-HP, HEAL 1 wounded ally,
  HEAL 2 self, physical scenes) and 65 neutral-input timeout ticks; owned by
  [`../verification/battles.md#heal-scene-verification`](../verification/battles.md#heal-scene-verification).

## Recovery, Cure & Equipment Recovery Records (#2227, #2232, #2291, #2317)

- **Enemy healing family (`#2227`):** `engine_enemy_healing_art_observation.gd` on controlled
  Battle06 Dark Cleric (`enemy-0` HEAL 1 on `enemy-8`, MP `7->4`, HP `1->11`, all 9 evil-fairy
  resources; HD, Original, and missing `healing-enemy/dust4` fallback) plus allied
  `engine_hd_heal_observation.gd` Battle04 counterexample. Engine suite: 3,263 pass / 50 skips.
  Retained failures: C# local-name collision, nonexistent `scene.json` assumption (`main-scenes.json`),
  missing Pillow, 64×64 viewport, probe field lookup, and 4-instance ObjectDB exit warnings (**Unknown**).
- **Prepared DETOX (`#2232`):** `engine_detox_art_observation.gd` on controlled Sarah Battle04
  (clean DETOX 1 Original `MP 10->7` 1 EXP; DETOX 2 missing `detox/frame-10` HD fallback + Reduced
  Flash `STUN 1->0` `MP 10->4` 5 EXP; DETOX 3 `MP 10->0`; silenced `status 768` `MP 10->7` no
  effect) and Battle09 (complete HD `Poison 2->0` 5 EXP). Engine gate: 3,263 pass / 50 skips.
  Retained failures: overlapping Release build lock, unnamed projection tuple, GDScript `Array`
  type, Battle04 poison-injection rejection -> dropped death-credit context in controlled start
  hook, cancel/reopen Magic row advance, and ObjectDB warnings (`local/issue2232`).
- **Equipment recovery (`#2291`):** `derived/issue2282/buff-v1` (175 files, 368,493,196 B) +
  `derived/issue2291/review-v1/Boot.ps1` + `engine_equipment_recovery_observation.gd`: confirmed
  Holy Lance (`holy-b` HP `1->11`, `holy-full-b` full HP / Battle26 Original-only fairy), White
  Ring (`aura-d` 7-ally area HP `10->25`, Reduced Flash + held speed), Rune Axe (`rune-c` complete
  HD poison+stun `3->0` with both notices, `rune-clean-a`, `rune-fallback`, `rune-missing`),
  Healing Seed (`seed-a` `NONE`), and learned regressions (`heal-a`, `detox-a`). Retained failures:
  accidental string-return compile error, `holy-a` late token check, `aura-c` end-turn recovery
  count, `holy-full-a` Battle26 fairy HD expectation, `rune-b` missing second cure notice (fixed),
  `rune-a`/`aura-b` recipe-10/active-member mismatches, and 2–6 ObjectDB exit warnings.
- **Enemy AURA recipient handoff (`#2317`):** `derived/issue2316/kiwi-v1` + `derived/issue2317/review-v1/Boot.ps1`
  + `engine_enemy_aura_observation.gd` on Battle19 Dark Bishop (`enemy-4` AURA 1 -> Bubbling Ooze
  body 0/pal 2, Dark Bishop 42/1, Gargoyle 9/0; recoveries `18/0/18`, MP `38->31`, Original &
  HD/Reduced Flash). Engine: 3,385 pass / 50 skips (26 healing / 1 skip). Retained failures: two
  pre-fix `LaterEnemyRecipientsKeepTheirOwnTextIdentityAndIdleWork` cases, standby seed,
  two-recipient geometry, numeric-array comparison, and up to 8 ObjectDB warnings.

### Supported historical AURA partition defect

**Confirmed historical compatibility defect; corrected by accepted `#2295`.** Unmodified `#2273`
`review-v1/seeds/aura.json` (recipe 10, 20 allies / 15 enemies, 0 retained allies) loaded on
pre-fix `buff-v1` with White Ring disabled (`aura-source-slots` on `initialization.sourceCombatants`)
because `BattleRestore.Build` kept all 45 Initialization source-slot entries after restoring 35
deployed actors. `#2295` fixed `WithDeployments` to preserve only restored-actor source mappings;
current behavior and reproduction live in
[`../application/battle-save-and-continue.md#historical-battle-source-slot-partition`](../application/battle-save-and-continue.md#historical-battle-source-slot-partition).
The original failed `aura-a` receipt remains historical evidence only.

## Support & Status Records (#2238, #2280, #2282)

- **DISPEL (`#2238`):** Published 3-frame `DEBUFF1` pilot (5,614 B; successor 361,637,333 B / 174
  files, max scene 3,193,914 B) and verified `engine_dispel_art_observation.gd` on Battle04 Kazin
  (Original, HD/Reduced Flash, missing `debuff-1/frame-2` fallback, silenced) and Battle07 (mixed
  seed `123456789` Cleric `128->896`; Dark Smoke AI SUPPORT on Sarah/Kazin, MP `20->15`). Retained
  failures: missing Pillow, unmasked palette words (`0x0EEE`), single-frame instant-text duration,
  enemy blocked/activation/ATTACK1 setups, and ObjectDB warnings (`local/issue2238`).
- **DEBUFF family (`#2280`):** `derived/issue2274/equipment-v2` (174 files, 368,469,461 B) +
  `derived/issue2280/review-v1/Boot.ps1` + `engine_debuff_family_observation.gd`: confirmed Battle26
  Sarah `SLOW 1/2`, Kazin `MUDDLE 1/2`, Tyrin `SLEEP 1`, MMNK Sarah bare Giant Knuckles (`31->287`),
  BRGN Rohde bare Grand Cannon (`54->310`), DISPEL ally/enemy regressions, and SLOW 2 Original /
  HD+Reduced+Fast / missing `frame-2` fallback. Retained failures: Continue async race, empty slot /
  float `Array.find`, Tyrin missing joined/deployed flag triggering Godot finalizer access violation
  `0xC0000005` (**Unknown**, `#1716`), opening overlay blocking old enemy probe, unawaited coroutine
  script errors, and 6–8 ObjectDB warnings.
- **BUFF family (`#2282`):** `derived/issue2282/buff-v1` (5,865 stereo PSH samples) +
  `derived/issue2282/review-v1`/`review-v2` + `engine_buff_family_observation.gd`: confirmed Karna
  `BOOST 1/2` (ordered mixed effective/ineffective), Sarah VICR Power Ring/Protect Ring/Wish Staff,
  Chester PLDN bare Valkyrie, Protect Ring Original/HD/body-fallback (`equipment/ally25-palette1/frame1`),
  and `review-v2` `compat-old-boost1` (`equipment-v2`) vs. `compat-new-boost1` (`buff-v1`). Retained
  failures: missing `97` audio/YM5 slot, `ActionMenu` vs. `ActionChoice`, off-by-one ring IDs,
  end-turn HP comparison, Valkyrie `ATT 8 -> 5` (one failed-record run hit `0xC0000005`, `#1716`),
  and 4–8 ObjectDB warnings.

## Flame Family (#2068 / #2105 / #2293 / #2409)

- **BLAZE 1 (`#2068`):** Mounted 2 tileset-2 rasters (`SpellGraphics02` at `0x1BF3E6`, 7,104 B,
  base palette `0x198A8` + `$022E/$028E/$08EE`, +4,496 B across 4 scenes, max scene 879,858 B) via
  `remake_retail_assets --family blaze`. Verified `engine_prepared_blaze_observation.gd` on Battle04
  Kazin (normal, coin-skip, Reduced Flash; 6 damage, MP `13->11`, 49 EXP, 1 kill, gold `60->110`;
  10 ObjectDB warnings) and Battle05 Galam Mage (`SF2_BLAZE_ENEMY=1`; MP `5->3`, HP `12->6`; 8
  ObjectDB warnings).
- **BLAZE 2 (`#2105`):** Mounted 6 rank-2 rasters (+14,240 B, max scene 883,418 B) via
  `remake_retail_assets --family blaze-2`. Verified Battle04 Kazin level 5 (`MP 13->7`, two 9-damage
  hits `1->0` and `11->2`, 49 EXP, gold `60->110`) under Normal, Reduced Flash, and Held 1.5× +
  coin-skip, plus rank-1 ally/enemy regressions and ObjectDB warnings.
- **Flame family (`#2293`):** Published `derived/issue2293/flame-v1` + `review-v2` (26 scenes, 182
  BLAZE/KATON bindings, 156 equipment bindings; engine 3,378 pass / 50 skips). Confirmed `blaze3`,
  `blaze4` HD, `katon1`, `katon3` HD/Reduced/Fast, Black Ring, Atlas Axe, Wizard enemy (`mainSeed
  2000<<16`), `Shining Ball` (`NONE`), silenced Magic, and `blaze4` incomplete-HD fallback. Retained
  failures: old `BattleRasterObservation` type name, relative project/namespace errors, controlled
  record spell/class/membership rejections, absent-slot-view exit-1 observer, unpromoted Black Ring
  Item index (WIZ Item 21), physical-attack enemy seed, early Shift press, `review-v1` closure-JSON
  `save-shape` failure, Ruff import order, and ObjectDB warnings.
- **Area-cast flame lifetime (`#2409` / `#2413`):** Re-verified `engine_prepared_blaze_observation.gd`
  on canonical four-role selection (`SF2_PRIVATE_OPENING_CONTENT` unset): baseline hid/emptied
  effect on both reaction tokens; fixed Original drew 24×48 flame and HD/Reduced/1.5× drew 96×192
  first flame across both reactions (`MP 13->7`, `1->0` and `11->3`, 49 EXP, 50 gold), retiring by
  reward; `SF2_BLAZE_SINGLE_TARGET=1` retired by sole reaction. **Budget deviation retained:** HD
  repeat working set reached **2.09 GiB** against the 2 GiB budget, so the remaining repeat was
  stopped and the earlier single-target receipt retained.

## FREEZE Family (#2298)

Published `derived/issue2298/freeze-v1` + `review-v1` (Battle26 pilot 14 Original + 14 HD rasters,
6,460,629 B / 0.21 s; 26 scenes, 104 FREEZE + 26 Freeze Staff bindings; reader peak 0.96 GB, native
peak ~1.30 GB; engine 3,378 pass / 50 skips). Confirmed `engine_freeze_family_observation.gd` across
`freeze1`–`freeze4`, Freeze Staff (`staff`), Blizzard (`none`), Battle19 Dark Madam (`enemy`),
HD/Reduced/Fast, and incomplete-HD fallback. Retained failures: non-UTF8 doc append, Ruff line
length, missing copied source dir, Tyrin/enemy controlled-record validation, enemy standby before
activation bit, audio-list dict assumption, missing `sfx-slots-unavailable` for command `120` (fixed
via PSG tone3 mapping), swapped trig axes, initial conhost memory measurement, and ObjectDB warnings.

## Lightning Family (#2301)

Published `derived/issue2301/bolt-v1` + `review-v2` (from `freeze-v1` 176 files / 370,341,646 B;
26 scenes, 30 Original/HD rasters, 182 BOLT/RAIJIN + 78 equipment bindings; native peak
1,330,892,800 B, scratch 817,677,889 B; engine 3,383 pass / 50 skips). Confirmed
`engine_bolt_family_observation.gd` on `bolt1`–`bolt4`, `raijin1`/`raijin3`, `halberd`, `ring`,
Battle18 `taros`, HD/Reduced/Fast, and incomplete-HD fallback. Retained failures: omitted
`--with pillow`, audio tuple missing `119`, Ruff line length, Halberd missing active flag, WIZ 21 vs.
PLDN 13 Item expectation, Taros range-2 physical decision & `AttackItem` filter miss, `review-v1`
GBK decode failure, and ObjectDB warnings.

## Wind Family (#2106 / #2306)

- **BLAST 1 (`#2106`):** Mounted 15 tileset-15 rasters (slot 15 at `0x1B800C`, header `0x1C2C56`,
  6,816 B, `$0EC8/$026C/$0C82`) + cue `114` WAV (51,192 B; `derived/issue2106/pre-voyage-spells-v2`,
  147 files, 5 rewritten = 105,448,603 B, max scene 888,552 B). Confirmed
  `engine_private_wind_cast_observation.gd` on Battle04 Sarah level 10 (Normal 15 frames, Reduced
  Flash 5 frames, coin-skip + 1.5×; MP `10->8`, 6 damage, 1 EXP, 1 kill, gold `60->110`) plus
  BLAZE 1/2 regressions. Retained failures (`local/issue2106-baseline`): DETOX 1 row offset, reset
  target query during Reaction, `sfx-slots-unavailable` for `114` (3 deadline failures before PSG
  tone3+noise mapping), and 8–10 ObjectDB warnings.
- **Wind family (`#2306`):** Published `derived/issue2306/blast-v1` + `review-v1` (from `bolt-v1`
  177 files / 373,560,638 B; pilot 23 Original/HD rasters, 0.29 s / 76,963,840 B peak; native peak
  1,348,579,328 B, scratch 400,884,507 B; 104 BLAST bindings across 26 scenes; engine 3,383 pass /
  50 skips). Confirmed `blast1`–`blast4`, Battle26 Dark Bishop `bishop` (`MAIN 2000`), HD/Reduced/
  Fast, and incomplete-HD4 fallback. Retained failures: Ruff import/line length, envelope-root
  `KeyError`, Sarah active-membership flag, Dark Bishop heal/physical decisions before `MAIN 2000`,
  and 6–8 ObjectDB warnings.

## DESOUL Family (#2307)

Published `derived/issue2307/desoul-v1` + `review-v1` / `verification-v1` (26 scenes, 52 learned +
26 Dark Sword bindings; Draft PR `#2318`; engine 3,383 pass / 50 skips). Confirmed
`engine_desoul_family_observation.gd` on `desoul1`, `desoul2` HD/Reduced/Fast/incomplete, `miss`,
`silence`, and `dark-sword`. Retained failures: preparation interpreter/format/audio-selection
failures, initial missing `106` audio slot, first Item observer expectations, unregistered-mount
planner refusal, and 6–8 ObjectDB exit warnings.

## ABSORB Family (#2309)

Reused `derived/issue2307/desoul-v1` (178 files / 374,714,972 B; warp `89` pilot 24,093 stereo
frames / 96,372 B; native peak 1,328,558,080 B, scratch 395,500,164 B; engine 3,383 pass / 50 skips)
with `derived/issue2309/review-v1` (104 SPOIT + 702 equipment appearance bindings across 26 scenes).
Confirmed `engine_absorb_family_observation.gd` on `indra` (`37->32` / `0->5`), `demon-full`
(`37->32` / `60`), and `supply-empty` (`0`/`0`), HD/Reduced/Fast, and incomplete-HD body fallback
(Misty Knuckles covered by reader/appearance closure). Retained failures: empty-target observer
expecting two MP-change events at zero, and 4 ObjectDB exit warnings.

## Summon Families — DAO (#2310), APOLLO (#2312), NEPTUN (#2313), ATLAS (#2314)

All four verified 52 rank bindings across 26 scenes on controlled Battle26 SORC Kazin records (Wooden
Rod, seed `0x0DA20000`; engine 3,383 pass / 50 skips except ATLAS inherited-env run noted below):

- **DAO (`#2310`):** `derived/issue2310/dao-v2` + `review-v1` (`dao-v1` rejected for wrong
  invocation palette offset); `engine_dao_family_observation.gd` confirmed `dao1-single/multi`
  (22 vs. 11/9, 8 MP), `dao2-single/multi` (50 vs. 25/19, 15 MP), HD/Reduced/Fast, incomplete-HD.
  Retained failures: missing Pillow, redundant inherited audio request, unset DAO selector, over-max
  HP, 1-frame caster visibility reset, and 8 ObjectDB warnings.
- **APOLLO (`#2312`):** `derived/issue2312/apollo-v1` + `review-v1`; `engine_apollo_family_observation.gd`
  confirmed `apollo1-single` (21, 10 MP), `apollo2-multi` (24/25, 17 MP), HD/Reduced/Fast,
  incomplete-HD. Retained failures: initial preloaded pose order audit fix, source-dir assumption,
  non-UTF8 report read, formatter line length, and 8 ObjectDB warnings.
- **NEPTUN (`#2313`):** `derived/issue2313/neptun-v1` + `review-v1` (reader peak 976 MB, native
  peak 1.34 GB); `engine_neptun_family_observation.gd` confirmed `neptun1-single` (37, 12 MP),
  `neptun2-multi` (38/30, 19 MP; water y `64 -> -21`), cues `77/108/110/115`, HD/Reduced/Fast,
  incomplete-HD. Retained failures: `audio-command-unavailable` (unmounted `108/115`),
  `sfx-slots-unavailable`, draft `108` third-channel mask fix, source-dir/TEMP warnings, and 8
  ObjectDB warnings.
- **ATLAS (`#2314`):** `derived/issue2314/atlas-v1` + `review-v1` (reader peak 887 MB, native peak
  <1.4 GB); `engine_atlas_family_observation.gd` confirmed `atlas1-single` (43, 14 MP),
  `atlas2-multi` (45/35, 23 MP), base-bank frame 1 -> impact frame 0, cues `77/83/84`, HD/Reduced/
  Fast, incomplete-HD. Retained failures: initial pose-order witnesses superseded by bank-traced
  correction; inherited-env engine run completed 3,392 pass / 6 skip / 35 FAIL (missing
  `SF2_PRIVATE_CONTROLLED_START`; fresh rerun of those 35 + `SummonSpellTests` gave 5 pass / 35
  optional skips); Git tree quoting, TEMP warnings, URL, encoding, and 8 ObjectDB warnings.

## Breath & Converted Attack Records — AQUA (#2315) & KIWI (#2316)

- **AQUA (`#2315`):** `derived/issue2315/aqua-v1` + `review-v1` (26 scenes, 7 current rank bindings;
  reader <900 MB, native <1.31 GB, <4.4 s; engine 3,383 pass / 50 skips). Confirmed
  `engine_aqua_family_observation.gd` on Battle16 Kraken Head (`aqua1`, 16 damage) and Battle23
  Bubbling Ooze (`aqua2`, 15 damage), cue `104`, HD/Reduced/Fast, incomplete-HD. Retained failures:
  missing Pillow, Battle16 filename, raw palette-bit rejection, nullable build error, save-writer
  overload, nonformation deployment, Kraken swarm guard, Battle23 dead leader, Ooze standby, lost
  Shift gesture, relative-output/ctypes/encoding setup errors, and 6–10 ObjectDB warnings.
- **KIWI (`#2316`):** `derived/issue2316/kiwi-v1` + `review-v1` (26 scenes, 104 KIWI bindings;
  reader peak 882 MB, native <1.33 GB, <4.7 s; engine 3,383 pass / 50 skips). Confirmed
  `engine_kiwi_breath_observation.gd` on `#1956` controlled Monster conversion (body 27 / seq 84,
  selector `76`, 6 growth states, cue `92`, 39 damage, 48 EXP, 0 MP), Original/HD/Reduced/Fast/
  incomplete-HD, plus `PromotedMonsterConvertsAnAdmittedOwnSideStrikeAfterTheGuard` engine test
  (own-side MUDDLE seam is engine-verified, not native friendly-target observed). Retained failures:
  unneeded separate `92` candidate, unprefixed body key (`equipment/ally27-palette0/`), Git tree
  quoting, CLI help path, import-order lint, Pillow 11.3 vs. pinned 13.0 PNG encoding diff (equal
  decoded pixels), and 0–8 ObjectDB warnings.
