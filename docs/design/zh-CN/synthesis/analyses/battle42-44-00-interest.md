# Battle42–44 与隐藏战 Battle00 兴趣点

[English](../../../synthesis/analyses/battle42-44-00-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

**已确认。** 比较美版原版普通难度下的首次入战。开场活敌计入首领，隐藏槽另列。
对照战开场没有同一定义 ID，即计入新敌。HP / ATT / DEF 使用难度和装备修正后的
当前 ATT 与 DEF。主线按 42 对 41、43 对 42 比。可选的 Fairy Woods 试炼以精灵村岔路
上的 Battle19 为对照，进村无需先打赢 Battle19。隐藏战 Battle00 以 Battle43 为对照，
两战都有 Zeon 和两名直线攻击单位，且主线结局会通往隐藏战。
[Battle41 对照](battle39-41-interest.md#battle41-对比-battle40) ·
[精灵村岔路（英文源）](../../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#independent-map68-entrance-to-map23) ·
[字幕后入口（英文源）](../../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#battle0-admission-and-normal-return-reset)

**推断。** `L_ref` 取普通敌按数量加权的较低中位数，`L_grind` 取其中最高等级加 6，
即击倒该普通敌仍有非零基础击杀经验的最后一档。Battle43 的两名射线单位单列。
Battle44 初始化时没有活着的普通敌，故以 13 个普通休眠槽作为条件样本，单列唯一的
Lv42 Shaman。Battle00 是十名旧首领加两株特殊棱镜花，借用 Battle43 的两档等级，
让共同的 Zeon 算例可以直接对照。这对等级不表示隐藏战自身的经验衰减档位。
[对比等级与经验](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 等级样本与数量 | 单列单位 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 42 | Lv40 ×2、Lv41 ×6、Lv42 ×6 | Lv99 Galam、四个隐藏槽 | 41 / 48 |
| 43 | Lv41 ×1、Lv42 ×5、Lv44 ×7 | Lv99 Zeon、Lv45 Zeon Guard ×2 | 44 / 50 |
| 44 | 休眠 Lv11 ×1、Lv17 ×2、Lv22 ×3、Lv23 ×1、Lv27 ×1、Lv28 ×1、Lv36 ×4 | Lv21 Bubbling Ooze、休眠的 Lv42 Blue Shaman | 23 / 42 |
| 00 | 沿用 Battle43 样本 | 十名首领和两株棱镜花 | 44 / 50（沿用） |

## Battle42 对比 Battle41

**已确认。** 开场活敌从 **20 降至 15**。Galam、一只 Devil Griffin、两只 Evil Beast
和两名 Horseman 共 **6/15** 个新敌。三名 Reaper 改作普通敌登场。
Devil Griffin 是飞行单位，能对相邻目标用 `FLAME 3`（0 MP，基础威力 34）。
Horseman 用射程 2–3 的 Buster Shot，Blue Shaman 和两名能用 `FREEZE 4` 的
Demon Master 延续上一战的治疗与冰法压力。

首领 HP / ATT / DEF 从 Reaper 的 **82 / 110 / 49** 变为 Galam 的 **240 / 111 / 50**。
Galam 装备 Demon Rod，ATT 加 50、AGI 减 10。刷新后的 AGI 仍给他两条行动队列记录。
其中性吐息 `DEMON 1` 耗 0 MP、射程 1–2、半径 1。Bowie 存活且 Galam 倒下时
可扫除残敌。本战没有物品掉落表项。

战场从塔外转到 Map59，范围是原点 (0,0) 的 28×38 区域，使用 42 号战斗地形。
十二个开场布阵点都在四个带斜边的激活区域之外。四个隐藏槽从场外起步，
各自在对应区域旗标已立且出生格空着时可以出现一次。首次入战的 Elis 是 0 HP
的中立场景角色，敌人计数不包括她。
[开场与装备（英文源）](../../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) ·
[区域、隐藏单位与队列（英文源）](../../../../research/chapters/final-confrontations-ending/battle42-activation-and-first-control.md) ·
[首领清场与掉落（英文源）](../../../../research/chapters/final-confrontations-ending/battle42-outcomes-and-zeon-admission.md#terminal-dispatcher-leader-sweep-and-no-selected-drops)

## Battle43 对比 Battle42

**已确认。** 开场活敌从 **15 增至 16**，Battle42 的四个隐藏槽退场。
Zeon、五只 Pyrohydra、两名 Zeon Guard、两只 Arch Demon 和另一种 Blue Shaman
按定义 ID 共计 **11/16** 个新敌。该 Shaman 变体仍带 `AURA 3` 和 `BLAST 4`。
其余五个敌人沿用旧定义。Pyrohydra 为 **80 / 126 / 53**，能对相邻目标用
`FLAME 3`。飞行的 Arch Demon 带来 `BOLT 3`（20 MP，射程 1–3，半径 2）。

Zeon 为 **500 / 127 / 50**、MOV 0，有两条行动队列记录。它的 0 MP 吐息 `DEMON 2`
比 Galam 的吐息打得更远、更广（射程 1–3，半径 2）。两名护卫各为 **130 / 136 / 54**，
分别从当前位置向东、向西发射固定射线。命中时每个目标受 12–16 点伤害，无视普通防御
和地形。两条射线均未穿过开场布阵。选招时查线上是否有我方单位，执行时重建双方目标，
因此也可能打中线上友军。

两战共用 Map59 战场范围和战斗背景。Battle43 使用 43 号战斗地形，
只有一个激活区域，开场布阵点都在区域之外。Bowie 存活且 Zeon 倒下时可扫除残敌。
首次击倒事件把 0 HP 的 Zeon 从死亡队列中移除，保留其位置供后续场景使用。
另一种 Blue Shaman 持有的 Healing Rain 另走条件掉落。
[开场与敌阵（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-initialization.md) ·
[区域与行动队列（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-activation-and-first-control.md) ·
[护卫射线（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) ·
[首领清场与 Healing Rain（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-outcomes-and-ending-admission.md)

## Battle44 对比 Battle19

**已确认。** 从精灵村（Map23）东出口进入 Map24 邀请场景，同意后会发出入战请求，
由后续入口检查接纳。Battle19 在 48×32 的户外战场有 15 名开场活敌。
这场 18×32 的森林试炼开场只有**一名**活敌，新敌 Bubbling Ooze（**32 / 47 / 35**），
能对相邻目标用 0 MP 的 `AQUA 2`。15 个声明位置里，只有休眠的 Dark Madam 与 Battle19 共用敌人定义。
四只 Lv36 Mist Demon 实际初始化后为 **68 / 100 / 41**。休眠的 Lv42 Blue Shaman
为 **72 / 109 / 54**，带 `AURA 3` 和 `BLAST 4`。这些威胁取决于它们是否出现。

十四个休眠槽各有对应区域。五个只能出现一次，九个死后可以在之后符合条件的
回合开始阶段再现。对应旗标须已立，出生格也须空着。Bowie 存活时，通常的行动
后处理可在 Ooze 倒下后扫除残敌，即使部分休眠槽从未登场。本战没有物品掉落表项。

计时窗把持续累计的秒数复制成快照。关窗本身不会暂停秒数累加。胜利结算拿最后的快照与
最佳纪录比较，只有用时严格更短才更新纪录。结算后返回 Map23，之后可以再次挑战。
[Battle19 对照](battle18-20-interest.md#battle19-对比-battle18) ·
[试炼准入、敌群、计时与纪录（英文源）](../../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md)

## 隐藏战 Battle00 对比 Battle43

**已确认。** 字幕与结局画面之后，结局流程在魔法隧道枢纽 Map63 调用隐藏战。
战场是原点 (0,12) 的 32×36 区域。开场活敌从 **16 降至 12**，仅 Zeon 沿用同一个敌人定义。
其余十一席由九名过去的首领（包括 Galam 和 Odd Eye）与两株棱镜花组成。
十名首领各有两条行动队列记录。棱镜花沿固定射线发射时，每个目标同样受到 12–16 点
伤害，双方都可能被打中。十二名敌人全都已在场。

Battle00 关闭首领清场。击倒 Zeon 后其余敌人仍在场。Bowie 存活时，胜利须清除所有计入
剩余数量的敌人，包括棱镜花。胜利、败北或获准撤退后，只要战斗正常返回，结局流程就进入
软件复位。战斗菜单会在存档询问前拒绝 Suspend。本战没有物品掉落表项。
[结局准入（英文源）](../../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#battle0-admission-and-normal-return-reset) ·
[隐藏战敌阵、激光与复位（英文源）](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)

## 两档强度对比

**推断。** 假定鲍伊、贾哈（Jaha）和卡辛均已加入、存活并出战，显示 Lv20 在教会普通转职为
`HERO / GLDT / WIZ`。继承的 HP / MP / 基础 ATT / DEF 投影依次为
**42 / 14 / 28 / 25**、**32 / 0 / 27 / 32**、**26 / 40 / 13 / 18**。
按显示等级（有效等级减 20）叠加转职后的累计成长，只对累计增量取整一次，省略逐级随机
成长和其一点修正。42、43、00 沿用 Force Sword（ATT +46）、Large Axe（+25）和
Indra Staff（+25）。44 的两档均使用较早的 Achilles Sword（+19）、Power Axe（+17）
和 Power Stick（+15）。这组假定从 Ribble 取得剑，并买过 Hassan 早期柜台的装备。
[转职与经验](battle-growth-baseline.md#跨过转职节点) ·
[后期配装、加入与取得路径](battle39-41-interest.md#两档强度对比) ·
[Ribble 取剑（英文源）](../../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) ·
[Hassan 早期装备（英文源）](../../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#fresh-hassan-population-init-and-conditional-control)

| 战斗 | 显示等级 | 鲍伊 HP / MP / ATT / DEF | 贾哈 HP / ATT / DEF | 卡辛 HP / MP / ATT / DEF |
| --- | --- | --- | --- | --- |
| 42 | 21 / 28 | 83 / 21 / 94 / 72 → 98 / 23 / 101 / 88 | 69 / 75 / 83 → 82 / 83 / 101 | 58 / 70 / 48 / 45 → 73 / 80 / 52 / 54 |
| 43 / 00 | 24 / 30 | 90 / 21 / 97 / 79 → 102 / 23 / 103 / 93 | 75 / 78 / 91 → 86 / 85 / 106 | 64 / 74 / 50 / 49 → 77 / 83 / 53 / 57 |
| 44 | 3 / 22 | 46 / 15 / 49 / 30 → 85 / 21 / 68 / 74 | 36 / 46 / 37 → 71 / 68 / 85 | 29 / 43 / 29 / 21 → 60 / 71 / 39 / 46 |

鲍伊的 `BOLT` 在 42 为 2 → 3，43/00 两档均为 3，44 为 1 → 3。
卡辛在后期各档都已学会 `BLAZE 4`，44 的两档分别为 3 → 4。

物理攻击命中且防守方有效地形效果按 0% 时，从 `max(ATT − DEF, 1)` 起算。
表中法术采用无相应抗性的目标。强化施法者从 `floor(基础威力 × 5/4)` 起算，
普通施法者 Ooze 直接用基础威力。激光从 16 起算。起算伤害为 `d` 时，两次随机扣减
各最多减去 `floor(d/8)`。命中次数从满血计算，省略恢复、暴击、追加攻击和反击。
比如 Zeon 的 `DEMON 2` 从 `floor(38 × 5/4) = 47` 起算，两次最多各减 5 点。
[物理伤害计算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术伤害计算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与交手 | `L_ref` 每击伤害 · 命中次数 | `L_grind` 每击伤害 · 命中次数 |
| --- | --- | --- |
| 42 鲍伊 → Galam | 34–44 · 6–8 | 39–51 · 5–7 |
| 42 Galam 物理 → 鲍伊 | 31–39 · 3 | 19–23 · 5–6 |
| 42 Galam `DEMON 1` → 鲍伊 | 32–42 · 2–3 | 32–42 · 3–4 |
| 42 Devil Griffin → 贾哈 | 29–37 · 2–3 | 15–19 · 5–6 |
| 43 / 00 鲍伊 → Zeon | 37–47 · 11–14 | 41–53 · 10–13 |
| 43 / 00 Zeon `DEMON 2` → 鲍伊 | 37–47 · 2–3 | 37–47 · 3 |
| 43 / 00 护卫或棱镜花激光 → 鲍伊 | 12–16 · 6–8 | 12–16 · 7–9 |
| 44 鲍伊 → Bubbling Ooze | 12–14 · 3 | 25–33 · 1–2 |
| 44 Bubbling Ooze `AQUA 2` → 鲍伊 | 13–15 · 4 | 13–15 · 6–7 |
| 44 Mist Demon → 贾哈 | 49–63 · 1 | 13–15 · 5–6 |
| 44 Blue Shaman `BLAST 4` → 卡辛 | 29–37 · 1 | 29–37 · 2–3 |
| 00 Geshp `FREEZE 4` → 卡辛 | 48–62 · 2 | 48–62 · 2 |

低档下，鲍伊需要 11–14 剑击倒 Zeon，Galam 则需 6–8 剑。吐息与激光在两档的每击伤害
区间相同。隐藏战沿用同样的 Zeon 对比，但清场还要处理其余单位。森林试炼里，
低档鲍伊三剑可击倒 Ooze，较强的休眠敌登场后却能一击打倒低档的同伴。

**未知。** 自然到达等级、成长与装备，真实 AI 选择与行动顺序，接敌地形与区域触发时机，
试炼实际用时、纪录持久化、掉落结果、演出完成情况以及软件复位后的行为。
[重制版能力状态（英文源）](../../../../../remake/docs/capability-status.md)

## 源码索引

固定源码为 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
英文研究保留美版原版的取证出处。

| 核对项 | 固定源码 |
| --- | --- |
| 敌阵、等级与战场范围 | `spriteset00.asm`、`spriteset19.asm`、`spriteset41.asm`–`spriteset44.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`。 |
| 法术、射线与结算 | `spelldefs.asm`、`spellelements.asm`、`AdjustSpellPower`、`laserbattles.asm`、`enemyleaderpresence.asm`、`enemyitemdrops.asm`。 |
| 试炼与隐藏战流程 | Map23 传送表、Map24 初始化、`populateenemyspawns.asm`、`timerwindow.asm`、`battleloop_2.asm`、`EndGame`。 |
| 我方属性投影 | `allystats00.asm`、`allystats03.asm`、`allystats04.asm`、`growthcurves.asm`、`promotions.asm`、`itemdefs.asm`、`shopinventories.asm`。 |
