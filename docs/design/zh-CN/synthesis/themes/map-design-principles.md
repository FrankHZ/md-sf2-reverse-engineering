# L2 · 地图设计原则

你已经和 Polca 的市长谈了三次，南边的镇口也走得通。**现在离开，回来还能接着谈吗？** 重新进镇，前三次就白谈了。留下来再谈一次，Luke 就能替鲍伊（Bowie）要到一条木筏，以后出镇还有筏可找。差别就在离开前有没有把这桩交易谈成。

## 连接实例：从 Polca 返回到南方行程

Battle13 中，保住鲍伊，打倒敌方首领。首次获胜回到 Polca，Luke 提议去找市长要木筏。他暂时跟着队伍，还没正式加入军团。再次获胜会跳过这段会面，败北或成功撤退则回到 Bedoe。[战斗结果（英文源）](../../../synthesis/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#battle-outcome-and-where-it-returns)

没拿到木筏、没招募 Luke、没带上 Oddler，照样能走南口。想坐筏走水路，就趁还在镇里，回头去市长家。下面每个选择的条件都来自**已确认**的原版规则，把它们串成一次旅行是**推断**。能否在原版自然游玩中走通每条分支仍为**未知**。[南出口条件（英文源）](../../../synthesis/chapters/eastern-parmecia/polca-departure-through-luke-recruitment.md#leaving-polca-and-reaching-the-scene)

## 行动与交互

面对市长，再和他谈一次。战后刚回到镇上，交易还没谈成，还没人提过让 Oddler 同行。这时候，**每谈完一次，下次对话就往前进一步**。前三次谈完，第四次 Luke 才开口，答应替市长保密，条件是给鲍伊一条木筏。等这段剧情结束，筏就停在镇外了。

重新进镇时，游戏会清掉前三次谈话的进度。如果只是重新载入当前地图，镇子没有重新布置，进度就有可能保留。可要是已经谈成，再问市长也只会得到一句答复，木筏仍留在原处。哪怕交易时离场的 Ripster 又出现了，也用不着重新要筏。[市长的四次接触（英文源）](../../../synthesis/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#optional-mayor-contacts)

在别处，做完哪一步才算数？到了 Ribble，反复搜索树干也打不开通道。站在两个合适位置中的一个，面对树，**使用** Wooden Panel 才能进去。阿喀琉斯之剑（Achilles Sword）还在另一个宝箱里。要是谁都装不下，箱子就会合上，这回倒可以放心离开，腾出空位再来拿剑。[Ribble 的树洞与宝剑（英文源）](../../../synthesis/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) · [搜索规则（英文源）](../../../../research/world/field-search-control.md#confirmed-static-spine)

## 对话与继续执行

拿到木筏后，出镇路上有两处可能问你愿不愿意带上 Oddler。**选了拒绝，他就会留下吗？** 先看是谁在问。

| 谁提起同行 | 答应 | 拒绝或按 B |
| --- | --- | --- |
| 市长托付，彼得（Peter）请鲍伊决定 | Oddler 跟着队伍走。 | 这段谈话结束，队伍照旧。市长不会再发起同一次请求。 |
| Oddler 自己开口 | Oddler 跟着队伍走。 | 他解释留下的危险，Luke 替他说情，彼得答应带上他。中间不会再问你一次。 |

哪怕没听过市长的请求，Oddler 也能自己开口。拒绝市长之后，这个机会还在，但未必碰得上。走到相应区域还得触发他的剧情。两处区域重叠时，游戏只处理先匹配的事件，哪怕那次什么也没发生。Oddler 随行也不会占用出战名额。[两次请求与触发条件（英文源）](../../../synthesis/chapters/eastern-parmecia/polca-oddler-choice-and-following.md)

原版在同一次检查中优先处理待发生的地图事件，然后才看按键。A 打开菜单，优先于 C。按 C 可以叫出同地车队（Caravan）的服务、交谈、检查眼前的位置，或转回菜单。原版读取按键的确切时机仍为**未知**。在重制版里，一次展开整句后仍能停下来读，确认才继续。等场景交还操作，待处理的事件也结束，鲍伊才能自由走动。[探索操作（英文源）](../../../contracts/world/exploration-control-flow.md#player-action-and-entity-interaction-boundary) · [对话规则（英文源）](../../../contracts/interface/dialogue-system.md#poll-order-and-distinct-consumers) · [重制版文字显示（英文源）](../../../../../remake/docs/godot/audio.md#accepted-fast-text-speech-policy)

## 交通工具：获取、登乘、行驶与登陆

从南口出去，已解锁的遭遇可能先打断行程。正常步行进入大地图时，要分别看两件事。

- **Luke 能不能入队？** 看市长的交易是否谈成、Luke 是否尚未加入军团。即使 Oddler 没跟来、木筏没出现，招募剧情也能发生。[Luke 的招募（英文源）](../../../synthesis/chapters/eastern-parmecia/polca-departure-through-luke-recruitment.md)
- **木筏会不会出现？** 得先取得木筏，停泊地点还得在这张图上。在战斗之外，朝没被挡住的登筏处迈步。木筏要正好在面前一格，没对准就仍在步行，可以换个位置再试。等登筏动作完成，才轮到你掌舵。[木筏登乘（英文源）](../../../synthesis/chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md)

掌舵后，同样往南去 South Parmecia，走固定出口，进新地图前会先检查有没有已解锁的战斗。沿南边界滚动过图，只要避开会优先通往别处的角落，就能带着原来的一行人和木筏继续航行，这次过界不检查战斗。两条路线在同一次游玩中是否都走得到，仍为**未知**。木筏靠岸也只确认到发出请求，后续过程仍为**未知**。[两种南出口（英文源）](../../../synthesis/chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md#two-southern-exits-one-correct-destination)

首次打倒塔罗斯（Taros）后得到的车队另有登车地点。在那里打开服务菜单，鲍伊仍在步行。走上登车处才能驾车，在合适的地方下车才恢复步行。之后还得走到相应区域，才能触发前往 Battle19 这样的步行遭遇。[取得车队（英文源）](../../../synthesis/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md) · [行驶与登陆（英文源）](../../../synthesis/chapters/southern-travel-creed/caravan-boarding-and-southwest-parmecia-travel.md)

## 返回与持久性

**谈了三次就走，重新进镇还得谈四次。谈成再走，就该去找筏了。** 重新进镇时，游戏根据当前剧情布置居民，多种布置都符合条件就用列表中最后一种。重新载入当前地图可能保留刚改变的地形，沿边界滚动过图却可以重建地形、保留在场的人。战后按战斗指定的地点返回，从出口进图则可能先遇敌。[战后返回（英文源）](../../../contracts/battle/battle-control-lifecycle.md) · [地图布置（英文源）](../../../contracts/world/map-exploration.md#load-and-selection-order) · [遭遇检查（英文源）](../../../contracts/world/map-entry-routing-state.md#battle-candidate-selection)

如果准备关机，到了对岸也不会自动存档。教堂存档会记下撤离返回点，普通场地读档要查找地图存档点，读取战斗中断存档则接着打。原版断电后能否完整恢复这趟行程，包括在 Polca 中途停下时的具体状态，仍为**未知**。[教堂存档（英文源）](../../../contracts/party/service-interactions.md#church-save-runtime-seam) · [原版读档（英文源）](../../../contracts/system/save-system.md) · [重制版存读档（英文源）](../../../design-map.md#exploration-services-and-savecontinue)

重制版已有可以实际游玩的路段，包括与市长谈成交易、登筏并在水上前进一步，也包括首次击败 Taros、取得 Caravan 并驾驶它。[Polca 和第一次行筏（英文源）](../../../../../remake/docs/application/polca-first-raft.md) · [Taros 神殿（英文源）](../../../../../remake/docs/application/taros-caravan.md) · [当前重制支持范围（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)

[玩法总览](../gameplay-overview.md)把探索接到整备和战斗。[剧情推进](story-progression.md#分段阅读故事内容)按地区说明后续路线。

## 地图规则与依据

[区域与事件（英文源）](../../../contracts/world/map-exploration.md#areas-events-and-items) · [地图结构（英文源）](../../../../research/world/map-content.md) · [地形布局（英文源）](../../../../research/world/common-maps.md) · [居民与触发条件（英文源）](../../../../research/world/map-data-inventory.md) · [地图切换（英文源）](../../../../research/world/common-scripting.md) · [地图探索（英文源）](../../../contracts/world/map-exploration.md) · [英文地图篇](../../../synthesis/themes/map-design-principles.md)
