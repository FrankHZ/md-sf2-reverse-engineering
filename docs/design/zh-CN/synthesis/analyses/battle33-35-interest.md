# Battle33–35 兴趣点

[English](../../../synthesis/analyses/battle33-35-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**先打谁，才能让下一次进攻更有把握？** 在 Moun，放过会治疗的首领，刚打出的伤害就可能白费。
到飞船入口，得防首领在援手赶来前再出一招。前往 Roft 时，最该拦的可能是首领身旁的法师。

三战都能在鲍伊存活时靠击倒首领清场。以下**推断**按美版普通难度首次入战，
假定鲍伊在剑士 Lv20 普通转职，买下并装备 Great Sword。
[两档等级](#对比口径)下的[击数](#两档强度对比)从满血起算，物理取地形减伤 0% 的普通命中，
法术取中性抗性，期间无人治疗。谁能先动、能走到哪里还得看实战。

## Battle33 对比 Battle32

贾罗倒戈前，上一战开场有 16 名活敌。Moun 城门前正式开战时也有 16 名。
若先打两只 Mud Man（95 ATT），首领 Shaman 可以用 `AURA 2`（11 MP，半径 2）给受伤的敌人一起回血。
若绕过它们，低档鲍伊有 61 HP，挨 Mud Man 一击就损失 37–49 HP，两击必倒。

先看看能否一口气打倒 Shaman。它有 56 HP、42 DEF。低档鲍伊 66 ATT，
一剑能打 **18–24** 点，三剑最低只有 54 点，还差 2 点。若有人能及时补上，就值得先打首领。
若得贴身久战，Shaman 的物理攻击符合条件时还有 1/4 概率吸走 3–5 MP，最多吸走目标剩余的 MP。
它也能用 `BLAST 3`。站得远些还得留意两名会 `FREEZE 3` 的 Necromancer。

盘算谁能补击时，要看开场演出后的布阵。Frayja 在开场治疗前正式入队。
若他仍未出战，剧情按成员编号检查，优先替换末位之前首个倒下的队员，否则替换末位。
若他已出战，即使名单有 13 人也跳过替换。正式布阵只检查前 12 人，倒下的也占名额，超额者退出出战队。

[Moun 布阵与 Frayja（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) ·
[Shaman 清场（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-outcomes-and-zynk-handoff.md) ·
[Battle32 胜利与贾罗（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## Battle34 对比 Battle33

Nazca 飞船入口有 17 名活敌，每轮却有 18 次行动机会。Cameela 每轮占两次，中间可能插入别人的行动。
她有 99 HP、96 ATT、52 DEF。低档鲍伊即使连中三剑，最多也只打掉 **42** 点。
若她两次都用 Iron Ball 近身打中鲍伊，至少造成 **76** 点，足够击倒他。
除非能集中多人出手，否则先让接应者跟上。高档鲍伊能撑住两次普通命中，仍得提防暴击、二连击与反击。

退开一步也要看道具。即使 MP 都是 0，Cameela 的 Iron Ball 仍可施放 `BLAZE 3`，
四只 Dragonewt 的 Heat Axe 可施放 `BLAZE 2`，能否用上要看选招和目标。
想拿 Wish Staff，得先击倒持杖的 Shaman。Wish Staff 和 Iron Ball 都要求符合条件的行动击杀，
其中 Cameela 的 Iron Ball 还要求在 32 个结果中抽到 0。只为 Sky Orb 则可专攻 Cameela。
胜利剧情强制发放宝珠，先找已入队成员的背包空位，全满才提示丢弃物品。

[布阵与地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) ·
[二动与激活区域（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-activation-and-first-turn-dispatch.md) ·
[胜利、掉落与 Sky Orb（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md)

## Battle35 对比 Battle34

Geshp 出现在战前演出里，开场 13 名活敌的首领却是持 Hyper Cannon 的 Bow Rider
（61 HP、95 ATT、55 DEF，射程 2–3）。若要从 Chaos Wizard 身边穿过去，先看它能否在
1–2 格内用单体 `BLAZE 4`（10 MP）打到鲍伊。高档鲍伊能挨七次法师的普通攻击，
但两发火球合计 **76–100** 点，已经可能打掉全部 85 HP。若不能及时击倒弓手，先避开或压制法师。

绕路也可能多出敌人。另有五只 Mud Man 开场在场外，HP 为 0。
触发区域 3 后，尚未出过场且出生格空着的才会进场。占住格子只能推迟出场，
区域标记仍在就可重试。出场后再被击倒的不会按此规则重生。

[战前演出、布阵与地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) ·
[隐藏 Mud Man（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-activation-and-first-turn-dispatch.md#bounded-changed-state-that-reaches-all-five-rows) ·
[Bow Rider 清场（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-outcomes-and-roft-return.md)

## 对比口径

**已确认。** 按美版普通难度首次入战的活敌计数，首领和隐藏槽单列。敌方 ATT 已计入难度与装备。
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

## 两档强度对比

**推断。** 物理伤害按防守方有效地形效果为 0% 的普通单次命中计算。
Chaos Wizard 有 86 ATT、49 MP，强化 `BLAZE 4` 从 50 点起算，两次随机扣减各最多减 6。
法术按中性抗性、无暴击计算。击数以满 HP 起算，期间无治疗或追加攻击。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对照对象 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 33 鲍伊（HP / MP / ATT / DEF，已学 BOLT） | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv17 · 75 / 19 / 73 / 62 · `BOLT 2` |
| 33 鲍伊 → Shaman | 18–24 伤害 · 3–4 次 | 25–31 伤害 · 2–3 次 |
| 33 Mud Man → 鲍伊 | 37–49 伤害 · 2 次 | 25–33 伤害 · 3 次 |
| 34 鲍伊（HP / MP / ATT / DEF，已学 BOLT） | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv18 · 77 / 20 / 74 / 65 · `BOLT 2` |
| 34 Cameela → 鲍伊 | 38–50 伤害 · 2 次 | 25–31 伤害 · 3–4 次 |
| 34 鲍伊 → Cameela | 12–14 伤害 · 8–9 次 | 18–22 伤害 · 5–6 次 |
| 35 鲍伊（HP / MP / ATT / DEF，已学 BOLT） | `HERO` Lv12 · 65 / 18 / 68 / 51 · `BOLT 2` | `HERO` Lv22 · 85 / 21 / 78 / 74 · `BOLT 3` |
| 35 Chaos Wizard → 鲍伊，物理 | 27–35 伤害 · 2–3 次 | 10–12 伤害 · 8–9 次 |
| 35 Chaos Wizard `BLAZE 4` → 火系中性抗性的鲍伊 | 38–50 伤害 · 2 次 | 38–50 伤害 · 2–3 次 |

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
