# L2 · 战术战斗循环

贾哈（Jaha）有两处落脚点，都够得着同一只巨鼠（Huge Rat），一斧砍下去，伤害也一样。**万一他挥空了，站哪一格能给莎拉（Sarah）多留一次救他的机会？**

假设 Battle02 南侧的巨鼠走到 `(10,13)`。沿用[首次接敌战例](../analyses/battle02-first-contact.md)的条件，普通难度，首次开战，指定的四名 1 级队员都已回满 HP 和 MP，没有异常状态。贾哈有 9 HP，装备短斧（Short Axe）。莎拉有 10 MP。鲍伊（Bowie）和 Chester 留在原位。

## 进入战斗与选择单次行动

贾哈从 `(12,13)` 出发，可以直接踏上平原，也能绕到道路上。算上地形消耗，两条路都走得通。无论选哪一格，贾哈都紧挨着巨鼠，正好能用短斧攻击。再回头看看莎拉。

| 贾哈从哪里攻击 | 莎拉可以去哪里接应 |
| --- | --- |
| 走一步到平原 `(11,13)` | 走到贾哈刚刚让出的 `(12,13)`。 |
| 绕三步到道路 `(10,12)` | 等贾哈经过后，走到 `(11,12)`。 |

莎拉起初在 `(12,12)`，到两处落脚点都要走两步，斜对角也不例外。治疗（HEAL）1 只能给自己或相邻一格的队友补血。她留在原地，两边都够不着。轮到她时，可以先移动再施法。

### 玩家选择、取消与提交

先试走到道路上。只要还没确认攻击，你就能再想一想，愿不愿意让贾哈站在这里挨打。取消选择不花 MP、不消耗物品，也不占用这次出手机会。选了**待机**，贾哈就会留在这里，哪怕一斧没砍，这次机会也用完了。

