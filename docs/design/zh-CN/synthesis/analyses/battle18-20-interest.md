# Battle18–20 兴趣点

[English](../../../synthesis/analyses/battle18-20-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

以下比较采用美版原版普通难度的首次战斗，按 17 至 20 的编号逐场对照。
[西南 Parmecia 分岔（英文源）](../../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#independent-map68-entrance-to-map23)
允许队伍在赢得 Battle19 之前进入精灵村。Battle20 由鹰身女妖之池另行触发。
[池边入战（英文源）](../../../../research/chapters/southern-travel-creed/harpy-pond-approach-through-battle20-entry.md)

**已确认。** 敌群按开场已布置的活敌计数，等待行动的敌人也计入。「新增」指上一编号槽位未出现的敌种。
HP / ATT / DEF 中的 ATT 已计入普通难度和装备。已通关的 Battle19 在重新开战时可以替换敌种。
本文采用首次战斗的原有敌群。
[普通难度与装备](battle15-17-interest.md#对比口径) ·
[Battle19 重战替换（英文源）](../../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md#f519-and-level-dependent-repeat-selection)

**推断的对比等级。** 使用[成长基准的数量加权较低中位数和经验衰减档](battle-growth-baseline.md#用于两档等级对比)。
塔洛斯（Taros）与 Battle19 首领 Orc 单列，另两名 Orc 和五只 Harpy 都计入普通敌群。
在有效 Lv23 时，各战最高等级的普通敌人（Lv17）处于 +6 档，基础击杀经验为 10。
塔洛斯（Lv20）仍在 +3 档（40），首领 Orc（Lv17）在 +6 档（10）。衰减档描述每次符合条件的击杀收益。

| 战斗 | 普通敌人等级分布 | 单列首领 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 17 | Lv12 ×2、Lv14 ×4、Lv15 ×4、Lv16 ×2、Lv17 ×2 | — | 15 / 23 |
| 18 | Lv12 ×3、Lv14 ×3、Lv15 ×3、Lv16 ×2、Lv17 ×2 | Lv20 塔洛斯 | 15 / 23 |
| 19 | Lv15 ×3、Lv16 ×4、Lv17 ×7 | Lv17 Orc | 16 / 23 |
| 20 | Lv17 ×12 | — | 17 / 23 |

低档样例采用存活且出战的剑士鲍伊（`SDMN`）和法师卡辛（`MAGE`），显示等级与经验有效等级相同。
高档样例假定表中角色在显示 Lv20 时于教堂普通转职，随后升到显示 Lv3、有效 Lv23。
沿用[成长基准中的 Lv20 继承属性](battle-growth-baseline.md#两个普通转职样例)，再加上转职职业的累计成长。
继承属性与后续成长均为代表性投影。低档鲍伊掌握 `EGRESS`，英雄（`HERO`）档还掌握 `BOLT 1`（8 MP）。
低档卡辛掌握 `BLAZE 2`、`MUDDLE 1` 和 `DISPEL 1`。巫师（`WIZ`）档保留后两项，
继承 Lv18 学到的 `DESOUL 1`，并在有效 Lv22 学到 `BLAZE 3`。

假定鲍伊已走 Ribble 的树洞支线取得阿喀琉斯之剑，并在两档都装备它（ATT +19，剑士、英雄可用）。
卡辛沿用 Hassan 早期柜台（零基索引 6）的 Power Stick（ATT +15，法师、巫师可用，法术威力无加成）。
击败塔洛斯后重新进入 Hassan，才会出现后期柜台（索引 7）。若玩家在 Battle19 前回城购买，
英雄鲍伊可选 Broad Sword（ATT +22），剑士阶段无法装备。
[取剑流程（英文源）](../../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) ·
[Hassan 商店与教堂](battle-growth-baseline.md#两个普通转职样例) ·
[后期商人（英文源）](../../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#fresh-hassan-population-init-and-conditional-control)

物理算例采用防守方有效地形效果为 0% 时命中的普通单击。法术按指定阶数和属性抗性结算，
涉及施放次数时以满 MP 起算。伤害与满血所需命中数省略暴击、连击、反击、异常状态和期间治疗。
战区范围、布阵和激活记录只能确定布局。实际到场等级、随机成长、购买选择、具体可达路线、
接敌时的地形效果以及 AI 行动顺序均为**未知**。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

## Battle18 对比 Battle17

**已确认。** 普通敌种沿用上一战，区别在于多了一名首领。
[塔洛斯定性样例](battle-design-analysis-pilot.md#taros保护能对首领造成伤害的角色)
介绍备战条件和支援鲍伊的问题。本页补充限定条件下的数值对比。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **14 → 14**。塔洛斯是唯一新增单位（**1/14**，7%）。13 名普通敌人均为旧种（3 只 Gargoyle、3 只 Golem、2 台 Arrow Launcher、2 名 Master Mage、2 只 Soulsower、1 名 Black Monk）。比 Battle17 多一只 Golem，少一只 Gargoyle 和一名 Black Monk。普通敌群的 HP / ATT / DEF 各项最高值仍为 **33 / 43 / 32**。 |
| 法术 | 两名 14 MP 的 Master Mage 沿用 `BLAZE 2`（6 MP，射程 1–2，作用半径 1）。一名 19 MP 的 Black Monk 仍会 `HEAL 2` 和 `BLAST 1`。塔洛斯为 0 MP，也没有已学法术。他的武器提供 1–2 格物理射程，还可作为道具发动 `BOLT 2`（射程 1–3，半径 2，威力 16，无 MP 消耗）。敌人使用这把剑时，该流程不会损坏它。 |
| 首领与胜利 | 塔洛斯的 HP / ATT / DEF 为 **49 / 43 / 32**，MOV 为 0，每轮有两个行动条目。在直接攻击他的通常流程中，须由装备阿喀琉斯之剑的鲍伊选择「攻击」才可造成伤害。仅携带剑、向他施法或换用别的武器都过不了起始门槛。该规则属于本战的伤害判定。鲍伊存活时，击倒塔洛斯可触发首领清场。Battle17 要求全歼。 |
| 地形 | 从 Map69 的 30×32 野外战区进入 Map12 的 26×32 神殿战区，交战画面采用固定神殿背景。我方模板集中在南端，塔洛斯和三个近卫在北端，其余敌人分布于中间和两侧。五个区域可激活指定敌群。塔洛斯及其近卫无需等待区域激活。 |

[布阵、道具攻击和用剑门槛（英文源）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) ·
[首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md#outcome-selection-and-shared-battle-boundary)

| 对阵 | `L_ref` 鲍伊 `SDMN` Lv15（34 HP、41 ATT、19 DEF） | `L_grind` 鲍伊 `HERO` Lv3（46 HP、49 ATT、30 DEF） |
| --- | --- | --- |
| 鲍伊用阿喀琉斯之剑 → 塔洛斯 | 7–9 伤害 · 6–7 击 | 13–17 伤害 · 3–4 击 |
| 塔洛斯物理攻击 → 鲍伊 | 18–24 伤害 · 2 击 | 11–13 伤害 · 4–5 击 |
| 塔洛斯道具 `BOLT 2` → 鲍伊 | 单次 12–16 伤害 | 单次 12–16 伤害 |

**推断。** 高档的代表 DEF 降低了物理威胁。鲍伊两档都无雷抗，道具施放的伤害区间相同。
较高的 ATT 减少了满足用剑条件后的命中需求。攻击力更高的其他武器依然无法通过直接伤害门槛。
表中的击数只描述命中后的伤害累积。

## Battle19 对比 Battle18

**已确认。** 普通前排变硬，已学法术提升，塔洛斯的特殊伤害门槛退出。首领沿用普通 Orc 的属性与装备，
另有击倒首领触发清场的规则。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **14 → 15**。新增 **6/15**（40%），为 3 名 Orc、2 名 High Priest、1 名 Dark Madam。单列首领后，普通敌群中新增 **5/14**。沿用旧种 **9/15**，为 4 只 Soulsower、3 只 Gargoyle、2 台 Arrow Launcher。塔洛斯、Golem、Master Mage 和 Black Monk 退出。Orc 为 **30 / 43 / 37**，与 Soulsower 的 ATT 相同，DEF 高 **5**。普通敌人的最高 DEF 从 32 升到 37。 |
| 法术 | 一名 17 MP 的 Dark Madam 用 `FREEZE 2`（7 MP）接替两名 Master Mage 的 `BLAZE 2`（6 MP），射程同为 1–2，半径同为 1。对无对应属性抗性的目标，每目标普通伤害从火系 **8–10** 变为冰系 **10–12**。两名 29 MP 的 High Priest 接替一名 19 MP 的 Black Monk。`HEAL 3`（10 MP）的单体标称治疗量 **15 → 30**，射程 **0–2 → 0–3**。`BLAST 2`（5 MP）对无风抗目标的伤害从 **6** 变为 **6–8**，原先相邻单体的 `BLAST 1`（2 MP）升级为射程 1–2、半径 1。 |
| 首领与掉落 | 鲍伊存活时，击倒首领 Orc 可清场。第一名 High Priest 携带 Shining Ball，符合条件的行动击杀可触发一次性掉落，首领清场不会代收。常规开场入包时，道具上声明的 AI 使用标记会被清除，Shining Ball 与祭司已学的攻击法术是两回事。 |
| 地形 | Map68 的 48×32 野外战区比神殿更宽。我方模板贴近东侧，首领组位于中部偏西，其他敌人散布在两者之间和周围。三个区域从西缘向东延伸不同距离，用来激活指定敌人。我方模板都在这些区域以东。 |

[布阵、法术、区域与 Shining Ball（英文源）](../../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) ·
[首领清场与精灵村分岔（英文源）](../../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md)

同档内固定鲍伊的属性与阿喀琉斯之剑，对比两种敌人。

| 对阵 | `L_ref` 鲍伊 `SDMN` Lv16（43 ATT） | `L_grind` 鲍伊 `HERO` Lv3（49 ATT） |
| --- | --- | --- |
| 鲍伊 → Soulsower（27 HP、32 DEF） | 9–11 伤害 · 3 击 | 13–17 伤害 · 2–3 击 |
| 鲍伊 → Orc（30 HP、37 DEF） | 6 伤害 · 5 击 | 10–12 伤害 · 3 击 |

**推断。** 低档击倒 Orc 要五击。高档下 Orc 固定需要三击，而 Soulsower 最快两击便会倒下。
英雄鲍伊若装备可选的 Broad Sword
（52 ATT），对 Orc 可打 13–15 伤害，需 2–3 击。前排最高 ATT 仍为 43，
敌方可用更高阶治疗，实际施放阶数取决于 MP 和治疗目标。这个治疗选项和覆盖更广的风系攻击都会增加压力。

## Battle20 对比 Battle19

**已确认。** 鹰身女妖之池回到全歼胜利。Harpy 接替 Gargoyle 和 Soulsower，飞行敌人的单击更重，
其中三只带有条件等待。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **15 → 12**。新增五只 Harpy（**5/12**，42%），沿用旧种七名（2 名 Orc、2 名 Dark Madam、2 名 High Priest、1 台 Arrow Launcher）。四只 Soulsower、三只 Gargoyle 全部退出。飞行的 Harpy 为 **32 / 48 / 38**，比 Gargoyle 高 **3 HP / 10 ATT / 15 DEF**。它的暴击可施毒，且弱火、弱风。 |
| 法术 | 17 MP、掌握 `FREEZE 2` 的 Dark Madam 从一名增至两名。两名 High Priest 沿用 `HEAL 3` 和 `BLAST 2`。每只 Harpy 有 10 MP，掌握 `DISPEL 1`（5 MP，射程 1–2，半径 1）。AI 在支援指令中考虑沉默，范围评分至少要覆盖两名符合条件的施法者。能否执行到该指令并找到有效施法位置取决于当时的状态。 |
| Harpy 等待条件 | 开场 **12** 名敌人已布置且 HP 大于 0。三只满血 Harpy 分别在击倒数未达 **1、2、3** 时等待。原版只检查前 **11** 个敌人槽位是否为 HP0。门槛为 1 的那只恰在被漏计的末槽，单独击倒它无法推进另外两只的门槛。受伤可绕过等待，回到满血便重新检查门槛。另两只用普通攻击 AI。本战没有由区域触发的增援。 |
| 胜利与 Elric | 鲍伊存活时须清除全部十二名敌人。首次战斗 中池边的 Elric 是中立营救对象，战斗单位 HP 为 0，不计入活敌。首次胜利的救援剧情会让他加入队伍，有出战空位时才编入出战队伍。 |
| 地形 | Map51 的 18×26 战区使用固定山谷背景。中立 Elric 的场景位于北侧我方布阵附近的水中。两只 Harpy 布置在我方模板以北，多数敌人在更南边。本战没有激活区域。水池场景与布阵只给出初始布局，实际步行路线和接敌位置仍待确定。 |

[布阵、中立 Elric、等待与支援（英文源）](../../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) ·
[全歼与入队（英文源）](../../../../research/chapters/southern-travel-creed/battle20-outcomes-and-elric-recruitment.md)

Gargoyle 一行沿用本战鲍伊的代表属性，以便比较两种敌人。卡辛的伤害按单只 Harpy 的火弱点结算。

| 对阵 | `L_ref` Lv17 | `L_grind` 有效 Lv23 / 显示 Lv3 |
| --- | --- | --- |
| Battle19 Gargoyle → 鲍伊（`SDMN` 37 HP / 22 DEF 或 `HERO` 46 HP / 30 DEF） | 12–16 伤害 · 3–4 击 | 6–8 伤害 · 6–8 击 |
| Harpy → 同档鲍伊 | 20–26 伤害 · 2 击 | 14–18 伤害 · 3–4 击 |
| 卡辛 → Harpy（32 HP） | `MAGE`，36 MP · `BLAZE 2`（6 MP）· 10–12 伤害 · 3–4 击 · 最多施放 6 次 | `WIZ`，43 MP · `BLAZE 3`（10 MP）· 18–22 伤害 · 2 击 · 最多施放 4 次 |

**推断。** 两档中 Harpy 击倒鲍伊所需的命中次数都少于旧敌 Gargoyle。
巫师卡辛靠更高的火系法术阶数和转职加成，两次命中就能打掉一只满血 Harpy。
同样以满 MP 开始，他能施放的最高阶法术次数有所减少。实际等待何时解除、选择哪项法术、
能否同时命中多个目标仍为**未知**。

## 来源简表

原版源码锁定在 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
相应的美版 ROM 证据见各节所链接的英文研究页。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌群、战区和胜利条件 | `spriteset17.asm` 至 `spriteset20.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm`、`CountRemainingCombatants`。 |
| 装备、职业与 MP | `Map9_EntityEvent5/7/11`、`shopinventories.asm` 索引 6/7、`itemdefs.asm` 条目 61/62/89/110、`growthcurves.asm`、`allystats00.asm`、`allystats04.asm`、`spelldefs.asm`。Lv15/16/17 的线性分子为 123/132/141，Lv17 早熟分子为 156。转职后 Lv3 的线性、早熟、晚熟分子依次为 17/22/13。 |
| 特殊规则 | `DetermineIneffectiveAttack`、`UseItem`、`GenerateBattleTurnOrder`、`table_SwarmAiEnemyCounts1`、`CountDefeatedEnemies`、`JoinForce`。 |
