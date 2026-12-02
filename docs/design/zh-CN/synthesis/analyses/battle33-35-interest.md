# Battle33–35 兴趣点

[English](../../../synthesis/analyses/battle33-35-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

**已确认。** 按战斗编号对照美版原版普通难度首次入战。贾罗尚未入队时，Battle32 开场有
16 名活敌。如果他在其他敌人倒下前倒戈，原敌阵剩 15 名。新种指上一战开场没有的敌种，
两种配装的 Necromancer 视为同种。新种占比计入首领，另列只计普通敌的占比。
敌人 HP / ATT / DEF 中的 ATT 已计入普通难度及装备修正。
[Battle32 开场与贾罗（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) ·
[普通难度 ATT 与敌群口径](battle27-29-interest.md#对比口径)

**推断。** `L_ref` 取普通开场敌人按数量加权的较低中位数。`L_grind` 取普通开场敌
最高等级加 6，对该敌仍能获得非零基础击杀经验的最后一档。首领和隐藏槽单列。
Battle35 的 12 名普通敌中有 3 名 Lv36 施法者，均纳入。
[两档对比等级与经验](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 普通敌等级与数量 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- |
| 33 | Lv29 ×3、Lv30 ×10、Lv31 ×2 | 30 / 37 |
| 34 | Lv30 ×8、Lv31 ×3、Lv32 ×5 | 30 / 38 |
| 35 | Lv32 ×9、Lv36 ×3 | 32 / 42 |

假定鲍伊存活并出战，在教会从显示 Lv20 剑士普通转职为勇者。投影继承的 HP / MP /
ATT / DEF 为 42 / 14 / 28 / 25，再按显示等级叠加勇者累计成长。有效经验等级为
显示等级加 20。假定他购买并装备勇者可用的 Great Sword（ATT +29）。三战之前，
Pacalon 的武器柜台（零基索引 10）已有此剑。Moun 武器柜台依赖城镇恢复后的配置，
Roft 的柜台则需要另行进城。
[转职与法术学习](battle-growth-baseline.md#两个普通转职样例) ·
[Pacalon 商店（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Moun 商店（英文源）](../../../../research/chapters/moun-nazca-grans/moun-town-painter-and-golem-arm.md) ·
[Roft 入口（英文源）](../../../../research/chapters/moun-nazca-grans/nazca-to-roft-and-battle35-admission.md#the-separate-roft-warp-and-fresh-population)

## Battle33 对比 Battle32

**已确认。** Moun 城门开场活敌 **16 → 16**。新种 **3/16** 为 Lv32 Shaman 首领和
两只 Mud Man。Mud Man 占普通敌 **2/15**，属性为 **55 / 95 / 51**。一名
Necromancer 改用 Mage Staff，ATT 从 75 升至 83，并可将 `BLAZE 2` 纳入攻击道具
候选。两名 Necromancer 都保留 42 MP 和习得的 `FREEZE 3`。

Shaman 属性为 **56 / 82 / 42**，有 46 MP。它的指令允许用 `AURA 2` 治疗
（11 MP、半径 2），也可用 `BLAST 3` 攻击（8 MP，对风系中性抗性的目标造成
13–15 点非暴击伤害）。Wish Staff 有 `ATTACK` 使用效果，属支援类，无法进入
攻击道具候选。习得支援法术的选择器接受 `MUDDLE 2` 和 `DISPEL`。Shaman 的物理攻击
满足条件时有 1/4 概率吸取 3–5 MP，最多吸走目标剩余 MP。吸魔与 `SPOIT` 共用效果，
但 Shaman 未习得 `SPOIT`。鲍伊存活时击倒 Shaman 可触发清场。

Frayja 在开场治疗前正式入队并被安排出战。如果入队后仍不在出战队，剧情会从按
成员 ID 排序的出战名单中替换末位之前首个倒下的成员，找不到则替换末位。
若 Frayja 已在出战队，即使已有 13 人也会跳过这次替换。之后布阵最多检查
前 12 名，超额成员退出出战队。前 12 名中即使有人倒下，也占用一次检查。
Battle32 的贾罗倒戈可临时使出战名单达到 13 人，完整的胜利剧情会在赴 Moun 前让
他退出出战队。

Map31 使用 32×38 战区、城镇战斗背景和独立地形 33。Battle32 使用野外地形 27。
开场演出与正式布阵各有站位。
[Moun 布阵与 Frayja（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) ·
[Shaman 清场（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-outcomes-and-zynk-handoff.md) ·
[Battle32 胜利与贾罗（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## Battle34 对比 Battle33

**已确认。** Nazca 飞船入口的开场活敌 **16 → 17**。新种 **5/17** 为 Cameela 和
四只 Dragonewt，后者占普通敌 **4/16**。Dragonewt 属性为 **60 / 87 / 42**，
有 0 MP，装备的 Heat Axe 可提供攻击道具候选 `BLAZE 2`。已装备的攻击道具可凭
装备状态进入候选，实际是否使用还取决于行动选择和目标。

Lv50 Cameela 属性为 **99 / 96 / 52**，有 0 MP。她的 Iron Ball 可对相邻目标
物攻，也可作为攻击道具提供 `BLAZE 3`。符合条件时，物理暴击（伤害 +25%）、
二连击和反击各有 1/4 的判定概率。额外行动来自当前敏捷 186 中的二动标记，
实际敏捷数值为 58。首次开场的 17 名敌人因此在整轮回合中有 18 个行动条目，
她的两次行动可以在队列中分开。鲍伊存活时击倒她可清场。胜利剧情会强制发放
Sky Orb，先在已入队成员中寻找空位，全部满包才提示丢弃物品。Iron Ball 和
Wish Staff 则是有条件的战斗掉落。

Map55 使用 32×32 战区、Nazca 战斗背景和独立地形 34。战场定义了 6 处激活区域，
开场队伍布阵在这些区域之外。
[布阵与地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) ·
[二动与激活区域（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-activation-and-first-turn-dispatch.md) ·
[胜利、掉落与 Sky Orb（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md)

## Battle35 对比 Battle34

**已确认。** 前往 Roft 的道路开场活敌 **17 → 13**。新种 **9/13** 为 Bow Rider、
Chaos Wizard、三只 Purple Worm、两只 Griffin 和两只 Mist Demon。首领 Bow Rider
单列后，新种占普通敌 **8/12**。Purple Worm 和 Griffin 分别有 97 和 96 ATT。
Mist Demon 有 100 ATT、28 MP，支援指令可选其习得的 `MUDDLE 2`（11 MP）。
Chaos Wizard 有 49 MP，习得 `BLAZE 4`（10 MP、射程 1–2、单体）。
强化施放对火系中性抗性目标造成 **38–50** 点非暴击伤害。

Lv33 Bow Rider 是首领，属性为 **61 / 95 / 55**，Hyper Cannon 射程 2–3。
Geshp 出现在战前演出中。开战、首领倒下和战后演出槽为空。鲍伊存活时击倒
Bow Rider，通用首领规则仍会清掉其余敌人。

另有 5 只 Mud Man 开场 HP 为 0，处于场外。开场队伍站位未触发它们所在的区域。
后续触发区域 3 时，尚未初始化且出场格空闲的 Mud Man 可以进场。占格可推迟出场，
区域标记仍在时可继续尝试。进场后的 Mud Man 倒下仍保有最大 HP，因此无法由同一
规则再刷出。Map76 的 48×32 战区起点为 (16,12)，使用野外背景及独立地形 35。
开场敌阵集中，与东北方的我方布阵分开。
[战前演出、布阵与地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) ·
[隐藏 Mud Man（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-activation-and-first-turn-dispatch.md#bounded-changed-state-that-reaches-all-five-rows) ·
[Bow Rider 清场（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-outcomes-and-roft-return.md)

## 两档强度对比

**推断。** 物理伤害按防守方有效地形效果为 0% 的普通单次命中计算。
法术按中性抗性、无暴击计算。击数以满 HP 起算，期间无治疗或追加攻击。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对照对象 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 33 鲍伊（HP / MP / ATT / DEF，已学 BOLT） | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv17 · 75 / 19 / 73 / 62 · `BOLT 2` |
| 33 Mud Man → 鲍伊 | 37–49 伤害 · 2 次 | 25–33 伤害 · 3 次 |
| 34 鲍伊（HP / MP / ATT / DEF，已学 BOLT） | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv18 · 77 / 20 / 74 / 65 · `BOLT 2` |
| 34 Cameela → 鲍伊 | 38–50 伤害 · 2 次 | 25–31 伤害 · 3–4 次 |
| 34 鲍伊 → Cameela | 12–14 伤害 · 8–9 次 | 18–22 伤害 · 5–6 次 |
| 35 鲍伊（HP / MP / ATT / DEF，已学 BOLT） | `HERO` Lv12 · 65 / 18 / 68 / 51 · `BOLT 2` | `HERO` Lv22 · 85 / 21 / 78 / 74 · `BOLT 3` |
| 35 Chaos Wizard → 鲍伊，物理 | 27–35 伤害 · 2–3 次 | 10–12 伤害 · 8–9 次 |
| 35 Chaos Wizard `BLAZE 4` → 火系中性抗性的鲍伊 | 38–50 伤害 · 2 次 | 38–50 伤害 · 2–3 次 |

Cameela 的额外行动和战斗特性会改变达到这些击数所需的轮数。DEF 成长压低了
Chaos Wizard 的物理伤害。抗性相同时，`BLAZE 4` 的单次伤害范围保持不变。

**未知。** 自然到场等级、转职和随机成长、购买选择、具体路径的通行性与接敌时的
地形效果、实际 AI 行动与次序，以及自然游玩中 Mud Man 是否或何时进场。

## 来源说明

原版源码固定为 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
美版原版证据由所链接的研究文档保留。

| 核对项 | 固定源码 |
| --- | --- |
| 敌阵与地形 | `spriteset32.asm` 至 `spriteset35.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`。 |
| 队伍与胜利 | Battle33 的 `cs_beforebattle.asm`、`csc51_joinBattleParty`、`InitializeAllAlliesBattlePositions`、`PopulateEnemySpawns`、`enemyleaderpresence.asm`、Battle34 的 `cs_afterbattle.asm`、`ReceiveMandatoryItem`。 |
| 攻击、法术与回合 | `criticalhitdefs.asm`、`inflictAilment_AbsorbMp`、`GenerateBattleTurnOrder`、`aicommandsets.asm`、`GetNextUsableAttackItem`、`spelldefs.asm`、`AdjustSpellPower`。 |
| 成长与装备 | `allystats00.asm`、`growthcurves.asm`、`Map2_EntityEvent7`、`shopinventories.asm` 的索引 10、`itemdefs.asm`。 |
