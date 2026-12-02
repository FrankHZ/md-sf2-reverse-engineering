# Battle08–11 战斗兴趣点

[English](../../../synthesis/analyses/battle08-11-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[Battle05–07](battle05-07-interest.md) ·
[成长基准](battle-growth-baseline.md)

## 对比条件

按战役顺序比较 Normal 难度的首次入战，从北崖，经通往 Ribble 的道路与 Ribble
以东，最后进入黑暗洞窟。敌人数值按 **HP / 最终 ATT / DEF** 排列，最终 ATT 已计
Normal 难度修正和装备。数量指入战时的存活敌方布阵。地图尺寸表示实际战斗区域。
每战各选一份地形数据，解码到 48×48 的数组。布阵和激活记录可确定起点与区域条件。
实际可走路线、接敌格的地形效果和 AI 自然行动时序均为 **Unknown（未知）**。

### 两档等级

既有受控队伍早于这一段战役。以普通敌人记录等级按布阵数量加权的中位数为
`L_ref`，偶数取中间两项中较低者。最高普通敌人等级加六得到 `L_grind`。
Battle11 单独比较唯一的 Lv9 Hobgoblin，其 AI 命令组和胜利条件各有自己的规则。
[等级选取和经验规则](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 普通敌人等级与数量 | 单列的高等级敌人 | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 08 | Lv5 ×2、Lv6 ×4、Lv7 ×5 | — | 6 / 13 |
| 09 | Lv5 ×2、Lv6 ×3、Lv7 ×6 | — | 7 / 13 |
| 10 | Lv6 ×3、Lv7 ×9 | — | 7 / 13 |
| 11 | Lv7 ×9 | Lv9 Hobgoblin ×1 | 7 / 13 |

Lv13 相对 Lv7 敌人为 +6，基础击杀经验档是 10。相对 Lv5–6 是 +7 或更高，
基础档为 0。相对 Lv9 Hobgoblin 是 +4，基础档仍有 30。动作结算经验最低为 1。
中位数是对比假设，+6 是经验衰减参照。实际玩家等级与升至较高一档所需时间均为
**Unknown（未知）**。08–10 在完成后重新初始化时可替换敌种。Battle11 不在替换
名单中。本页估算限于首次阵容，实际再入战条件及阵容另见各战研究。

### 合法队伍与装备

采用已入队、已出战且存活的 Bowie（`SDMN`）、Sarah（`PRST`）和已招募的
Jaha（`WARR`），三人起始记录均为 Lv1。算例沿用初始职业，显示等级与经验判定的有效等级
相同。彼得入队时为 Lv9 `PHNK`，可选队员 May 入队时为 Lv10 `RNGR`，套用 Lv7 会
低于各自的入队等级。即使在 Lv13，两人是否上场也取决于真实队伍状态，所以算例继续
使用前述三名队员。入队等级见 `allystartdefs.asm:table_AllyStartDefinitions`
第 7、8 条记录。
[Jaha 入队（英文源）](../../../synthesis/chapters/grans-opening/battle01-return-through-battle02.md) ·
[成长与起始装备](battle-growth-baseline.md#装备和已学法术)

假设进行了普通购物，每战在两档间固定装备。Battle08 沿用渡海前在加拉姆买到的装备。
从 Battle09 起采用新格兰希尔 F702 武器店早期库存可买到的升级武器。Battle10 前
Ribble 的 F708 武器店仍销售这三件武器，因此相同配置用到 Battle11。实际购物与
花费分配为 **Unknown（未知）**。
[战役商店库存选择（英文源）](../../../../../remake/docs/content/profiles-and-trust.md#ordinary-campaign-shops) ·
[Battle05–07 装备](battle05-07-interest.md#合法队员与装备)

| 角色 | Battle08 武器 / ATT 加成 | Battle09–11 武器 / ATT 加成 |
| --- | --- | --- |
| Bowie | 短剑（Short Sword） / +5 | 中剑（Middle Sword） / +8 |
| Sarah | 短杖（Short Rod） / +5 | 短杖（Short Rod） / +5 |
| Jaha | 短斧（Short Axe） / +5 | 手斧（Hand Axe） / +9 |

库存与装备取自固定版本 `shopinventories.asm` 索引 1–3 及 `itemdefs.asm`
第 33、34、57、58、86 条记录。Sarah 在两档都已学会 `DETOX 1`。Lv6 的投影为
17 MP，会 `HEAL 1`。Lv7 和 Lv13 的投影分别为 18 和 25 MP，均会 `HEAL 2`。

### 属性与命中次数怎么算

沿用[累计投影](battle-growth-baseline.md#用累计曲线估算基础属性)及
[Battle05–07 的起始值和 Lv30 投影值](battle05-07-interest.md#属性和命中次数的复算)。
固定版本 `growthcurves.asm:table_StatGrowthCurves` 中 Lv6/7/13 的 LINEAR 分子
为 44/52/105，EARLY 分子为 53/62/120，分母均为 256。例如 Jaha 的 Lv7 HP 为
`9 + floor((32 × 62 + 128) / 256) = 17`。这些是作为代表值使用的成长目标，实得属性会波动。

合法普通攻击命中时，若防守方有效地形效果为 0%，则
`d = floor(max(ATT − DEF, 1) × 256 / 256)`。两次向下随机扣减并钳制后，伤害区间为
`max(1, d − 2 × floor(d / 8))` 到 `max(1, d)`。地形设置为 1 或 2 时分别以 230、205
代替分子的 256，仍按整数截断。满 HP 分别除以伤害高端、低端后向上取整，得到最少、
最多命中次数。算例无对空加成，不计治疗、状态、暴击、连击和反击。击数只表示满 HP
目标承受普通已命中单击的阈值，命中率与单回合生存概率另有条件。
[整数结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[最终伤害下限（英文源）](../../../synthesis/themes/battle-numbers.md#2-physical-damage-terrain-land-effect-and-follow-ups)

## Battle08 对比 Battle07

**Inferred（推断）**。北崖整批换敌。更多普通敌人的物理 ATT 达到 Dark Smoke
的水平。上一战的额外行动与沉默威胁退场，取而代之的是固定距离射击与冰系伤害。

| 变化 | 首次入战已确认事实 |
| --- | --- |
| 敌群 | **11/11 新敌，保留 0**。4 只 Goblin **18/22/13**、3 只 Hunter Goblin **24/22/12**、2 只 Green Ooze **17/22/12**、2 名 Witch **21/19/12**。上战八名普通加拉姆兵和两只 Dark Smoke 均退出。 |
| 数值上档 | Battle07 普通敌群各项最高为 **16/18/11**。这一战四类敌人的各项最低都有 **17/19/12**。上战两只 Dark Smoke 是 **18/22/13**，且可额外行动。这战有九个敌人达到同样的 ATT 22，十一敌均按普通行动次数入队列。Hunter 只能在距离 2 射击，连击和反击率比普通 Goblin 高。 |
| 法术 | 两名 Witch 的 `FREEZE 1` 接替先前敌群的 `BLAZE 1`、`HEAL 1` 和 `DISPEL 1`。每名有 10 MP，够放三次。每次耗 3 MP，射程 1–2，半径 0，威力 10。它对单个目标造成伤害，绕过物理 DEF。 |
| 营救与胜利 | 槽 128 是使用 `LEADER` AI 命令组的 Hunter。首访工人是 HP0 的中立单位，无战斗回合。Bowie 存活并击败全部十一敌才会获胜。 |
| 地图和地形 | 从塔内换到 Map72 的野外战区，战斗背景随地图块而变。北崖实际区域为 32×30，我方从西侧开始，有四个激活区域。北崖与工人交代了营救场景。特殊移动限制是否存在仍为 **Unknown（未知）**。 |

[Battle07 敌群](battle05-07-interest.md#battle07-对比-battle06) ·
[Battle08 敌群、地形与工人（英文源）](../../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle08-outcomes-through-new-granseal-handoff.md#outcomes-rows-and-return-fields) ·
[法术伤害（英文源）](../../../synthesis/themes/battle-numbers.md#3-spell-damage-elemental-resistance-and-healing)

**Hunter Goblin → 我方。** 在合法距离 2，Hunter 以 ATT 22 射击。
各格依次为我方 **HP / 装备后 ATT / DEF**（Sarah 加列 MP），然后是普通命中单击
的伤害和击倒所需命中次数。

| 防守方 | `L_ref` Lv6 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 20/17/10 · 10–12 伤害 · 2 击 | 31/25/17 · 5 伤害 · 7 击 |
| Sarah | 16/14/8 · 17 MP · 12–14 伤害 · 2 击 | 23/19/13 · 25 MP · 7–9 伤害 · 3–4 击 |
| Jaha | 16/19/14 · 6–8 伤害 · 2–3 击 | 24/25/23 · 1 伤害 · 24 击 |

**Inferred（推断）**。同样是 Lv6 Bowie 和 0% 地形效果，Battle07 最高的普通敌方
ATT 18 要命中 3–4 次。此战 ATT 22 只需两次，若改用地形设置 2 则需三次
（7–9 伤害）。Lv13 Jaha 已能轻松承受普通箭击，`FREEZE 1` 仍走另一套防护规则。
实际接敌位置和施法选择为 **Unknown（未知）**。

## Battle09 对比 Battle08

**Inferred（推断）**。通往 Ribble 的战斗保留北崖的大部分敌种。Vampire Bat 带来
飞行、火系范围伤害和更强的物理压力。彼得改变了可能上场的队伍，以及由谁选择他的行动。

| 变化 | 首次入战已确认事实 |
| --- | --- |
| 敌群 | **2/11 新敌**为 Vampire Bat **20/26/16**。**9/11 为保留敌种**，包括 3 只 Goblin、2 只 Hunter、2 只 Ooze、2 名 Witch，数值相同。两只蝙蝠分别取代一只 Goblin 和一只 Hunter。 |
| 数值与特殊攻击 | 蝙蝠将 ATT、DEF 的最高值分别提高 4、3 点。最高 HP 仍是 Hunter 的 24。蝙蝠会飞，暴击可施加中毒，行动次数为普通档。 |
| 法术 | 两名 Witch 仍会 `FREEZE 1`。每只蝙蝠有 8 MP，会 `BLAZE 2`，耗 6 MP，射程 1–2，半径 1，威力 10。按初始 MP 每只够放一次二级，剩余 MP 在符合施法条件时可用低阶。和 `FREEZE 1` 相比，半径增加使一次施法可能命中更多目标。 |
| 彼得与胜利 | 城堡的入队命令设置彼得的强制 AI 位。已入队且出战时，他按我方单位布阵；轮到他且该位仍在时由我方 AI 行动。地图跟随标志只决定跟随身份。Bowie 存活并击败全部十一敌才会获胜。 |
| 地图和地形 | Map69 为 48×32 野外战区，战斗背景随地图块而变。我方从西北开始，敌群分布在更东、更南的位置。有两个激活区域，布阵没有固定移动点。 |

[Battle09 敌群、彼得与地形（英文源）](../../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) ·
[城堡入队（英文源）](../../../../research/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md#membership-ai-and-the-two-follower-mechanisms) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md#battle09-outcome-and-first-exploration-return)

**蝙蝠 ↔ 我方。** 蝙蝠 ATT 26、DEF 16、HP 20。各格依次为我方
**HP / 装备后 ATT / DEF**（Sarah 加列 MP），以及所示方向的伤害和击数。

| 对比 | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| 蝙蝠 → Bowie | 21/21/11 · 13–15 伤害 · 2 击 | 31/28/17 · 7–9 伤害 · 4–5 击 |
| 蝙蝠 → Sarah | 17/15/9 · 18 MP · 13–17 伤害 · 1–2 击 | 23/19/13 · 25 MP · 11–13 伤害 · 2–3 击 |
| Jaha → 蝙蝠 | 17/24/15 · 6–8 伤害 · 3–4 击 | 24/29/23 · 11–13 伤害 · 2 击 |

**Inferred（推断）**。伤害取高端时，蝙蝠可用一次普通命中击倒 Lv7 Sarah。
Lv7 Jaha 用手斧需 3–4 击打倒一只蝙蝠，沿用短斧则需五击（每击 4 伤害）。
两档都面临范围火焰与中毒威胁。彼得实际出场、蝙蝠行动与目标是否聚集均为
**Unknown（未知）**。

## Battle10 对比 Battle09

**Inferred（推断）**。向东的战斗新增第三只飞行施法者，以及两名物理数值更高的
Dark Dwarf。虽然法术等级沿用前战，Ribble 的可选队员与力量戒指的条件掉落仍是本战的变化。

| 变化 | 首次入战已确认事实 |
| --- | --- |
| 敌群 | **2/12 新敌**为 Dark Dwarf **21/27/17**。**10/12 为保留敌种**，包括 3 只蝙蝠（+1）、3 只 Goblin、2 只 Hunter、2 名 Witch。两只 Green Ooze 都退出。 |
| 数值和法术 | 矮人将 ATT、DEF 的最高值各提高 1 点，使用短斧，无习得法术。三只蝙蝠各有 8 MP，会 `BLAZE 2`。两名 Witch 仍各有 10 MP，会 `FREEZE 1`。 |
| May | Ribble 的可选互动可招募 May。出战队列有空位时可成为出战成员，存活与实际队伍状态决定是否布阵。入队与 Battle10 的入战条件独立。 |
| 戒指与胜利 | Witch 129 初始持有未装备的力量戒指，ATT 为 19。符合条件的我方动作击杀持有戒指的槽 129 时，可触发一次性掉落。行动者存活且背包有空位时由其获得，否则可在有容量时进入稀有商品栏。Bowie 存活并击败全部十二敌才会获胜。 |
| 地图和地形 | Map70 开辟 32×32 的新战区，沿用随地图块选择的野外战斗背景。我方从西侧开始，有三个激活区域和一个固定移动点。现有证据只确认这些布局条件，特殊地形危险为 **Unknown（未知）**。 |

[Battle10 敌群与布阵（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#twelve-enemies-and-five-base-definitions) ·
[May 入队（英文源）](../../../../research/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md#membership-active-capacity-ai-and-current-following) ·
[力量戒指归属（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#power-ring-conditional-action-drop-custody) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle10-outcomes-through-east-shrine-visit.md#battle10-outcomes-and-immediate-return)

**我方 → Dark Dwarf。** 矮人有 21 HP、DEF 17。各格依次为我方
**HP / 装备后 ATT / DEF**，以及打矮人的伤害和击数。

| 攻击方 | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 21/21/11 · 4 伤害 · 6 击 | 31/28/17 · 9–11 伤害 · 2–3 击 |
| Jaha | 17/24/15 · 7 伤害 · 3 击 | 24/29/23 · 10–12 伤害 · 2–3 击 |

**Inferred（推断）**。在给定条件下，Lv7 手斧 Jaha 所需命中次数是 Bowie 的一半。
这战提高了敌方物理防御，增加了一个范围伤害来源，法术档位沿用上一战。
May 是否出战、戒指实际归属和施法时点均为 **Unknown（未知）**。

## Battle11 对比 Battle10

**Inferred（推断）**。洞窟战移除剩余近战敌种中最弱的 Goblin，加入一只等级更高、
DEF 更高的 Hobgoblin。矮人仍打得更重。场景切到洞窟区域和洞窟表现，保留蝙蝠与
Witch 的法术压力。

| 变化 | 首次入战已确认事实 |
| --- | --- |
| 敌群 | **1/10 新敌**为 Hobgoblin **21/25/19**。**9/10 为保留敌种**，包括 3 只蝙蝠、2 名矮人、2 只 Hunter 和 2 名 Witch，数量与数值均相同。三只 Goblin 都退出。 |
| 数值和法术 | Lv9 Hobgoblin 的中斧在难度修正后增加 13 ATT。Hobgoblin 将 DEF 最高值提高 2 点。最高 ATT 仍是矮人的 27，最高 HP 仍是 Hunter 的 24。三只蝙蝠、两名 Witch 的法术等级、消耗与 MP 沿用 Battle10。 |
| 胜利 | Hobgoblin 128 使用 `LEADER` AI 命令组。Bowie 存活并击败全部十敌才会获胜。本战无力量戒指或其他专属敌人掉落表项。 |
| 地图和地形 | Map48 在指定触发坐标选中独立的 27×32 洞窟区域。我方起点在北部 Hobgoblin 小组的南面。有四个激活区域，战斗使用固定的洞窟背景。战前程序按相机目标对齐次平面。实际黑暗、可视范围及相关移动限制均为 **Unknown（未知）**。 |

[Battle11 敌群与洞窟区域（英文源）](../../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) ·
[洞窟表现的证据边界（英文源）](../../../../research/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md#plane-b-helper-and-darkness-evidence-boundary) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md#outcomes-and-the-separate-cave-return)

**Hobgoblin 和矮人 ↔ 我方。** Hobgoblin 有 21 HP、ATT 25、DEF 19。各格依次
为我方 **HP / 装备后 ATT / DEF**，以及所示方向的伤害和击数。

| 对比 | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| 矮人 → Jaha | 17/24/15 · 10–12 伤害 · 2 击 | 24/29/23 · 4 伤害 · 6 击 |
| Hobgoblin → Jaha | 17/24/15 · 8–10 伤害 · 2–3 击 | 24/29/23 · 2 伤害 · 12 击 |
| Bowie → Hobgoblin | 21/21/11 · 2 伤害 · 11 击 | 31/28/17 · 7–9 伤害 · 3 击 |

**Inferred（推断）**。Lv7 Bowie 的投影要击中十一下才能打倒 Hobgoblin，打矮人需
六下。反过来，矮人更容易在较少命中次数内击倒满 HP 的 Jaha。按这个算例，Hobgoblin
的高等级主要体现为耐打。实际洞窟可视范围、路线与首次接敌为 **Unknown（未知）**。
