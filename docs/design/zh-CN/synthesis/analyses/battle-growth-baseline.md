# 逐战分析的成长基准

[English](../../../synthesis/analyses/battle-growth-baseline.md) ·
[逐场索引](battle-design-index.md) ·
[核心战斗数值与成长速查](../themes/battle-numbers.md)

莎拉出手前，贾哈扛得住 Battle03 巨型蝙蝠的两次普通命中吗？同样满血、地形效果为 0%，1 级的贾哈第二击就倒下，6 级的样例却总共只损失 2 HP。**推断。** 换一支队伍，就值得重新考虑谁站前排。蝙蝠仍能飞过崎岖地形，威胁其他队员。[比较两档承伤](battle-interest-pilot.md#battle03-对比-battle02)

想换一组数值试算，先[选两个比较等级](#用于两档等级对比)，再按**人物、职业、显示等级和转职史**查表。早期样例从入队职业的 1 级起算。转职样例明确了 20 级转职时的
路线和继承状态。两组都采用普通成长条件，排除凹点、永久属性道具、隐藏最优装备和临时属性增益。

## 用累计曲线估算基础属性

**已确认**的输入来自现有成长提取机制（30 人、59 条职业记录）。每项属性都有初值、30 级投影值和成长曲线。
原版每级对随机增量取整。若成长后的数值低于累计目标，再补 1 点。
[成长证据（英文）](../../../../research/party/ally-growth.md) ·
[升级契约（英文）](../../../contracts/party/level-up.md#confirmed-original-sequence)

**推断**的代表属性直接取累计目标，方便手算和比较等级，也省去了逐级取整累积和选择随机轨迹。
原版的 `expectedMinimum` 只用于触发 1 点补偿，实际属性可以高于或低于目标。这个投影值既非保证下限，
也非数学期望。自然成长的分布、玩家实际带进每战的等级和装备仍为**未知**。

```text
base(L) = start + floor(((projected30 - start) * cumulative(L) + 128) / 256)
```

有成长曲线的属性各自套用公式。1 级直接取初值 `start`。曲线为 `NONE` 时，各样例等级均保留初值。
HP 和 MP 取上限，ATT、DEF、AGI 取基础值。累计比例和初值来自锁定的 `SF2DISASM`
`c834c652b6862bc5679fd7f69a38a7093206efc6`。在 `disasm/data/stats/allies/` 下，查
`growthcurves.asm:table_StatGrowthCurves`，以及 `stats/allystats00.asm`、`stats/allystats01.asm`、
`stats/allystats03.asm` 的首个职业记录。

| 曲线 | 1 级 | 2 级 | 6 级 | 9 级 |
| --- | ---: | ---: | ---: | ---: |
| `LINEAR` | 0 | 8 | 44 | 70 |
| `EARLY` | 0 | 11 | 53 | 82 |

例如莎拉的 MP 采用 `EARLY` 曲线，初值 10，30 级投影值 42。
9 级计算为 `10 + floor((32 × 82 + 128) / 256) = 20`。

## 基础属性样例

| 人物 / 职业 | 等级 | HP 上限 | MP 上限 | 基础 ATT | 基础 DEF | 基础 AGI |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 鲍伊 / `SDMN` | 1 | 12 | 8 | 6 | 4 | 4 |
| 鲍伊 / `SDMN` | 2 | 13 | 8 | 7 | 5 | 5 |
| 鲍伊 / `SDMN` | 6 | 20 | 10 | 12 | 10 | 10 |
| 鲍伊 / `SDMN` | 9 | 25 | 11 | 15 | 13 | 13 |
| 莎拉 / `PRST` | 1 | 11 | 10 | 6 | 5 | 5 |
| 莎拉 / `PRST` | 2 | 12 | 11 | 7 | 6 | 6 |
| 莎拉 / `PRST` | 6 | 16 | 17 | 9 | 8 | 9 |
| 莎拉 / `PRST` | 9 | 19 | 20 | 11 | 10 | 12 |
| 贾哈 / `WARR` | 1 | 9 | 0 | 9 | 7 | 4 |
| 贾哈 / `WARR` | 2 | 10 | 0 | 10 | 8 | 5 |
| 贾哈 / `WARR` | 6 | 16 | 0 | 14 | 14 | 8 |
| 贾哈 / `WARR` | 9 | 19 | 0 | 17 | 17 | 11 |

## 装备和已学法术

两档比较都固定使用各人的起始武器。在这组配置下，装备后 ATT = 基础 ATT + 武器加成。例如贾哈 6 级时，
基础 ATT 为 14，装备后为 19。已刷新过的 ATT 已计入装备，可直接用于伤害计算。这里的武器均无 DEF 或 AGI 加成。
装备来源为 `allystartdefs.asm:table_AllyStartDefinitions` 和 `disasm/data/stats/items/itemdefs.asm`（第 71、85、33 条）。
[当前属性与派生属性（英文）](../../../contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh)

| 人物 | 起始装备 | ATT 加成 | 样例等级内的法术习得 |
| --- | --- | ---: | --- |
| 鲍伊 | 木剑（Wooden Sword） | +3 | 1 级起会 `EGRESS` |
| 莎拉 | 木杖（Wooden Rod） | +3 | 1 级起会 `HEAL 1`，4 级习得 `DETOX 1`，7 级升为 `HEAL 2` |
| 贾哈 | 短斧（Short Axe） | +5 | 无 |

从同一职业记录读取法术。先记入入队时已学的法术，再按顺序应用后续等级门槛。每种法术保留已习得的最高阶。
比较威胁时分别列出已学法术与可用 MP。

## 跨过转职节点

**已确认**普通教堂转职可在 20 级走 `SDMN → HERO` 或 `MAGE → WIZ` 路线。转职保留 HP/MP 上限和当前值、
基础 ATT/DEF/AGI、已学法术，以及这里选用的两件武器的装备状态。游戏载入新职业的基础移动力、移动类型、抗性和
暴击、连击、反击设定，再按状态和装备刷新派生属性。两条路线的基础移动力（鲍伊 6、卡辛 5）和抗性（无）保持一致。
鲍伊的连击和反击率提高，卡辛的反击率提高。仪式结束时，显示等级为 1 级、经验为 0。计算造成伤害及击杀所得的经验时，
转职后 1 级按有效等级 21 计算。成长曲线使用显示等级，经验计算使用有效等级。
[教堂契约（英文源）](../../../contracts/party/service-interactions.md#church-source-boundary) ·
[职业与转职数据（英文源）](../../../contracts/party/ally-definition-data.md#class-and-promotion-definition-topology)

**推断**的对比方法是先用[已有累计公式](#用累计曲线估算基础属性)投影未转职 20 级数值，作为转职后 1 级的继承前提。
估算转职后至显示等级 30 级的属性时，在继承值上加新职业的累计成长量。

```text
promotedEstimate(L) = inherited + base_promoted(L) - base_promoted(1)
```

其中 `base_promoted` 将新职业的成长记录代入同一个累计公式。记录中的 1 级值是曲线参数，恰好与本页列出的 20 级投影值一致。
其他继承状态仍使用各自的实际起点。原版升级使用转职后曲线的单级比例，逐级随机、取整，再拿实际属性与新职业的累计目标比较，
判断是否补 1 点。样例对累计增量只取整一次，省去这项补偿。以鲍伊为例，假设他把 42 HP 带入 `HERO` 1 级。
该职业 HP 的投影从 42 到 102，2 级的 `LINEAR` 分子为 8，因此样例增加 2 HP，得到 44。若继承 43 HP，
同一投影得到 45。实际转职时的属性和后续随机成长仍为**未知**。若有适合对比、来源明确的转职状态，可用它替代 20 级投影作为继承值。

## 两个普通转职样例

假设两人都在出战队伍中，并在 20 级进行普通转职。卡辛在 Battle04 前以 4 级 `MAGE` 入队。
这里用职业记录的 1 级曲线初值投影其 20 级 HP 和 MP。两个样例的显示等级依次为 20 → 1 → 2，
对应经验判定有效等级 20 → 21 → 22。用 `L_ref` 或 `L_grind` 做对比时，须交代是否已经转职，再选用转职后的样例行。
[卡辛入队（英文源）](../../../../research/chapters/grans-opening/battle03-to-battle04-content-route.md#hawel-house-content-and-caller-state)

鲍伊固定装备钢剑（Steel Sword），卡辛固定装备力量杖（Power Stick）。两件武器都是哈桑早期柜台的普通商品，
该柜台和教堂在 Battle18 开战前就已开放。早期柜台使用从零数的索引 6（源码注释为“Weapon shop 7”），
Battle18 完成后重新进城，才会出现使用索引 7 的商人。钢剑适用于 `SDMN/HERO`，加 16 ATT。力量杖适用于 `MAGE/WIZ`，加 15 ATT，
对 HP、MP 和法术威力均无加成。本对比假设已买到两件武器，转职后的样例继续沿用。
[哈桑进城与柜台时序](battle15-17-interest.md#合法队员装备与命中)

| 鲍伊 / 显示等级 | HP 上限 | MP 上限 | 基础 ATT | 基础 DEF | 基础 AGI | 装备后 ATT | 已学法术（MP） |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| `SDMN` 20 | 42 | 14 | 28 | 25 | 24 | 44 | `EGRESS`（8） |
| `HERO` 1 | 42 | 14 | 28 | 25 | 24 | 44 | `EGRESS`（8） |
| `HERO` 2 | 44 | 14 | 29 | 27 | 26 | 45 | `EGRESS`（8）、`BOLT 1`（8） |

| 卡辛 / 显示等级 | HP 上限 | MP 上限 | 已学最高阶 `BLAZE`（MP） | 其他已学法术（MP） |
| --- | ---: | ---: | --- | --- |
| `MAGE` 20 | 26 | 40 | `BLAZE 2`（6） | `MUDDLE 1`（6）、`DISPEL 1`（5）、`DESOUL 1`（8） |
| `WIZ` 1 | 26 | 40 | `BLAZE 2`（6） | `MUDDLE 1`（6）、`DISPEL 1`（5）、`DESOUL 1`（8） |
| `WIZ` 2 | 27 | 41 | `BLAZE 3`（10） | `MUDDLE 1`（6）、`DISPEL 1`（5）、`DESOUL 1`（8） |

两种转职职业都沿用各自首个职业记录的法术学习表。仪式保留已有法术。之后第一次升级的有效等级恰为 22，
因此鲍伊习得 `BOLT 1`，卡辛将 `BLAZE 2` 升为 3。卡辛在未转职的 5、9、13、18 级分别学会
`BLAZE 2`、`MUDDLE 1`、`DISPEL 1` 和 `DESOUL 1`。
[习得法术的证据（英文源）](../../../contracts/party/level-up.md#confirmed-projection-cap-and-spell-boundaries)

卡辛刚转职时，HP、MP 和法术等级保持一致，火焰法术已经变强。对火焰抗性中性目标，且不触发暴击时，
`BLAZE 2` 转职前每个目标受 8–10 点伤害，转职后为 10–12 点。升到 `WIZ` 2 级后改用 `BLAZE 3`，
相同条件下为 14–18 点。两阶的射程均为 1–2 格，作用半径为 1。若满 MP 且只施放表中对应阶的火焰法术，
`WIZ` 1 级可以施放六次，2 级可以施放四次。实战的当前 MP 和目标抗性会影响能打出的伤害。
[法术威力、抗性与伤害浮动（英文源）](../../../contracts/battle/spell-resolution.md#1-resolve-base-power-and-caster-adjustment)

以下源码位置均对应前文锁定的版本。

- `churchactions_1.asm:ChurchMenu`、`newgame.asm:Promote/LoadAllyClassData`、
  `updatecombatantstats.asm:UpdateCombatantStats`、`classes/promotions.asm` 和 `classes/classdefs.asm`
  对应转职仪式、职业默认值与属性刷新。
- `levelup.asm:LevelUp/CalculateStatGain`、`earnexp.asm:battlesceneScript_GetKillExp`、
  `allystats00.asm`、`allystats04.asm` 和 `spelldefs.asm` 对应成长、经验判定和法术。
  20 级的 `LINEAR/EARLY` 曲线分子为 `167/181`，2 级的
  `LINEAR/EARLY/LATE/EARLYANDLATE` 为 `8/11/6/12`。
- `Map9_EntityEvent5/7`、`shopactions.asm:GetShopInventoryAddress`、
  `shopinventories.asm`、`itemdefs.asm` 第 60、89 条和 `itemstats.asm:IsWeaponOrRingEquippable`
  对应教堂、柜台库存及装备资格。

## 用于两档等级对比

- **`L_ref`** 是分析选定的代表等级。已有适用且来源明确的受控队伍时优先沿用。
  若缺少口径一致的参考、需要两战按同一方法选出一个等级，则按普通敌人出场数量取有效等级中位数
  （偶数取中间较低的一项），必要时按合法入队等级或职业调整。这是可复算的比较锚点，真实玩家平均等级仍为**未知**。
- **`L_grind`** 候选值取等级最高的普通敌人最后一档非零基础击杀经验对应的等级（敌等级 +6）。
  少量高等级敌人和首领另行说明。若重复战更换了敌人，另行记录阵容。用行动者的有效等级减去目标存储等级。差值小于 3，
  或等于 3/4/5/6 时，基础击杀经验依次为 50/40/30/20/10。从 +7 起基础值归零，但最终经验最低仍为 1，
  治疗和辅助也另有规则。这一档用来描述收益衰减，人物还能继续升级。涉及转职时同时写明经验判定有效等级
  和显示职业、等级。[经验规则（英文）](../../../contracts/battle/combat-resolution.md#9-award-confirmed-battle-01-exp)

以首次进入、敌人未升级的阵容演示选级。Battle03 的 6 名敌人存储等级均为 0（见
`disasm/data/stats/enemies/enemydefs.asm` 第 0、1、40 条）。中位数 0 调整为入队等级 1，
经验衰减参考为 6 级。Battle04 有 3 只 0 级蝙蝠、3 名 2 级士兵和 2 名 3 级弓手，中位数为 2，
经验衰减参考为 9 级。两战都将蝙蝠计入普通敌人。这里仅演示选级，重复战阵容和刷级耗时需另有依据。
Battle03 原有分析引用的受控队伍快照适用于该页各自的比较条件。
[Battle03 分析](battle03-first-flier.md) · [Battle04 分析](battle04-galam-ambush.md) ·
[Battle03 敌人属性刷新（英文）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md#enemy-refresh-the-bats-item-and-completed-repeats) ·
[Battle04 敌人属性刷新（英文）](../../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md#all-selected-combatants-and-refresh)

回到贾哈，蝙蝠的 ATT 固定为 15，短斧只加攻击。1 级时他有 9 HP、DEF 7，每击损失 6–8 HP。按 6 级投影，他有 16 HP、DEF 14，每击只掉 1 HP。换成[受控队伍里 3 级的贾哈](battle03-first-flier.md)，挨两击也还剩 2 HP。手头有实际属性时可以直接代入。只要**当前 HP 大于单击伤害上限的两倍**，无论伤害怎么浮动，他都扛得住。这里仍只算两次普通单击命中，假定属性不变，期间没有其他伤害或治疗。
