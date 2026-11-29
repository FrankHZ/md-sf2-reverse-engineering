# L2 · 逐场战斗策划分析索引（原版 45 个战斗槽位）

[English](../../../synthesis/analyses/battle-design-index.md) ·
[重制设计地图](../../design-map.md) ·
[战术战斗循环](../themes/tactical-battle-loop.md) ·
[核心战斗数值与成长速查](../themes/battle-numbers.md)

本页作为持久覆盖地图，索引《光明力量 II》美版原版全部 **45 个战斗槽位**（`00`–`44`）现有的 L2 战术策划分析、限定样例与英文 L3 研究来源。排期、批次优先级与评审状态归 [`#2467`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467) 追踪，不写入本索引。

## 分母口径与覆盖边界

- **以原版 45 个战斗槽位（`00`–`44`）为准，区别于 43 份地形与 48 条过场表：** **已确认**（见[战斗定义合同（英文源）](../../../contracts/battle/battle-encounter-definition.md#forty-five-slot-encounter-backbone)、[路由与地形清单（英文源）](../../../../research/battle/battle-routing-data.md)）——原版共有 **45** 个战斗槽位（`00`–`44`），底层复用 **43** 份独立地形（`Battle04` 复用 `Battle03` 地形，`Battle32` 复用 `Battle27` 地形），而战前/战后过场路由另占独立的 **48** 条表项。
- **静态研究 ≠ L2 战术分析 ≠ 重制可玩进度：** 全部 45 个槽位均已有英文静态研究文档，各章节总览也按剧情串起战役流程，但都不能替代逐场战术策划分析。同样，分析原版遭遇也不等于宣称重制已实装——当前本地私密重制主线可玩前沿为 **`Battle01`–`Battle26`** 至首次旱灾状态 Pacalon，并另含不限时的 `Battle44` 可选切片（详见[重制能力状态（英文源）](../../../../../remake/docs/capability-status.md)）。
- **语言分工：** L2 逐场战术分析维护完整英/中双语；L3 规则合同、数据表与原版研究直链英文规范源。

## 当前覆盖总览

| 现有设计材料 | 数量 | 对应槽位 | 当前覆盖内容 |
| --- | ---: | --- | --- |
| **独立 L2 分析** | 2 | `03`、`04` | 完整双语 L2 遭遇分析（核心战术问题、压力结构、关键算例与有条件应对）。 |
| **限定样例 / 算例** | 4 | `01`、`02`、`18`、`22` | 定性样例（`01`、`18`、`22`）或限定条件首次接敌算例（`02`），均带明确范围边界（`01`–`07` 另有[渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)）。 |
| **仅原版研究** | 39 | `00`、`05`–`17`、`19`–`21`、`23`–`44` | 已有英文原版静态研究，尚无独立 L2 战术策划分析。 |
| **合计** | **45** | `00`–`44` | 与原版 45 个战斗槽位完全一致。 |

## Grans 开篇（`01`–`07`）

以下 7 场均已在当前本地私密重制中可玩，并覆盖于[渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)。

| 槽位 | 遭遇与地点 | 现有材料 | L2 分析 / 覆盖 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- | --- |
| `01` | 古代之塔（`Map57`） | 限定样例 | [三场分析样例](battle-design-analysis-pilot.md#battle01让小队彼此照应) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle01 布阵研究（英文源）](../../../../research/chapters/grans-opening/battle01-placement.md) | 定性样例；任意自然队伍状态下的精确回合与路线余量仍为**未知**。 |
| `02` | 通往耶尔村（`Map66`） | 限定算例 | [Battle02 首次接敌](battle02-first-contact.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle02 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md) | 限定条件巨鼠/贾哈/莎拉首次接敌算例；整场策略与自然 AI 路径仍为**未知**。 |
| `03` | 通往哈维尔小屋（`Map66`） | 独立 L2 分析 | [Battle03：首个飞行威胁](battle03-first-flier.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle03 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) | 普通难度首次遇敌分析；自然养成、重复战替换与精确 AI 路径仍为**未知**。 |
| `04` | 加拉姆伏击战（`Map66`，复用 `03` 地形） | 独立 L2 分析 | [Battle04：加拉姆伏击战](battle04-galam-ambush.md) · [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle04 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) | 反置复用 `03` 地形、卡辛入队、距离 2 弓手与胜/败双线入狱；自然属性与 AI 路径仍为**未知**。 |
| `05` | 加拉姆城堡（`Map16`） | 仅原版研究 | [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle05 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) | 仅有原版静态配置与覆盖审计，尚无独立 L2 战术分析。 |
| `06` | 南返格兰希尔（`Map66`） | 仅原版研究 | [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle06 开场与控制（英文源）](../../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) | 仅有原版静态配置与覆盖审计，尚无独立 L2 战术分析。 |
| `07` | 古代之塔：Dark Smokes（`Map58`） | 仅原版研究 | [覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) | [Battle07 开场与控制（英文源）](../../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) | 仅有原版静态配置与覆盖审计，尚无独立 L2 战术分析。 |

## Parmecia、Creed 与北方至首次 Pacalon（`08`–`26`）

当前本地私密重制主线已可玩至 `Battle26` 与首次旱灾状态 Pacalon（见[战役特性追踪（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)）。

| 槽位 | 遭遇与地点 | 现有材料 | L2 分析 / 覆盖 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- | --- |
| `08` | 北崖营救战（`Map72`） | 仅原版研究 | — | [Battle08 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) | 仅有原版静态研究，尚无独立 L2 战术分析。 |
| `09` | 通往 Ribble（`Map69`） | 仅原版研究 | — | [Battle09 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) | 仅有原版静态研究（AI 控制彼得），尚无独立 L2 分析。 |
| `10` | Ribble 以东（`Map70`） | 仅原版研究 | — | [Battle10 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) | 仅有原版静态研究（可选 May、力量戒指掉落），尚无独立 L2 分析。 |
| `11` | 黑暗洞窟（`Map48`） | 仅原版研究 | — | [Battle11 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) | 仅有原版静态研究，尚无独立 L2 战术分析。 |
| `12` | 火山地带（`Map52`） | 仅原版研究 | — | [Battle12 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) | 仅有原版静态研究（双区触发、首领清场），尚无独立 L2 分析。 |
| `13` | Polca 村保卫战（`Map13`） | 仅原版研究 | — | [Battle13 初始化与控制（英文源）](../../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) | 仅有原版静态研究（格哈特入队、手动彼得、败北返 Bedoe），尚无独立 L2 分析。 |
| `14` | 东南沙漠（`Map70`） | 仅原版研究 | — | [Battle14 沙漠遭遇（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) | 仅有原版静态研究（随机升级规则），尚无独立 L2 分析。 |
| `15` | 古代神殿 / 南方神祠（`Map50`） | 仅原版研究 | — | [Battle15 神殿进路（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md) | 仅有原版静态研究（隐藏石像鬼宝箱、木板路线），尚无独立 L2 分析。 |
| `16` | 南 Parmecia 河道：Kraken（`Map49`） | 仅原版研究 | — | [Battle16 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) | 仅有原版静态研究（触手波次、本体二动），尚无独立 L2 分析。 |
| `17` | Hassan 前往 Taros 道路（`Map69`） | 仅原版研究 | — | [Battle17 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md) | 仅有原版静态研究，尚无独立 L2 战术分析。 |
| `18` | Taros 神殿（`Map12`） | 限定样例 | [三场分析样例](battle-design-analysis-pilot.md#taros保护能对首领造成伤害的角色) | [Battle18 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) | 定性样例（鲍伊装备阿喀琉斯之剑门槛与 `BOLT 2`）；地形通行与量化余量仍为**未知**。 |
| `19` | 精灵村外（`Map68`） | 仅原版研究 | — | [Battle19 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) | 仅有原版静态研究（独立于进村），尚无独立 L2 分析。 |
| `20` | 鹰身女妖之池（`Map51`） | 仅原版研究 | — | [Battle20 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) | 仅有原版静态研究（增援阈值、中立 Elric），尚无独立 L2 分析。 |
| `21` | 恶魔之尾（`Map67`） | 仅原版研究 | — | [Battle21 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) | 仅有原版静态研究，尚无独立 L2 战术分析。 |
| `22` | 桌面王国：棋盘战（`Map22`） | 限定样例 | [三场分析样例](battle-design-analysis-pilot.md#棋盘决定何时扩大交战) | [Battle22 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) | 定性样例（棋子计数激活阈值与国王首领清场）；精确地形与接敌顺序仍为**未知**。 |
| `23` | Willard 巢穴（`Map27`） | 仅原版研究 | — | [Battle23 初始化与控制（英文源）](../../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) | 仅有原版静态研究（`AQUA 2`、Willard 二动），尚无独立 L2 分析。 |
| `24` | 北 Parmecia 道路（`Map72`） | 仅原版研究 | — | [Battle24 初始化与控制（英文源）](../../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) | 仅有原版静态研究（全歼条件、`AURA 1` 与施法者），尚无独立 L2 分析。 |
| `25` | 北方洞窟（`Map48`） | 仅原版研究 | — | [Battle25 初始化与控制（英文源）](../../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) | 仅有原版静态研究（全歼条件、战后 `Fairy Tear` 宝箱），尚无独立 L2 分析。 |
| `26` | Geshp 伏击 / 营救 Higins（`Map72`） | 仅原版研究 | — | [Battle26 编队（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) · [派发（英文源）](../../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md) | 仅有原版静态研究（0 HP 中立 Higins、蜥蜴人首领清场、`Black Ring` 掉落），尚无独立 L2 分析。 |

## 首次 Pacalon 之后的后期战役（`27`–`43`）

以下各槽位均已有英文原版静态研究，但**重制版主线可玩前沿目前止于 `Battle27` 之前**，且均尚无独立 L2 战术分析。

| 槽位 | 遭遇与地点 | 现有材料 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- |
| `27` | Pacalon 以北（`Map74`） | 仅原版研究 | [Battle27 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `28` | Pangoat 山谷大桥（`Map47`） | 仅原版研究 | [Battle28 大桥战（英文源）](../../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `29` | Mitula 神殿外部（`Map0`） | 仅原版研究 | [Battle29 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `30` | Mitula 神殿内部：Zalbard（`Map1`） | 仅原版研究 | [Battle30 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `31` | 雨后 Pacalon 城镇（`Map2`） | 仅原版研究 | [Battle31 开场（英文源）](../../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `32` | 通往 Moun：贾罗叛离（`Map74`，复用 `27` 地形） | 仅原版研究 | [Battle32 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) | 私密/战役 Battle32 尚未接入（超出当前重制主线可玩前沿），但已存在有限自编版贾罗阵营转换/入队机制子集（见[特殊机制设计（英文源）](../../../../../remake/docs/domain/special-mechanics-design.md#current-support-and-the-real-gaps)）；尚无 L2 分析。 |
| `33` | Moun 城门：Frayja（`Map31`） | 仅原版研究 | [Battle33 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `34` | Nazca 飞船入口：Cameela（`Map55`） | 仅原版研究 | [Battle34 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `35` | 前往 Roft（`Map76`） | 仅原版研究 | [Battle35 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `36` | 棱镜花（`Map53`） | 仅原版研究 | [Battle36 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) · [激光规则（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) | 私密/战役 Battle36 尚未接入（超出当前重制主线可玩前沿），但已存在有界自编版棱镜激光机制子集（不含非 15 激活、边界输入与原版音画时序，见[特殊机制设计（英文源）](../../../../../remake/docs/domain/special-mechanics-design.md#current-support-and-the-real-gaps)）；尚无 L2 分析。 |
| `37` | Red Baron（`Map77`） | 仅原版研究 | [Battle37 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `38` | 重返 Grans：Geshp 与 Burst Rocks（`Map66`） | 仅原版研究 | [Battle38 开场（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) · [自爆石（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `39` | 古代神殿进路：Hydra（`Map66`） | 仅原版研究 | [Battle39 开场与控制（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `40` | Odd Eye（`Map54`） | 仅原版研究 | [Battle40 开场（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `41` | 古代之塔登顶（`Map56`） | 仅原版研究 | [Battle41 开场与控制（英文源）](../../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `42` | 加拉姆国王（`Map59`） | 仅原版研究 | [Battle42 开场（英文源）](../../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |
| `43` | 泽翁（`Map59`） | 仅原版研究 | [Battle43 初始化（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-initialization.md) · [护卫激光（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | 超出当前重制主线可玩前沿；尚无 L2 分析。 |

## 可选与通关后隐藏槽位（`44`、`00`）

| 槽位 | 遭遇与地点 | 现有材料 | 原版研究来源（英文源） | 事实覆盖边界 |
| --- | --- | --- | --- | --- |
| `44` | Fairy Woods 可选限时试炼（`Map24`） | 仅原版研究 | [Battle44 Fairy Woods 试炼（英文源）](../../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) | 主线 `01`–`43` 之外的可选限时试炼（区别于 Fairy Cave `Map32`）；重制版另行支持不限时可选切片（计时与纪录仍开放）；尚无 L2 分析。 |
| `00` | 通关字幕后隐藏战（`Map63`） | 仅原版研究 | [Battle00 隐藏战与复位（英文源）](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) | 通关后隐藏战，拒绝战斗中断并软复位返回；重制版未实装；尚无 L2 分析。 |

## 依据与写作参考

- **源码基线：** 原版 45 槽位事实源自锁定美版 ROM 与 `SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6`（详见各行英文研究所有者与[原版剧情覆盖 · 槽位核查（英文源）](../../../../research/story-content-coverage.md#encounter-omission-check)）。
- **写作规范：** 遵循[文档路线图（英文源）](../../../documentation-roadmap.md#bounded-battle-design-analysis-pilot)。分析严格区分原版已确认事实、推断的玩家取舍、重制现状与未解未知，不宣称原作者意图、最优路线或难度评分。
