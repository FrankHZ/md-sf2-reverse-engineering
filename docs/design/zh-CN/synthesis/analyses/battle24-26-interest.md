# Battle24–26 兴趣点

[English](../../../synthesis/analyses/battle24-26-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**前排被缠住，后排又在射程内，该先帮谁？** 北路和洞窟都得全歼。花几次行动去砍最难打的敌人，就可能让远处的射手多打几次。等队伍回到 Map72，才有机会靠集中攻击一个目标，让所有射手一起停手。

以下**推断**按美版普通难度首战比较。
假定鲍伊在剑士 Lv20 普通转职，并已买到、装备 Buster Sword。
北路和洞窟用同一组英雄 Lv2 与 Lv10 的属性，伏击战低档改为 Lv3。
按满血、普通单击、防守方有效地形效果 0% 算，不计治疗，不预设谁先出手。
[两档伤害](#两档强度对比) · [等级与购剑条件](#对比口径)

## Battle24 对比 Battle23

鼠巢里，让伤员离开 Ooze 身边就能避开它当下的吐息。
北路上，即使鲍伊挡在前面，三名 Dark Sniper 仍能用 Hyper Cannon 射击 2–3 格外的队员。
五只飞行的 Lesser Demon 会 `BLAZE 3`，两名 Dark Bishop 会 `BLAST 3`。
两种法术的射程都是 1–2 格，半径都是 1，对相应属性中性的目标分别造成 14–18 点火伤、13–15 点风伤。
退到鲍伊身后一格，仍可能和他一起挨打。

让鲍伊多往前走一步，能换来多少安全距离？低档鲍伊有 44 HP，挨 Lesser Demon 两次普通攻击就倒。
高档有 61 HP，得挨五次。
但对无火抗的鲍伊，火伤没变。
高档也可能四次就倒。
一只满 MP 的 Lesser Demon 有 21 MP，每次耗 10 MP，最多放两次。
若几只都有机会施法，就不能只看面前那一只还剩多少 MP。

让伤员离开射程，同时让治疗者够得着他。
若两者难以兼顾，优先打掉能越过前排威胁他的敌人。
第一名 Dark Bishop 虽按首领方式行动，击倒他也不能跳过其余敌人，鲍伊须活到十六敌全灭。
优先打 Bishop 的理由在于阻止治疗。

敌人 HP 降到三分之二或以下时，Bishop 可能找到机会施放 `AURA 1`（7 MP，射程 0–3，半径 1，强化后威力 18），同时救回几名伤兵。
第二名携带的 Blizzard 另有掉落条件，通常的道具攻击选取不会用到它。

[布阵、法术与道具规则（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) ·
[全歼胜利（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-outcomes-through-north-cliff-preparation.md#actual-end-checks-and-battle24-discriminators)

## Battle25 对比 Battle24

洞窟仍有两名 Bishop 和三只 Lesser Demon。Dark Sniper 却从三名增到四名。假如射手已经能打到治疗者，值得让鲍伊先砍倒挡路的 Dark Soldier 吗？

这名士兵有 35 HP、46 DEF，只有贴身才能用 Large Axe。
换作 30 HP、40 DEF 的 Skeleton，低档鲍伊两三击就能解决，打士兵却要四五击。
即使高档鲍伊也分别要两击和三击。
若能避开斧头、先够到射手，就可以把士兵留到稍后。
若士兵已经贴住伤员，或堵住队友赶去救援的路，合力清掉它才值得。

士兵虽排在敌阵第一位，鲍伊仍须活到十五敌全灭。绕过它或许能给后排解围，却省不掉最后这场交手。Fairy Tear 宝箱得等战后另外开启。

[布阵、法术和北洞战区（英文源）](../../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) ·
[全歼与返回洞窟（英文源）](../../../../research/chapters/northern-travel-mitula/battle25-outcomes-through-ketto-entry.md#actual-termination-and-battle25-outcome-joins)

## Battle26 对比 Battle25

回到 Map72，别照搬北路的走法。北路战区从 `(1,32)` 开始，大小为 32×30。伏击战区从 `(28,0)` 开始，大小为 36×32，地形也不同。

对峙时露面的 Geshp 没有参战，Higins 开场是战斗 HP 为 0 的中立角色，首次获胜后才获救入队。
十五敌中，击倒 `(22,7)` 起步的 **Lizardman** 才能在鲍伊存活时触发首领清场。

这名首领有 40 HP、67 ATT、45 DEF，弱冰。
低档鲍伊用 Buster Sword 要四五击，若仍装备 Broad Sword（ATT +22，合计 52），每击 7 点，得六击。
可他自己挨两击就倒。
高档换剑从 59 ATT 升到 63，击数由三四击降到三击，自己也可能第三击就倒。
即便能接近，仍得看队友能否补击或治疗。

首领、旁边的 Wizard 和 Dark Bishop 都不用等区域触发。
Wizard 有 37 MP，若只放 `BLAZE 3`，最多三次。
若支援跟不上，先解除火焰或远处射手对后排的威胁，再围攻首领。
若支援已到，直接打倒首领能省下逐个清敌的工夫，代价是错过第一名 Bishop 尚未触发的 Black Ring 掉落。

[敌阵、中立对象和战区（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) ·
[区域与行动（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md#per-row-activation-writes) ·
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
| 24 Battle23 Rat（56 ATT）→ 鲍伊 | 23–29 伤害 · 2 击 | 8–10 伤害 · 7–8 击 |
| 24 Lesser Demon（61 ATT）→ 鲍伊 | 26–34 伤害 · 2 击 | 13–15 伤害 · 5 击 |
| 24 Lesser Demon `BLAZE 3` → 无火抗的鲍伊 | 14–18 伤害 · 3–4 击 | 14–18 伤害 · 4–5 击 |
| 25 鲍伊 → Skeleton | 13–15 伤害 · 2–3 击 | 19–23 伤害 · 2 击 |
| 25 鲍伊 → Dark Soldier | 7–9 伤害 · 4–5 击 | 13–17 伤害 · 3 击 |
| 26 鲍伊（HP / ATT / DEF） | `HERO` Lv3 · 46 / 56 / 30 | `HERO` Lv10 · 61 / 63 / 46 |
| 26 鲍伊 → Lizardman | 9–11 伤害 · 4–5 击 | 14–18 伤害 · 3 击 |
| 26 Lizardman → 鲍伊 | 29–37 伤害 · 2 击 | 17–21 伤害 · 3–4 击 |

**未知。** 实际到场等级、随机成长、买了哪些装备、最初行动、实际施法、路径，以及接敌时的地形效果仍待确定。
战区和区域资料描述初始场地与激活条件。

## 对比口径

本篇按 23 至 26 的编号逐场对比，采用美版原版普通难度的首次入战。
北行路线在 Battle24 前返回新格兰希尔，打开北洞后进入 Battle25，再经 Ketto 一带遇到 Battle26 的伏击。
[章节路线](../chapters/northern-travel-mitula/chapter-overview.md)

**已确认。** 按开场已布置的活敌计数。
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
三战表格中的两档鲍伊都装备这把剑。
[返回新格兰希尔（英文源）](../../../../research/chapters/northern-travel-mitula/new-granseal-return-and-astral-following.md) ·
[Ketto 商人（英文源）](../../../../research/chapters/northern-travel-mitula/ketto-interactions-and-merchant-relocation.md)

## 来源简表

所链接的研究采用美版原版基线和固定 SF2DISASM 版本 `c834c652b6862bc5679fd7f69a38a7093206efc6`。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌群、地形与胜利 | `spriteset23.asm` 至 `spriteset26.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm`、`battleneutralentities.asm` 和 `enemyitemdrops.asm`。 |
| 法术与道具选择 | `spelldefs.asm`、`spellelements.asm`、`AdjustSpellPower`、`command/heal.asm`、`command/support.asm`、`GetNextUsableAttackItem` 和 `AddItem`。 |
| 商店与成长 | `Map6_EntityEvent5` 检查 702 和 802，从柜台侧互动才会打开索引 8 的商店。Ketto 使用索引 9。`shopinventories.asm`、`itemdefs.asm` 62/63、`allystats00.asm` 和 `growthcurves.asm` 提供库存、装备与成长数据。转职后 Lv2/3/10 的线性分子为 8/17/79。 |
