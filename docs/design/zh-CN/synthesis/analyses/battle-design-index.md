# L2 · 逐场战斗策划分析索引（原版 45 个战斗槽位）

[English](../../../synthesis/analyses/battle-design-index.md) ·
[重制设计地图](../../design-map.md) ·
[战术战斗循环](../themes/tactical-battle-loop.md) ·
[核心战斗数值与成长速查](../themes/battle-numbers.md)

本页索引《光明力量 II》美版原版全部 **45 个战斗槽位**（`00`–`44`）的 L2 分析、限定样例与英文 L3 研究。
[#2467](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467) 追踪排期、批次优先级和评审。
[Battle03–04 兴趣点样例](battle-interest-pilot.md) 的两档强度对比沿用[成长基准](battle-growth-baseline.md)的代表属性。

## 分母口径与覆盖边界

- **以原版 45 个战斗槽位（`00`–`44`）为准，区别于 43 份地形与 48 条过场表：** **已确认**（见[战斗定义合同（英文源）](../../../contracts/battle/battle-encounter-definition.md#forty-five-slot-encounter-backbone)、[路由与地形清单（英文源）](../../../../research/battle/battle-routing-data.md)）——原版共有 **45** 个战斗槽位（`00`–`44`），底层复用 **43** 份独立地形（`Battle04` 复用 `Battle03` 地形，`Battle32` 复用 `Battle27` 地形），而战前/战后过场路由另占独立的 **48** 条表项。
- **覆盖层次。** 英文 L3 研究覆盖全部 45 个槽位，章节总览梳理剧情顺序。下方 L2 索引标明有独立分析、轻量分析或限定样例的战斗。
  重制版当前可玩范围见[战役特性追踪（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)。
- **语言分工：** L2 逐场战术分析维护完整英/中双语；L3 规则合同、数据表与原版研究直链英文规范源。

## 当前覆盖总览

| 现有设计材料 | 数量 | 对应槽位 | 当前覆盖内容 |
| --- | ---: | --- | --- |
| **独立 L2 分析** | 2 | `03`、`04` | 完整双语 L2 遭遇分析（核心战术问题、压力结构、关键算例与有条件应对）。 |
| **限定样例 / 算例** | 2 | `01`、`02` | 定性样例（`01`）或限定条件首次接敌算例（`02`），均带明确范围边界（`01`–`07` 另有[渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)）。 |
| **轻量分析** | 41 | `00`、`05`–`44` | [Battle05–07](battle05-07-interest.md)、[Battle08–11](battle08-11-interest.md)、[Battle12–14](battle12-14-interest.md)、[Battle15–17](battle15-17-interest.md)、[Battle18–20](battle18-20-interest.md)、[Battle21–23](battle21-23-interest.md)、[Battle24–26](battle24-26-interest.md)、[Battle27–29](battle27-29-interest.md)、[Battle30–32](battle30-32-interest.md)、[Battle33–35](battle33-35-interest.md)、[Battle36–38](battle36-38-interest.md)、[Battle39–41](battle39-41-interest.md) 与 [Battle42–44、00](battle42-44-00-interest.md) 的双语兴趣点涵盖敌群变化、特殊敌人、地形与两档物理或法术威胁。 |
| **仅原版研究** | 0 | — | 全部槽位均有 L2 分析或限定样例。 |
| **合计** | **45** | `00`–`44` | 与原版 45 个战斗槽位完全一致。 |

## Grans 开篇（`01`–`07`）

原版研究范围见[渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)。

| 槽位 | 遭遇与地点 | 现有材料 | L2 分析 / 覆盖 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- | --- |
| `01` | 古代之塔（`Map57`） | 限定样例 | [三场分析样例](battle-design-analysis-pilot.md#battle01让小队彼此照应) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle01 布阵研究（英文源）](../../../../research/chapters/grans-opening/battle01-placement.md) | 定性样例；任意自然队伍状态下的精确回合与路线余量仍为**未知**。 |
| `02` | 通往耶尔村（`Map66`） | 限定算例 | [Battle02 首次接敌](battle02-first-contact.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle02 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md) | 限定条件巨鼠/贾哈/莎拉首次接敌算例；整场策略与自然 AI 路径仍为**未知**。 |
| `03` | 通往哈维尔小屋（`Map66`） | 独立 L2 分析 | [Battle03：首个飞行威胁](battle03-first-flier.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle03 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) | 普通难度首次遇敌分析；自然养成、重复战替换与精确 AI 路径仍为**未知**。 |
| `04` | 加拉姆伏击战（`Map66`，复用 `03` 地形） | 独立 L2 分析 | [Battle04：加拉姆伏击战](battle04-galam-ambush.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle04 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) | 反置复用 `03` 地形、卡辛入队、距离 2 弓手与胜/败双线入狱；自然属性与 AI 路径仍为**未知**。 |
| `05` | 加拉姆城堡（`Map16`） | 轻量分析 | [Battle05 兴趣点](battle05-07-interest.md#battle05-对比-battle04) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle05 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) | 短矛骑士触发条件清场，两名火焰法师，城堡室内。 |
| `06` | 南返格兰希尔（`Map66`） | 轻量分析 | [Battle06 兴趣点](battle05-07-interest.md#battle06-对比-battle05) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle06 开场与控制（英文源）](../../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) | 新野外战区，牧师提供治疗窗口，需击败所有敌人。 |
| `07` | 古代之塔：Dark Smokes（`Map58`） | 轻量分析 | [Battle07 兴趣点](battle05-07-interest.md#battle07-对比-battle06) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle07 开场与控制（英文源）](../../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) | 两只悬浮 Dark Smoke 可额外行动并施加沉默，胜利须击败全部十敌。 |

## Parmecia、Creed 与北方至首次 Pacalon（`08`–`26`）

| 槽位 | 遭遇与地点 | 现有材料 | L2 分析 / 覆盖 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- | --- |
| `08` | 北崖营救战（`Map72`） | 轻量分析 | [Battle08 兴趣点](battle08-11-interest.md#battle08-对比-battle07) | [Battle08 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) | 敌群全部换新，两名冰系法师和中立营救对象。 |
| `09` | 通往 Ribble（`Map69`） | 轻量分析 | [Battle09 兴趣点](battle08-11-interest.md#battle09-对比-battle08) | [Battle09 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) | 飞行范围施法者可暴击施毒，彼得按条件交由我方 AI 控制。 |
| `10` | Ribble 以东（`Map70`） | 轻量分析 | [Battle10 兴趣点](battle08-11-interest.md#battle10-对比-battle09) | [Battle10 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) | 两名 Dark Dwarf、可选队员 May 和力量戒指的条件掉落。 |
| `11` | 黑暗洞窟（`Map48`） | 轻量分析 | [Battle11 兴趣点](battle08-11-interest.md#battle11-对比-battle10) | [Battle11 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) | 一只高 DEF 的 Hobgoblin，延续敌方法术档位，区分洞窟地形和画面表现。 |
| `12` | 火山地带（`Map52`） | 轻量分析 | [Battle12 兴趣点](battle12-14-interest.md#battle12-对比-battle11) | [Battle12 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) | Death Archer 首领清场、悬浮的 Evil Cloud 和新增敌方治疗。 |
| `13` | Polca 村保卫战（`Map13`） | 轻量分析 | [Battle13 兴趣点](battle12-14-interest.md#battle13-对比-battle12) | [Battle13 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) | Zombie 的近战压力、格哈特入队和彼得可按条件手动指挥。 |
| `14` | 东南沙漠（`Map70`） | 轻量分析 | [Battle14 兴趣点](battle12-14-interest.md#battle14-对比-battle13) | [Battle14 沙漠遭遇（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) | Map70 的 Golem 与全清规则，以及再访时有条件的敌种替换。 |
| `15` | 古代神殿 / 南方神祠（`Map50`） | 轻量分析 | [Battle15 兴趣点](battle15-17-interest.md#battle15-对比-battle14) | [Battle15 神殿进路（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md) | Arrow Launcher 首领清场、隐藏 Golem 的美版菜单边界，以及独立的木板宝箱。 |
| `16` | 南 Parmecia 河道：Kraken（`Map49`） | 轻量分析 | [Battle16 兴趣点](battle15-17-interest.md#battle16-对比-battle15) | [Battle16 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) | 水栖肢体、头部的 SWARM 门槛与额外行动，以及独立的胜利条件。 |
| `17` | Hassan 前往 Taros 道路（`Map69`） | 轻量分析 | [Battle17 兴趣点](battle15-17-interest.md#battle17-对比-battle16) | [Battle17 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md) | 全灭胜利、两只高 DEF Soulsower，以及独立的 Map69 活动区和重战替换。 |
| `18` | Taros 神殿（`Map12`） | 轻量分析 | [Battle18 兴趣点](battle18-20-interest.md#battle18-对比-battle17) · [三场分析样例](battle-design-analysis-pilot.md#taros保护能对首领造成伤害的角色) | [Battle18 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) | 鲍伊装备阿喀琉斯之剑的门槛、塔洛斯的道具 `BOLT 2` 及限定伤害算例。具体地形通行性与接敌时机仍为**未知**。 |
| `19` | 精灵村外（`Map68`） | 轻量分析 | [Battle19 兴趣点](battle18-20-interest.md#battle19-对比-battle18) | [Battle19 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) | Orc 的高 DEF、更强的已学法术与首领清场。进村另有独立入口。 |
| `20` | 鹰身女妖之池（`Map51`） | 轻量分析 | [Battle20 兴趣点](battle18-20-interest.md#battle20-对比-battle19) | [Battle20 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) | 五只飞行 Harpy、三档等待条件、中立 Elric 和全歼胜利。十二名敌人开场均已在场。 |
| `21` | 恶魔之尾（`Map67`） | 轻量分析 | [Battle21 兴趣点](battle21-23-interest.md#battle21-对比-battle20) | [Battle21 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) | Skeleton 首领清场、四个激活区域及独立装备掉落。 |
| `22` | 桌面王国：棋盘战（`Map22`） | 轻量分析 | [Battle22 兴趣点](battle21-23-interest.md#battle22-对比-battle21) · [三场分析样例](battle-design-analysis-pilot.md#棋盘决定何时扩大交战) | [Battle22 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) | 开场十六枚棋子，九枚按击倒数等待，攻击法术强化，King 二动并可触发首领清场。精确地形与接敌顺序仍为**未知**。 |
| `23` | Willard 巢穴（`Map27`） | 轻量分析 | [Battle23 兴趣点](battle21-23-interest.md#battle23-对比-battle22) | [Battle23 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) | Rat 与 Ooze、相邻吐息 `AQUA 2`，以及 Willard 二动和首领清场。 |
| `24` | 北 Parmecia 道路（`Map72`） | 轻量分析 | [Battle24 兴趣点](battle24-26-interest.md#battle24-对比-battle23) | [Battle24 初始化与控制（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) | 全歼十六名敌人、范围施法者与单独持有的 Blizzard。 |
| `25` | 北方洞窟（`Map48`） | 轻量分析 | [Battle25 兴趣点](battle24-26-interest.md#battle25-对比-battle24) | [Battle25 初始化与控制（英文源）](../../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) | 全歼十五名敌人、高 DEF 的 Dark Soldier 和战后 Fairy Tear 宝箱。 |
| `26` | Geshp 伏击 / 营救 Higins（`Map72`） | 轻量分析 | [Battle26 兴趣点](battle24-26-interest.md#battle26-对比-battle25) | [Battle26 编队（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) · [派发（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md) | Lizardman 首领清场、独立的 Map72 战区、中立 Higins 与 Black Ring 条件掉落。 |

## 首次 Pacalon 之后的后期战役（`27`–`43`）

以下各槽位均有英文原版静态研究与双语 L2 兴趣点。

| 槽位 | 遭遇与地点 | 现有材料 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- |
| `27` | Pacalon 以北（`Map74`） | [轻量分析](battle27-29-interest.md#battle27-对比-battle26) | [Battle27 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) | Wyvern 吐息、Map74 独立战区与 Lizardman 首领清场。 |
| `28` | Pangoat 山谷大桥（`Map47`） | [轻量分析](battle27-29-interest.md#battle28-对比-battle27) | [Battle28 大桥战（英文源）](../../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md) | 大桥独立入战、救援演出与 Wizard 首领清场。 |
| `29` | Mitula 神殿外部（`Map0`） | [轻量分析](battle27-29-interest.md#battle29-对比-battle28) | [Battle29 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) | 开场祭司揭示身份、Dark Knight 首领清场与 Master Monk 支援。 |
| `30` | Mitula 神殿内部：Zalbard（`Map1`） | [轻量分析](battle30-32-interest.md#battle30-对比-battle29) | [Battle30 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) | Zalbard 二动与 BOLT 2，以及隐藏 Harpy Queen 的出场边界。 |
| `31` | 雨后 Pacalon 城镇（`Map2`） | [轻量分析](battle30-32-interest.md#battle31-对比-battle30) | [Battle31 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) | Devil Soldier 首领清场、新的冰系法术与 Frayja 的临时随行。 |
| `32` | 通往 Moun：贾罗叛离（`Map74`，复用 `27` 地形） | [轻量分析](battle30-32-interest.md#battle32-对比-battle31) | [Battle32 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) | Bow Master 首领清场、Jaro 的区域倒戈与 Battle27 地形复用。 |
| `33` | Moun 城门：Frayja（`Map31`） | [轻量分析](battle33-35-interest.md#battle33-对比-battle32) | [Battle33 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) | Shaman 的物理吸魔与治疗、Frayja 强制出战及首领清场。 |
| `34` | Nazca 飞船入口：Cameela（`Map55`） | [轻量分析](battle33-35-interest.md#battle34-对比-battle33) | [Battle34 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) | Cameela 二动、四只 Dragonewt 与战后强制发放 Sky Orb。 |
| `35` | 前往 Roft（`Map76`） | [轻量分析](battle33-35-interest.md#battle35-对比-battle34) | [Battle35 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) | Bow Rider 首领清场、BLAZE 4 及五只由区域触发的 Mud Man。 |
| `36` | 棱镜花（`Map53`） | [轻量分析](battle36-38-interest.md#battle36-对比-battle35) | [Battle36 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) · [激光规则（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) | 棱镜花固定射线可误伤双方，击倒 Executioner 可清场。重制版已有有界自编版棱镜激光机制子集（不含非 15 激活、边界输入与原版音画时序，见[特殊机制设计（英文源）](../../../../../remake/docs/domain/special-mechanics-design.md#current-support-and-the-real-gaps)）。 |
| `37` | Red Baron（`Map77`） | [轻量分析](battle36-38-interest.md#battle37-对比-battle36) | [Battle37 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) | Red Baron 二动、首领清场，以及独立的 Lemon 剧情和招募。 |
| `38` | 重返 Grans：Geshp 与 Burst Rocks（`Map66`） | [轻量分析](battle36-38-interest.md#battle38-对比-battle37) | [Battle38 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) · [自爆石（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) | 区域触发的自爆石、条件连爆与 Geshp 的 FREEZE 4。 |
| `39` | 古代神殿进路：Hydra（`Map66`） | [轻量分析](battle39-41-interest.md#battle39-对比-battle38) | [Battle39 开场与控制（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) | 同为 Map66，战场范围收窄。Hydra 是唯一新敌种，自爆石退场。 |
| `40` | Odd Eye（`Map54`） | [轻量分析](battle39-41-interest.md#battle40-对比-battle39) | [Battle40 开场（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) | Odd Eye 有两条行动记录和范围光束。区域场景改地图布局，战斗地形独立读取。 |
| `41` | 古代之塔登顶（`Map56`） | [轻量分析](battle39-41-interest.md#battle41-对比-battle40) | [Battle41 开场与控制（英文源）](../../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) | Reaper 只有一条行动记录。普通敌群增加了 `FREEZE 4`、强化吐息和范围治疗的压力。 |
| `42` | 加拉姆国王（`Map59`） | [轻量分析](battle42-44-00-interest.md#battle42-对比-battle41) | [Battle42 开场（英文源）](../../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) | Galam 有两条行动记录。15 名开场活敌之外另有四个一次性隐藏槽。 |
| `43` | 泽翁（`Map59`） | [轻量分析](battle42-44-00-interest.md#battle43-对比-battle42) | [Battle43 初始化（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-initialization.md) · [护卫激光（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | 共用 Map59 战场范围，Zeon 有 500 HP，两名护卫可用射线打中双方。 |

## 可选与通关后隐藏槽位（`44`、`00`）

| 槽位 | 遭遇与地点 | 现有材料 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- |
| `44` | Fairy Woods 可选限时试炼（`Map24`） | [轻量分析](battle42-44-00-interest.md#battle44-对比-battle19) | [Battle44 Fairy Woods 试炼（英文源）](../../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) | Map23 东出口可进入独立试炼，与 Fairy Cave（`Map32`）分开。开场仅 Ooze 在场，计时快照用于纪录。重制版另行支持不限时可选切片（计时与纪录仍开放）。 |
| `00` | 通关字幕后隐藏战（`Map63`） | [轻量分析](battle42-44-00-interest.md#隐藏战-battle00-对比-battle43) | [Battle00 隐藏战与复位（英文源）](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) | 字幕后隐藏战须清除所有计数敌人，拒绝战斗中断，正常返回后软复位。重制版未实装。 |

## 依据与写作参考

- **源码基线：** 原版 45 槽位事实源自锁定美版 ROM 与 `SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6`（详见各行英文研究所有者与[原版剧情覆盖 · 槽位核查（英文源）](../../../../research/story-content-coverage.md#encounter-omission-check)）。
- **新增 L2 分析。** 写清相对上一战的变化、值得关注的敌人或首领，以及有特点的地形。需要用数字解释威胁时，
  加一小组两档强度对比，并列明原版依据、分析假设和未知项。早期限定样例见[文档路线图（英文源）](../../../documentation-roadmap.md#bounded-battle-design-analysis-pilot)。