- 原版从外层行动菜单取消，贾哈会回到起点，重新计算移动范围。各层子菜单的完整返回步骤和按键时机仍为**未知**。
- 重制版从目标选择返回，会回到原来选中的命令、法术或物品。从魔法或物品菜单返回，回到主菜单。在主菜单按返回，会停在试走的位置，让你按原来起点的移动范围重新选路。如果刚才换装导致这里已经走不到，就退回起点。在移动时再按一次取消，才会撤回试走，进入自由检视。[主菜单返回与重选移动（英文源）](../../../../../remake/docs/godot/battle-ui-composition.md#main-back-and-movement-reselection)

## 确认行动后能改变什么

巨鼠有 10 HP。贾哈每次普通命中能打掉 5 HP，连着两次打中，就有机会赶在巨鼠第二次咬他之前解决它。假设前两斧里有一斧被躲开，贾哈照样用掉了那次行动。巨鼠还有 5 HP，可能再咬一口。

关键在于挨打的一方站在哪里。两种走法下，巨鼠都站在同一格平原上，贾哈砍它一样疼。换成巨鼠咬贾哈，**贾哈脚下的地形**就会改变伤害。

| 在治疗前挨两次攻击 | 第一击后 | 第二击后 |
| --- | --- | --- |
| 平原，每次损失 4 HP | 9 → 5 HP | 5 → **1 HP** |
| 道路，每次损失 5 HP | 9 → 4 HP | 4 → **0 HP** |

这是按**已确认**规则作的条件**推断**。假设巨鼠两次都攻击贾哈，除贾哈挥空一次外，双方都是普通单次命中，属性不变，没有反击或其他伤害。会心一击、二连击或其他敌人插手，都可能改变结果。[伤害计算（英文源）](../../../synthesis/analyses/battle02-first-contact.md#damage-and-the-one-discriminating-comparison) · [战斗数值速查](battle-numbers.md)

### 魔法、治疗与辅助

莎拉该怎么做，取决于**什么时候轮到她**。每一轮都会重排出手顺序。敏捷加上随机调整，可能让莎拉这一轮排在巨鼠前面，下一轮又落到它后面。

假设贾哈砍出第一斧后，莎拉就上前接应。第二轮，莎拉先行动，巨鼠才咬第一口。第三轮，巨鼠抢在莎拉前面又咬一口。两次攻击分属两轮，中间却一次也没轮到莎拉。

- **第一口之前**，贾哈的 9 HP 还是满的，提前治疗存不下多余的 HP。先走到能施法的位置方便稍后救人，但巨鼠也够得着莎拉。
- **两口之间**，如果出手顺序换了，莎拉有机会施放 HEAL 1，补回缺少的 4 或 5 HP。这样贾哈站在哪边都还能再挨一口。
- **两口之后**，站在平原上的贾哈还活着，莎拉能补回他缺少的全部 8 HP。站在道路上的贾哈已经倒下，HEAL 1 救不回来。

施法要用掉莎拉的一次行动，花 3 MP，原有的 10 MP 还剩 7。**这次交手，优先选平原。** 贾哈一样能出手，莎拉却多了一次救人的机会。巨鼠实际会走哪条路、选谁当目标仍为**未知**。还要看看其他敌人走到哪里了，哪怕多挨 1 点伤害，最后这点余地也没了。[出手顺序示例（英文源）](../../../synthesis/analyses/battle02-first-contact.md#when-does-sarah-actually-get-a-window) · [HEAL 1 规则（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-heal-1-subset)

### 战斗中的恢复物品

如果莎拉还没赶到就又轮到贾哈，他可以用随身的药草（Medical Herb）疗伤。短斧照样装备在身，用药也不花 MP，代价是少一份药草，少砍一斧。想把物品交给别人，成功转交也会结束这次行动。[回镇后的补给](../gameplay-overview.md) · [物品命令（英文源）](../../../contracts/battle/battle-functions-control-flow.md#equipment-items-and-chests)

确认使用恢复道具前，先看看目标实际缺多少。治愈之水（Healing Water）给一名队友补满 HP，治愈之雨（Healing Rain）给在场存活的己方全员补满 HP，妖精之泪（Fairy Tear）给一名队友最多恢复 20 MP。有效确认后，即使实际回复量为 0 也会消耗道具。原版这三件物品的完整自然使用与中断恢复仍为**未知**。[重制版恢复物品（英文源）](../../../../../remake/docs/domain/recovery-items-design.md)

## 行动提交、构建与回放

贾哈挥空也会用掉一次攻击，法术没生效也可能照扣 MP。原版有个**已确认**的例子，施法者有 20 MP，确认前取消选择，20 MP 都还在。如果在沉默（SILENCE）下确认施放烈焰（BLAZE）1，最后就只剩 18 MP，没造成伤害，也没得到经验。同样是沉默，吸魔（SPOIT）仍能生效，因为是否受沉默影响取决于法术本身。[沉默扣费顺序（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-silence-cast-gate-and-cost-order)

游戏先算出效果和奖励，再逐项演出。有些状态在计算时就已改变，法术的 MP 则可以在演出中扣除。要判断谁挨得住、谁可能先出手，得看当前的防御和敏捷。重施迟缓（SLOW）或强化（BOOST）失败时，计数可能已经改变，实际属性却要等下次刷新才会变。重制版从战斗存档继续时保留这个差别。原版迟缓 2 重施后在自然游玩中能持续多久、属性刷新前读档会怎样，仍为**未知**。[行动结算（英文源）](../../../contracts/battle/battle-action-construction.md) · [法术与状态（英文源）](../../../contracts/battle/spell-resolution.md) · [重制版迟缓与强化（英文源）](../../../../../remake/docs/domain/support-spell-status-design.md)

## 行动结算、回合后状态与战局结果

假设莎拉救回了只剩 1 HP 的贾哈，他也许撑得到再砍一斧，却未必马上就轮到他。每次行动后，游戏先移走倒下的单位并检查胜负。如果战斗继续，就处理刚才行动的单位身上的中毒伤害、装备回复等效果，再检查一次胜负。之后才轮到下一名能行动的单位。即使待机，也要经过这些检查。如果最后一个敌人和鲍伊同时倒下，优先判败北。

### 胜利、败北与获准撤退留下不同状态

| 结果 | 对下一趟出行的影响 |
| --- | --- |
| 胜利 | 符合条件的队员恢复 HP 和 MP，倒下的贾哈仍需复活。战斗记为完成，战后还可能有新路可走。 |
| 普通败北 | 鲍伊恢复 HP，队伍带着一半金币回到撤退城镇，余数舍去。其他倒下的同伴不会复活。Battle04 先扣败北代价，再走专门的剧情路线。 |
| 获准撤退 | 施放 EGRESS 要花 MP，使用 Angel Wing 会消耗物品。回镇时金币保住了，也没有赢下这场战斗。取消或不满足条件时战斗继续。 |

### 进入战斗与排定出手顺序

回到场地不会自动存档。重新开战时，存活的队员恢复全部 HP 和 MP。彼得（Peter）和雷蒙（Lemon）即使倒下也能得到这次恢复。原版从中断处继续战斗时，接着原来的行动顺序走，没有这次恢复。中断时只剩 1 HP 的贾哈，回来后仍然需要救援。断电后能否保留中断状态仍为**未知**。[原版开战规则（英文源）](../../../contracts/battle/battle-control-lifecycle.md#entry-and-round-scheduling) · [重制版战斗存档与继续（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md)

## 塔罗斯一战，谁需要队友照应？

到 Battle18，把贾哈换成鲍伊，再问一次谁能赶来治疗。能否开战看这场战斗是否已解锁。要用普通攻击伤到塔罗斯（Taros），**必须由鲍伊亲自装备阿喀琉斯之剑（Achilles Sword）**。别人替不了他，给他留一个能得到治疗的位置，可能比多砍护卫一刀更值。首胜获得车队（Caravan），实际登车和塔罗斯之剑的随机掉落各有条件。[塔罗斯与车队](story-progression.md#完整示例taros-与-caravan) · [Battle18 规则（英文源）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md)

把这个打法带去别处之前，先看打倒首领能不能结束战斗。Fairy Woods 试炼可以靠打倒首领结束，隐藏战里打倒泽翁（Zeon）后却还得对付剩下的敌人。隐藏战不能中断，结束后会软复位，复位后保留哪些状态仍为**未知**。

## 依据与边界

战例依据原版规则推演。已有观察之外的完整自然通关、敌人每次的实际选择与原版硬件时序仍为**未知**。[英文战术篇](../../../synthesis/themes/tactical-battle-loop.md)

| 想查什么 | 规则与依据 |
| --- | --- |
| 开战、整轮回合、行动顺序与胜负 | [战斗流程（英文源）](../../../contracts/battle/battle-control-lifecycle.md) · [战斗循环研究（英文源）](../../../../research/battle/battle-loop.md) |
| 谁来操作、取消、宝箱、物品与撤退 | [操作与命令（英文源）](../../../contracts/battle/battle-functions-control-flow.md) · [共用操作（英文源）](../../../../research/battle/battle-functions.md) |
| 移动消耗、射程与目标 | [战场寻路（英文源）](../../../contracts/battle/battlefield-navigation.md) · [寻路研究（英文源）](../../../../research/battle/battlefield-pathfinding.md) |
| AI 选择行动和目标 | [AI 决策（英文源）](../../../contracts/battle/battle-ai-decision.md) · [AI 研究（英文源）](../../../../research/battle/battle-ai.md) |
| 行动结算、物品损坏与演出 | [行动结算（英文源）](../../../contracts/battle/battle-action-construction.md) · [战斗演出（英文源）](../../../../research/battle/battle-scene-engine.md) |
| 伤害、法术、状态与奖励 | [战斗数值与成长](battle-numbers.md) · [物理交战（英文源）](../../../contracts/battle/combat-resolution.md) · [法术结算（英文源）](../../../contracts/battle/spell-resolution.md) · [随机数与战斗计算（英文源）](../../../../research/battle/runtime-rng-and-battle-math.md) |
| 特殊战斗 | [剧情推进](story-progression.md) · [Battle18（英文源）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) · [Battle32（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) · [Battle36（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) · [Battle44（英文源）](../../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) · [Battle0（英文源）](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) |
| 成长、掉落和城镇服务 | [成长与经济](progression-and-economy.md) |
| 原版观察与重制支持范围 | [原版开场（英文源）](../../../synthesis/milestones/map3-battle01-readiness.md#accepted-original-frontier) · [可玩范围（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace) · [对照记录（英文源）](../../../../../remake/docs/evidence/retained-comparisons.md) |
| 为什么重玩时随机结果可能不同 | [音乐时序（英文源）](../../../contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy) · [重制架构（英文源）](../../../../decisions/0019-state-and-content-driven-remake-engine.md) |
