# Battle03：贾哈向北追，谁来挡住第一只蝙蝠？

[English](../../../synthesis/analyses/battle03-first-flier.md) ·
[逐场战斗索引](battle-design-index.md) ·
[Battle04：同地形反置伏击](battle04-galam-ambush.md) ·
[渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)

去哈维尔小屋的路上，贾哈盯着西北方的泥怪，西南方的巨型蝙蝠（Huge Bat）却可能飞向莎拉。贾哈来得及打倒泥怪，再回头帮忙吗？**推断。** 先看他走后还有谁够得着蝙蝠。有人能接应，才值得先去解决泥怪，免得两面挨打。

## 1. 向北走多远，会再引来两名敌人？

**已确认**，普通难度首次交战，这段道路的战斗区域为 22×30，十二个己方起点都在东南方（`X15–18, Y19–24`）。能出战的至多只有鲍伊、莎拉、Chester 和贾哈，倒下的队员还得先复活。即使卡辛从耶尔村一路跟了过来，也得等到哈维尔小屋才正式入队。安排补刀时还不能指望他。

六名敌人都只能近战一格，不会施法。以下是战斗区域内的局部坐标。

| 敌人 | 开场就能正常行动 | 待命 | HP / ATT / DEF / AGI / MOV |
| --- | --- | --- | --- |
| 巨型蝙蝠 | `(8,26)` | — | 11 / 15 / 8 / 8 / 6 |
| 巨鼠 | `(13,12)` | `(6,7)` | 10 / 12 / 8 / 7 / 6 |
| 泥怪 | `(9,14)`、`(14,16)` | `(5,8)` | 9 / 11 / 6 / 5 / 4 |

近处的泥怪一开始就在第 16 行。区域检查时，只要发现存活的己方队员站在 **`X0–19, Y0–15`** 内，包含边界，北侧的巨鼠和泥怪就能结束待命。即便还在待命，它们也可能在原位附近移动。全员从开场起都留在 `Y >= 16`，就能先对付另外四敌。[触发区与待命（英文）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md#region0-first-round-activation-and-control-endpoint)

## 2. 蝙蝠先到，谁能照应莎拉？

崎岖地面会拖慢地面敌人，蝙蝠却能飞过去。它的敏捷为 8，行动得分 7–9，高于泥怪的 4–6。暴击还可能催眠。莎拉睡着就没法治疗，前排睡着也没法自己退回来。蝙蝠不会用身上的药草给自己回血，可以照着它剩下的 HP 安排补刀，但不能指望一定拿到那份药草。

**推断。** 如果有几人都能打到蝙蝠，可以先停在北侧触发区外，合力解决它。记得给莎拉留一个能走到的相邻位置和 3 MP，让她能用治疗（HEAL）1。等下去会耽搁推进，还可能两面同时接敌。若能赶在蝙蝠抵达前击倒一只泥怪，可以向西北压上，前提是莎拉仍能接应前排，后方也有人够得着蝙蝠。追着巨鼠进入北侧区域，队形拉开时就可能又多两名对手。

## 3. 改变决策的关键算例：蝙蝠为何抬高风险

实际打完 Battle02 时的队伍等级仍为**未知**。按[物理交战规则（英文）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline)比较两组受控数值。假设鲍伊、莎拉和贾哈存活出战，从满 HP 起算，属性不变，只计普通单击命中，没有治疗、暴击、二连击或反击。`max(ATT − DEF, 1)` 乘受击者的有效地形系数后向下取整为 `d`，再减去两次 `0..floor(d/8)` 的随机值。下表比较两档系数，不据此断定飞行敌人在特定地格能享受地形防御。

- [1 级对照（英文）](../../../../../remake/reference/inputs/battle01-to-battle02-party.json)中，鲍伊有 12 HP、DEF 4、ATT 9，莎拉有 11 HP、DEF 5，贾哈有 9 HP、DEF 7、ATT 14。
- [Battle02 战后受控队伍（英文）](../../../../../remake/reference/inputs/yeel-to-battle03-party.json)中，鲍伊 3 级，16 HP、DEF 6、ATT 11、AGI 7。莎拉 2 级，12 HP、DEF 6、11 MP、AGI 6。贾哈 3 级，12 HP、DEF 10、ATT 16、AGI 6。此时 Chester 的 HP 为 0，没复活就不能指望他来补刀。

| 交锋 | 0%（256/256） | 显示 15%（230/256） | 对选择的影响（**推断**） |
| --- | --- | --- | --- |
| 蝙蝠 → 1 级鲍伊 | 9–11 | 7–9 | 同地形下，巨鼠或泥怪再来一击就可能致命。两次蝙蝠命中必败。 |
| 蝙蝠 → 1 级贾哈 | 6–8 | 7 | 两击就会倒下。 |
| 蝙蝠 → 3 级贾哈 | 5 | 4 | 两击后剩 2 或 4 HP，还得看谁能再打到他。 |
| 3 级贾哈 → 蝙蝠 | 6–8 | 若适用第 1 档则为 7 | 一斧过后至少还剩 3 HP，要安排补刀。 |

0% 地形下，3 级贾哈扛得住两次，身后的莎拉却只有 12 HP、DEF 6，每次要掉 7–9 HP。**推断。** 贾哈变强了，可以考虑早点向北走，但得先确认蝙蝠不会逮住落单的莎拉。

## 4. 守不住时还能退到哪里？

鲍伊 HP 归零时优先判负。战败会损失一半金币，返回撤退点。用撤离（`EGRESS`，8 MP）或天使之翼（Angel Wing）可以保住金币。首次全新开场会把撤退点设在耶尔村，即使没进过村也一样。以后跳过开场时沿用当前撤退点。战败、撤退都不算过关。

鲍伊存活并击败六敌，才能获胜回到大地图。招募卡辛和开启下一战还要看小屋剧情。自然接敌顺序、实际成长、闪避和催眠的精确概率，以及走到小屋的实际路线仍为**未知**。通关后再次遭遇时，敌人种类可能变化。

**规则与结算（英文）**
[Battle03 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) ·
[Battle02→03 准入（英文源）](../../../synthesis/chapters/grans-opening/battle02-outcome-through-battle03.md) ·
[Battle03→04 结算（英文源）](../../../synthesis/chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[物理交战合同（英文源）](../../../contracts/battle/combat-resolution.md) ·
[战场寻路合同（英文源）](../../../contracts/battle/battlefield-navigation.md) ·
[战斗生命周期合同（英文源）](../../../contracts/battle/battle-control-lifecycle.md)

重制版另见[战役（英文）](../../../../../remake/docs/application/pre-voyage-campaign.md#ordinary-new-game-through-the-battle03-return) · [功能状态（英文）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)
