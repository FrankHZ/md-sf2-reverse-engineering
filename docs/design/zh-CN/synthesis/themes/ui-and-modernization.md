# L2 · 界面、交互与现代化体验

莎拉已经走到受伤的贾哈身边，目标卡上显示着贾哈，治疗（HEAL）1 要花 3 MP。**这 3 MP 已经扣了吗？** 在重制版里，这时还能换人、换个位置，甚至留到明天再决定。区别在于要退回哪一步。

按[项目范围（英文源）](../../../../../README.md#project-goals)，美术现代化暂缓，界面改进继续。以这次治疗为例，玩家应当看得清目标、费用，以及现在取消会不会扣 MP。

<a id="1-设计方向与当前可玩范围"></a>
<a id="战斗行动选目标悔步与自由检视"></a>

## 先看清这一发治疗会落在谁身上

假设莎拉有 10 MP，能正常施法，贾哈身旁有空格可站。治疗 1 能给自己或相邻一格的队友补血。若贾哈在斜对角，莎拉就够不着他。[这一步为什么要紧](tactical-battle-loop.md) · [治疗 1 规则（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-heal-1-subset)

选好合法的落脚点，按确认会打开主指令列表。这一步还算试走。选**法术 → 治疗 1**，看清消耗和射程，再看战场上的光标与卡片上的姓名、HP。此时卡片显示的是受术者。莎拉自己若是合法目标，界面会优先选中她。哪怕只有贾哈受了伤，也值得先核对名字。

走路能一直按住方向键。换目标要松开再按，或按切换目标键（键盘默认 `Tab`）。用鼠标悬停可以预览，移到战场上无效的空格会清除当前选择。对合法目标按确认，或在同一个合法目标上按下并松开鼠标左键，才会提交行动。若操作被拒绝，界面会留在目标页并说明原因。
[法术列表（英文源）](../../../../../remake/docs/godot/battle-ui-composition.md#magic-levels) · [目标选择（英文源）](../../../../../remake/docs/godot/battle-ui-composition.md#target-selection-and-commitment)

## 想改主意，要退回哪一步？

| 想做什么 | 施法前按返回会怎样 |
| --- | --- |
| 再看一眼要花多少 MP | 从贾哈的目标页退回，仍选中治疗 1，能重看说明。莎拉还有 10 MP。 |
| 换一道指令 | 从法术列表退回，主指令仍选中**法术**，刚才试走的位置也保留着。 |
| 绕到贾哈另一侧 | 从主指令退回，落脚点仍合法就从那里继续走。如果换装备后已走不到那里，莎拉会沿原路退回起点。 |
| 先看看周围有多危险 | 在移动阶段停稳后按取消（默认 `X`），撤销试走，从本次行动的起点进入自由查看。对单位按确认看详情，对空地按确认可选**选项 → 地图**。从自由查看的光标界面返回，莎拉就能从起点重新走。 |

如果直接对贾哈确认，成功施法后，莎拉剩下 7 MP，这次行动也用完了。演出时按返回已经无法撤销。另一个容易错过的区别是**待机**。可以待机时，选中并执行就会结束这次行动，中间没有选目标这一步。
[移动与悔步（英文源）](../../../../../remake/docs/godot/battle-ui-composition.md#movement-preview-and-undo) · [自由查看（英文源）](../../../../../remake/docs/godot/battle-ui-composition.md#read-only-inspection-and-the-member-view) · [行动演出（英文源）](../../../../../remake/docs/godot/battle-ui-composition.md#action-playback)

<a id="系统菜单设置存读档与暂停"></a>

## 留到明天再决定

普通战役战斗中，选目标时不能存读档。默认键位下，移动阶段按 `Esc` 会打开系统菜单并保留试走位置，按 `X` 才会撤销试走。施法前沿上面的步骤一路退回，等莎拉在本次行动的起始格回到移动阶段，再选**系统菜单 → 保存**，选槽位并确认。要离开就选**保存并退出**。下次从女巫菜单选**继续**，本轮先前的行动结果都还在，莎拉仍有 10 MP，落脚点和治疗目标要重新选。如果已经施法，就要等下一个允许保存的己方移动时机。奖励战（Battle00）无法中断存档。
[各入口的存读档条件（英文源）](../../../../../remake/docs/godot/host-ui.md#access-by-caller) · [保存时机与兼容性](engine-content-and-debug.md#当前支持的常规存读档边界)

<a id="2-玩家旅程中的核心界面与交互规则"></a>
<a id="开场标题与女巫存档界面"></a>
<a id="探索界面目标提示与拾取微光"></a>
<a id="对话立绘与快进跳过"></a>
<a id="队员整备与城镇服务商店教堂车队"></a>

## 离开战场，按确认又意味着什么？

先看清眼前这页让你做哪个决定。

- **开始哪一段旅程？** 在[女巫菜单（英文源）](../../../../../remake/docs/godot/presentation.md#opening-title-and-witch)里，选好的槽位和名字都还能改，最后选**开始并保存**才写入首份存档。从继续游戏的选档页返回会见到女巫，从游戏内读档返回则回到系统菜单。
- **这里还有什么可做？** [现代引导（英文源）](../../../../../remake/docs/godot/objective-guidance.md)默认开启。在支持的区域，提示依据剧情已透露的信息。拾取微光另看各张地图的条件。玩家仍可自行[走动、交谈和搜索（英文源）](../../../../../remake/docs/godot/field-and-shop.md#exploration-controls)。遇到[可跳过的对白（英文源）](../../../../../remake/docs/godot/presentation.md#shared-story-dialogue-agreement)，按取消会结束当前段落，下一处选择或服务仍由你决定。
- **谁还有空位？** 去[商店（英文源）](../../../../../remake/docs/godot/field-and-shop.md#shop-services)付款前，先在[成员与整备（英文源）](../../../../../remake/docs/godot/field-and-shop.md#field-member-entry)里查看每人四格背包。击败塔罗斯后，可以把物品存入[车队仓库（英文源）](../../../../../remake/docs/application/caravan-services-design.md)腾出空位。若存进去的是特殊转职道具，去[教堂（英文源）](../../../../../remake/docs/godot/field-and-shop.md#church-services)前记得取出，让一名已入队成员带在身上。

<a id="3-输入可读性与节奏控制"></a>

## 缩短等待，留足做决定的时间

[设置（英文源）](../../../../../remake/docs/godot/host-ui.md#system-menu)各页共用一份草稿。[改键或互换确认与取消（英文源）](../../../../../remake/docs/godot/input-remapping.md)后，要先应用，再按新提示操作。提示会随当前输入设备切换。大窗口里，[菜单相对停靠（英文源）](../../../../../remake/docs/godot/ui-design-language.md#relative-menu-placement-at-high-resolution-2457)让指令靠近游玩区域。[正文和操作提示（英文源）](../../../../../remake/docs/godot/ui-design-language.md#fixed-reading-sizes)分别用 36 和 29 个逻辑单位。

按住加速能缩短部分演出。文字速度和[战斗速度（英文源）](../../../../../remake/docs/godot/host-ui.md#battle-speed)能调节阅读时间。关闭战斗动画可省去特写，直接在战场看结果。默认情况下，切到其他窗口会暂停游戏和音频，切回来能接着玩。要关掉游戏下次再来，记得先保存。
[游玩辅助（英文源）](../../../../../remake/docs/godot/host-ui.md#gameplay-aids) · [音画体验与双画质模式](art-and-audio.md)

<a id="4-当前已实现-vs-提议功能-vs-开放问题"></a>
<a id="4-当前边界与待解决的问题"></a>
<a id="5-依据与边界给维护者与协作者"></a>

## 哪些操作已经能用？

[界面功能索引（英文源）](../../../../../remake/docs/godot/ui-scene-review.md#ui-function-index)可查各页已支持的操作和[改版方案（英文源）](../../../../../remake/docs/godot/ui-design-language.md#design-changes-and-regression-review)。冒险指令与商店、教堂、车队的轻量级根菜单保留在角落以避让画面中央，整备页与商店、车队、铁匠铺及教堂的展开子页已迁入屏幕中央内容工作区（[#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551)）。[接近 4K 的窗口与混合 DPI 环境](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)下，实体鼠标能否准确点中菜单按钮仍属**未知**。曾有一个候选版本在[冷启动读取 Map36 存档后退出时崩溃](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)，原因仍未查明。

[战役能力一览（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)分别说明已实现的路线、正式选用的内容与实测范围。章节已实现，不能据此断定引导已覆盖、阅读舒适或实体设备操作正常。
原版规则见[输入（英文源）](../../../contracts/interface/input-system.md)、[对白（英文源）](../../../contracts/interface/dialogue-system.md)、[服务（英文源）](../../../contracts/party/service-interactions.md)与[存档（英文源）](../../../contracts/system/save-system.md)契约。
[三层证据边界（英文源）](../../../documentation-roadmap.md#three-layer-boundary) · [重制愿景](../../game-vision.md#保真与现代化) · [玩家操作手册](../../../../../remake/docs/player-guide.zh-CN.md) · [重制设计地图](../../design-map.md) · [本文英文版](../../../synthesis/themes/ui-and-modernization.md)
