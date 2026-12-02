# Battle24–26 兴趣点

[English](../../../synthesis/analyses/battle24-26-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

以下按 23 至 26 的编号逐场对比，采用美版原版普通难度的首次入战。
北行路线在 Battle24 前返回新格兰希尔，打开北洞后进入 Battle25，再经 Ketto 一带遇到 Battle26 的伏击。
[章节路线](../chapters/northern-travel-mitula/chapter-overview.md)

**已确认。** 按开场已布置的活敌计数。「新增」指上一编号槽位未出现的敌种。
HP / ATT / DEF 中的 ATT 已计入难度和装备。Battle24、Battle26 通关后重新入战可替换敌人，
Battle25 沿用基础敌群。
[Battle24 重战替换（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md#f524-and-actual-repeat-selection) ·
[Battle26 重战替换（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md#completion-held-upgrade-alternative)

**推断的对比等级。** 沿用[数量加权较低中位数与经验衰减档](battle-growth-baseline.md#用于两档等级对比)。
首领单列。Battle26 还单列唯一的 Lv26 Wizard，其余普通敌人最高为 Lv24。
有效 Lv30 时，普通敌群最高等级和 Lv24 的首领 Lizardman 都在基础击杀经验为 10 的档位。
此时 Wizard 仍可给 30 基础击杀经验，到有效 Lv32 才落入 10 的档位。
这些参考等级只描述所选敌群与单次击杀收益的衰减。

| 战斗 | 普通敌人等级分布 | 单列敌人 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 23 | Lv21 ×6、Lv22 ×5 | Lv25 Willard（首领） | 21 / 28 |
| 24 | Lv21 ×6、Lv22 ×5、Lv23 ×2、Lv24 ×3 | — | 22 / 30 |
| 25 | Lv21 ×5、Lv22 ×3、Lv23 ×3、Lv24 ×4 | — | 22 / 30 |
| 26 | Lv22 ×4、Lv23 ×6、Lv24 ×3 | Lv24 Lizardman（首领）、Lv26 Wizard | 23 / 30 |

样例采用存活且出战的英雄鲍伊。两档均假定剑士显示 Lv20 时在教堂普通转职，
沿用[成长基准中的继承属性投影](battle-growth-baseline.md#两个普通转职样例)，
再加上英雄显示 Lv2、3 或 10 的累计成长，对应有效 Lv22、23 或 30。
这些样例掌握 `EGRESS` 和 `BOLT 1`（各耗 8 MP）。`BOLT 2` 在有效 Lv31 学会，超出表中等级。

假定鲍伊从 Creed 返回后，在新格兰希尔买到 Buster Sword（ATT +26，英雄可装备）。
地下室事件后使用的武器柜台是零基索引 8，Battle24 前即可买到。新格兰希尔早期柜台是索引 2。
Battle26 前也可在 Ketto 购入，需先完成商人搬迁，再到索引 9 的柜台购买。
三战的两档算例均沿用同一把已购买的剑。
[返回新格兰希尔（英文源）](../../../../research/chapters/northern-travel-mitula/new-granseal-return-and-astral-following.md) ·
[Ketto 商人（英文源）](../../../../research/chapters/northern-travel-mitula/ketto-interactions-and-merchant-relocation.md)

## Battle24 对比 Battle23

**已确认。** 巢穴里的首领与相邻吐息退场，北路敌军带来范围法术和更远的武器射程，胜利改为全歼。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **12 → 16**，全部换新（**16/16**，100%）：6 只 Skeleton、5 只飞行的 Lesser Demon、3 名 Dark Sniper 和 2 名 Dark Bishop。Lesser Demon 为 **40 / 61 / 37**，比 Rat 高 5 ATT、5 DEF，少 1 HP。Dark Sniper 为 **38 / 53 / 37**，Hyper Cannon 射程为 2–3。 |
| 已学法术 | 两名 38 MP 的 Dark Bishop 掌握 `AURA 1`（7 MP，射程 0–3，半径 1）和 `BLAST 3`（8 MP，射程 1–2，半径 1）。治疗 AI 可考虑 HP 不超过三分之二的存活同伴，并寻找可施法的位置。强化 `AURA 1` 在按缺失 HP 封顶前的威力为 18。五只 21 MP 的 Lesser Demon 掌握 `BLAZE 3`（10 MP，射程 1–2，半径 1）和 `BOOST 2`（5 MP）。攻击指令可选 `BLAST 3` 或 `BLAZE 3`，对无对应抗性的目标每次非暴击分别造成 **13–15** 风伤和 **14–18** 火伤。普通支援指令只接受 `DISPEL 1` 和 `MUDDLE 2`，已学的 `BOOST 2` 过不了筛选。 |
| 持有的 Blizzard | 第二名 Dark Bishop 携带 Blizzard，符合条件的行动击杀可触发掉落。开场入包会清掉 AI 使用标记，已装备的 Flail 还会让普通攻击道具扫描在到达 Blizzard 槽位前终止。可用时，Blizzard 无需 MP，使用后消耗一次，对相邻单体发动威力 33 的冰属性攻击。主教的已学法术与此道具分开处理。 |
| 胜利与地形 | 第一名 Dark Bishop 使用首领 AI，但鲍伊存活时仍须清除全部 16 名敌人。Map72 的战区从 (1,32) 起，大小 32×30，有独立的战斗地形，交战背景随地形选取。我方布阵模板在西边，第一名主教在东北侧。三个区域会激活指定敌人。 |

[布阵、法术与道具规则（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) ·
[全歼胜利（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-outcomes-through-north-cliff-preparation.md#actual-end-checks-and-battle24-discriminators)

## Battle25 对比 Battle24

**已确认。** 北洞沿用敌方法术阶数和全歼条件。新增的 Dark Soldier 抬高了物理属性上限，
持远程武器的 Dark Sniper 多了一名。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **16 → 15**。Dark Soldier 是唯一新增敌种（**1/15**，7%）。其余 14 名为 5 只 Skeleton、4 名 Dark Sniper、3 只 Lesser Demon 和 2 名 Dark Bishop。Dark Soldier 为 **35 / 63 / 46**，比 Skeleton 高 **5 / 9 / 6**。Large Axe 攻击相邻目标。 |
| 法术 | 主教与恶魔沿用北路的攻击和治疗法术阶数。17 MP 的 Dark Soldier 掌握 `ATTACK 1`，但和 `BOOST 2` 一样过不了普通支援指令的筛选。北洞敌群未携带 Blizzard。 |
| 胜利与地形 | 鲍伊存活时需清除全部 15 名敌人。只击倒首槽的 Dark Soldier，其他敌人仍在场。Map48 从 (28,0) 起取 32×32 战区，与先前的西部洞窟战区分开，使用独立地形和固定洞窟背景。我方布阵模板集中在东南，三个区域会激活指定敌人。战后可在探索中另行搜索 Fairy Tear 宝箱。 |

[布阵、法术和北洞战区（英文源）](../../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) ·
[全歼与返回洞窟（英文源）](../../../../research/chapters/northern-travel-mitula/battle25-outcomes-through-ketto-entry.md#actual-termination-and-battle25-outcome-joins)

## Battle26 对比 Battle25

**已确认。** 返回 Map72 后换了战区，也恢复首领清场。Geshp 出现在对峙场景中，本战首领为 Lizardman。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **15 → 15**。新增 Lizardman 和 Wizard（**2/15**，13%）。其余 13 名为 4 名 Dark Soldier、4 只 Lesser Demon、3 名 Dark Sniper 和 2 名 Dark Bishop，Skeleton 退出。Lizardman 为 **40 / 67 / 45**，比 Dark Soldier 高 4 ATT、5 HP，低 1 DEF，且弱冰。 |
| 法术与戒指 | Wizard 为 **37 / 59 / 40**，有 37 MP，掌握强化 `BLAZE 3`。若满 MP 只施放三阶法术，Wizard 可用三次，Lesser Demon 可用两次。第一名 Dark Bishop 持有可条件掉落一次的 Black Ring。戒指入包时未装备，所以主教没有获得 ATT 加成。首领清场不会代收戒指。 |
| 胜利与营救 | 鲍伊存活时，击倒 Lizardman 可清场。Geshp 在首次战斗中没有敌人槽位。Higins 开场为 HP0 的中立对象，不计入活敌。首次胜利后的营救剧情会让他加入队伍。 |
| 地形 | Map72 从 (28,0) 起取 36×32 战区，读取独立地形，背景与 Battle24 一样随地形选取。我方布阵模板位于首领组西南。三个区域会激活指定敌人，Lizardman、Wizard 和其旁的主教无需等待区域激活。 |

[敌阵、中立对象和战区（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) ·
[Geshp 对峙（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-admission-and-geshp-confrontation.md) ·
[清场、掉落和营救（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-outcomes-and-higins-recruitment.md)

## 两档强度对比

**推断。** 物理算例采用防守方有效地形效果 0% 时命中的普通单击，法术按指定阶数和目标抗性结算。
击数从满 HP 起算，省略暴击、追击、状态及治疗。对比 Rat 和 Lesser Demon 时固定 Battle24 的鲍伊属性。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对阵 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 24–25 鲍伊（HP / ATT / DEF） | `HERO` Lv2 · 44 / 55 / 27 | `HERO` Lv10 · 61 / 63 / 46 |
| 24 Battle23 Rat → 鲍伊 | 23–29 伤害 · 2 击 | 8–10 伤害 · 7–8 击 |
| 24 Lesser Demon → 鲍伊 | 26–34 伤害 · 2 击 | 13–15 伤害 · 5 击 |
| 24 Lesser Demon `BLAZE 3` → 无火抗的鲍伊 | 14–18 伤害 · 3–4 击 | 14–18 伤害 · 4–5 击 |
| 25 鲍伊 → Skeleton | 13–15 伤害 · 2–3 击 | 19–23 伤害 · 2 击 |
| 25 鲍伊 → Dark Soldier | 7–9 伤害 · 4–5 击 | 13–17 伤害 · 3 击 |
| 26 鲍伊（HP / ATT / DEF） | `HERO` Lv3 · 46 / 56 / 30 | `HERO` Lv10 · 61 / 63 / 46 |
| 26 鲍伊 → Lizardman | 9–11 伤害 · 4–5 击 | 14–18 伤害 · 3 击 |
| 26 Lizardman → 鲍伊 | 29–37 伤害 · 2 击 | 17–21 伤害 · 3–4 击 |

Battle24 高档样例的 DEF 更高，Lesser Demon 的 `BLAZE 3` 伤害区间相同。
即使鲍伊已换剑，Dark Soldier 仍比 Skeleton 耐打。Battle26 若沿用 Broad Sword（ATT +22），
击倒 Lizardman 两档各需 6 击和 3–4 击，Buster Sword 则各需 4–5 击和 3 击。

**未知。** 实际到场等级、随机成长、买了哪些装备、最初行动、实际施法、路径，以及接敌时的地形效果仍待确定。
战区和区域资料描述初始场地与激活条件。

## 来源简表

所链接的研究采用美版原版基线和固定 SF2DISASM 版本 `c834c652b6862bc5679fd7f69a38a7093206efc6`。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌群、地形与胜利 | `spriteset23.asm` 至 `spriteset26.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm`、`battleneutralentities.asm` 和 `enemyitemdrops.asm`。 |
| 法术与道具选择 | `spelldefs.asm`、`spellelements.asm`、`AdjustSpellPower`、`command/heal.asm`、`command/support.asm`、`GetNextUsableAttackItem` 和 `AddItem`。 |
| 商店与成长 | `Map6_EntityEvent5` 检查 702 和 802，从柜台侧互动才会打开索引 8 的商店。Ketto 使用索引 9。`shopinventories.asm`、`itemdefs.asm` 62/63、`allystats00.asm` 和 `growthcurves.asm` 提供库存、装备与成长数据。转职后 Lv2/3/10 的线性分子为 8/17/79。 |
