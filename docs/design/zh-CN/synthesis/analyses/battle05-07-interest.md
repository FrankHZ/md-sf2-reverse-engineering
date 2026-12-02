# Battle05–07 兴趣点

[English](../../../synthesis/analyses/battle05-07-interest.md) ·
[逐场索引](battle-design-index.md) ·
[Battle03–04 兴趣点样例](battle-interest-pilot.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

按战役顺序对比普通难度首次入场，依次是加拉姆城堡、返回格兰希尔的道路和古代之塔。
敌方属性按 **HP / 最终 ATT / DEF** 记录，ATT 已计入敌方难度修正与装备。
人数按入场时已布阵的存活敌人计算。
[渡海前覆盖审计（英文）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md#coverage-by-encounter)

### 两档参考等级

前几场已有受控队伍，但这些记录早于本段战役。
本页对每场普通敌人的存储等级按出场人数取中位数作为 `L_ref`，取最高等级加 6 作为 `L_grind`。
人数为偶数时取中间偏低的一项。三场分别计算后，得到相同的两档等级。

| 战斗 | 普通敌人等级与数量 | 单列单位 | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 05 | Lv2 × 3、Lv3 × 4 | 触发清场的 Lv3 骑士 × 1 | 3 / 9 |
| 06 | Lv2 × 3、Lv3 × 6 | — | 3 / 9 |
| 07 | Lv3 × 8 | Lv7 Dark Smoke × 2 | 3 / 9 |

Lv9 对 Lv3 敌人的等级差是 +6，处于最后一个非零基础击杀经验档（10）。
对 Lv2 的等级差是 +7，基础击杀经验为 0。
对 Lv7 Dark Smoke 的等级差只有 +2，基础击杀经验仍为 50。
最终动作经验至少为 1。Lv9 的衰减参考适用于普通敌人，Dark Smokes 的基础击杀经验仍明显较高。
[等级选择与经验规则](battle-growth-baseline.md#用于两档等级对比)

两档等级以首次入场的敌表为依据。
通关后能否再战，以及普通游玩要多久才能达到较高一档，均为**未知**。

### 合法队员与装备

选用已入队、处于出战队伍且存活的鲍伊（`SDMN`）、莎拉（`PRST`）和贾哈（`WARR`）。
三人的起始记录均为 Lv1，两档均沿用初始职业，保持未转职。
此时显示等级等于经验规则使用的有效等级，Lv3 是三场共用的普通敌人对照档。
算例假定此前已招募贾哈。
[成长与装备记录](battle-growth-baseline.md#装备和已学法术) ·
[贾哈入队（英文）](../../../synthesis/chapters/grans-opening/battle01-return-through-battle02.md)

卡辛在 Battle04 前以 Lv4 `MAGE` 入队。斯莱德在逃狱时随行，Battle05 首胜后才以
Lv5 `THIF` 入队。Battle06 后可选招募 Lv7 `TORT` 的 Kiwi。
入队等级取自 `allystartdefs.asm:table_AllyStartDefinitions`，三人都在本页 Lv3 对照表之外。
按 `allystats04.asm`，未转职的卡辛在 Lv5 学会 `BLAZE 2`。
[卡辛入队（英文）](../../../../research/chapters/grans-opening/battle03-to-battle04-content-route.md) ·
[斯莱德入队（英文）](../../../../research/chapters/grans-opening/battle05-to-battle06-content-route.md#after-program-jewel-recruitment-and-return) ·
[Kiwi 入队（英文）](../../../../research/chapters/grans-opening/battle06-to-battle07-content-route.md#granseal-content-recruitment-and-followers)

保持三人的起始武器已装备，分别是木剑（ATT +3）、木杖（+3）与短斧（+5）。
被俘影响地图上的角色出场与随行，已有证据的牢狱与卫兵脚本保留队伍装备。
Battle05 前，加拉姆 F663 状态的武器商可选购短剑和短杖，各为 +5 ATT，可替换原先的 +3。
货品取自 `shopinventories.asm` 的索引 1，ATT 加成分别取自
`itemdefs.asm` 的条目 57 和 86。
Battle06 的算例另列换剑对一个命中次数阈值的影响。
玩家实际购买、入场等级和成长结果仍为**未知**。
[牢狱与物品栏（英文）](../../../../research/chapters/grans-opening/battle04-to-battle05-content-route.md#entities-and-persistent-state) ·
[原版商店选择（英文）](../../../../../remake/docs/content/profiles-and-trust.md#finite-galam-shop-admission)

### 属性和命中次数的复算

成长输入按「初值 → Lv30 投影」书写。LINEAR 在 Lv3、Lv9 的累计比例分别为
`17/256`、`70/256`，EARLY 则为 `22/256`、`82/256`。
表中未标记的曲线均为 LINEAR。

| 队员 | HP | 基础 ATT | DEF | 本页使用的 MP |
| --- | --- | --- | --- | --- |
| 鲍伊 | 12 → 58 | 6 → 40 | 4 → 36 | — |
| 莎拉 | 11 → 41 | 6 → 26 | 5 → 25 | 10 → 42 EARLY |
| 贾哈 | 9 → 41 EARLY | 9 → 37 | 7 → 45 | — |

取上列累计比例的分子为 `cumulative`，按
`start + floor(((projected30 − start) × cumulative + 128) / 256)` 计算。
装备 ATT 加成计入基础 ATT 之后。例如贾哈 Lv3 的 DEF 为
`7 + floor((38 × 17 + 128) / 256) = 10`。
莎拉 Lv3 投影为 13 MP，会 `HEAL 1`。Lv9 投影为 20 MP，会 `HEAL 2`
与 `DETOX 1`。这些累计目标用作代表成长投影。
[成长公式与固定版本数据](battle-growth-baseline.md#用累计曲线估算基础属性)

合法普通攻击命中满血的防御者时，假定防御者的**有效地形效果为 0%**，
计算 `d = floor(max(ATT − DEF, 1) × 256 / 256)`。
伤害下限为 `max(d − 2 × floor(d / 8), 1)`，上限为 `max(d, 1)`。
用 HP 分别除以上限与下限并向上取整，得到击倒所需的最少与最多命中数。
三组算例均走普通物理伤害分支，无对空加成。每击只计一次已命中的普通攻击，
不计暴击、连击、反击、治疗或状态变化。命中次数只描述满血目标的伤害门槛。
[整数伤害结算（英文）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[最终伤害下限](../themes/battle-numbers.md#2-物理伤害地形防御与追击)

各场分别列出有效战斗区域尺寸和对应的 48×48 解码地形数据。
站位说明只描述布阵。具体可通行路线、交战格的地形效果及自然 AI 的接敌时机仍为**未知**。

## Battle05 对比 Battle04

**推断。** 城堡战保留五名加拉姆军，用两名远程施法者和一名攻击更高的骑士
替换了三只飞行蝙蝠。骑士可触发清场，是最影响胜利条件的变化。
法师也新增了绕过物理 DEF 的伤害来源。

| 变化 | 已确认的首次入场事实 |
| --- | --- |
| 敌人构成 | **新敌占 3/8**：1 名加拉姆骑士 **16/17/11**、2 名加拉姆法师 **14/15/9**。**沿用种类占 5/8**：3 名士兵 **11/15/10**、2 名弓手 **15/15/10**，人数均不变。3 只巨型蝙蝠全部退出。 |
| 强度与射程 | 骑士把前战的 HP、ATT、DEF 最高值分别抬高 1、2、1。短矛射程 1–2，保留的弓手仍只在距离恰好为 2 时射击。 |
| 新法术 | 两名法师各有 5 MP 和 `BLAZE 1`（2 MP、射程 1–2、作用半径 0、威力 6）。若有合适的目标和行动机会，起始 MP 各够施放两次。 |
| 首领与清场 | 从战斗演出返回时，若鲍伊存活且槽位 128 的骑士已倒下，专用的位置与 HP 重置会清除其余存活敌人。随后常规胜利判定读到敌人数为零。需经过该返回路径才会触发重置。 |
| 地图与地形 | 加拉姆城堡室内，Map16。有效区域 24×14，队伍在西侧，骑士及其随从在东侧。使用 `BattleTerrain05` 和固定城堡背景，有一个激活区域。 |

[Battle04 算例](battle-interest-pilot.md#battle04-对比-battle03) ·
[Battle05 布阵与敌表（英文）](../../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) ·
[骑士清场触发（英文）](../../../../research/chapters/grans-opening/battle05-to-battle06-content-route.md#battle05s-defeated-consumer-and-outcomes)

**骑士攻击我方。** 骑士 ATT 17。每格给出队员的 **HP / 装备后 ATT / DEF**，
以及每击伤害和击倒所需命中数。

| 防御者 | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| 鲍伊 | 15/11/6 · 伤害 9–11 · 2 击 | 25/18/13 · 伤害 4 · 7 击 |
| 莎拉 | 13/10/6 · 伤害 9–11 · 2 击 | 19/14/10 · 伤害 7 · 3 击 |
| 贾哈 | 12/16/10 · 伤害 7 · 2 击 | 19/22/17 · 伤害 1 · 19 击 |

**推断。** 骑士两次普通命中就能击倒任一 Lv3 代表，打 Lv9 贾哈时每击只有 1 点；
法师的火焰伤害与骑士触发的清场仍需按各自规则判断。

## Battle06 对比 Battle05

**推断。** 加拉姆主力转到野外，多一名骑士，少一名弓手。
新来的 Dark Cleric 能救回受伤敌人。骑士在本场与其他敌人一样计入胜利条件。

| 变化 | 已确认的首次入场事实 |
| --- | --- |
| 敌人构成 | **新敌占 1/9**：1 名 Dark Cleric **15/18/11**。**沿用种类占 8/9**：3 名士兵 **11/15/10**、2 名骑士 **16/17/11**、2 名法师 **14/15/9**、1 名弓手 **15/15/10**。 |
| 强度与新法术 | 牧师把前战最高 ATT 抬高 1，敌方最高 HP 与 DEF 不变。牧师有 7 MP，够施放两次 `HEAL 1`（3 MP、射程 0–1、作用半径 0、威力 15）。治疗指令要求有可及的存活目标，且其当前 HP 至多为上限的三分之二。两名法师仍会 `BLAZE 1`。 |
| 胜利条件 | 鲍伊存活并击败全部九敌。槽位 128 的牧师不触发首领清场。 |
| 地图与地形 | 回到 Battle04 所在的 Map66 大地图，但使用不同的 20×32 有效区域与独立的 `BattleTerrain06`。队伍从北侧出发。牧师与一名法师在最南端的敌群中，该组对应一个激活区域。 |

[Battle06 布阵与敌表（英文）](../../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) ·
[Battle06 胜利判定（英文）](../../../../research/chapters/grans-opening/battle06-to-battle07-content-route.md#battle06-outcome-and-return-consumers)

**我方攻击骑士。** 骑士有 16 HP、DEF 11。每格给出队员的 **HP / 装备后 ATT / DEF**，
以及每击伤害和击倒骑士所需的命中数。

| 攻击者 | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| 鲍伊 | 15/11/6 · 伤害 1 · 16 击 | 25/18/13 · 伤害 7 · 3 击 |
| 莎拉 | 13/10/6 · 伤害 1 · 16 击 | 19/14/10 · 伤害 3 · 6 击 |
| 贾哈 | 12/16/10 · 伤害 5 · 4 击 | 19/22/17 · 伤害 9–11 · 2 击 |

**推断。** Lv3 贾哈打两下后，骑士剩 6/16 HP，已满足治疗的血量门槛，
一次可及的 `HEAL 1` 就能把这两下补回来。Lv9 贾哈只需在治疗前打中两下就能击倒骑士。
鲍伊若买下并装备短剑，Lv3 的 ATT 从 11 升到 13，击倒所需的命中从 16 次降到 8 次。
是否赶在牧师治疗前击倒目标，仍取决于实际行动时机。

## Battle07 对比 Battle06

**推断。** 大半敌人仍是加拉姆军。数值跳升集中在两只 Dark Smoke，
它们还可能在同一轮内再次行动，并通过 `DISPEL 1` 的沉默封住莎拉的治疗
与卡辛的火焰法术。贾哈没有已学法术，按该法术的目标判定对它免疫。

| 变化 | 已确认的首次入场事实 |
| --- | --- |
| 敌人构成 | **新敌占 2/10**：2 只 Dark Smoke **18/22/13**。**沿用种类占 8/10**：3 名骑士 **16/17/11**、3 名弓手 **15/15/10**、1 名法师 **14/15/9**、1 名牧师 **15/18/11**。3 名士兵全部退出。法师保留 `BLAZE 1`，牧师保留 `HEAL 1`。 |
| 强度与行动 | Dark Smokes 把前战最高 HP / ATT / DEF 分别抬高 2 / 4 / 2。两只都会悬浮，暴击可附加沉默，每轮各可进入行动队列两次。十敌在玩家行动改变状态前可排出十二个行动队列项。 |
| 新法术 | 每只 Dark Smoke 有 20 MP，会 `DISPEL 1`（5 MP、射程 1–2、作用半径 1），可对已习得法术的目标施加沉默。它们怕火，卡辛的 `BLAZE` 因而有用。卡辛在 Lv5 学会的 `BLAZE 2` 增加到作用半径 1（6 MP、射程 1–2、威力 10）。 |
| 胜利条件 | 鲍伊存活并击败全部十敌。只击倒一只 Dark Smoke 无法结束战斗。首次入场时，加拉姆等中立角色的 HP 为 0，没有战斗行动。 |
| 地图与地形 | 古代之塔室内，Map58，固定塔内背景。有效区域 28×38，使用 `BattleTerrain07`。队伍位于南端，敌人在不同纵深列阵，有四个激活区域。 |

[Battle07 布阵、敌表与法术（英文）](../../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) ·
[DISPEL 与沉默（英文）](../../../contracts/battle/spell-resolution.md#confirmed-dispel-1-spell-gate-and-recast) ·
[Battle07 胜利判定（英文）](../../../../research/chapters/grans-opening/battle07-outcomes-and-aftermath-handoff.md#outcome-branches-and-caller-order)

**Dark Smoke 攻击我方。** 每只的 ATT 均为 22。每格给出队员的
**HP / 装备后 ATT / DEF**，以及每击伤害和击倒所需命中数。

| 防御者 | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| 鲍伊 | 15/11/6 · 伤害 12–16 · 1–2 击 | 25/18/13 · 伤害 7–9 · 3–4 击 |
| 莎拉 | 13/10/6 · 伤害 12–16 · 1–2 击 | 19/14/10 · 伤害 10–12 · 2 击 |
| 贾哈 | 12/16/10 · 伤害 10–12 · 1–2 击 | 19/22/17 · 伤害 5 · 4 击 |

**推断。** 任一 Lv3 代表都有可能被一次高伤害普通命中击倒，Lv9 莎拉仍只需两击。
Lv9 的承伤余量也只反映逐击伤害，Dark Smokes 的额外行动和两种沉默来源仍会施加压力。
它们在实战中的行动选择、可及的施法目标与是否成功施加状态仍为**未知**。
