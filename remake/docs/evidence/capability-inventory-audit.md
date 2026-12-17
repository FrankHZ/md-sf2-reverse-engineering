# Capability inventory audit

[Current capability table](../capability-status.md) · [Scope #3024](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3024) ·
[Reviewed revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/bbc2329975c283ac85f884984b77042b68f5350a)

This Standard review covered every system and chapter row, the playable and engineering
boundaries, milestones and deferrals. It traced claims to readers, rules, chapter evidence
and tests, then checked for omissions from launch, Witch, System, Adventure, services,
battle input, ending and recent deliveries. It used tracked material and previous observations
only. The highest-impact questions concern restoring saves and finishing a battle.

## Progress and recovery risks

1. **Save compatibility.** A player could mistake a supported format for a portable save.
   The [writer](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs) selects by current
   and pending strategy. [Cold cases](../../tests/Sf2.Remake.Engine.Tests/EnemyTargetingSaveTests.cs)
   cover mixed choices. [Composition protection](../verification/battle-save.md#campaign-composition)
   applies separately, including backups. Keep the [#2855](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2855) default, optional Mod
   and unmarked predecessor records with their matching installations. For a refusal, compare
   required and installed selections for the primary and backup before considering recovery.
   The [Battle44 report](../application/fairy-woods.md#verification-boundary) calls one
   result “v6 battle”. Its [contemporary codec](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/78ce44dc6cbae2c44f4fc74463675387af6bcab6/remake/src/Sf2.Remake.Content/Persistence/SaveRecord.cs)
   reserves v6 for field records. Retain the battle observation without assigning that version.
2. **Campaign completion.** [#1818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818) and [#2620](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2620) accepted a
   [controlled tower party](../../tests/Sf2.Remake.Engine.Tests/Ending/InheritedEndingJourneyTests.cs)
   through credits. A [native bedside visit](mid-late-showcase-e2e.md#bedside-and-witch)
   failed after line 465. The [music fix](ending-castle-music.md#farewell-to-battle00)
   and [terminal return](../application/battle00-terminal-design.md#connected-verification)
   have distinct starts. A [subsequent native visit](ending-castle-music.md#bedside-to-battle00-in-one-native-session)
   carried the bedside music history through the repaired handoff. It ended at the
   first Battle00 action menu after a one-tile move. The three outcomes and
   return to title still rely on the separate terminal checks.
3. **Native shutdown.** [#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577) retains a Map36 crash. On recurrence, preserve
   build identity, cold entry and ordinary Quit diagnostics. The [two clean exits](host-verification-records.md#map36-ordinary-quit-2577)
   leave the cause unresolved.

### Battle43 Healing Rain

**At the reviewed revision** the risk was **Inferred** and the runtime result **Unknown**.
The [controlled follow-up](../application/battle43-zeon.md#blue-shaman-using-healing-rain)
confirmed the refusal in Normal and verified the fix through cold Continue. The original
audit identified a possible stall under either strategy. [Slot 143](../application/battle43-zeon.md#roster-and-field) is the
Blue Shaman with Holy Staff and two copies of Healing Rain. With Zeon at 250/500 HP, an active, unconfused
[HEALER5](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceMoveOrderAi.cs) tries
[healing](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySpellDecision.cs) before attacking.

- [Initialization](../application/enemy-difficulty.md#evidence-and-current-limits) gives
  80 + 29 = 109 ATT. [Item payment at review](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/bbc2329975c283ac85f884984b77042b68f5350a/remake/src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs#L177)
  called [RemoveItem](../../src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs)
  without the adjusted base, predicting 64 + 29 = 93.
- [ValidateItem → ValidateState](../../src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs)
  refreshes the expected loadout via [With](../../src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs),
  retaining enemy ATT. [Continue](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationRestore.cs)
  independently expects the initialized value with remaining gear.
- [Roster checks](../../tests/Sf2.Remake.Engine.Tests/Battle43ContentTests.cs) cover holdings.
  The [Rain action fixture](../../tests/Sf2.Remake.Engine.Tests/FairyWoodsTests.cs) uses an
  unequipped caster. The [equipped regression](../../tests/Sf2.Remake.Engine.Tests/RecoveryItemSessionTests.cs)
  now exercises the automatic turn with and without a start policy.

## Player choices and discovery

- **New Game and battle feedback.** [#2404](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2404) and [#2510](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2510) have playable
  versions awaiting feedback. Check the [four difficulties and next-battle changes](../verification/host.md#difficulty-trial)
  and check [HP marks with animations Off](../verification/battle-ui.md#battle-animation-settings)
  against campaign art near 4K. [#3017](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3017) proposes windowed close-ups with animations On.
  [Camera closeout](../application/camera-composition-review.md#closeout-decision)
  under [#2424](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2424) leaves sea
  pacing and framing to [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406).
  Assess the optional crossing separately from its [technical handoff](voyage-mod-journey.md#route-and-landing-evidence).
- **Player guides and optional recruitment.** At the reviewed revision, the [English](../player-guide.md)
  and [Chinese](../player-guide.zh-CN.md) guides stopped at Battle29 and omitted
  [Adventure Depot](../godot/field-and-shop.md#adventure-depot) from the action list.
  [#3040](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/3040) addressed
  [#3029](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3029) in both guides,
  clarifying campaign coverage through the ending and Depot access from the first free walk.
  The [optional-content summary](../application/remaining-campaign-risk-baseline.md#optional-content-and-ownership)
  also listed Claude recruitment as open at review. [#3030](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3030)
  distinguishes [managed cold restore after recruitment](voyage-mod-journey.md#tunnel-payment-and-restart)
  from [native Continue in #3028](../verification/host.md#late-save-locations-3028) on a separate
  Hard tunnel visit without Mods. Native Continue after recruitment remains **Unknown**.
- **Save destinations.** [Map37](mid-late-showcase-e2e.md#nazca) showed an unknown place
  but resumed successfully. At the reviewed revision Map63, Battles27–28 and Battles33–43
  also lacked labels. [#3028 verification](../verification/host.md#late-save-locations-3028)
  covers the expanded [location lookup](../../game/src/Localization/SaveLocationNames.cs)
  and bilingual ship, tunnel and tower saves. [#2897](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2897) concerns paging.
