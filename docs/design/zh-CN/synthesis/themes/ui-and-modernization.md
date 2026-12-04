# L2 · 界面、交互与现代化体验

重制版保留战棋站位、每人四格物品栏、城镇服务和随剧情解锁的路线。桌面界面提供清楚的操作提示，
让玩家在提交前能够返回，也能按自己的节奏游玩。
[重制愿景](../../game-vision.md#保真与现代化) ·
[玩家操作手册](../../../../../remake/docs/player-guide.zh-CN.md)

## 1. 设计方向与当前可玩范围

当前已实现的章节、正式选用包与实际验收范围，以[战役能力一览（英文）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)
及其章节链接为准。三者不能混为一个“可玩到哪里”的数字，本主题页不重复维护截止点。
界面预览、人工评审和[文字引导（英文）](../../../../../remake/docs/godot/objective-guidance.md)另有各自的覆盖范围。

## 2. 玩家旅程中的核心界面与交互规则

让玩家看得清当前选中哪一项，也知道某个选项此时为何不可用。购买、覆盖存档和对目标采取行动都可能有代价，
应先让玩家看清后果。战斗中的**待机**则可以一步提交。各页面规定选项何时可用、按返回会回到哪里。
[界面功能索引（英文）](../../../../../remake/docs/godot/ui-scene-review.md#ui-function-index)

### 开场、标题与女巫存档界面

玩家可以看完片头和女巫问候，也可以使用各自的快捷操作跳过。选好存档位置和主角名字后仍可返回，
最终确认开始才会写入新旅程的首份存档。继续游戏和游戏内读取共用存档列表，取消时各自回到来时的界面。
[片头与女巫（英文）](../../../../../remake/docs/godot/presentation.md#opening-title-and-witch) ·
[各入口的选档与返回规则（英文）](../../../../../remake/docs/godot/host-ui.md#access-by-caller)

### 探索界面、目标提示与拾取微光

自由探索时，玩家可以留意周围环境，通过走动、交谈和搜索发现线索。**现代引导**默认开启。
目标与下一步提示依据剧情已交代的信息，在已接通引导的区域显示；章节实装不自动代表引导已覆盖。
地面微光帮助玩家发现可拾取物品。哪些物品会发光由每张地图分别判断，与当前目标无关。
[探索（英文）](../../../../../remake/docs/godot/field-and-shop.md#exploration-controls) ·
[目标与拾取指引（英文）](../../../../../remake/docs/godot/objective-guidance.md)

### 对话、立绘与快进跳过

带框文字和立绘让玩家看清每个角色的发言。按确认可按自己的节奏阅读，按取消可跳过当前脚本对白段落，
到下一处选择或服务时交还操作。片头和女巫各有自己的入口操作。
[共用对白与选择（英文）](../../../../../remake/docs/godot/presentation.md#shared-story-dialogue-agreement)

### 队员、整备与城镇服务（商店、教堂、车队）

在成员页查看队伍，并通过整备管理每人有限的背包空间。商店和教堂在确认前显示选项和费用。
击败塔罗斯后，车队提供编队管理和仓库。把物品存入仓库可以腾出背包空间，但剧情若要求随身携带某件物品，
仍需将它放在已入队成员的背包中。
[成员与整备（英文）](../../../../../remake/docs/godot/field-and-shop.md#field-member-entry) ·
[教堂（英文）](../../../../../remake/docs/godot/field-and-shop.md#church-services) ·
[商店（英文）](../../../../../remake/docs/godot/field-and-shop.md#shop-services) ·
[车队（英文）](../../../../../remake/docs/application/caravan-services-design.md)

### 战斗行动、选目标、悔步与自由检视

先预览移动，结合地形和行动范围决定站位。从主指令列表返回可继续调整仍合法的停靠位置。
从目标页返回会保留刚才的指令选择，可以在花费资源前重新决定。
在移动阶段按取消会回到本次行动的起点，并进入只读的自由查看模式，需要时可以打开地图。
提交行动后，演出和结果提示会把玩家带到下一次可操作的时机。
[战斗决策与悔步（英文）](../../../../../remake/docs/godot/battle-ui-composition.md#movement-preview-and-undo) ·
[自由查看（英文）](../../../../../remake/docs/godot/battle-ui-composition.md#read-only-inspection-and-the-member-view) ·
[演出与操作恢复（英文）](../../../../../remake/docs/godot/battle-ui-composition.md#action-playback)

### 系统菜单、设置、存读档与暂停

在允许打开的游玩状态下进入系统菜单。设置会把各页改动暂存在同一份草稿中，玩家可以调整完再统一应用。
存读档要求当前操作已经停稳，并通过明确确认保护原有进度。后台运行默认关闭，切到其他窗口会暂停游戏和音频。
[系统菜单与设置（英文）](../../../../../remake/docs/godot/host-ui.md#system-menu)

## 3. 输入、可读性与节奏控制

键盘、手柄和鼠标使用同一套操作流程。提示会随当前输入设备切换，玩家可以在操作设置中改键或互换确认与取消。
战斗选目标需要逐次按键，以免长按时越过想选的目标。**正文为 36 逻辑单位，操作提示为 29**，方便玩家按固定预期阅读。
大窗口中的菜单采用相对停靠，让常用操作仍在手边。两项规则及旧版大字号设置的兼容方式以设计系统为准。
[操作设置（英文）](../../../../../remake/docs/godot/input-remapping.md) ·
[阅读字号与旧偏好兼容（英文）](../../../../../remake/docs/godot/ui-design-language.md#fixed-reading-sizes) ·
[相对停靠（英文）](../../../../../remake/docs/godot/ui-design-language.md#relative-menu-placement-at-high-resolution-2457)

按住加速可临时加快适用的演出。文字速度和战斗速度可调整阅读节奏与常规战斗提示，跳过对白则结束当前脚本段落。
关闭战斗动画可以省略行动特写，同时保留结算结果和战场反馈。玩家可以少等一会儿，仍有时间自行确认关键决定。
[游玩辅助（英文）](../../../../../remake/docs/godot/host-ui.md#gameplay-aids) ·
[战斗速度（英文）](../../../../../remake/docs/godot/host-ui.md#battle-speed) ·
[音画体验与双画质模式](art-and-audio.md)

<a id="4-当前已实现-vs-提议功能-vs-开放问题"></a>

## 4. 当前边界与待解决的问题

各页面的实施状态和依据见[界面功能索引（英文）](../../../../../remake/docs/godot/ui-scene-review.md#ui-function-index)。
成员、整备、商店和车队的中央内容区仍待设计与实现（[#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551)）。
相关桌面场景中的实体鼠标输入与混合 DPI 下的点击命中仍属**未知**（[#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)）。
已知退出崩溃的历史观察与当前处置见 [#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)，
不把某次候选包或进程状态作为本页的现行前置。

有实质视觉取舍的改版先用一至两个生产代表页展示样式、几何和交互，经用户确认方向后再迁移同类页面。
普通缺陷修复不增加重复确认。先核当前布局下的鼠标命中，再定中央工作区，随后接旅车图标与四法术详情；
地图飘字可在共享文件和运行资源不冲突时独立推进。
[评审与派发规则（英文）](../../../../../remake/docs/godot/ui-design-language.md#design-changes-and-regression-review)

## 5. 依据与边界（给维护者与协作者）

[输入](../../../contracts/interface/input-system.md)、[对白](../../../contracts/interface/dialogue-system.md)、
[服务](../../../contracts/party/service-interactions.md)和[存档](../../../contracts/system/save-system.md)契约记录原版行为，均为英文。
[三层证据边界（英文）](../../../documentation-roadmap.md#three-layer-boundary)说明这些契约如何支撑重制设计。
具体验证之外，人工阅读舒适度、音画观感、原机硬件时序和实体手柄表现仍属**未知**。

[重制设计地图](../../design-map.md) ·
[现代引擎、内容协作与调试支持](engine-content-and-debug.md) ·
[本文英文版](../../../synthesis/themes/ui-and-modernization.md)
