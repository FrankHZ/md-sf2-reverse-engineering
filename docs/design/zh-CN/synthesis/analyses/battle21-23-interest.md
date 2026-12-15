# Battle21–23 兴趣点

[English](../../../synthesis/analyses/battle21-23-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**击倒眼前的敌人，谁就安全了？** 恶魔之尾的两只 Skeleton 一样强，只有一只倒下能让全队脱险。棋盘上，解了前排的围，后排却可能多挨一箭。到了鼠巢，先看谁能贴到鲍伊身边。

以下**推断**比较美版普通难度首战，三场都要让鲍伊活到击倒首领，才有机会直接清场。
文中的低档和高档是[逐战选取的等级与装备](#对比口径)，并非同一支队伍的练级过程。
[伤害与击数](#两档强度对比)从满血算起，按普通单击、防守方有效地形效果 0%、无治疗计算。一次命中不等于一轮。

## Battle21 对比 Battle20

池边有三只 Harpy 等的是击倒数，恶魔之尾的两只 Harpy 却要看队伍走进了哪个区域。队伍从东侧出发，起点都在四个触发区外。若要绕过近敌去找西侧的 Skeleton，先看谁会因这次推进而出动。

开场在 `(7,23)` 的 Skeleton 是首领，`(21,17)` 的那只则可能掉 Broad Sword。
两只都是 30 HP、54 ATT、40 DEF，弱火、弱风、强抗冰。
要是第二只已经能打到鲍伊，绕过它的代价有多大？

低档鲍伊有 37 HP，挨 Skeleton 或 Harpy 两下都会倒。
高档鲍伊有 54 HP，同样挨四下，Harpy 最多打掉 36 HP，Skeleton 却能造成 52–60 点伤害。
若首领还远，优先解决够得着鲍伊的 Skeleton 可以让他少冒险，也给队伍拿剑的机会。
若首领就在眼前，先打倒它可以省掉这场交手，却不会代收另一只的剑或 Dark Madam 的 Protect Ring。
两件都得分别满足一次性掉落条件。

[布阵、区域门槛与掉落（英文源）](../../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) ·
[首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle21-outcomes-and-devils-tail-return.md#actual-outcome-routing)

## Battle22 对比 Battle21

[三场战例](battle-design-analysis-pilot.md#棋盘决定何时扩大交战)解释了为什么擦伤一枚待命棋子也可能让它出动。
再看一个更难选的局面。
**假如计数还是零，两枚 Pawn 都只剩一击，且都够得着，先打哪枚？** 坐标只用来辨认开场的棋子。

- 击倒 `(11,6)` 的 Pawn，少一个能贴身攻击前排的敌人，计数不变。
- 击倒 `(13,6)` 的 Pawn，同样解了近处的围，计数却升到 1。
如果还活着，`(11,5)` 的 Knight、`(23,5)` 的 Rook 和 `(19,6)` 的 Pawn 就算满血也不用再等。
Knight 打 1–2 格，Rook 射 2–3 格。
若 Rook 行动时能找到射位，站在前排身后的治疗者也可能挨打。

十六枚棋子开场就已摆好，没有触发区。
只统计 128–138 号位，另五枚 Pawn 在 139–143 号位。
九枚待命棋子中，三枚等 1 次击倒，四枚等 3 次，两枚等 6 次。
受伤时跳过等待，回满后重新检查。
达到门槛不会额外插入一次攻击，仍要轮到它行动，也要够得着目标。

能不能趁机先打掉 Rook？高档鲍伊对满血的弱雷 Rook 用 `BOLT 1`，两次用完 16 MP，只能打出 34–42 伤害。
Rook 有 40 HP，可能还剩 6 HP，若施法前它还在待命，第一击就可能让它提前出动。
没有队友能补击时，先把治疗者移出射程也许更稳。

后排若为躲箭而靠拢，又可能一起挨 Queen 的 `FREEZE 2`。同样无冰抗，上一战 Dark Madam 每次打掉每人 10–12 HP，Queen 的强化法术却能打掉 13–15 HP。

若能持续围攻 King，击倒它就能免去后面的交手。
可 King 有 55 HP、40 DEF，每轮有两次行动机会，Bishop 还会治疗。
低档剑士独自要命中十次，打掉 48 HP、34 DEF 的 Knight 只需四五次。
高档英雄若仍用阿喀琉斯之剑（52 ATT），要打 King 五六次，换 Broad Sword（55 ATT）降到四五次。
队友能否接上，比第一人能否冲到 King 面前更重要。

[棋子、法术修正与等待（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) ·
[首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle22-outcomes-and-desktop-return.md#outcome-selection-and-actual-wrapper-returns)

## Battle23 对比 Battle22

鼠巢里可以放心补掉眼前的 Rat，不会因此放出下一批敌人。
但追上去可能踏进唯一的触发区，牵动六只 Rat 或 Bubbling Ooze。
Willard 和身旁两只 Rat 原本就不用等，Willard 每轮还有两次行动机会。

低档鲍伊满血只有 42 HP，Rat 一击至少造成 25 点伤害，Willard 一击至少 29 点，两边各打中一下他就撑不住。
若队友来不及击倒 Willard，先除掉能贴身的 Rat 就有意义。
高档鲍伊有 56 HP，同样两击最多损失 36 HP，这时可以考虑把火力留给 Willard。

但要给治疗者也留出位置。
Ooze 的冰属性吐息 `AQUA 2` 只打相邻一人，威力 15，不耗 MP，也绕过通常的沉默检查。
它也可能选择物理攻击。
若吐息打中无冰抗的鲍伊，两档都损失 13–15 HP，能多挨几下靠的是 HP 增长。
若能让它靠不到受伤的队友身边，就有机会把原本用来清敌的行动换成一次对首领的攻击。

[布阵、区域与 AQUA 选择（英文源）](../../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) ·
[Willard 的首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle23-outcomes-and-burrow-return.md#post-action-checks-and-leader-cleanup)

## 两档强度对比

**推断。** 属性与伤害沿用[对比口径](#对比口径)中的假设。物理样例为防守方有效地形效果 0% 时命中的普通单击，
法术按指定阶数及目标属性抗性结算。击数从满 HP 起算，省略暴击、追击、状态与治疗。
Battle20 的 Harpy 一行使用 Battle21 的鲍伊属性，用于对照两种敌人。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对阵 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 21 鲍伊（HP / DEF） | `SDMN` Lv17 · 37 / 22 | `HERO` Lv7 · 54 / 39 |
| Battle20 Harpy（48 ATT）→ 鲍伊 | 20–26 伤害 · 2 击 | 7–9 伤害 · 6–8 击 |
| Skeleton → 鲍伊 | 24–32 伤害 · 2 击 | 13–15 伤害 · 4–5 击 |
| 22 鲍伊（装备后 ATT / MP） | `SDMN` Lv19 · 46 / 13 | `HERO` Lv6 · 55 / 16 |
| 鲍伊 → Knight | 10–12 伤害 · 4–5 击 | 17–21 伤害 · 3 击 |
| 鲍伊 → King | 6 伤害 · 10 击 | 13–15 伤害 · 4–5 击 |
| 鲍伊 `BOLT 1` → 弱雷 Rook | 尚未学会 | 17–21 伤害 · 2–3 击 · 16 MP 最多施放 2 次 |
| 23 鲍伊（HP / DEF） | `HERO` Lv1 · 42 / 25 | `HERO` Lv8 · 56 / 41 |
| Rat（56 ATT）→ 鲍伊 | 25–31 伤害 · 2 击 | 13–15 伤害 · 4–5 击 |
| Willard（62 ATT）→ 鲍伊 | 29–37 伤害 · 2 击 | 17–21 伤害 · 3–4 击 |
| Bubbling Ooze `AQUA 2` → 无冰抗的鲍伊 | 13–15 伤害 · 3–4 击 | 13–15 伤害 · 4–5 击 |

**未知。** 自然到场等级、转职时机、随机属性、购买选择、可达路线、接敌地形效果、AI 决策和实际行动顺序仍待确定。
战区范围、交战背景选取方式和布阵只描述开局场地。

## 对比口径

本篇按 20 至 23 的编号逐场对比，采用美版原版普通难度的首次战斗。
走出妖精洞窟可进入 Battle21。棋盘战和 Willard 巢穴各有入战条件，中间要经过 Cotton Balloon 路线。
[妖精洞窟出口（英文源）](../../../../research/chapters/southern-travel-creed/fairy-cave-exploration-and-devils-tail-return.md) ·
[从桌面王国到巢穴](../chapters/southern-travel-creed/chapter-overview.md)

**已确认。** 按开场已布置的活敌计数，等待行动的敌人也计入。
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

## 来源简表

所链接的研究采用美版原版基线和固定 SF2DISASM 版本 `c834c652b6862bc5679fd7f69a38a7093206efc6`。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌群、地形与清场 | `spriteset20.asm` 至 `spriteset23.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm`、`CountRemainingCombatants`。 |
| 等待与行动 | `table_SwarmAiEnemyCounts2`、`CountDefeatedEnemies`、`GenerateBattleTurnOrder`。 |
| 装备、成长和法术 | Hassan 的 `Map9_EntityEvent11`、`shopinventories.asm` 索引 7、`itemdefs.asm` 条目 61/62、`allystats00.asm`、`growthcurves.asm`、`spelldefs.asm`、`spellelements.asm`、`AdjustSpellPower`。Lv17/19 的线性分子为 141/158，转职后 Lv6/7/8 为 44/52/61。 |
