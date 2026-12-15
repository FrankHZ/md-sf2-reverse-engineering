# Battle08–11 战斗兴趣点

[English](../../../synthesis/analyses/battle08-11-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[Battle05–07](battle05-07-interest.md) ·
[成长基准](battle-growth-baseline.md)

**洞窟里最难打倒的敌人，也最该先打吗？** 从北崖一路走到黑暗洞窟，可以先找出谁正有危险，
再决定把攻击留给谁。能替同伴挨箭的人，未必能护住站在身边的治疗者。

下文按 Normal 首战作**推断**。假设三人均未转职并已出战，北崖用短剑、短杖和短斧，从通往 Ribble
的路上起改用中剑和手斧，Sarah 仍用短杖。[两档成长投影](#对比条件)只比较满血目标在
有效地形效果 0% 时承受的普通单击，另标地形的例子除外。表内依次列我方 HP / 装备后 ATT / DEF、
每击伤害与击倒所需命中数。治疗、特殊效果与实际出手顺序另计。

## Battle08 对比 Battle07

**北崖上，谁会和弓手恰好相隔两格？** 塔里只有两只 Dark Smoke 的 ATT 达到 22。
现在十一敌中有九个达到 22，虽都没有额外行动，三只 Hunter Goblin 却能从恰好两格处射击。
首访时工人是 HP 为 0 的中立角色，不会行动。判断 Bowie 是否安全，要从弓手能站到的位置量距离。

同一个 Lv6 Bowie 面对上一战普通敌人的最高 ATT 18 要挨 3–4 击才倒，
换成下表的 Hunter 只需两箭。若能选到地形设置 2 的落脚点，每箭降到 7–9 点，得三箭才倒。
若能让 Lv13 Jaha 单独处在射程内，每箭更只掉 1 HP。
但两名 Witch 的 `FREEZE 1`
射程 1–2，能绕过物理 DEF 打击单个目标，换人接箭也要看谁还在法术射程里。

| 防守方 | `L_ref` Lv6 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 20/17/10 · 10–12 伤害 · 2 击 | 31/25/17 · 5 伤害 · 7 击 |
| Sarah | 16/14/8 · 17 MP · 12–14 伤害 · 2 击 | 23/19/13 · 25 MP · 7–9 伤害 · 3–4 击 |
| Jaha | 16/19/14 · 6–8 伤害 · 2–3 击 | 24/25/23 · 1 伤害 · 24 击 |

[Battle07 敌群](battle05-07-interest.md#battle07-对比-battle06) ·
[Battle08 敌群、地形与工人（英文源）](../../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle08-outcomes-through-new-granseal-handoff.md#outcomes-rows-and-return-fields) ·
[法术伤害（英文源）](../../../synthesis/themes/battle-numbers.md#3-spell-damage-elemental-resistance-and-healing)

## Battle09 对比 Battle08

**在通往 Ribble 的路上，靠拢保护 Sarah 反而可能连累同伴。** 新来的两只 Vampire Bat
能飞，普通一击最高正好打掉 Lv7 Sarah 的全部 17 HP。若能避开近战，还要看她身旁站了谁。
每只蝙蝠起始 8 MP，够放一次 `BLAZE 2`（6 MP，射程 1–2，半径 1）。
散开能减少一次被烧到的人数，却不能消除近身暴击施毒的风险。

若想在蝙蝠再次出手前击倒它，先算谁能帮忙。Lv7 Jaha 用短斧每击 4 点，打掉 20 HP 要五击，
换手斧仍要 3–4 击。即使彼得已入队出战，只要强制 AI 标志还在，轮到他也由 AI 行动，
不能预先把他算作听令补击的人。

| 对比 | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| 蝙蝠 → Bowie | 21/21/11 · 13–15 伤害 · 2 击 | 31/28/17 · 7–9 伤害 · 4–5 击 |
| 蝙蝠 → Sarah | 17/15/9 · 18 MP · 13–17 伤害 · 1–2 击 | 23/19/13 · 25 MP · 11–13 伤害 · 2–3 击 |
| Jaha → 蝙蝠 | 17/24/15 · 6–8 伤害 · 3–4 击 | 24/29/23 · 11–13 伤害 · 2 击 |

[Battle09 敌群、彼得与地形（英文源）](../../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) ·
[城堡入队（英文源）](../../../../research/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md#membership-ai-and-the-two-follower-mechanisms) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md#battle09-outcome-and-first-exploration-return)

## Battle10 对比 Battle09

**Ribble 以东，Jaha 该去追蝙蝠，还是留下对付 Dark Dwarf？** 会放范围火焰的蝙蝠增加到三只。
若 Sarah 正受威胁，拖住 Jaha 的代价可能是无人帮忙击倒蝙蝠。若她已经脱险，
让谁打新来的两名矮人就有了另一种算法。

同一只矮人有 21 HP、DEF 17。Lv7 Jaha 用手斧三击就够，Bowie 用中剑要六击。
到 Lv13，两人都要 2–3 击，此时让离矮人近的人接手就更划算。
这些比较无需假定 May 已在 Ribble 入队出战，也没算上 Witch 129 携带但未装备的力量戒指。
只有满足击杀掉落条件才有机会取得戒指，归属还取决于行动者是否存活和背包或稀有商品栏的容量。

| 攻击方 | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 21/21/11 · 4 伤害 · 6 击 | 31/28/17 · 9–11 伤害 · 2–3 击 |
| Jaha | 17/24/15 · 7 伤害 · 3 击 | 24/29/23 · 10–12 伤害 · 2–3 击 |

[Battle10 敌群与布阵（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#twelve-enemies-and-five-base-definitions) ·
[May 入队（英文源）](../../../../research/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md#membership-active-capacity-ai-and-current-following) ·
[力量戒指归属（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#power-ring-conditional-action-drop-custody) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle10-outcomes-through-east-shrine-visit.md#battle10-outcomes-and-immediate-return)

## Battle11 对比 Battle10

**进洞后，把“谁能多挨几下”和“谁能先打倒 Jaha”分开算。** Lv9 Hobgoblin 与矮人同为 21 HP，
DEF 却从矮人的 17 提高到 19。Lv7 Bowie 每击只打掉 2 点，六击变成十一击。
Hobgoblin 虽用 `LEADER` 指令，击倒它也不能清场。这四战都得让 Bowie 存活并消灭全部敌人。

反过来，矮人的 ATT 27 高于 Hobgoblin 的 25。若两者都能打到满血的 Lv7 Jaha，
矮人两击必能击倒他，Hobgoblin 则可能需要第三击。若眼下能任选其一打倒，先打矮人
就有了理由。若蝙蝠仍能袭击 Sarah，优先次序又会改变。洞窟的实际视野、路线与首次接敌均为**未知**。

| 对比 | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| 矮人 → Jaha | 17/24/15 · 10–12 伤害 · 2 击 | 24/29/23 · 4 伤害 · 6 击 |
| Hobgoblin → Jaha | 17/24/15 · 8–10 伤害 · 2–3 击 | 24/29/23 · 2 伤害 · 12 击 |
| Bowie → Hobgoblin | 21/21/11 · 2 伤害 · 11 击 | 31/28/17 · 7–9 伤害 · 3 击 |

[Battle11 敌群与洞窟区域（英文源）](../../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) ·
[洞窟表现的证据边界（英文源）](../../../../research/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md#plane-b-helper-and-darkness-evidence-boundary) ·
[胜利条件（英文源）](../../../../research/chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md#outcomes-and-the-separate-cave-return)

## 对比条件

按战役顺序比较 Normal 难度的首次入战，从北崖，经通往 Ribble 的道路与 Ribble
以东，最后进入黑暗洞窟。敌人数值按 **HP / 最终 ATT / DEF** 排列，最终 ATT 已计
Normal 难度修正和装备。数量指入战时的存活敌方布阵。
每战各选一份地形数据，解码到 48×48 的数组。布阵和激活记录可确定起点与区域条件。
实际可走路线、接敌格的地形效果和 AI 自然行动时序均为 **未知**。

| 战斗 | **已确认**的首次阵容 |
| --- | --- |
| 08 | **11/11 新敌，保留 0**。4 只 Goblin **18/22/13**、3 只 Hunter Goblin **24/22/12**、2 只 Green Ooze **17/22/12**、2 名 Witch **21/19/12**。上战八名普通加拉姆兵和两只 Dark Smoke 均退出。 |
| 09 | **2/11 新敌**为 Vampire Bat **20/26/16**。**9/11 为保留敌种**，包括 3 只 Goblin、2 只 Hunter、2 只 Ooze、2 名 Witch，数值相同。两只蝙蝠分别取代一只 Goblin 和一只 Hunter。 |
| 10 | **2/12 新敌**为 Dark Dwarf **21/27/17**。**10/12 为保留敌种**，包括 3 只蝙蝠（+1）、3 只 Goblin、2 只 Hunter、2 名 Witch。两只 Green Ooze 都退出。 |
| 11 | **1/10 新敌**为 Hobgoblin **21/25/19**。**9/10 为保留敌种**，包括 3 只蝙蝠、2 名矮人、2 只 Hunter 和 2 名 Witch，数量与数值均相同。三只 Goblin 都退出。 |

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
**未知**。08–10 在完成后重新初始化时可替换敌种。Battle11 不在替换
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
花费分配为 **未知**。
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
