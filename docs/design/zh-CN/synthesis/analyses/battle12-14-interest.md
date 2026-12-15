# Battle12–14 战斗兴趣点

[English](../../../synthesis/analyses/battle12-14-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[Battle08–11](battle08-11-interest.md) ·
[成长基准](battle-growth-baseline.md)

**前排能撑到首领倒下吗？** 在火山，弓手倒下就有机会结束战斗。到了 Polca 村，
追着弓手打可能让 Zombie 摸到治疗者。进了沙漠，哪怕打倒了上一战的首领，也得留下人手对付四只 Golem。

以下**推断**按 Normal 首战比较。假设三人都已出战，Lv20 暂缓转职，Bowie 装备长剑，Sarah 装备青铜杖，
Jaha 在火山用手斧，之后用中斧。表内依次列我方 HP / 装备后 ATT / DEF、伤害和击倒所需命中数。
[两档投影](#对比条件)从满血算起，只计有效地形效果 0% 的普通单击，不计治疗和特殊效果。
各方能否打到对方、谁先行动，要看实际战况。

## Battle12 对比 Battle11

**火山上，打得到 Death Archer 才值得绕过护卫。** 洞窟的 Hobgoblin 和这名弓手都用
`LEADER` 指令，区别在于这次若 Bowie 存活，击倒 128 号弓手就能让其余敌人随死亡处理清场。
这给了队伍绕过五只 Hobgoblin 的理由，却没给 Bowie 安全接近的保证。

弓手只能从恰好两格处射击。Lv9 Bowie 要命中 4–5 次才能打掉它的 27 HP，
自己挨两箭就会倒下。若能避开射距、让同伴一起进攻，突进就更有把握。
派 Jaha 牵制旁敌也有代价。对同一个 Lv9 Jaha，洞窟矮人每击
8–10 点，要 2–3 击才够，Evil Cloud 每击 11–13 点，两击就够。

**别忘了跟随弓手的 Death Monk。** 弓手剩 18 HP 或更少且仍存活时，便达到治疗的血量门槛。
僧侣虽学会 `HEAL 2`，这条 AI 分支却要有至少 5 MP 才能通过检查，最终按 `HEAL 1`
选位（射程 0–1，威力 15）。若它能靠到弓手身边并成功治疗，就得重算还差几击。

| 对阵 | `L_ref` Lv9 | `L_grind` Lv16 |
| --- | --- | --- |
| Bowie → Death Archer | 25/27/13 · 伤害 6–8 · 4–5 击 | 36/36/21 · 伤害 13–17 · 2–3 击 |
| Death Archer → Bowie | 25/27/13 · 伤害 13–15 · 2 击 | 36/36/21 · 伤害 7 · 6 击 |
| Evil Cloud → Jaha | 19/26/17 · 伤害 11–13 · 2 击 | 27/32/27 · 伤害 3 · 9 击 |

[Battle11 原版阵容（英文源）](../../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md#ten-enemies-base-definitions-and-no-repeat-substitution) ·
[Battle12 阵容、法术与区域（英文源）](../../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) ·
[僧侣的治疗选择（英文源）](../../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md#all-twelve-enemies-and-complete-selected-definitions) ·
[首领清场（英文源）](../../../../research/chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md#battle12-outcome-and-return-order)

## Battle13 对比 Battle12

**村里，先给 Sarah 留出活到下次行动的余地。** 四名弓手都成了普通敌人。
能触发同样清场的是西南侧 128 号 Master Mage，身边有弓手和 Black Monk 跟随。
Lv10 Bowie 打倒法师只要 3–4 击，但他离队去追法师时，谁来挡住五只 Zombie？
格哈特虽在剧情中入队，也要存活并排在前十二个出战位内才能上场。彼得须已解除强制 AI 并实际出战，
才能在可操作时听令。首访的 Luke 是中立角色，不能指望他出手。

Zombie 普通一击最高 21 点，足以击倒满血的 Lv10 Sarah。若由同级 Jaha 接这一击，
ATT 32 对 DEF 19 只打出 11–13 点，他的 21 HP 至少能撑过一下，队友才有机会施援。
能否赶在第二击前出手仍要看顺序。挤在一起又可能同吃法师的 `BLAZE 2`（射程 1–2，半径 1）。
即使 Lv20 Jaha 把 Black Monk 的普通攻击压到 1 点，物理 DEF 也挡不住范围火焰。

| 对阵 | `L_ref` Lv10 | `L_grind` Lv20 |
| --- | --- | --- |
| Bowie → Master Mage | 26/28/14 · 伤害 8–10 · 3–4 击 | 42/40/25 · 伤害 18–22 · 2 击 |
| Zombie → Sarah | 20/20/11 · 伤害 17–21 · 1–2 击 | 31/27/18 · 伤害 12–14 · 3 击 |
| Black Monk → Jaha | 21/31/19 · 伤害 12–14 · 2 击 | 32/40/32 · 伤害 1 · 32 击 |

[Battle13 阵容、控制与地形（英文源）](../../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) ·
[格哈特剧情与入战（英文源）](../../../../research/chapters/eastern-parmecia/bedoe-return-through-battle13-admission.md) ·
[首领清场（英文源）](../../../../research/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#battle13-outcome-selection-and-return)

## Battle14 对比 Battle13

**沙漠里，谁来接下一只 Golem？** 这次击倒 Master Mage 或 128 号 Golem 都不能清场。
Bowie 必须活到十五敌全灭。四只 Golem 移动较慢（MOV 4），若能分开接敌，
就有机会在下一只靠近前换人或治疗。实际路线以及沙地有无特殊移动惩罚均为**未知**。

Golem 只有 24 HP，比 Zombie 少 3 点，DEF 却从 20 升到 24。Lv11 Bowie 打 Zombie
每击 8–10 点，需 3–4 击，打 Golem 固定要四击，自己挨两击就倒。
同级 Jaha 用中斧也要 3–4 击。他自己也只能挨一下（ATT 35 对 DEF 20，每击 13–15 点），换人仍得安排支援。
若两人都保持未转职到 Lv20，打 Golem 各需两击，Bowie 也只需两击就能打倒 Zombie。
此时让谁接敌更取决于剩余 HP 和援手的位置。

| 对阵 | `L_ref` Lv11 | `L_grind` Lv20 |
| --- | --- | --- |
| Golem → Bowie | 28/30/15 · 伤害 16–20 · 2 击 | 42/40/25 · 伤害 8–10 · 5–6 击 |
| Bowie → Golem | 28/30/15 · 伤害 6 · 4 击 | 42/40/25 · 伤害 12–16 · 2 击 |
| Jaha → Golem | 22/32/20 · 伤害 6–8 · 3–4 击 | 32/40/32 · 伤害 12–16 · 2 击 |

[Battle14 遭遇请求、阵容与地形（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[Battle10 地形选择（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) ·
[Battle14 清场与掉落（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#terminal-power-stick-victory-and-retreats)

**已确认的再访条件。** 首访 131 号法师持铁杖，身上没有 Power Stick，就无法掉落这件武器。
Battle14 未完成时，沙漠事件产生遭遇请求，
此步无随机抽取。Map70 入战按表顺序选择，若 Battle10 解锁仍有效会先选 10。
14 完成后，请求取决于步数计数器和随机抽取。若在完成位已置位时重新入战，
初始化可按 Bowie 的有效等级、基础敌种的移动类别和随机数替换敌人定义。
常规有效等级低于 24 时仍用基础敌种，包括本页两档。24 起可能改变敌人的数值、
法术和道具，保留布阵指令和区域。131 号敌人发生替换时可能持有 Power Stick。
空中类别排除表越界读取，因此自然再访中 Evil Cloud 的实际替换集合为
**未知**。Battle12 和 13 均不在替换名单内。
[完成后的替换规则（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#completed-repeats-and-actual-enemy-upgrade-selection)

## 对比条件

按战役顺序比较 Normal 难度首次入战，从火山到 Polca 村，再到东南沙漠。
敌人数值按 **HP / 最终 ATT / DEF** 排列。Normal 最终 ATT 为
`floor(基础 ATT × 5 / 4)` 加装备加成。数量指按敌种统计的布阵人数。
各战的活动区域各自选用一份地形数据，解码到 48×48 的数组。
实际路线、接敌格的地形效果与 AI 自然行动时序均为 **未知**。

| 战斗 | **已确认**的首次阵容 |
| --- | --- |
| 12 | **5/12 个位置为新敌种**：1 名 Death Archer **27/28/19**、1 只 Evil Cloud **22/30/18**、3 名 Death Monk **23/27/14**。**7/12 个位置沿用旧敌种**：5 只 Hobgoblin **21/25/19**（原为 1 只），2 名 Witch **21/19/12**（不变）。原有的 2 只 Dark Dwarf、2 名 Hunter Goblin、3 只 Vampire Bat 退出阵容。 |
| 13 | **7/16 个位置为新敌种**：1 名 Master Mage **28/25/18**、1 名 Black Monk **30/33/18**、5 只 Zombie **27/32/20**。**9/16 个位置沿用旧敌种**，数值不变：4 名 Death Archer（原为 1 名）、2 只 Evil Cloud（原为 1 只）、3 只 Hobgoblin（原为 5 只）。Witch 和 Death Monk 退出阵容。 |
| 14 | **4/15 个位置为新敌种**，均为 Golem **24/35/24**。**11/15 个位置沿用旧敌种**，数值不变：4 只 Zombie（原为 5 只）、2 名 Death Archer（原为 4 名）、2 只 Evil Cloud、1 名 Master Mage 和 2 名 Black Monk（原为 1 名）。Hobgoblin 全部退出阵容。 |

### 两档合法等级与普通装备

以普通敌人的记录等级按布阵数量加权取中位数作为 `L_ref`，偶数取中间两项中
较低者。最高普通敌人等级加六得到 `L_grind`。12、13 的脚本清场目标单列。
等级差 +6 时基础击杀经验为 10，+7 起基础档为 0，动作结算经验最低为 1。
两档都是对比假设。玩家实到等级及升到较高一档的用时均为 **未知**。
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
实际购物和资金分配为 **未知**。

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
