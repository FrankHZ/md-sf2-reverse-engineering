# Battle21–23 兴趣点

[English](../../../synthesis/analyses/battle21-23-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

以下按 20 至 23 的编号逐场对比，采用美版原版普通难度的首次战斗。
走出妖精洞窟可进入 Battle21。棋盘战和 Willard 巢穴各有入战条件，中间要经过 Cotton Balloon 路线。
[妖精洞窟出口（英文源）](../../../../research/chapters/southern-travel-creed/fairy-cave-exploration-and-devils-tail-return.md) ·
[从桌面王国到巢穴](../chapters/southern-travel-creed/chapter-overview.md)

**已确认。** 按开场已布置的活敌计数，等待行动的敌人也计入。「新增」指上一编号槽位未出现的敌种。
HP / ATT / DEF 中的 ATT 已计入普通难度和装备。Battle21 通关后重新入战有条件地替换敌种。
[普通难度数值与敌群口径](battle18-20-interest.md#对比口径) ·
[Battle21 重战替换（英文源）](../../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md#f521-and-conditional-repeat-selection)

**推断的对比等级。** 沿用[成长基准](battle-growth-baseline.md#用于两档等级对比)的数量加权较低中位数，
高档取普通敌人最高等级加六。首领单列，第二只 Skeleton 计入普通敌群。
有效 `L_grind` 使当战最高等级的普通敌人落在基础击杀经验为 10 的档位。
以各自高档等级击倒首领 Skeleton、King 或 Willard，基础击杀经验分别为 10、50、40。
这些等级仅用于对照经验衰减。

| 战斗 | 普通敌人等级分布 | 单列首领 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 20 | Lv17 ×12 | — | 17 / 23 |
| 21 | Lv17 ×10、Lv21 ×1 | Lv21 Skeleton | 17 / 27 |
| 22 | Lv19 ×10、Lv20 ×5 | Lv24 King | 19 / 26 |
| 23 | Lv21 ×6、Lv22 ×5 | Lv25 Willard | 21 / 28 |

样例采用存活且出战的鲍伊。Battle21、Battle22 低档为剑士（`SDMN`）显示 Lv17、Lv19，
与经验有效等级相同。有效等级超过 Lv20 的各档均假定在显示 Lv20 时于教堂普通转职。
英雄（`HERO`）继承基准中的 Lv20 属性投影，再加上英雄职业的累计成长。
Battle23 低档已转职，显示 Lv1。鲍伊全程保留 `EGRESS`（8 MP），并在有效 Lv22 学会 `BOLT 1`（8 MP）。
[转职与学法术](battle-growth-baseline.md#两个普通转职样例)

假定剑士鲍伊装备 Ribble 支线取得的阿喀琉斯之剑（ATT +19，剑士、英雄可用），英雄鲍伊装备购买的
Broad Sword（ATT +22，英雄可用）。击败 Battle18 的首领后重新进入 Hassan，才会出现后期柜台
（零基索引 7）。样例假定队伍已在对应战斗前回城买到该剑。Battle21 的条件掉落也能为后续战斗提供 Broad Sword。
[取剑流程（英文源）](../../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) ·
[Hassan 柜台与职业许可](battle18-20-interest.md#对比口径)

## Battle21 对比 Battle20

**已确认。** 恶魔之尾沿用大多数敌种，胜利条件由全歼改为首领清场。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **12 → 12**。新增两只 Skeleton（**2/12**，17%），其中一只是首领，另一只占普通敌群的 **1/11**。十个敌位沿用旧种：3 名 Orc、2 只 Harpy、2 名 Dark Madam、2 名 High Priest 和 1 台 Arrow Launcher。相比池边战，多一名 Orc，少三只 Harpy。Skeleton 为 **30 / 54 / 40**，比 Harpy 高 6 ATT、2 DEF，少 2 HP。它弱火、弱风，具有较强冰抗。 |
| 法术 | 两名 17 MP 的 Dark Madam 沿用 `FREEZE 2`，两名 29 MP 的 High Priest 沿用 `HEAL 3` 和 `BLAST 2`。两只 10 MP 的 Harpy 仍会 `DISPEL 1`（5 MP），这次按区域待机。Skeleton 没有已学法术。 |
| 首领与掉落 | 鲍伊存活时，击倒第一只 Skeleton 可清场。第二只 Skeleton 的 Broad Sword 与一名 Dark Madam 的 Protect Ring 各有一次性行动掉落条件，首领清场不会代收。戒指开场入包后未装备，该 Dark Madam 仍是 31 DEF。 |
| 地形 | 从采用固定山谷背景的 18×26 池边战区，转入 Map67 的 32×42 野外战区。交战背景按地图选取。我方模板在东侧，首领小组在更靠西的位置。四个区域会激活指定敌人，开场模板均在区域外。 |

[布阵、区域门槛与掉落（英文源）](../../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) ·
[首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle21-outcomes-and-devils-tail-return.md#actual-outcome-routing)

## Battle22 对比 Battle21

**已确认。** 棋子替换了整支敌军，物理射程和攻击法术威力提升，部分敌人按击倒数等待。
[棋盘定性样例](battle-design-analysis-pilot.md#棋盘决定何时扩大交战)介绍布阵及有条件的应对。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **12 → 16**，全部换新（**16/16**，100%）：6 枚 Pawn、3 枚 Queen、Knight、Rook、Bishop 各 2 枚，以及 King。Pawn 为 **36 / 53 / 37**。Knight 为 **48 / 51 / 34**，Power Spear 射程 1–2。Rook 为 **40 / 48 / 31**，Robin Arrow 射程 2–3，上一战的 Arrow Launcher 只能在距离 2 攻击。 |
| 法术 | 三枚 26 MP 的 Queen 与两枚 36 MP 的 Bishop 沿用 Dark Madam 和 High Priest 的法术阶数。强化攻击法术使无对应抗性、无暴击时的每目标伤害增加，`FREEZE 2` 从 **10–12** 升至 **13–15**，`BLAST 2` 从 **6–8** 升至 **8–10**。King 新增强化 `BLAZE 2`（6 MP，射程 1–2，半径 1），对无火抗目标造成 **10–12** 伤害。Bishop 掌握 `HEAL 3`，实际治疗阶数取决于 MP 和治疗目标。 |
| 等待条件 | 开场 **16** 枚棋子都已在场且存活。九枚棋子在满血时按 **1、3、6** 三档击倒数等待，分别有 3、4、2 枚。原版只统计槽位 **128–138** 的 HP0。末尾 **139–143** 的五枚棋子被击倒时不会增加计数。受伤可绕过等待，回到满血便重新检查。七枚棋子采用其他行动指令。等待的棋子也已经排入回合。 |
| 首领与地形 | King 为 **55 / 55 / 40**，有 28 MP，每轮有两个行动条目。鲍伊存活时，击倒 King 可触发首领清场。Map22 的 30×30 战区采用固定棋盘背景，激活区域为零。敌军排成两行，与我方横列隔棋盘相对。观战的 Ponpei 和女仆战斗单位 HP 为 0，不计入敌人数。 |

[棋子、法术修正与等待（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) ·
[首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle22-outcomes-and-desktop-return.md#outcome-selection-and-actual-wrapper-returns)

## Battle23 对比 Battle22

**已确认。** Rat 和 Willard 抬高了巢穴战的物理攻击上限。棋子的范围法术换成了相邻单体的冰属性吐息。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **16 → 12**，全部换新（**12/12**，100%）：五只 Rat **41 / 56 / 32**、六只 Bubbling Ooze **32 / 47 / 35**，以及 Willard **50 / 62 / 36**。Rat 比 Pawn 高 3 ATT，低 5 DEF。Willard 比 King 高 7 ATT，少 5 HP 和 4 DEF。 |
| 法术 | Bubbling Ooze 掌握 `AQUA 2`（0 MP，射程 1，半径 0，威力 15，冰属性）。即使 MP 为零也能用，施放时绕过通常的法术沉默检查。有两种攻击可选时，AI 也可能选择物理攻击。Ooze 的物理暴击可施加沉默。Willard 和 Rat 没有已学法术。 |
| 首领与地形 | Willard 每轮有两个行动条目，无击倒数等待门槛。鲍伊存活时，击倒 Willard 可触发本战的首领清场。Map27 的 27×16 战区采用固定巢穴背景。我方从西侧模板入场，Willard 在中部偏东。一个区域控制六只 Rat 或 Ooze 的激活。Willard 及身旁两只 Rat 护卫无需等待这个区域。 |

[布阵、区域与 AQUA 选择（英文源）](../../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) ·
[Willard 的首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle23-outcomes-and-burrow-return.md#post-action-checks-and-leader-cleanup)

## 两档强度对比

**推断。** 属性与伤害沿用以上假设。物理样例为防守方有效地形效果 0% 时命中的普通单击，
法术按指定阶数及目标属性抗性结算。击数从满 HP 起算，省略暴击、追击、状态与治疗。
Battle20 的 Harpy 一行使用 Battle21 的鲍伊属性，用于对照两种敌人。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对阵 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 21 鲍伊（HP / DEF） | `SDMN` Lv17 · 37 / 22 | `HERO` Lv7 · 54 / 39 |
| Battle20 Harpy → 鲍伊 | 20–26 伤害 · 2 击 | 7–9 伤害 · 6–8 击 |
| Skeleton → 鲍伊 | 24–32 伤害 · 2 击 | 13–15 伤害 · 4–5 击 |
| 22 鲍伊（装备后 ATT / MP） | `SDMN` Lv19 · 46 / 13 | `HERO` Lv6 · 55 / 16 |
| 鲍伊 → Knight | 10–12 伤害 · 4–5 击 | 17–21 伤害 · 3 击 |
| 鲍伊 → King | 6 伤害 · 10 击 | 13–15 伤害 · 4–5 击 |
| 鲍伊 `BOLT 1` → 弱雷 Rook | 尚未学会 | 17–21 伤害 · 2–3 击 · 16 MP 最多施放 2 次 |
| 23 鲍伊（HP / DEF） | `HERO` Lv1 · 42 / 25 | `HERO` Lv8 · 56 / 41 |
| Rat → 鲍伊 | 25–31 伤害 · 2 击 | 13–15 伤害 · 4–5 击 |
| Willard → 鲍伊 | 29–37 伤害 · 2 击 | 17–21 伤害 · 3–4 击 |
| Bubbling Ooze `AQUA 2` → 无冰抗的鲍伊 | 13–15 伤害 · 3–4 击 | 13–15 伤害 · 4–5 击 |

Battle21 高档下，Skeleton 击倒鲍伊需要命中 4–5 击，Harpy 需要 6–8 击。
Battle22 的英雄鲍伊若继续装备阿喀琉斯之剑，要命中 King 5–6 击，改用 Broad Sword 后为 4–5 击。
在巢穴战中，更高的 DEF 降低了 Rat 和 Willard 的伤害。`AQUA 2` 的伤害区间相同，更多 HP 提高了击倒门槛。

**未知。** 自然到场等级、转职时机、随机属性、购买选择、可达路线、接敌地形效果、AI 决策和实际行动顺序仍待确定。
战区范围、交战背景选取方式和布阵只描述开局场地。

## 来源简表

所链接的研究采用美版原版基线和固定 SF2DISASM 版本 `c834c652b6862bc5679fd7f69a38a7093206efc6`。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌群、地形与清场 | `spriteset20.asm` 至 `spriteset23.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm`、`CountRemainingCombatants`。 |
| 等待与行动 | `table_SwarmAiEnemyCounts2`、`CountDefeatedEnemies`、`GenerateBattleTurnOrder`。 |
| 装备、成长和法术 | Hassan 的 `Map9_EntityEvent11`、`shopinventories.asm` 索引 7、`itemdefs.asm` 条目 61/62、`allystats00.asm`、`growthcurves.asm`、`spelldefs.asm`、`spellelements.asm`、`AdjustSpellPower`。Lv17/19 的线性分子为 141/158，转职后 Lv6/7/8 为 44/52/61。 |
