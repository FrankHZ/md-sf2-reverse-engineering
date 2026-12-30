# 简体中文设计文档

从[设计地图](design/zh-CN/design-map.md)按层级阅读。英文是规范源，中文维护 L0–L2 愿景、玩法总览、系统专题与章节总览；L3 机制规则、段级详解、原版研究、源码与 ROM 机制、配置记录、实现和验收均直链主仓英文规范源。参阅[英文文档索引](README.md)和[设计与支撑范围（英文源）](design/documentation-roadmap.md#design-and-support-scope)。

[项目目标（英文）](../README.md#project-goals)以研究原版设计为主。想看一条规则怎样从原版证据走到可玩的重制版，可以从[鲍伊与塔罗斯](design/zh-CN/game-vision.md)读起，沿链接追查规则依据，再核对[重制版实测范围（英文）](../remake/docs/capability-status.md)。

## L0 愿景

[重制愿景](design/zh-CN/game-vision.md)说明核心体验、保真边界、已接受的现代化及待定的产品选择。

## L1 总体玩法

[玩法总览](design/zh-CN/synthesis/gameplay-overview.md)串起探索、准备、战斗、奖励与返回。

## L2 系统设计

| 我想了解 | 中文入口 |
| --- | --- |
| 移动、目标、法术、回合与战斗结果 | [战术战斗循环](design/zh-CN/synthesis/themes/tactical-battle-loop.md) · [核心战斗数值与成长速查](design/zh-CN/synthesis/themes/battle-numbers.md) |
| 敌方 AI 决策流程、区域触发、指令集与难度矩阵 | [战斗 AI 机制拆解](design/zh-CN/synthesis/themes/battle-ai-mechanics.md) |
| 双 RNG 流、暴击/闪避/异常/掉落方差与战前可见信息 | [随机数流与战斗方差机制拆解](design/zh-CN/synthesis/themes/randomness-and-combat-variance.md) |
| 战棋随机性、信息透明与 30 年设计演化（推断分析） | [随机性与信息透明：从「黑盒搏命」到「确定性 / 可预测风险」](design/zh-CN/synthesis/analyses/srpg-randomness-and-transparency.md) |
| 加入、出战、职业、装备、学习及服务 | [成长与经济](design/zh-CN/synthesis/themes/progression-and-economy.md) |
| 交互、地图重入、车辆和返回 | [地图设计原则](design/zh-CN/synthesis/themes/map-design-principles.md) |
| 章节、遭遇与可选条件 | [剧情推进](design/zh-CN/synthesis/themes/story-progression.md#分段阅读故事内容)（含 [Grans](design/zh-CN/synthesis/chapters/grans-opening/chapter-overview.md) · [东部 Parmecia](design/zh-CN/synthesis/chapters/eastern-parmecia/chapter-overview.md) · [南方旅行与 Creed](design/zh-CN/synthesis/chapters/southern-travel-creed/chapter-overview.md) · [北方旅行至首次 Pacalon](design/zh-CN/synthesis/chapters/northern-travel-mitula/chapter-overview.md) · [寻找 Mitula，雨后重返 Pacalon](design/zh-CN/synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md) · [从 Moun 解围到 Nazca 飞船坠毁后离船](design/zh-CN/synthesis/chapters/moun-nazca-grans/chapter-overview.md) · [经 Roft 返回格兰希尔，直至古代神殿前](design/zh-CN/synthesis/chapters/moun-nazca-grans/road-to-granseal.md) · [拔出神力之剑、登塔封印 Zeon，直到重回格兰希尔](design/zh-CN/synthesis/chapters/final-confrontations-ending/chapter-overview.md) · [谁能唤醒 Elis？从议事到隐藏战斗与返回](design/zh-CN/synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md)） |
| 查队员、上阵时机与补招机会 | [招募与随行速查](design/zh-CN/synthesis/chapters/recruitment-and-following.md) |
| 查开路道具、登乘与停靠地点 | [剧情道具与载具速查](design/zh-CN/synthesis/chapters/story-items-and-vehicles.md) |
| 界面焦点、交互、现代化体验与音画双画质 | [界面、交互与现代化体验](design/zh-CN/synthesis/themes/ui-and-modernization.md) · [音画体验与双画质模式](design/zh-CN/synthesis/themes/art-and-audio.md) |
| 引擎分工、内容配置与本地调试入口 | [现代引擎、内容协作与调试支持](design/zh-CN/synthesis/themes/engine-content-and-debug.md) |

## L3 机制与行为

以下 L3 机制合同仅维护英文规范源（旧中文 L3 摘录已按语言政策退役，历史版本保留于 Git）；点击直达主仓英文所有者：

- **探索和选择。** [地图探索（英文源）](design/contracts/world/map-exploration.md)、[输入（英文源）](design/contracts/interface/input-system.md)、[对话（英文源）](design/contracts/interface/dialogue-system.md)。
- **战斗和效果。** [战斗生命周期（英文源）](design/contracts/battle/battle-control-lifecycle.md)、[战场寻路（英文源）](design/contracts/battle/battlefield-navigation.md)、[AI 选择（英文源）](design/contracts/battle/battle-ai-decision.md)、[行动结算（英文源）](design/contracts/battle/battle-action-construction.md)、[物理交战（英文源）](design/contracts/battle/combat-resolution.md)、[法术结算（英文源）](design/contracts/battle/spell-resolution.md)和[效果呈现（英文源）](design/contracts/battle/battle-scene-presentation.md)。
- **军团与经济。** [名册（英文源）](design/contracts/party/party-roster-state.md)、[升级（英文源）](design/contracts/party/level-up.md)、[法术书（英文源）](design/contracts/party/spellbook-state.md)、[转职](design/zh-CN/design-map.md#装备与转职)和 [Caravan 与特卖（英文源）](design/contracts/party/caravan-and-deals-state.md)。
- **服务与继续。** [服务（英文源）](design/contracts/party/service-interactions.md)、[存档和继续（英文源）](design/contracts/system/save-system.md)和[有限音乐等待（英文源）](design/contracts/interface/music-wait-service.md)。

[Battle01、Taros 与棋盘](design/zh-CN/synthesis/analyses/battle-design-analysis-pilot.md)讨论条件成立时如何准备和应对。[Battle02 首次接敌](design/zh-CN/synthesis/analyses/battle02-first-contact.md)对照 Jaha 的地形选择及 Sarah 的治疗窗口。

## 证据和同步

**已确认**以所引静态规则或观察范围为限。**推断**用于读出规则间联系，未确立的问题为**未知**。重制决定以其设计所有者为准。

[英文规范源与验证入口](README.md) · [术语表](design/glossary.md) · [L0–L2 翻译审阅与漂移记录](../manifests/zh-translation-index.json) · [维护协议（英文源）](design/documentation-roadmap.md#bounded-translation-repair-agreement)
