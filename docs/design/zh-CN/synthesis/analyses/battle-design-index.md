# L2 · 逐场战斗策划分析索引（原版 45 个战斗槽位）

[English](../../../synthesis/analyses/battle-design-index.md) ·
[重制设计地图](../../design-map.md) ·
[战术战斗循环](../themes/tactical-battle-loop.md) ·
[核心战斗数值与成长速查](../themes/battle-numbers.md)

本索引追踪 [`#2467`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467) 下原版全部 **45 个战斗槽位**（`00`–`44`）的 L2 战术策划分析进度。每篇分析围绕玩家面对的核心战术问题展开：地形、布阵、敌方职责与激活条件如何形成压力，在明确合法假设下有哪些合理应对与代价；始终把**原版事实（已确认）**、**策划解读（推断）**、**重制现状**与**未知**边界分开，不虚构自然等级、必然 AI 路线、最优解或原作者意图。

## 分母口径与边界

- **以原版 45 个战斗槽位（`00`–`44`）为准，不与 43 份地形或 48 条过场表混算：** 据[战斗定义合同（英文源）](../../../contracts/battle/battle-encounter-definition.md#forty-five-slot-encounter-backbone)与[路由与地形清单（英文源）](../../../../research/battle/battle-routing-data.md)**已确认静态**，原版共有 **45** 个战斗编队/地图/地形槽位（`BattleSpriteset00`–`BattleSpriteset44`），底层复用 **43** 份独立压缩地形（`Battle04` 复用 `Battle03` 地形，`Battle32` 复用 `Battle27` 地形），而战前/战后过场路由另占独立的 **48** 槽位表。
- **静态研究 ≠ 逐场策划分析 ≠ 重制可玩进度：** 45 个槽位均已有英文静态研究文档，[剧情推进](../themes/story-progression.md)与四篇章节总览也按剧情串起战役流程，但都不能替代逐场战术分析；分析原版遭遇也不等于宣称重制已实装（当前本地私密可玩前沿为 **`Battle01`–`Battle26`** 至首次旱灾状态 Pacalon，详见[重制能力状态（英文源）](../../../../../remake/docs/capability-status.md)）。
- **语言分工：** L2 逐场战术分析维护完整英/中双语；L3 规则合同、数据表与原版研究直链英文规范源。

## 当前进度总览

| 分析状态 | 数量 | 对应槽位 | 口径说明 |
| --- | ---: | --- | --- |
| **已有样例** | 4 | `01`、`02`、`18`、`22` | `#1402` 定性样例（`01`/`18`/`22`）与 `#1725` 限定条件首次接敌算例（`02`）；直接复用并保留原有限制（`01`–`07` 另有 `#1718` [渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)）。 |
| **待复核** | 2 | `03`、`04` | `#2474`（`#2467` 第一批）新增完整双语 L2 分析，待 main-gate 独立验收。 |
| **已接受** | 0 | — | 供 `#2467` 后续批次通过独立验收后记入。 |
| **待分析** | 20 | `05`–`07`、`08`–`17`、`19`–`21`、`23`–`26` | 现行排期：第一优先补齐渡海前剩余 `05`–`07`，第二优先按章节推进当前可玩的 `08`–`26`（扣除已有样例 `18`/`22`）。 |
| **明确延期（后续排期）** | 19 | `27`–`43`、`44`、`00` | 超出当前可玩 Pacalon 前沿的后期战役（`27`–`43`）及可选/隐藏特殊战（`44`、`00`）；本轮不派发。 |
| **合计** | **45** | `00`–`44` | 与原版 45 个战斗槽位完全一致。 |

## 第一优先：渡海前 Grans 篇（`01`–`07`）

以下 7 场均已在本地私密重制中可玩，并覆盖于 `#1718` [渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)。

| 槽位 | 遭遇与地点 | 当前状态 | L2 策划分析 / 审计 | 原版研究来源（英文源） | 剩余边界 |
| --- | --- | --- | --- | --- | --- |
| `01` | 古代之塔（`Map57`） | 已有样例 | [三场分析样例](battle-design-analysis-pilot.md#battle01让小队彼此照应) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle01 布阵研究（英文源）](../../../../research/chapters/grans-opening/battle01-placement.md) | `#1402` 定性样例；任意自然队伍状态下的精确回合与路线余量仍为**未知**。 |
| `02` | 通往耶尔村（`Map66`） | 已有样例 | [Battle02 首次接敌](battle02-first-contact.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle02 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md) | `#1725` 限定条件巨鼠 131 / 贾哈 / 莎拉算例；自然 AI 路径与整场策略仍为**未知**。 |
| `03` | 通往哈维尔小屋（`Map66`） | 待复核（`#2474`） | [Battle03：首个飞行威胁](battle03-first-flier.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle03 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) | 首次普通难度分析；自然养成、重复战飞行升级越界扫描结果与精确 AI 路径仍为**未知**。 |
| `04` | 加拉姆伏击战（`Map66`，复用 `03` 地形） | 待复核（`#2474`） | [Battle04：加拉姆伏击战](battle04-galam-ambush.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle04 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) | 与 `03` 同地形反置开局、卡辛入队、距离 2 弓手与胜/败双线入狱；自然属性与 AI 路径仍为**未知**。 |
| `05` | 加拉姆城堡（`Map16`） | 待分析 | [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle05 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) | 下一批第一优先（`05`–`07`）；骑士清场条件 vs 双法师 `BLAZE 1` 压力待补 L2 分析。 |
| `06` | 南返格兰希尔（`Map66`） | 待分析 | [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle06 开场与控制（英文源）](../../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) | 下一批第一优先（`05`–`07`）；斯莱德入队后，暗黑牧师 `HEAL 1` 与集火取舍待补 L2 分析。 |
| `07` | 古代之塔：Dark Smokes（`Map58`） | 待分析 | [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle07 开场与控制（英文源）](../../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) | 下一批第一优先（`05`–`07`）；可选 Kiwi 与双二动 Dark Smokes + `DISPEL 1` 压力待补 L2 分析。 |

## 第二优先：当前可玩的 Parmecia、Creed 与北方篇（`08`–`26`）

当前本地私密重制已可玩至 `Battle26` 与首次旱灾状态 Pacalon（见[战役特性追踪（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)）。

| 槽位 | 遭遇与地点 | 当前状态 | L2 策划分析 / 审计 | 原版研究来源（英文源） | 剩余边界 |
| --- | --- | --- | --- | --- | --- |
| `08` | North Cliff 工人救援（`Map72`） | 待分析 | — | [Battle08 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) | 静态研究已接受；待第二优先批次展开 L2 分析。 |
| `09` | 前往 Ribble（`Map69`） | 待分析 | — | [Battle09 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) | 静态研究已接受（AI 控制彼得）；待补 L2 分析。 |
| `10` | Ribble 以东（`Map70`） | 待分析 | — | [Battle10 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) | 静态研究已接受（可选 May、Power Ring 掉落）；待补 L2 分析。 |
| `11` | Dark Caves（`Map48`） | 待分析 | — | [Battle11 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) | 静态研究已接受；待补 L2 分析。 |
| `12` | Mount Volcano（`Map52`） | 待分析 | — | [Battle12 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) | 静态研究已接受（双区域激活、首领清场）；待补 L2 分析。 |
| `13` | Polca 村庄保卫战（`Map13`） | 待分析 | — | [Battle13 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) | 静态研究已接受（Gerhalt 入队、手控彼得、败北回 Bedoe）；待补 L2 分析。 |
| `14` | 东南沙漠（`Map70`） | 待分析 | — | [Battle14 沙漠战研究（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) | 静态研究已接受（含随机升级规则）；待补 L2 分析。 |
| `15` | Ancient Hall / 南神殿（`Map50`） | 待分析 | — | [Battle15 神殿战研究（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md) | 静态研究已接受（隐藏 Golem 陷阱宝箱、Wooden Panel 路线）；待补 L2 分析。 |
| `16` | 南 Parmecia 河道 Kraken（`Map49`） | 待分析 | — | [Battle16 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) | 静态研究已接受（SWARM 触手、头部二动）；待补 L2 分析。 |
| `17` | Hassan 至塔罗斯神殿之路（`Map69`） | 待分析 | — | [Battle17 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md) | 静态研究已接受；待补 L2 分析。 |
| `18` | 塔罗斯神殿（`Map12`） | 已有样例 | [三场分析样例](battle-design-analysis-pilot.md#taros保护能对首领造成伤害的角色) | [Battle18 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) | `#1402` 定性样例（鲍伊装备阿喀琉斯之剑门槛 + 塔罗斯 `BOLT 2`）；具体通行与数值余量仍为**未知**。 |
| `19` | Elven Village 外（`Map68`） | 待分析 | — | [Battle19 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) | 静态研究已接受（与进村相互独立）；待补 L2 分析。 |
| `20` | Harpy Pond（`Map51`） | 待分析 | — | [Battle20 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) | 静态研究已接受（SWARM 阈值、中立埃尔里克）；待补 L2 分析。 |
| `21` | Devil's Tail（`Map67`） | 待分析 | — | [Battle21 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) | 静态研究已接受；待补 L2 分析。 |
| `22` | Desktop Kingdom：棋盘战（`Map22`） | 已有样例 | [三场分析样例](battle-design-analysis-pilot.md#棋盘决定何时扩大交战) | [Battle22 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) | `#1402` 定性样例（槽位 128–138 的 SWARM 计数与首领清场）；精确通行与目标顺序仍为**未知**。 |
| `23` | Willard Burrow（`Map27`） | 待分析 | — | [Battle23 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) | 静态研究已接受（`AQUA 2`、Willard 二动）；待补 L2 分析。 |
| `24` | 北 Parmecia 道路（`Map72`） | 待分析 | — | [Battle24 初始化与控制（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) | 静态研究已接受（全灭胜利、`AURA 1`/法系敌军）；待补 L2 分析。 |
| `25` | North Cave（`Map48`） | 待分析 | — | [Battle25 初始化与控制（英文源）](../../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) | 静态研究已接受（全灭胜利、战后 `Fairy Tear` 宝箱）；待补 L2 分析。 |
| `26` | Geshp 伏击与营救 Higins（`Map72`） | 待分析 | — | [Battle26 编队（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) · [首次分发（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md) | 静态研究已接受（0 HP 中立 Higins、Lizardman 首领清场、`Black Ring` 掉落）；待补 L2 分析。 |

## 明确延期：后期战役（`27`–`43`）

以下各场均有原版静态研究文档，但**重制版当前可玩前沿止于 `Battle27` 之前**。后期场次的 L2 战术分析留待后续排期，不因存在静态研究而宣称重制已实装。

| 槽位 | 遭遇与地点 | 当前状态 | 原版研究来源（英文源） | 剩余边界 |
| --- | --- | --- | --- | --- |
| `27` | Pacalon 以北（`Map74`） | 明确延期 | [Battle27 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `28` | Pangoat Valley Bridge（`Map47`） | 明确延期 | [Battle28 桥梁战研究（英文源）](../../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `29` | Mitula 神殿外部（`Map0`） | 明确延期 | [Battle29 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `30` | Mitula 神殿内部：Zalbard（`Map1`） | 明确延期 | [Battle30 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `31` | 雨后 Pacalon 城镇（`Map2`） | 明确延期 | [Battle31 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `32` | 通往 Moun：贾罗叛离（`Map74`，复用 `27` 地形） | 明确延期 | [Battle32 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) | 超出当前可玩前沿；私密战役叛离机制未实装；L2 分析留待后续排期。 |
| `33` | Moun 城门：Frayja（`Map31`） | 明确延期 | [Battle33 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `34` | Nazca 飞船入口：Cameela（`Map55`） | 明确延期 | [Battle34 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `35` | 前往 Roft（`Map76`） | 明确延期 | [Battle35 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `36` | 棱镜花（`Map53`） | 明确延期 | [Battle36 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) · [激光规则（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) | 超出当前可玩前沿；私密战役棱镜激光未实装；L2 分析留待后续排期。 |
| `37` | Red Baron（`Map77`） | 明确延期 | [Battle37 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `38` | 重返 Grans：Geshp 与 Burst Rocks（`Map66`） | 明确延期 | [Battle38 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) · [自爆石（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `39` | 古代神殿进路：Hydra（`Map66`） | 明确延期 | [Battle39 开场与控制（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `40` | Odd Eye（`Map54`） | 明确延期 | [Battle40 开场（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `41` | 古代之塔登顶（`Map56`） | 明确延期 | [Battle41 开场与控制（英文源）](../../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `42` | 加拉姆国王（`Map59`） | 明确延期 | [Battle42 开场（英文源）](../../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |
| `43` | 泽翁（`Map59`） | 明确延期 | [Battle43 初始化（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-initialization.md) · [护卫激光（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | 超出当前可玩前沿；L2 分析留待后续排期。 |

## 明确延期：特殊与隐藏槽位（`44`、`00`）

| 槽位 | 遭遇与地点 | 当前状态 | 原版研究来源（英文源） | 剩余边界 |
| --- | --- | --- | --- | --- |
| `44` | Fairy Woods 可选限时试炼（`Map24`） | 明确延期 | [Battle44 Fairy Woods 试炼（英文源）](../../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) | 主线 `01`–`43` 之外的可选限时试炼（区别于 Fairy Cave `Map32`）；重制版已有独立的不限时私密候选边界（计时/纪录归 `#2471`）；L2 分析留待后续排期。 |
| `00` | 通关字幕后隐藏战（`Map63`） | 明确延期 | [Battle00 隐藏战与复位（英文源）](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) | 通关后由 EndGame 进入，拒绝战斗中断并软复位返回；私密重制未实装；L2 分析留待后续排期。 |

## 依据与维护说明

- **源码基线：** 原版 45 槽位事实源自锁定美版 ROM 与 `SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6`（详见各行英文研究所有者与[原版剧情覆盖 · 槽位核查（英文源）](../../../../research/story-content-coverage.md#encounter-omission-check)）。
- **写作与更新口径：** 遵循[文档路线图（英文源）](../../../documentation-roadmap.md#bounded-battle-design-analysis-pilot)与 [`#2467`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467)。仅在对应批次合入时更新受影响槽位状态，不提前为未派发场次展开分析，也不虚构难度分、最优解或自然等级。
