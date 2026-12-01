# 逐战分析的成长基准

[English](../../../synthesis/analyses/battle-growth-baseline.md) ·
[逐场索引](battle-design-index.md) ·
[核心战斗数值与成长速查](../themes/battle-numbers.md)

这份试点供 [#2467](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467) 按等级查询角色的代表性基础属性。
查表条件是**人物、职业、显示等级和转职史**。三位样例都从入队职业的 1 级起算，全程未转职。
日后若要加入转职样例，需明确转职等级、路线和继承的状态。本试点采用普通成长条件，排除凹点、永久属性道具、
隐藏最优装备和临时属性增益。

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

扩展人物、等级或转职路线前，先验收本试点口径。
