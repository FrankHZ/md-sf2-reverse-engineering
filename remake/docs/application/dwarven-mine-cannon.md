# Dwarven mine: Fairy recovery and Cannon

## Outcome and agreement

High rigor under [the campaign agreement](remaining-campaign-risk-baseline.md) and
[Issue1891](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1891): two real consumers
(Creed and the mine) retain loaded scene state across flags that select a different fresh population.
This slice continues the unchanged bilingual [Creed mine-approach slots](creed-recruitment.md),
entering Map30 from Map68 (57,25), completing recovery, handling Bowie's full pack, giving Cannon,
digging, returning control, saving/cold Continuing, leaving and reentering. It ends at an ordinary
controllable mine return. Astral, Dynamite, Battle24, North Cliff and later towns are excluded.

The original [mine owner](../../../docs/research/chapters/southern-travel-creed/creed-departure-dwarf-recovery-and-cannon-gift.md)
pins SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6` and the registered USA ROM.
Remake observations do not prove original natural reach, hardware timing or human presentation quality.

## Implementation boundary

The private selection admits Map30's base, F785 and F761 populations and their shared source callbacks.
The existing compiler lowers the source scenes, item helper and caller independently. A typed pack-space
branch and actor item addition reuse the four-slot inventory rule. They address the named combatant,
without party-wide fallback, membership/HP checks or an implicit one-time reward guard. Full addition
is a no-op; the source caller still owns narration, music, flags and subsequent actions.

`Sf2FieldSceneRestore` extracts the settled scene mechanics used by both actual consumers.
`Sf2CreedRestore` and `Sf2MineRestore` own their separate context/population admission. Existing
`SavedFieldScene` carries loaded population, actors/aliases/current list, following and layout deltas;
no executable continuation or new wire field is saved. The accepted save-format protection writes
populated scenes as field-v3 while continuing to accept prior Creed scene-v1 data.

A current F785 room keeps five dwarves and the digging 2×2 copy after F761. Fresh F761 entry has no
residents and also applies the 4×4 copy. Every Map30 save requires its actual scene; flags alone cannot
recover which room was loaded. In the F68-clear history B31 resolves to physical0 during recovery.
The later Bowie inline action replaces that temporary following. The distinct F68-set B can keep
its source follower relation. Current versus fresh layout/population must be checked separately.

## Acceptance and resources

**Confirmed** in the remake through native Godot state/input/projection/error observations:

| Boundary | Result and limits |
| --- | --- |
| Unchanged ordinary entrances | English and Chinese Creed mine-approach slots enter Map30 (8,20), Up. English Bowie already has three items after its earlier battle; Chinese Bowie has four. Neither seed is edited. |
| Recovery and helper ordering | Both consume1711–1727. English receives Cannon114 and completes1728/1730–1732. Chinese consumes1729, retains all four items and no F761, but the caller still sets F760 and clears F69. Fairy is hidden and Bowie has no final follower relation. |
| Full pack and real retry | Chinese gives Healing Seed from Bowie to Chester through Item/Give, then talks to128. Cannon fills Bowie's vacant slot and digging completes. A separate English branch first gives Sarah's Healing Drop to Bowie, observes the same refusal, then legally moves it to Chester and retries. These are ordinary inventory variations, separate from the unchanged English baseline. |
| Live versus fresh | Gifted live F785 retains five dwarves, hidden Fairy and the2×2 copy. Fresh F761 has only Bowie/Peter and the additional4×4 copy. Three versus eighteen changed cells are this fixture's deltas; unchanged copied cells are omitted. Five full decoded-data cold comparisons cover both live/fresh languages and the full-pack state. |
| Search and services | Dry Stone115 at(8,10), flag156, is acquired through ordinary Search in both languages; full Bowie sends it to Chester. Chinese repeat Search after reentry adds nothing. Map30 has no shop/church binding. |
| Exit and next consumer | Both leave, reenter the empty fresh room without recovery/reward replay, leave again and save under the existing southwest-Parmecia recipe. Final `return` slots are ordinary Map68 (57,25), Down, with Cannon custody and F760/F761, without F69. They are the next slice's inputs; no New Granseal audience is claimed. |
| Previous saves | Old Creed scene-v1 slots Continue and save as field-v3 with complete data equality in both languages. Old Battle23 upgrades recipe5→6 and initializes the accepted extra carried definitions; its subsequent cold save is completely equal. Old Desktop loads/saves normally; elapsed ambient motion changes its RNG seed, so that observation is compatibility, not whole-data equality. |
| Changed conditions | `MineCannonTests` executes F68-clear alias0 and F68-set distinct B follow/action replacement, round-trips actual scene policy, and checks named dead/unjoined actor packs with0/1/3/4 items, full no-op and source-allowed repeated addition despite F761. These are controlled engine checks, not ordinary F68-set mine history. |

Resident128's F760 retry is observed. The producer admits all resident callbacks and the bilingual
catalog includes1705–1710: pre-recovery128, earthquake129, sick130, absent-Fairy131, digging132 and
F761-set131. Those optional lines are not reached in the tested ordinary histories. The Fairy route
crosses the healing zone before reaching the residents; current full-pack128 blocks the corridor
to the eastern group. Native attempts retain their navigation failures. Do not reinterpret admitted
source callbacks as naturally reached dialogue, or add a global F761 guard to suppress them.

No subsequent campaign slice is started by this work. Original natural timing, human visual/audio
acceptance and #1716 remain **Unknown** or outside this observation boundary. Menu Quit completes;
some runs retain the known two ObjectDB leak warnings, so this is not a clean-shutdown claim.

Initial free space: G about32 MiB; H about1.49 GiB. Existing toolchains/caches are reused. Candidate
world/media budget250 MiB; task build/observations/publication increment150 MiB; minimum H headroom
512 MiB. The first full candidate is about235 MiB, world100,634,495 bytes, below128 MiB reader bound.
Preparation is linear in selected content/media with estimated peak below1.5 GiB and no network/model
cost. External output uses an explicit task-owned scratch root; ordinary default stays checkout local/.
Localization remains a small checkout-local result copied into the task publication.

The reached music37/MITHRIL_DIGGERS uses the existing original-driver whole-channel recurrence and
unchanged-PCM workflow. MUSIC_ITEM27 uses source channel exhaustion and an unchanged finite PCM cut.
Controlled original-driver captures restore their core state and verify ROM/installation identity;
they do not establish natural mine timing. Finite effects reuse accepted same-command defaults;
no effect×Timer matrix is collected.
Old media, inputs and failures stay read-only. No complete predecessor bundle or tool installation is
copied. The final budget is750 MiB including a fresh complete rebuild, retained failures and a36 MiB
standalone player runtime, with512 MiB minimum H headroom. The full rebuild reproduces every world
field of the observed candidate; only its regenerated provenance list differs. Published live/fresh
cold observations from a different checkout/cwd retain complete data equality.

The affected74 engine checks and adapter compilation pass. Clean-head planner and actual CI results
are retained with the frozen PR. Shared Python edits prepare remake content;
they do not change research extraction or evidence contracts. Do not rerun the old completed
aggregate merely to replace its retained obsolete-assertion failures. #1716 remains open.

## Explicit music return (#2549)

**Confirmed source and production reader.** `sub_5A278` branches on Bowie's pack. The
space branch at `loc_5A296` gives Cannon114, starts MUSIC_ITEM27, shows text1728, waits 100
ticks, closes text and sets F761 before requesting `$FB` and calling `cs_5A4FE`. The
helper arm belongs to the distinct `$F0` command. See the
[pinned mine source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map30/mapsetups/s2_entityevents.asm#L100-L124)
and [the audio owner](../godot/audio.md#explicit-previous-music).

On the Tristan production reader and pre-fix engine, ordinary interaction with entity128 at
Map30 (10,11) facing East reached `loc-5a296:7`, with one Cannon, F761, logical item progress
162/168 and `MUSIC_MITHRIL_DIGGERS` on the stack. The previous request failed with
`music-previous-unavailable` before digging. The fixed request pops that history at the same
script boundary. Replaced finite playback may stop there. An already delivered completion yields
the same restore, and a receipt for the replaced generation is stale.

| Observation | Result |
| --- | --- |
| Current reader and managed session | With space, the 100-tick wait remains and text1726–1728 then 1730–1732 complete. With a full pack, two ordinary talks produce 1729 with zero Cannon and no F761. A normal Give to Chester frees a slot. Talk then gives one Cannon, writes F761 and digs. The ordinary East step after either successful grant moves (9,11) to (10,11) with the single reward. |
| Current managed segment skip | The existing skip command starts at text1728 and uses the standard wait and presentation delivery. The same controlled retry digs, completes and releases field input. |
| Current native Godot | A controlled v6 settled visit restores Map30, F760/F785 set, F761 clear, Bowie with three carried items. Ordinary reading and a route with six early Confirm actions during logical text work, including1728, each show one item start, one item stop, one playing mine-music restart, F761, one Cannon and the three-cell digging change. Both accept the next East input and exit through the ordinary Quit menu. The silent driver supplies playback receipts. |

The controlled visit used the current reader, initialized party, actual F785 population and
source flags for the post-recovery retry. The v6 capture, write, read and restore used the
production snapshot APIs. For a comparable setup use Map30 (10,11), East, F67/F760/F762/F785 set
with F69/F761 clear and Bowie, Sarah and Chester active. Settle the room and give one legal item
to Bowie's initial two-item pack for space, or two for full. Drive entity128 with ordinary
interaction or the debug port's `field interact`. In the normal run acknowledge only at text
input. For accelerated reading send `story confirm` during GlyphCursor/GlyphDelay before
logical completion. Read `observe state`, `observe audio` and `observe layout 4`, then
send `field right` after control returns. The [debug launcher](../verification/debug-port.md#development-default)
accepts the validated v6 seed through `--save` in a fresh disposable directory.

Native playback order confirms a deliberate stop and restart in the observed routes. The
finish/dispatch order in the original player report remains **Unknown**. Native hold-to-skip
and post-dig conversation with the relocated dwarf were outside the confirmed observations.
The source permits another direct reward call if Bowie again has space. The managed full-pack
refusal and retry establish one successful grant. One observer attempt completed digging while
its early-Confirm detector missed the logical text phase. It was retained and rerun with the
logical phase predicate. The two passing native runs retain the known ObjectDB exit warning.

## Reproduction and private handoff

The stable private handoff `issue1891/HANDOFF.md` names source dependencies, exact head, native samples,
all completed failures and rebuild arguments. Its `Prepare.py` invokes maintained producers with an
explicit output root, source/ROM identity checks, selected audio and icon bindings. `Report.py` compares
whole decoded save data. `Play.ps1` uses the bundled runtime, stable shared inputs and separate player
namespaces; it can start at `mine-approach`, `full`, `live`, `searched`, `fresh` or `return` in either language.
No historical task checkout is needed for playback. The unchanged predecessor slots remain separate.

```powershell
# From the stable private handoff; normal interactive player:
./Play.ps1 -Language zh-CN -StartAt return
# Fresh automated native sample; other modes and exact seeds are in HANDOFF.md:
./Play.ps1 -Language en -Sample mine-review01 -Mode route
# Configured source checkout, after loading its private-input configuration:
uv run sf2 verify adapter
# Selected actual engine behavior:
& $env:DOTNET_BIN test remake/tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj -c Release --no-restore --filter 'FullyQualifiedName~MineCannonTests|FullyQualifiedName~CreedRecruitmentTests|FullyQualifiedName~CreedRestorationTests|FullyQualifiedName~OpeningRestoreTests'
```
