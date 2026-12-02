# Battle36–38 兴趣点

[English](../../../synthesis/analyses/battle36-38-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

**已确认。** 对照美版原版普通难度的首次入战敌阵。新种指上一战开场没有的敌种。
活敌数计入首领和已在场的特殊单位，隐藏槽另列。敌人 HP / ATT / DEF 使用难度与装备
修正后的当前 ATT 和 DEF。Battle37 有独立入口，可以在 Battle36 获胜前开启，因此
此处按战斗编号对比 37 和 36。Battle38 的进路会检查 Battle37 是否已完成。
[Battle35 对照](battle33-35-interest.md#battle35-对比-battle34) ·
[Battle36 与 Battle37 的独立入口（英文源）](../../../../research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md#default-zone-request-widths-and-independent-battle37-admission) ·
[Battle38 准入（英文源）](../../../../research/chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md)

**推断。** `L_ref` 取普通开场活敌按数量加权的较低中位数。`L_grind` 取其中最高等级
加 6，对该敌仍有非零基础击杀经验的最后一档。Battle36 的八株 Lv40 棱镜花固定在场上
发射激光，故单列，让两档等级反映会移动的敌群。棱镜花仍计入开场活敌总数。
[对比等级与经验](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 普通开场敌等级与数量 | 单列敌人 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 36 | Lv32 ×4、Lv33 ×4、Lv36 ×3 | Lv33 Executioner、Lv40 棱镜花 ×8 | 33 / 42 |
| 37 | Lv33 ×5、Lv35 ×6、Lv36 ×4、Lv38 ×2 | Lv60 Red Baron | 35 / 44 |
| 38 | Lv35 ×2、Lv36 ×3、Lv38 ×5 | Lv70 Geshp、Lv38 自爆石 ×9（隐藏） | 36 / 44 |

假定鲍伊存活并出战，在教会从显示 Lv20 剑士普通转职为勇者。继承 HP / MP /
ATT / DEF 的投影值为 42 / 14 / 28 / 25，再按显示等级叠加勇者累计成长。
有效经验等级为显示等级加 20。三战的两档均固定装备 Great Sword（ATT +29）。
三战之前，Pacalon 的武器柜台已有此剑。Battle37 另列换装算例，假定鲍伊在
Battle36 满足条件掉落后已取得并装备 Battle Sword（ATT +35）。
[转职与法术学习](battle-growth-baseline.md#两个普通转职样例) ·
[Pacalon 武器柜台（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Battle Sword 掉落（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md#battle-sword-actual-inventory-drop-bit-and-delivery)

## Battle36 对比 Battle35

**已确认。** 开场活敌 **13 → 20**。新种为八株棱镜花和首领 Executioner（**9/20**）。
另外十一名能移动的敌人全是旧种。Bow Rider 从一名增至四名，仍是 **61 / 95 / 55**、
射程 2–3。Chaos Wizard 保留 `BLAZE 4`。前战有五只隐藏 Mud Man，这战的八株花开场
就在场上，每株 **62 / 20 / 55**、0 MP、0 MOV。

每株花的战斗槽位决定它沿上下左右哪个方向发射。决策先检查线上有无符合条件的我方单位。
激光实际发射时会按双方单位重新找目标，因此也能打到敌方。地形和单位都挡不住
光束。射线使用 48×48 战斗网格，可以延伸到可见战区之外。基础伤害 16 经普通
浮动后为 **12–16**。布阵表的十二个我方开场站位都避开了射线，这是各单位移动前
的布局。

Map53 在 (0,0) 取 28×32 战区，使用地形 36 和沼泽战斗背景。Battle35 则是 48×32
野外战区，有按区域出现的 Mud Man。鲍伊存活时击倒 Executioner 可清除残敌。
Geshp 在剧情中出现。Executioner 的 Battle Sword 另走战斗行动中的掉落判定。
[开场敌阵与地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) ·
[激光决策与伤害（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) ·
[Executioner 清场与返回探索（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md)

## Battle37 对比 Battle36

**已确认。** 开场活敌 **20 → 18**。新种为 Red Baron、两名 Evil Bishop、四只 Hell
Hound 和两只 Minotaur（**9/18**，只计非首领则是 **8/17**）。Executioner 回归为
普通敌人。Bow Rider 仍有四名，能用 `BLAZE 4` 的 Chaos Wizard 增至两名。
Evil Bishop 的法术表有 `AURA 2`（11 MP、半径 2）与 `BLAST 3`（8 MP）。
Hell Hound 带来相邻一格、消耗 0 MP 的 `FLAME 2`。

Lv60 Red Baron 的 **150 / 102 / 54** 高于前战 Executioner 的 **64 / 92 / 46**。
他装备的 Dark Sword 增加 50 ATT、扣除 5 DEF，AI 有合适用法时可将它作为攻击道具
施放 `DESOUL 1`。他习得的法术槽为空。速度字段给他两次行动排序记录。
物理暴击、二连击和反击另各有符合条件时 1/4 的判定，物理暴击增加 25% 伤害。

Map77 在 (16,32) 取 48×32 战区，使用地形 37 和野外战斗背景。敌阵分散，
部分单位由区域激活，Red Baron 位于远离我方开场站位的一端。鲍伊存活时，
击倒 Red Baron 可清除残敌。该战在道具掉落表中没有条目。首次胜利的剧情揭晓
Lemon 的身份。招募发生在后续独立事件，例如 Chaz 入队后触发的 Yeel 路线。
[开场敌阵与装备（英文源）](../../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) ·
[区域与两次行动（英文源）](../../../../research/chapters/moun-nazca-grans/battle37-activation-and-first-turn-dispatch.md) ·
[首领清场、掉落与剧情（英文源）](../../../../research/chapters/moun-nazca-grans/battle37-outcomes-and-lemon-aftermath.md) ·
[Yeel 招募（英文源）](../../../../research/chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md#chaz-join-lemon-join-and-changed-party-states)

## Battle38 对比 Battle37

**已确认。** 开场活敌 **18 → 11**。新种为 Geshp、两名 Dark Gunner、两只 White
Dragon 和一只 Cyclops（**6/11**，只计非首领则是 **5/10**）。Dark Gunner 为
**60 / 97 / 56**，装备射程 2–3 的 Buster Shot。White Dragon 为 **66 / 106 / 50**，
习得相邻一格、消耗 0 MP 的 `SNOW 1`。Lv70 Geshp 为 **180 / 116 / 51**，有两次
行动排序记录和 120 MP。习得的 `FREEZE 4` 消耗 12 MP，射程 1–3，只打一个目标。

Map66 在 (17,0) 取 32×32 战区，使用地形 38 和野外战斗背景。九颗自爆石开场
都在场外，HP 为 0。三个区域标记各管一组三颗，槽位尚未初始化且出生格空着时
才会入场。占位可能让石头等到后续检查才出现。入场后为 **45 / 0 / 60**、4 MOV，
走专属爆炸决策，双方单位均可为决策提供目标。爆炸命中离石头曼哈顿距离 1–2
的有单位格，排除中心格。普通非反击路径对普通目标造成 **14–18**，对其他自爆石
造成 **18**。只有排序后的最后一个目标是被这次伤害击倒的自爆石，才可登记立即
爆炸。一次爆炸即使击倒多颗石头，也只会登记一次后续爆炸。

鲍伊存活时击倒 Geshp 可清除残敌。未上场且 HP 为 0 的石头不会拖延战斗结束。
两名 Dark Gunner 中只有一名（槽位 9，敌人 ID 137）有条件掉落 Buster Shot。
被首领清场规则移除时，这名枪手不会因此掉落道具。
[开场敌阵与地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) ·
[自爆石激活与 Geshp 行动（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-activation-and-first-turn-dispatch.md) ·
[爆炸范围与后续爆炸（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) ·
[首领清场与 Buster Shot 掉落（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-outcomes-and-geshp-aftermath.md)

## 两档强度对比

**推断。** 物理算例取防守方地形减伤为 0% 时的一次普通命中。法术和特殊行动取普通
伤害，`FREEZE 4` 按冰系中性抗性计算。倒下所需命中次数从满 HP 算起，排除治疗、
暴击、额外攻击和反击。例如 Red Baron 打 Lv15 勇者，基础伤害为 102 − 58 = 44，
两次随机扣减各最多减 5。

[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对照 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 36 鲍伊（HP / MP / ATT / DEF，已习得 BOLT） | `HERO` Lv13 · 67 / 18 / 69 / 53 · `BOLT 2` | `HERO` Lv22 · 85 / 21 / 78 / 74 · `BOLT 3` |
| 36 Bow Rider → 鲍伊 | 32–42 伤害 · 2–3 击 | 17–21 伤害 · 5 击 |
| 36 棱镜花激光 → 鲍伊 | 12–16 伤害 · 5–6 击 | 12–16 伤害 · 6–8 击 |
| 37 鲍伊（HP / MP / ATT / DEF，已习得 BOLT） | `HERO` Lv15 · 71 / 19 / 71 / 58 · `BOLT 2` | `HERO` Lv24 · 90 / 21 / 80 / 79 · `BOLT 3` |
| 37 Red Baron → 鲍伊 | 34–44 伤害 · 2–3 击 | 19–23 伤害 · 4–5 击 |
| 37 鲍伊 → Red Baron，Great Sword | 13–17 伤害 · 9–12 击 | 20–26 伤害 · 6–8 击 |
| 37 鲍伊 → Red Baron，换装 Battle Sword | 19–23 伤害 · 7–8 击 | 24–32 伤害 · 5–7 击 |
| 38 鲍伊（HP / MP / ATT / DEF，已习得 BOLT） | `HERO` Lv16 · 73 / 19 / 72 / 60 · `BOLT 2` | `HERO` Lv24 · 90 / 21 / 80 / 79 · `BOLT 3` |
| 38 Geshp `FREEZE 4` → 鲍伊 | 48–62 伤害 · 2 击 | 48–62 伤害 · 2 击 |
| 38 自爆石爆炸 → 鲍伊 | 14–18 伤害 · 5–6 击 | 14–18 伤害 · 5–7 击 |

DEF 提高后，Bow Rider 和 Red Baron 的物理伤害下降。激光和自爆石的单次伤害
区间不变，HP 提高后在部分伤害结果下能多撑一击。Geshp 的 `FREEZE 4` 在两档均
是两击倒下。表里的单目标次数未计入同一行动波及多人的情况，也未计入首领的
第二次行动。

**未知。** 自然流程的到场等级与成长、转职时点、购买与掉落归属、接敌时的实际
地形修正、AI 实际首先采用的动作与行动顺序、自爆石出场和后续爆炸，以及实际
触发的服务或演出表现。这里分析原版规则和给定状态，重制验收由能力状态页单独追踪。
[重制能力状态（英文源）](../../../../../remake/docs/capability-status.md)

## 来源说明

原版固定源为 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
美版零售版本的来源记录见各英文研究页。

| 核查项 | 固定源 |
| --- | --- |
| 开场敌阵、等级与地形 | `spriteset35.asm` 至 `spriteset38.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`。 |
| 激光与自爆石的目标选择 | `ProcessLineAttackerAi`、`GetLaserFacing`、`laserbattles.asm`、`ProcessExploderAi`、`PopulateTargetsListForSpell`、`spellranges.asm`、`InflictDamage`。 |
| 装备、法术、行动与胜利 | `itemdefs.asm`、`GetNextUsableAttackItem`、`spelldefs.asm`、`GenerateBattleTurnOrder`、`enemyleaderpresence.asm`、`enemyitemdrops.asm`。 |
| 勇者成长投影 | `allystats00.asm`、`growthcurves.asm`、`shopinventories.asm`（零基索引 10）。 |
