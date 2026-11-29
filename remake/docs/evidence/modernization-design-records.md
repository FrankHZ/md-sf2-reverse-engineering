# Modernization Design Historical Records

This archive preserves pre-implementation source baselines, stage plans, and design-only pilot
budgets moved out of [Modernization Design](../godot/modernization-design.md) during `#2386`
calibration so the main modernization owner clearly separates current accepted behavior from
unimplemented proposals. Historical baselines below describe the inspected commits at the time
those designs were written and do **not** represent current campaign reach or current acceptance.

## `#1543` Historical Baseline Inspection (`27f7416b`)

At the time `#1543` was drafted (inspected accepted commit
[`27f7416bbb58d62c9cc7995b44186d9b0f695544`](https://github.com/FrankHZ/md-sf2-reverse-engineering/commit/27f7416bbb58d62c9cc7995b44186d9b0f695544)),
the remake campaign reached Battle04 outcomes and the first prison input, and the inspected
reusable services were limited to Galam F663 Buy/Sell, opening Map3 Church Raise/Cure/Record,
field Party/Prepare, and shared two-slot Save. Current accepted `main` has since expanded in-world
services across Shops (Buy/Sell/Repair/Deals), Church (Raise/Cure/Promote/Record), and post-Taros
Caravan through Battle26 / first drought-state Pacalon
([Capability Status](../capability-status.md#campaign-feature-trace)).

### Inspected entry, write, and return chains (`27f7416b`)

| Chain | Owning source at inspected baseline |
| --- | --- |
| Setup → service instruction | `mapsetups.asm` → F663 entity-event table → `CURRENT_SHOP_INDEX` → `j_ShopMenu`; `src/sf2tool/remake_exploration_programs.py` and `ShopInstructionReader.cs` bound source stock/item terms rather than UI prices. |
| Talk → program → wait | `ExplorationInteractionQuery.cs` and `ExplorationDispatcher.cs` checked entity reach/facing and flag-selected event; `MapEventDispatcher.cs` installed caller context; `ProgramRunner.cs` created `ShopWait` / `ChurchWait`. |
| Answer → payment/custody → continuation | `GameSession.Submit` checked session/revision; `ShopService.cs` and `FieldService.cs` required live wait/token/offer and replaced carried party atomically; closing resumed the retained caller. |
| Party and Save consumers | `FieldInventory.cs`, `PartyStatusView.cs`, `ExplorationSessionView.cs` (delaying accepted Church Save until `CanWaitAtInput`), `OpeningPersistenceHost.cs`, and `OpeningSave.cs`. |

Conclusion retained in [Modernization Design](../godot/modernization-design.md#local-services-and-battle-overview-1543):
a host shortcut cannot fabricate a `ShopWait`/`ChurchWait` or replay an absent NPC script; remote
town access requires a dedicated Application availability/entry seam if later approved.

## `#1619` Pre-Implementation Baseline, Staged Plan, and Pilot Budget (`a480804e`)

Held acceleration (`#1619` Stages A/B/C and `#2168` rate selector `1.5×`–`3×`) is now
**implemented and accepted** in both exploration and battle. The pre-implementation baseline
inspection at [`a480804eb16fe34249a2c8543da62734a9c4f271`](https://github.com/FrankHZ/md-sf2-reverse-engineering/commit/a480804eb16fe34249a2c8543da62734a9c4f271)
identified seven coupled owners (`GameInput` / `InputSettings`, `ExplorationSessionView.Clock`,
`ExplorationPresentation`, `BattleSessionView` / `Navigation`, `BattleSceneView` / `BattleStoryView`
/ `BattleMapViewport`, `SessionAudio` / `BattleRetreatView`, and `GameRoot` / `WindowSupportHost`)
requiring a single scaled 60 Hz parent budget (cap 4 opportunities/callback) rather than
`Engine.TimeScale` or multiplying actor speeds.

### Historical A/B/C implementation slices and pilot bounds

| Historical slice | Planned paths | Acceptance boundary |
| --- | --- | --- |
| A · Shared input and exploration | `GameInput.cs`, `InputSettings.cs`, `ExplorationMovementHold.cs`, `ExplorationSessionView(.Clock).cs`, `ExplorationPresentation.cs`, `GameRoot.cs`, `WindowSupportHost.cs`, `SettingsHost.cs`, `ControlsHelpView.cs`, `GameText.cs`, `en.po`, `zh_CN.po` | Field movement/NPC/seed cadence, autonomous wait/camera/fade, Shift event order, release latch, and modal/transfer reset; accepted in [Presentation agreement records](presentation-agreement-records.md#held-acceleration-agreements-1619-a-and-1619-bc) and [Field programs](../verification/field-programs.md#held-exploration-rate-1619-a). |
| B · Battle clock | `BattleSessionView(.Navigation/.Inspection/.Clock).cs`, `BattleSceneView.cs`, `BattleMapViewport.cs` | Single parent 60 Hz budget routing movement, automatic turns, scene/HEAL logical work, story, appearance, and retreat while keeping text reveal real-time; matched HEAL work at 30/60/120 FPS. |
| C · Integrated finite acceptance | `engine_battle_rate_observation.gd`, `engine_battle_speed_observation.gd`, `PreVoyageLocalizationObservation.cs` | Map3 → Battle02 → EGRESS → Map3 handoff at both rates with real normal-pitch cue completion; recorded in [Host verification](../verification/host.md#held-battle-rate-1619-bc). |

The historical B/C pilot budget capped acquisition at 39 launches (45 s/launch, 100 KiB/report,
2 MiB total semantic reports) with O(1) clock state and 4-step callback cap. Subjective comfort,
exact original hardware timing, all-device controller drivers, and unrelated shutdown warnings
remain **Unknown**.
