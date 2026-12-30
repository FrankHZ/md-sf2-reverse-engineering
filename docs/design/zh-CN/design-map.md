# 重制设计地图

**贾哈上前就能砍到巨鼠，该不该等莎拉？** 要是担心她赶不到，先查两人各能走到哪一格。
要是担心她赶到了也来不及治疗，就得看贾哈站在那里能挨几口。带着同一个问题，沿下面的例子就能从战术选择查到具体判定。

## 系统地图

| 想做的决定 | 从哪里读起 | 换一个条件再看 |
| --- | --- | --- |
| 贾哈该往哪儿走？ | [战术战斗循环](synthesis/themes/tactical-battle-loop.md)讲怎样给莎拉留出接应的位置。 | [Battle02 的两条路](synthesis/analyses/battle02-first-contact.md)都能接应。假如贾哈有一斧落空，治疗前又挨了两次普通攻击，平原和道路就有了生死之别。用[战斗数值](synthesis/themes/battle-numbers.md)核算伤害和出手顺序。 |
| 敌人为何原地待机、死守阵型或在高难下疯狂集火？ | [战斗 AI 机制拆解](synthesis/themes/battle-ai-mechanics.md)全量拆解 45 场战斗的触发多边形、`SWARM` 涌入、16 套 AI 指令集与 4×4 难度脚本矩阵。 | 沿 68000 决策闸门顺序、估伤打分、双随机流与源码级怪癖直查 [AI 决策合同（英文源）](../contracts/battle/battle-ai-decision.md)。 |
| 为什么稳赢的一击仍会落空、暴击或连击，战前又看不到预测伤害？ | [随机数流与战斗方差机制拆解](synthesis/themes/randomness-and-combat-variance.md)完整拆解双 68000 随机流、全部战斗/掉落/成长概率表，以及 1993 年战前 UI 的信息可见边界（含地形 `0% / 15% / 30%` 虚标偏差）。 | 配合[随机性与信息透明演化分析](synthesis/analyses/srpg-randomness-and-transparency.md)，追踪现代战棋如何从黑盒搏命演进到战前预测面板、双掷曲线与确定性意图展示。 |
| 莎拉来不及，贾哈能自救吗？ | [玩法总览](synthesis/gameplay-overview.md)从出发前把药草交给谁，讲到战后回城该补什么。 | 如果药草占了最后一格，还接得住敌人的掉落吗？[成长与经济](synthesis/themes/progression-and-economy.md)讲斯莱德背包装满时该让谁补刀。 |
| 何时值得让全队掩护鲍伊直取首领？ | [重制愿景](game-vision.md)从阿喀琉斯之剑讲起。罗德第一次提出同行时，军团里有人带着剑就行。用普通攻击伤到塔罗斯，得由鲍伊亲自装备。 | 对读[神殿和精灵村外的两战](synthesis/analyses/battle18-20-interest.md)。换成村外的首领，队友也能补上最后一击。再从[逐场战例索引](synthesis/analyses/battle-design-index.md)找出哪些仗打倒首领也不能收兵。 |

**想知道这一步还能不能改？** 莎拉选中了贾哈，先从[界面与交互](synthesis/themes/ui-and-modernization.md)看退回哪一步还能省下 MP。
确认施法以后，省去特写还能凭什么辨认结果？读[音画体验](synthesis/themes/art-and-audio.md)。
如果改了武器却看不出伤害变化，[引擎、内容与调试](synthesis/themes/engine-content-and-debug.md)用一把练习用剑演示怎样查明加成是否生效。

## 返程后，下一步还得做什么？

在 Polca 跟市长谈了三次就离开，回来得从头谈。要是留下来谈完第四次，以后出镇就有木筏可找。
[地图设计原则](synthesis/themes/map-design-principles.md)解释这次离开会丢掉什么进度。
要找回此行的目的，从[剧情推进](synthesis/themes/story-progression.md)选一段读。
想回头找漏掉的同伴？先查[招募与随行](synthesis/chapters/recruitment-and-following.md)，看看还来不来得及。

道具到手，路还没开？查[剧情道具与载具](synthesis/chapters/story-items-and-vehicles.md)，看去哪里用，用完还剩什么。

