# Battle37 and the Red Baron

Battle37 takes place in the Map77 Galam Kingdom region. The preceding Battle36 victory scene
restores field control on Map53. The current Battle37 implementation covers the Hell Hound’s
learned FLAME 2 action. The next milestone is admission of the private encounter with its 18
enemies, regions, opening and ordinary battle control. Victory, Lemon’s aftermath and continued
travel follow encounter admission. [Battle36](battle36-prism-galam.md) ·
[Battle37 formation and opening](../../../docs/research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) ·
[Chapter issue](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2615)

## Hell Hound’s learned FLAME 2

**Confirmed:** The pinned US source gives Hell Hound (enemy 29) enhanced spell power, zero MP and
a rank-2 FLAME book (packed byte 81). Spell 17 rank 2 has power 24, costs 0 MP, targets one
opponent at range 1 and checks fire resistance. Its attack properties allow casting under SILENCE.
`spellEffect_FlameBreath` takes the common spell-damage path with a 1-in-16 critical chance.
The source selector is `FLAME_BREATH|VARIATION2` (44).
[Enemy definition](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/enemies/enemydefs.asm) ·
[Spell table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm) ·
[Elements](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spellelements.asm) ·
[Damage routine](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/castspell.asm)

**Confirmed:** The managed test reads the authored `enemy-spells` yard and its controlled start.
Before session initialization it assigns the Sentry a two-rank learned book, packed byte 81 and the
offensive definitions from the private spell binder. With start seed `0x00081234`, the player's
Stay lets the ordinary AI choose FLAME 2 over the physical attack. The caster pays 0 MP and the
scene publishes one target and selector 44. Enhanced power raises 24 to 30 before resistance and
variance. The neutral target loses 26 HP. With major fire resistance the target loses 14 HP while
the caster retains SILENCE through the cast. Both cases acknowledge the action message, complete
the animation, acknowledge damage and accept the next player command. Kiwi's physical conversion
uses its existing selector 76. [Engine cases](../../tests/Sf2.Remake.Engine.Tests/EnemyFlameTwoTests.cs) ·
[Spell presentation](../godot/spell-presentation.md#learned-enemy-flame-breath)

Run the focused cases from `remake/` with the configured SDK and CLI home.
[Locked .NET environment](../development-and-verification.md#locked-net-workflow)

```powershell
$project = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
& $env:DOTNET_BIN restore $project --locked-mode
& $env:DOTNET_BIN test $project --no-restore --filter 'FullyQualifiedName~EnemyFlameTwoTests|FullyQualifiedName~Battle27EnemyActionsTests.Flame|FullyQualifiedName~Battle27EnemyActionsTests.ZeroMpFlame|FullyQualifiedName~MonsterBreathTests.BreathSceneFlows'
```

**Unknown:** Natural Battle37 reach, private encounter playback, native Hell Hound pixels and audio,
and hardware timing remain unobserved for this action. The adapter compiles against the existing
six-frame group. The enemy battle sprite selects the source mouth and the adapter approximates
the particle trajectory. [Enemy sprite table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/enemies/enemybattlesprites.asm) ·
[Flame setup](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlescenes/animation/flamebreath.asm) ·
[Particle update and origins](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlescenes/animation/update/flamebreath.asm)
