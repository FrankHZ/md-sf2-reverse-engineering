# Battle05–07 兴趣点

[English](../../../synthesis/analyses/battle05-07-interest.md) ·
[逐场索引](battle-design-index.md) ·
[Battle03–04 兴趣点样例](battle-interest-pilot.md) ·
[成长基准](battle-growth-baseline.md)

**骑士还剩一口气，值得放下其他敌人去补这一击吗？** 在加拉姆城堡，这一击可能让整场战斗结束。
到了野外，拖下去可能让敌人把血补满。进了古代之塔，还得看莎拉能否如期给队友治疗。

以下是普通难度首战的战术**推断**。假设鲍伊、莎拉和贾哈都已入队出战，未转职，沿用起始武器。
[两档等级与复算](#对比口径)用成长投影比较满血目标，表内依次为我方 HP / 装备后 ATT / DEF、
每击伤害和击倒所需的命中数。只算有效地形效果 0% 的普通单击，不计治疗和特殊效果。
命中数不代表行动顺序。

## Battle05 对比 Battle04

**城堡里，先看鲍伊能否撑到骑士倒下。** 上一战即便击倒领头的弓手，还得消灭其余敌人。
这次若击倒 128 号骑士，从战斗演出返回时鲍伊仍存活，就会清除其余敌人，随后判胜。
如果已有队员能补上最后一击，去追别处的弓手反而多给了对手机会。

难处在于靠近。弓手只能射两格，骑士的短矛却能打到一至两格。
下表看骑士（ATT 17）打谁。Lv3 三人都只撑得住一下，第二下就会倒下。
让 Lv9 贾哈接敌，每击只掉 1 HP，但两名法师的 `BLAZE 1` 能绕过物理 DEF。
若鲍伊也在火焰射程内（1–2 格），只算骑士的伤害就低估了突进的风险。

| 防御者 | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| 鲍伊 | 15/11/6 · 伤害 9–11 · 2 击 | 25/18/13 · 伤害 4 · 7 击 |
| 莎拉 | 13/10/6 · 伤害 9–11 · 2 击 | 19/14/10 · 伤害 7 · 3 击 |
| 贾哈 | 12/16/10 · 伤害 7 · 2 击 | 19/22/17 · 伤害 1 · 19 击 |

[Battle04 算例](battle-interest-pilot.md#battle04-对比-battle03) ·
[Battle05 布阵与敌表（英文）](../../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) ·
[骑士清场触发（英文）](../../../../research/chapters/grans-opening/battle05-to-battle06-content-route.md#battle05s-defeated-consumer-and-outcomes)

## Battle06 对比 Battle05

**回程路上，什么时候该把攻击集中到同一名骑士身上？** 这次鲍伊得活到九敌全灭。
两名骑士都和城堡里那名一样有 16 HP、DEF 11，但南边的 Dark Cleric 会 `HEAL 1`。
下表把攻守对调，看看贾哈每次打掉的 5 HP 怎样改变牧师的选择。

Lv3 贾哈第一击后，骑士剩 11 HP，还高于治疗上限（满血的三分之二）。
第二击后只剩 6 HP。此时若牧师能行动、到达施法位置并选中骑士，
一次治疗就能补回这 10 HP（射程 0–1，威力 15，起始 7 MP，每次耗 3 MP）。
若同伴能及时补足 6 点伤害，集中攻击就能保住前两击的成果。
若牧师还够不到骑士，便有余地先处理眼前另一处威胁。

Lv9 贾哈若在治疗前命中两次就能击倒骑士。Lv3 鲍伊若买来并装备短剑，
ATT 从 11 升到 13，单独击倒骑士从 16 击减至 8 击，但一击只能打掉 2 点，骑士还剩 4 HP。

| 攻击者 | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| 鲍伊 | 15/11/6 · 伤害 1 · 16 击 | 25/18/13 · 伤害 7 · 3 击 |
| 莎拉 | 13/10/6 · 伤害 1 · 16 击 | 19/14/10 · 伤害 3 · 6 击 |
| 贾哈 | 12/16/10 · 伤害 5 · 4 击 | 19/22/17 · 伤害 9–11 · 2 击 |

[Battle06 布阵与敌表（英文）](../../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) ·
[Battle06 胜利判定（英文）](../../../../research/chapters/grans-opening/battle06-to-battle07-content-route.md#battle06-outcome-and-return-consumers)

## Battle07 对比 Battle06

**塔里，我方也可能等不到下一次治疗。** 牧师仍能救敌人，但若一只 Dark Smoke 已威胁莎拉，
趁它再次行动前合力打倒它，可能比追击远处受伤的骑士更急。鲍伊仍须存活并消灭全部十敌。

两只 Dark Smoke 每轮各可排到两次行动，未必连续。下表只算其中一只的普通攻击（ATT 22）。
Lv3 三人都可能一击倒下，Lv9 莎拉也只能挨一下。即使她活着轮到行动，
暴击附带的沉默或 `DISPEL 1`（射程 1–2，半径 1，每次耗 5 MP，起始 20 MP）也可能封住治疗。

卡辛的火焰能利用敌人的弱点，但若与莎拉落在同一次施法的作用范围内，一次沉默就可能同时断掉进攻和治疗。
若能分开站又不耽误支援，就能降低这项风险。
敌人还得有机会选择辅助法术并找到可及、评分足够的目标区域，未必会施法。贾哈没学过法术，免受 `DISPEL 1` 影响，
仍可用斧头补击。敌人如何行动、选谁为目标以及沉默是否成功均为**未知**。

| 防御者 | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| 鲍伊 | 15/11/6 · 伤害 12–16 · 1–2 击 | 25/18/13 · 伤害 7–9 · 3–4 击 |
| 莎拉 | 13/10/6 · 伤害 12–16 · 1–2 击 | 19/14/10 · 伤害 10–12 · 2 击 |
| 贾哈 | 12/16/10 · 伤害 10–12 · 1–2 击 | 19/22/17 · 伤害 5 · 4 击 |

[Battle07 布阵、敌表与法术（英文）](../../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) ·
[DISPEL 与沉默（英文）](../../../contracts/battle/spell-resolution.md#confirmed-dispel-1-spell-gate-and-recast) ·
[Battle07 胜利判定（英文）](../../../../research/chapters/grans-opening/battle07-outcomes-and-aftermath-handoff.md#outcome-branches-and-caller-order)

## 对比口径

按战役顺序对比普通难度首次入场，依次是加拉姆城堡、返回格兰希尔的道路和古代之塔。
敌方属性按 **HP / 最终 ATT / DEF** 记录，ATT 已计入敌方难度修正与装备。
人数按入场时已布阵的存活敌人计算。
[渡海前各战资料（英文）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md#coverage-by-encounter)

| 战斗 | **已确认**的首次阵容 |
| --- | --- |
| 05 | **新敌占 3/8**：1 名加拉姆骑士 **16/17/11**、2 名加拉姆法师 **14/15/9**。**沿用种类占 5/8**：3 名士兵 **11/15/10**、2 名弓手 **15/15/10**，人数均不变。3 只巨型蝙蝠全部退出。 |
| 06 | **新敌占 1/9**：1 名 Dark Cleric **15/18/11**。**沿用种类占 8/9**：3 名士兵 **11/15/10**、2 名骑士 **16/17/11**、2 名法师 **14/15/9**、1 名弓手 **15/15/10**。 |
| 07 | **新敌占 2/10**：2 只 Dark Smoke **18/22/13**。**沿用种类占 8/10**：3 名骑士 **16/17/11**、3 名弓手 **15/15/10**、1 名法师 **14/15/9**、1 名牧师 **15/18/11**。3 名士兵全部退出。法师保留 `BLAZE 1`，牧师保留 `HEAL 1`。 |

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

各场地形数据均解码为 48×48 的数组。具体可通行路线、交战格的地形效果及自然 AI 的接敌时机仍为**未知**。
