# Battle12–14 战斗兴趣点

[English](../../../synthesis/analyses/battle12-14-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[Battle08–11](battle08-11-interest.md) ·
[成长基准](battle-growth-baseline.md)

## 对比条件

按战役顺序比较 Normal 难度首次入战，从火山到 Polca 村，再到东南沙漠。
敌人数值按 **HP / 最终 ATT / DEF** 排列。Normal 最终 ATT 为
`floor(基础 ATT × 5 / 4)` 加装备加成。数量指按敌种统计的布阵人数。
各战的活动区域各自选用一份地形数据，解码到 48×48 的数组。
实际路线、接敌格的地形效果与 AI 自然行动时序均为 **未知（Unknown）**。

### 两档合法等级与普通装备

以普通敌人的记录等级按布阵数量加权取中位数作为 `L_ref`，偶数取中间两项中
较低者。最高普通敌人等级加六得到 `L_grind`。12、13 的脚本清场目标单列。
等级差 +6 时基础击杀经验为 10，+7 起基础档为 0，动作结算经验最低为 1。
两档都是对比假设。玩家实到等级及升到较高一档的用时均为 **未知（Unknown）**。
[等级选取和经验规则](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 普通敌人等级与数量 | 单列首领 | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 12 | Lv7 ×2、Lv8 ×3、Lv9 ×5、Lv10 ×1 | Lv10 Death Archer ×1 | 9 / 16 |
| 13 | Lv9 ×3、Lv10 ×6、Lv11 ×5、Lv14 ×1 | Lv14 Master Mage ×1 | 10 / 20 |
| 14 | Lv10 ×4、Lv11 ×4、Lv12 ×4、Lv14 ×3 | — | 11 / 20 |

选用已入队、已出战且存活的 Bowie（`SDMN`）、Sarah（`PRST`）与已招募的
Jaha（`WARR`），三人的起始记录均为 Lv1。保留初始职业，显示等级与经验判定的
有效等级相同。Lv20 可在教会转职，13、14 的高档假设暂缓转职。
格哈特经 Polca 剧情以 Lv13 `WFMN` 入队，高于后两战的基准档。
12–14 的两档均沿用前三位队员。
[转职门槛（英文源）](../../../../research/party/enemy-promotions.md#confirmed-promotion-table-and-church-mapping) ·
[Jaha 入队（英文源）](../../../synthesis/chapters/grans-opening/battle01-return-through-battle02.md)

假设进行了普通购物。Battle12 前，Polca 武器店出售长剑、青铜杖，仍有手斧。
12 后若在 Bedoe 停留，可买中斧。每场的两档采用相同武器。
实际购物和资金分配为 **未知（Unknown）**。

| 角色 | Battle12 武器 / ATT 加成 | Battle13–14 武器 / ATT 加成 |
| --- | --- | --- |
| Bowie | 长剑（Long Sword） / +12 | 长剑（Long Sword） / +12 |
| Sarah | 青铜杖（Bronze Rod） / +8 | 青铜杖（Bronze Rod） / +8 |
| Jaha | 手斧（Hand Axe） / +9 | 中斧（Middle Axe） / +13 |

原版商店入口见 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`
各地图 `s2_entityevents.asm` 的
`Map13_EntityEvent4` 与 `Map10_EntityEvent9`。库存与装备效果分别见
`shopinventories.asm` 索引 4/5 和 `itemdefs.asm` 第 34/35/59/87 条记录。
入队等级见 `allystartdefs.asm:table_AllyStartDefinitions` 第 0/1/3/9 条记录。
[火山前的 Polca（英文源）](../../../../research/chapters/eastern-parmecia/polca-fairy-through-battle12-admission.md) ·
[村庄保卫战前的 Bedoe（英文源）](../../../../research/chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md)

### 属性与命中次数

沿用[累计投影](battle-growth-baseline.md#用累计曲线估算基础属性)及
[相同的 Lv1 和 Lv30 输入](battle05-07-interest.md#属性和命中次数的复算)。
固定版本 `growthcurves.asm` 中 Lv9/10/11/16/20 的 LINEAR 分子为
70/79/88/132/167，EARLY 分子为 82/92/102/147/181，分母均为 256。
例如 Lv11 Bowie 的装备后 ATT 为
`6 + floor((34 × 88 + 128) / 256) + 12 = 30`。成长目标用于估算代表值，
实得属性会波动。

防守方有效地形效果为 0% 时，普通单击命中取 `d = max(1, ATT − DEF)`。
伤害为 `max(1, d − 2 × floor(d / 8))` 至 `d`。用防守方满 HP 除以伤害
区间的高端和低端，再向上取整，得到最少和最多命中数。每格依次列出我方角色的
**HP / 装备后 ATT / DEF**、每击伤害和击倒防守方所需的命中数。算例采用合法攻击
距离，排除治疗、状态、暴击、连击与反击。
[整数结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[伤害下限与地形效果（英文源）](../../../synthesis/themes/battle-numbers.md#2-physical-damage-terrain-land-effect-and-follow-ups)

## Battle12 对比 Battle11

**推断（Inferred）**。洞窟仅有的一只 Hobgoblin 在火山成为常见敌人。清场目标
换成 HP 更高的弓手，新出现的 Evil Cloud 拉高了普通敌人 ATT。敌方治疗和首领
清场规则会影响哪些敌人需要交战。

| 变化 | 已确认（Confirmed）的首访事实 |
| --- | --- |
| 阵容 | **5/12 个位置为新敌种**：1 名 Death Archer **27/28/19**、1 只 Evil Cloud **22/30/18**、3 名 Death Monk **23/27/14**。**7/12 个位置沿用旧敌种**：5 只 Hobgoblin **21/25/19**（原为 1 只），2 名 Witch **21/19/12**（不变）。原有的 2 只 Dark Dwarf、2 名 Hunter Goblin、3 只 Vampire Bat 退出阵容。 |
| 数值和特殊敌人 | Battle11 的三项最高值 **24/27/19** 分别来自不同敌种。12 的普通敌人最高值为 **23/30/19**，Death Archer 将全阵最高 HP 提高至 27。弓手延续 Hunter 恰好 2 格的攻击距离，ATT 高 6。Evil Cloud 悬浮、无施法，强抗冰，弱火和风。 |
| 法术 | 两名 Witch 仍会 `FREEZE 1`。三名 Death Monk 新增 `HEAL 2`（5 MP，距离 0–2，半径 0，威力 15）与 `BLAST 1`（2 MP，距离 1，半径 0，威力 6），各有 13 MP。Vampire Bat 的 `BLAZE 2` 和暴击施毒随其退场。 |
| 清场 | 128 号 Death Archer 使用 `LEADER` AI 命令组。Battle11 已有同一命令组，胜利须击败全部十敌。本战 Bowie 存活时，首领死亡处理及非零首领表项使剩余敌人进入死亡队列。死亡处理把它们移出计数后即可取胜。 |
| 地图与地形 | Map52 的 32×32 山地战区和固定山地背景，接替 Map48 的 27×32 洞窟战区和洞窟背景。仍有四个激活区域，其中 Evil Cloud、一名 Witch 和一只 Hobgoblin 各有主、次区域条件。一名 Death Monk 跟随弓手的存活槽位。特殊移动限制及实际接近路线为 **未知（Unknown）**。 |

[Battle11 原版阵容（英文源）](../../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md#ten-enemies-base-definitions-and-no-repeat-substitution) ·
[Battle12 阵容、法术与区域（英文源）](../../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) ·
[首领清场（英文源）](../../../../research/chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md#battle12-outcome-and-return-order)

| 对阵 | `L_ref` Lv9 | `L_grind` Lv16 |
| --- | --- | --- |
| Bowie → Death Archer | 25/27/13 · 伤害 6–8 · 4–5 击 | 36/36/21 · 伤害 13–17 · 2–3 击 |
| Death Archer → Bowie | 25/27/13 · 伤害 13–15 · 2 击 | 36/36/21 · 伤害 7 · 6 击 |
| Evil Cloud → Jaha | 19/26/17 · 伤害 11–13 · 2 击 | 27/32/27 · 伤害 3 · 9 击 |

**推断（Inferred）**。在基准档，弓手两次命中可击倒满 HP 的 Bowie。对同一个
Lv9 Jaha，上战 Dark Dwarf 的 ATT 27 需要 2–3 击（伤害 8–10），Evil Cloud
只需两击。Death Monk 的治疗会改变击倒弓手所需的行动数。

## Battle13 对比 Battle12

**推断（Inferred）**。村庄保留山地战的弓手和悬浮怪，加入五只物理攻击更高的
Zombie，并把清场目标换成火系法师。战前剧情也改变了玩家能指挥哪些队员。

| 变化 | 已确认（Confirmed）的首访事实 |
| --- | --- |
| 阵容 | **7/16 个位置为新敌种**：1 名 Master Mage **28/25/18**、1 名 Black Monk **30/33/18**、5 只 Zombie **27/32/20**。**9/16 个位置沿用旧敌种**，数值不变：4 名 Death Archer（原为 1 名）、2 只 Evil Cloud（原为 1 只）、3 只 Hobgoblin（原为 5 只）。Witch 和 Death Monk 退出阵容。 |
| 数值和特殊敌人 | 普通敌人最高值从 **23/30/19** 升至 **30/33/20**。五只 Zombie 均有 ATT 32、暴击施毒与状态免疫标记。Black Monk 将 Death Monk 的 **23/27/14** 提升到 **30/33/18**，MP 从 13 增至 19。 |
| 法术 | Black Monk 保留 `HEAL 2` 与 `BLAST 1`。14 MP 的 Master Mage 带回 Battle12 缺席的 `BLAZE 2`（6 MP，距离 1–2，半径 1，威力 10），用范围火焰取代两名 Witch 的单体 `FREEZE 1`。 |
| 清场与队伍 | 128 号 Master Mage 使用 `LEADER` AI，击倒后可触发与 Battle12 相同的 Bowie 存活时首领清场。格哈特在 Polca 对峙时入队，出战且存活、位于前十二次成员迭代范围内时才会布阵。更早的 Volcanon 剧情清除彼得的强制 AI 位。完成该写入且彼得确实出战布阵时，符合条件的回合可手动指挥。Luke 首访为中立角色，无战斗回合。败北或撤退返回 Bedoe。 |
| 地图与地形 | Map13 采用 32×32 村庄战区、固定城镇背景和三个激活区域。我方布阵在东北侧，西南侧的 Master Mage 槽位有一名弓手和一名僧侣跟随。布阵和指令可确认，村内连通路线及有无特殊障碍为 **未知（Unknown）**。 |

[Battle13 阵容、控制与地形（英文源）](../../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) ·
[格哈特剧情与入战（英文源）](../../../../research/chapters/eastern-parmecia/bedoe-return-through-battle13-admission.md) ·
[首领清场（英文源）](../../../../research/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#battle13-outcome-selection-and-return)

| 对阵 | `L_ref` Lv10 | `L_grind` Lv20 |
| --- | --- | --- |
| Bowie → Master Mage | 26/28/14 · 伤害 8–10 · 3–4 击 | 42/40/25 · 伤害 18–22 · 2 击 |
| Zombie → Sarah | 20/20/11 · 伤害 17–21 · 1–2 击 | 31/27/18 · 伤害 12–14 · 3 击 |
| Black Monk → Jaha | 21/31/19 · 伤害 12–14 · 2 击 | 32/40/32 · 伤害 1 · 32 击 |

**推断（Inferred）**。Lv10 的满 HP Sarah 可能被 Zombie 一次普通命中击倒。
Lv20 Jaha 承受 Black Monk 的普通一击时可将伤害压到 1。僧侣的暴击、攻击法术及
法师的范围火焰另有结算规则。

## Battle14 对比 Battle13

**推断（Inferred）**。沙漠大体沿用村庄敌群，新增移动较慢、攻防更高的 Golem。
全清规则使四只 Golem 都与胜利条件直接相关。再访还可能改变敌种和装备。

| 变化 | 已确认（Confirmed）的首访事实 |
| --- | --- |
| 阵容 | **4/15 个位置为新敌种**，均为 Golem **24/35/24**。**11/15 个位置沿用旧敌种**，数值不变：4 只 Zombie（原为 5 只）、2 名 Death Archer（原为 4 名）、2 只 Evil Cloud、1 名 Master Mage 和 2 名 Black Monk（原为 1 名）。Hobgoblin 全部退出阵容。 |
| 数值与法术 | 普通敌人最高值从 **30/33/20** 提升至 **30/35/24**。Golem 的 MOV 为 4，比 Zombie 少 3 HP，移动较慢但 ATT 和 DEF 更高。第二名 Black Monk 多带来一个 `HEAL 2`／`BLAST 1` 来源。普通 Master Mage 保留 `BLAZE 2`。 |
| 清场与道具 | 128 号 Golem 采用 `ATTACKER2`，首领表项为零。Bowie 存活且我方仍有人在计数内时，清除计数中的全部敌人才可取胜。Power Stick 掉落规则指定 131 号敌人，该槽首访的 Master Mage 持铁杖。规则要求真实库存内有指定道具。 |
| 地图与地形 | 沙漠复用 Battle10 的野外 Map70。地图偏移 (15,26) 处的 32×32 战区与 Battle10 在 (0,0) 的战区部分重叠，选择独立地形数据。有三个激活区域，无固定移动点。两只 Golem 与一只 Evil Cloud 检查主、次区域 0/1。沙地有无特殊移动惩罚和实际行走路线为 **未知（Unknown）**。 |

[Battle14 遭遇请求、阵容与地形（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[Battle10 地形选择（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) ·
[Battle14 清场与掉落（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#terminal-power-stick-victory-and-retreats)

**已确认（Confirmed）的再访条件。** Battle14 未完成时，沙漠事件产生遭遇请求，
此步无随机抽取。Map70 入战按表顺序选择，若 Battle10 解锁仍有效会先选 10。
14 完成后，请求取决于步数计数器和随机抽取。若在完成位已置位时重新入战，
初始化可按 Bowie 的有效等级、基础敌种的移动类别和随机数替换敌人定义。
常规有效等级低于 24 时仍用基础敌种，包括本页两档。24 起可能改变敌人的数值、
法术和道具，保留布阵指令和区域。131 号敌人发生替换时可能持有 Power Stick。
空中类别排除表越界读取，因此自然再访中 Evil Cloud 的实际替换集合为
**未知（Unknown）**。Battle12 和 13 均不在替换名单内。
[完成后的替换规则（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#completed-repeats-and-actual-enemy-upgrade-selection)

| 对阵 | `L_ref` Lv11 | `L_grind` Lv20 |
| --- | --- | --- |
| Golem → Bowie | 28/30/15 · 伤害 16–20 · 2 击 | 42/40/25 · 伤害 8–10 · 5–6 击 |
| Bowie → Golem | 28/30/15 · 伤害 6 · 4 击 | 42/40/25 · 伤害 12–16 · 2 击 |
| Jaha → Golem | 22/32/20 · 伤害 6–8 · 3–4 击 | 32/40/32 · 伤害 12–16 · 2 击 |

**推断（Inferred）**。Lv11 Bowie 需要四次普通命中才能击倒 HP 较低的 Golem，
打 Zombie 则需 3–4 击（伤害 8–10）。有效地形效果为 0% 时，Lv20 对两者均
只需两击。基准档更能体现 Golem 提高 DEF 带来的差异。