| 走到哪里 | 接着查什么 |
| --- | --- |
| [Grans 开篇](synthesis/chapters/grans-opening/chapter-overview.md) | 进了加拉姆地牢，怎么逃回格兰希尔？ |
| [东部 Parmecia](synthesis/chapters/eastern-parmecia/chapter-overview.md) | 为什么要回 Polca 找市长？ |
| [南方旅行与 Creed](synthesis/chapters/southern-travel-creed/chapter-overview.md) | 到了 Hassan，为什么又要绕回 Ribble 取剑？ |
| [北方旅行至首次 Pacalon](synthesis/chapters/northern-travel-mitula/chapter-overview.md) | 重回北崖，开路还缺什么？ |
| [寻找 Mitula，雨后重返 Pacalon](synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md) | 雨已经下了，为什么还要去找 Frayja？ |
| [Moun 与 Nazca 的飞船](synthesis/chapters/moun-nazca-grans/chapter-overview.md) | 拿着天空宝珠，为什么还开不动飞船？ |
| [重返格兰希尔](synthesis/chapters/moun-nazca-grans/road-to-granseal.md) | 怎样突破 Geshp 的拦截，路上还有谁能补招？ |
| [神力之剑与古塔](synthesis/chapters/final-confrontations-ending/chapter-overview.md) | 打倒 Hydra，塔门为什么还关着？击败 Zeon，Elis 为什么还在沉睡？ |
| [封印后的格兰希尔](synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md) | 宫廷选定了鲍伊，到了 Elis 床边还能走开吗？隐藏战斗结束后能留下什么？ |

## 典型规则链路示例

要复核贾哈接近巨鼠的两条路，先按[战场移动](../contracts/battle/battlefield-navigation.md)找合法落脚格，
再按[物理伤害](../contracts/battle/combat-resolution.md)算地形影响。[原版 Battle02 研究](../../research/chapters/grans-opening/battle02-initialization-and-first-control.md)给出开局条件，巨鼠实际走哪条路仍是**未知**。

### 装备与转职

斯莱德转成忍者，背包里的武器还加攻击吗？从[携带与装备](synthesis/themes/progression-and-economy.md#携带与装备是两回事)看转职卸下了什么，
再查[属性刷新](../contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh)和[重制版教堂转职](../../../remake/docs/application/church-promotion-design.md)。
要判断[是否值得护送鲍伊](synthesis/analyses/battle-design-analysis-pilot.md)，可直接核对[原版对鲍伊所装备武器的检查](../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md#bowies-equipped-achilles-gate-and-its-lifetime)。

### 状态法术

重施强化或迟缓失败，下一击用哪个防御值？[法术结算](../contracts/battle/spell-resolution.md)区分计数变化和属性刷新。
[重制版支援法术](../../../remake/docs/domain/support-spell-status-design.md)记录了从战斗存档继续时如何保留这项差别。原版在属性刷新前读档的表现仍是**未知**。

### 探索服务与存读档

出镇再回来、撤离回城、关机后继续，各要查什么？先看[返回与持久性](synthesis/themes/map-design-principles.md#返回与持久性)，
再查[教堂记录](../contracts/party/service-interactions.md#church-save-runtime-seam)和[原版读档](../contracts/system/save-system.md)。
重制版分别说明[场地存档能恢复到哪里](../../../remake/docs/application/opening-session-lifecycle.md#eligibility-and-restoration-recipes)和[中断战斗后怎样继续](../../../remake/docs/application/battle-save-and-continue.md)。

## 依据与边界

[愿景、玩法总览与专题战例（L0–L2）](../../README.zh-CN.md)有中英两版。[L3 规则](../../README.zh-CN.md#l3-机制与行为)、章节详解、[原版研究](../../research/story-content-coverage.md)和实现文档用英文。
[已确认、推断与未知](../documentation-roadmap.md#three-layer-boundary)分别标明证据支持的事实、据此作出的解释和待核实的问题。
要判断重制版实际能玩到哪里，请查[各段的起点和验证结果](../../../remake/docs/capability-status.md#campaign-feature-trace)。

[English Design Map](../design-map.md) · [英文文档索引](../../README.md)
