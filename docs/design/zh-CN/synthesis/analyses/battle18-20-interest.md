# Battle18–20 兴趣点

[English](../../../synthesis/analyses/battle18-20-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**什么时候值得让全队掩护鲍伊，绕过眼前的敌人？** 神殿里，队友替他挡下一击，就可能换来一次谁也替不了的进攻。精灵村外，队友自己补上这一击，反倒可能更早取胜。到了鹰身女妖之池，绕过去的敌人迟早还得打。

以下**推断**按美版普通难度首战比较。
低档用未转职的剑士，高档假定 Lv20 普通转职后练到英雄 Lv3，两档鲍伊都装备阿喀琉斯之剑。
表中从满血算起，只计普通命中，物理攻击按防守方有效地形效果 0% 算，不计治疗和特殊效果。
击数不代表行动顺序。
[路线、装备与成长假设](#对比口径)

## Battle18 对比 Battle17

西路要全歼，神殿的十四名敌人却可以只击倒塔洛斯（Taros）。
前提是鲍伊活着。
要用普通攻击打伤这位首领，得由鲍伊装备阿喀琉斯之剑并选择攻击。
把剑放在背包里、改用别的武器或施法都过不了这道检查。
[三场战例](battle-design-analysis-pilot.md#taros保护能对首领造成伤害的角色)讲了怎么掩护他接近。
这里算一算，**接近以后，还要掩护多久？**

塔洛斯有 49 HP、43 ATT、32 DEF，不能移动，每轮却有两次行动机会。
普通攻击够到 1–2 格，还能用剑施放 `BOLT 2`，射程 1–3 格、半径 2、威力 16。
他的 MP 虽为零，用剑却不耗 MP，剑也不会因此损坏。
以下鲍伊对雷属性既无抗性也无弱点。

| 对阵 | `L_ref` 鲍伊 `SDMN` Lv15（34 HP、41 ATT、19 DEF） | `L_grind` 鲍伊 `HERO` Lv3（46 HP、49 ATT、30 DEF） |
| --- | --- | --- |
| 鲍伊用阿喀琉斯之剑 → 塔洛斯 | 7–9 伤害 · 6–7 击 | 13–17 伤害 · 3–4 击 |
| 塔洛斯物理攻击 → 鲍伊 | 18–24 伤害 · 2 击 | 11–13 伤害 · 4–5 击 |
| 塔洛斯道具 `BOLT 2` → 鲍伊 | 单次 12–16 伤害 | 单次 12–16 伤害 |

低档鲍伊只有 34 HP，两下普通攻击至少造成 36 点伤害，自己却要命中六七次。
若护卫会截住治疗者，宁可先打通支援路线。
高档鲍伊连挨三下普通攻击最多损失 39 HP，自己三击就有机会取胜。
这时若治疗跟得上，留下护卫直取首领更有吸引力。

但三次雷击最多能造成 48 点伤害，超过高档鲍伊的 46 HP。
队友挤在鲍伊身边，还可能一起中招。
决定谁跟上时，既要让治疗够得着鲍伊，也要看能否避免两人同时挨雷击。
塔洛斯和身边三名护卫都不必等五个区域触发，不能指望他们等全队站好。

[布阵、道具攻击和用剑门槛（英文源）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) ·
[首领清场（英文源）](../../../../research/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md#outcome-selection-and-shared-battle-boundary)

## Battle19 对比 Battle18

这回不必把最后一击留给鲍伊。十五敌中有三名 Orc，只有开场在 `(14,19)` 的那名倒下时，才可能在鲍伊存活的情况下清场。若只能先打到另一名 Orc，**花几次攻击来开路才划算？**

| 对阵 | `L_ref` 鲍伊 `SDMN` Lv16（43 ATT） | `L_grind` 鲍伊 `HERO` Lv3（49 ATT） |
| --- | --- | --- |
| 鲍伊 → Soulsower（27 HP、32 DEF） | 9–11 伤害 · 3 击 | 13–17 伤害 · 2–3 击 |
| 鲍伊 → Orc（30 HP、37 DEF） | 6 伤害 · 5 击 | 10–12 伤害 · 3 击 |

Orc 和 Soulsower 都有 43 ATT。
低档鲍伊对付前者却要多打两下。
若两者都威胁着队友，先解决较快倒下的 Soulsower，可以早些腾出人手。
若首领已在几名队员的攻击范围内，就有机会赶在治疗前合力击倒它。
合围时也要留点间距。
Dark Madam 的 `FREEZE 2` 和上一战 Master Mage 的 `BLAZE 2` 射程都是 1–2 格，半径都是 1，对相应属性中性的目标，每人承受的伤害却从 8–10 升到 10–12。

两名 High Priest 会 `HEAL 3`，射程 0–3 格，基础治疗量 30，足以补回 Orc 的全部损失。能否施放、用哪一阶，还要看距离、目标和 MP。

高档鲍伊仍要打 Orc 三下。
若已回 Hassan 买到并装备 Broad Sword，英雄的 ATT 从 49 升到 52，每击 13–15，只有两击都打出 15 才能独自两击取胜。
仍值得留人补击。
若想拿第一名 High Priest 携带的 Shining Ball，还得先满足击倒他的掉落条件，首领清场不会代收。

[布阵、法术、区域与 Shining Ball（英文源）](../../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) ·
[首领清场与精灵村分岔（英文源）](../../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md)

## Battle20 对比 Battle19

池边十二名敌人都得击倒，鲍伊也得活着。首次入战的 Elric 是中立救援对象，战斗 HP 为 0，不计入活敌。首次获胜后他才加入，有空位才出战。现在值得掩护的可能是能烧伤 Harpy 的卡辛。

五只会飞的 Harpy 中有两只在我方起点以北。
把鲍伊的属性固定在本战，再看上一战的 Gargoyle，就能看出单独追击有多危险。
卡辛一行按一只弱火的 Harpy 计算，两阶火焰都能打到 1–2 格外，半径为 1。

| 对阵 | `L_ref` Lv17 | `L_grind` 有效 Lv23 / 显示 Lv3 |
| --- | --- | --- |
| Battle19 Gargoyle（38 ATT）→ 鲍伊（`SDMN` 37 HP / 22 DEF 或 `HERO` 46 HP / 30 DEF） | 12–16 伤害 · 3–4 击 | 6–8 伤害 · 6–8 击 |
| Harpy（48 ATT）→ 同档鲍伊 | 20–26 伤害 · 2 击 | 14–18 伤害 · 3–4 击 |
| 卡辛 → Harpy（32 HP） | `MAGE`，36 MP · `BLAZE 2`（6 MP）· 10–12 伤害 · 3–4 击 · 最多施放 6 次 | `WIZ`，43 MP · `BLAZE 3`（10 MP）· 18–22 伤害 · 2 击 · 最多施放 4 次 |

高档鲍伊挨 Harpy 三下就可能倒。
巫师卡辛靠转职加成和更高阶的火焰，两次就能烧掉一只满血 Harpy。
可满 MP 也只够放四次 `BLAZE 3`，若每次只烧一只，最多独力解决两只。
让队友补击能省下 MP，范围施法则要先看会擦伤谁。

十二敌开场都已在场。
两只 Harpy 正常行动，另三只满血时分别等到击倒数达到 1、2、3。
受伤就能绕过等待，回满后重新检查。
只统计前 11 个敌位中 HP 归零的数量，单独击倒末位那只门槛为 1 的 Harpy，不会推进另两只的计数。
若范围魔法只能打伤几只待命的 Harpy，先合力解决一只，可能比同时招来几只更安全。
施法者也要留意彼此间距，Harpy 选择 `DISPEL 1` 时，范围内至少要有两名符合条件的施法者才可能通过评分。

[布阵、中立 Elric、等待与支援（英文源）](../../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) ·
[全歼与入队（英文源）](../../../../research/chapters/southern-travel-creed/battle20-outcomes-and-elric-recruitment.md)

## 对比口径

本篇比较采用美版原版普通难度的首次战斗，按 17 至 20 的编号逐场对照。
[西南 Parmecia 分岔（英文源）](../../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#independent-map68-entrance-to-map23)
允许队伍在赢得 Battle19 之前进入精灵村。Battle20 由鹰身女妖之池另行触发。
[池边入战（英文源）](../../../../research/chapters/southern-travel-creed/harpy-pond-approach-through-battle20-entry.md)

**已确认。** 敌群按开场已布置的活敌计数，等待行动的敌人也计入。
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

## 来源简表

原版源码锁定在 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
相应的美版 ROM 证据见各节所链接的英文研究页。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌群、战区和胜利条件 | `spriteset17.asm` 至 `spriteset20.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm`、`CountRemainingCombatants`。 |
| 装备、职业与 MP | `Map9_EntityEvent5/7/11`、`shopinventories.asm` 索引 6/7、`itemdefs.asm` 条目 61/62/89/110、`growthcurves.asm`、`allystats00.asm`、`allystats04.asm`、`spelldefs.asm`。Lv15/16/17 的线性分子为 123/132/141，Lv17 早熟分子为 156。转职后 Lv3 的线性、早熟、晚熟分子依次为 17/22/13。 |
| 特殊规则 | `DetermineIneffectiveAttack`、`UseItem`、`GenerateBattleTurnOrder`、`table_SwarmAiEnemyCounts1`、`CountDefeatedEnemies`、`JoinForce`。 |
