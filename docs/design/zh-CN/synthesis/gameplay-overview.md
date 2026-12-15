# L1 · 玩法总览与系统边界

为什么要让贾哈（Jaha）随身带一份药草（Medical Herb）？万一莎拉（Sarah）来不及赶到，他就能自己疗伤。可他要是用掉这次行动，谁来打倒眼前的敌人？在镇里分配补给时就得考虑这个问题。等你回来，头一件事也许是补买药草，也许是先去一趟教堂。

## 探索和准备

面向居民可以交谈，面向宝箱可以搜索。鲍伊（Bowie）的四个携带栏满了，找到的物品还可以交给其他能接收的队员。如果全队都装满了，宝箱会合上，腾出空位后可以再来。到商店买补给既要花金币，也得留出携带栏。哪些服务可用，要看所在地点以及剧情进展。[地图设计原则](themes/map-design-principles.md) · [成长与经济](themes/progression-and-economy.md)

有人装得下药草，还得看他能不能上场。跟在鲍伊身后的人可能只是同行一程，正式加入军团的队员也可能还在后备。让出战的贾哈带着药草，短斧（Short Axe）照样装备在身。等到交手，他就能看情况决定，这次是给自己疗伤，还是再砍一斧。[队伍与名册（英文源）](../../contracts/party/party-roster-state.md)

## 贾哈挥空之后，先疗伤还是再砍一斧？

拿普通难度的 [Battle02 战例](analyses/battle02-first-contact.md)来说，沿用例中[四名满状态的 1 级队员及其装备（英文源）](../../../../remake/reference/inputs/battle01-to-battle02-party.json)。以下是按原版**已确认**规则作的一种**推断**。假如南侧巨鼠（Huge Rat）走到 `(10,13)`，贾哈踏上平原，第一斧挥空。轮到莎拉时，贾哈还满血。接着巨鼠一口咬掉他 4 HP，原有的 9 HP 还剩 **5 HP**。这里仅考虑普通单次命中，假设属性不变，没有反击或其他伤害。

巨鼠的 10 HP 一点没少。再轮到贾哈，即使这次砍中了，也只能打掉 5 HP。赶在巨鼠再咬一口之前，他该怎么选？

- **用药草。** 贾哈补回缺少的 4 HP，不花 MP。药草用掉了，这次行动也用完了，巨鼠仍有 10 HP。
- **继续攻击。** 这一斧要是命中，再打中一下就能解决巨鼠。就算又挨一口，贾哈也还剩 1 HP，莎拉仍有机会救他。要是当初绕到道路上迎战，两次挨打就会让他的 HP 从 9 降到 4，再降到 0。莎拉得更早出手才行。

莎拉留在起点够不着贾哈。轮到她时，如果贾哈还活着，路也没被挡住，她就能移到相邻格，花 3 MP 施放治疗（HEAL）1。如果恰好赶在两次挨打之间，两条路上贾哈都可以继续攻击，把药草省下来。巨鼠也可能转头攻击莎拉。真要靠她来救，得先看清眼下的站位和出手顺序。[药草的战斗用法（英文源）](../../../../remake/docs/domain/gameplay-rules.md#ordinary-medical-herb-battle-action) · [战术战斗循环](themes/tactical-battle-loop.md)

## 返回世界与继续冒险

即使队友赢下整场战斗，也得回头看看贾哈怎么样了。胜利会为符合条件的队员恢复 HP 和 MP，用掉的药草却不会补回来，倒下的贾哈也不会就此复活。到教堂请人复活他，能用来买补给的钱就少了。如果他活了下来，药草也没用掉，下次还能带着上场。战斗中就算升了级，也可能还用得上这份药草。升级可能学会新法术或提高 HP、MP 上限，单是上限提高，当前值仍保持原样。[教堂服务](themes/progression-and-economy.md#商店教堂与车队服务) · [服务规则（英文源）](../../contracts/party/service-interactions.md) · [升级规则（英文源）](../../contracts/party/level-up.md)

眼看胜算不大，也得掂量重来一次的代价。普通败北会恢复鲍伊的 HP，队伍只剩一半金币，余数舍去。能撤退时，施放 EGRESS 要花 MP，使用 Angel Wing 则消耗这件物品。撤退能保住原本败北要损失的金币，胜利回报留待下次争取。个别战斗另有专门的收尾规则。[战斗结果与例外](themes/tactical-battle-loop.md#胜利败北与获准撤退留下不同状态) · [战斗流程（英文源）](../../contracts/battle/battle-control-lifecycle.md)

打完能走动，只说明队伍此刻回到了场地。下次启动时从哪里继续，还得看存过什么档。原版有两个存档槽位，中断战斗后恢复也有专门规则。原版断电后各种状态能否完整保留，现有观察仍有**未知**。重制中，符合条件的步行存档会记住这次到访时鲍伊实际站在哪里。战斗存档则让你回到当时正要移动的那名队员。[原版存档（英文源）](../../contracts/system/save-system.md) · [步行存档（英文源）](../../../../remake/docs/application/opening-session-lifecycle.md#unified-settled-field-snapshots) · [战斗存档（英文源）](../../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary)

想看一段更长的旅程，可以从[塔罗斯与车队](themes/story-progression.md#完整示例taros-与-caravan)看一把剑怎样把寻宝、交谈、战斗和旅行串起来。其他地区见[剧情推进](themes/story-progression.md#分段阅读故事内容)。

## 重制中可以走完的第一段旅程

[首个本地重制里程碑（英文源）](../../synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone)从地图 3 的指定起点出发，经过剧情和第一战，取胜后一直走到鲍伊可以重新迈步。[原版取胜路线（英文源）](../../../research/chapters/grans-opening/map3-messenger-acceptance.md#native-victory-and-stable-field-readiness)与[恢复移动（英文源）](../../synthesis/milestones/map3-battle01-readiness.md#accepted-original-frontier)各有[验证范围（英文源）](../../../../remake/docs/evidence/retained-comparisons.md#accepted-composition-review)。后续旅程可查[原版观察范围（英文源）](../../../research/story-content-coverage.md#four-different-frontiers)与[重制支持范围（英文源）](../../../../remake/docs/capability-status.md#campaign-feature-trace)。

[重制愿景](../game-vision.md#保真与现代化)介绍操作、节奏和引导，也列出[尚待决定的提案](../game-vision.md#待定的产品选择)。查某项规则可从[设计地图](../design-map.md)进入。
