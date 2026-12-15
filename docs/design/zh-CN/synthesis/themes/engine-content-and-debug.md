# L2 · 现代引擎、内容协作与调试支持

把练习用剑（Practice blade）的攻击加成调高两点，守卫却一滴血也没掉。**刚才那一改，到底生效了吗？** 在[练习场样例（英文源）](../../../../../remake/content/authored/battle-equipment.json)里，角色攻击力提高和守卫毫发无伤可以同时成立。先想清楚改动后应该看见什么，再选验证办法。

<a id="1-五个常见工作情境"></a>
<a id="11-调整武器数值-vs-改动私密战役装备或新增效果区分配置档边界"></a>
<a id="2-引擎内容状态与呈现的分工"></a>

## 先看拿剑的人

复制一份 `remake/content/authored/battle-equipment.json`，找到角色 `champion`。他带着两把练习用剑和一把 Achilles。只有装备在身上的那一把才加攻击力。

| 独立样例中的数值 | 原值 | 试改后 |
| --- | --- | --- |
| 练习用剑（物品 50）的 `attackBonus` | 5 | 7 |
| `champion` 的基础攻击力 `equipment.baseAttack` | 20 | 20 |
| `champion` 的初始攻击力 `attack` | 25 | 27 |
| Achilles（物品 61）的 `attackBonus` | 10 | 10 |

武器定义和角色的初始总值要一起改。载入时，游戏会检查初始攻击力是否等于基础值加上已装备武器的加成，上限为 200。改完还填 25，样例就过不了检查。若调高的是基础攻击力，角色空手也会变强。[样例武器的配置条件（英文源）](../../../../../remake/docs/content/profiles-and-trust.md#authored-weapon-admission)

<a id="重制版现代调试默认设置安全边界与真实启动参数"></a>

### 把剑卸下，看看多出的两点还在不在

调试版构建好后，用 `remake/tools/debug_dev.py` 分别启动原样例和修改版。手动查看选 `--scenario <package> --foreground`。每次启动都要指定独占的可用端口 `--port` 和 Git 仓库外尚不存在的运行目录 `--run-dir`。相对路径从执行命令的目录算起。[启动方法（英文源）](../../../../../remake/docs/verification/debug-port.md#development-default)

在起始格按确认打开主指令，用装备快捷键进入装备选择，核对已装备的槽位、攻击力和射程。假设期间没有升级，可以预期看到以下变化。

1. 修改版装备练习用剑时，攻击力应为 **27**，射程 **1–2** 格。把光标移到 Achilles，预览应为 **30**，射程 **1** 格。取消后仍用练习用剑，攻击力还是 **27**。
2. 确认空手，两版都应为 **20**。装备 Achilles，两版都应为 **30**。重新装备练习用剑，才又能看到 **25 和 27** 的差别。换完装备，仍由同一人继续行动。
3. 要核对伤害，另做一次尝试，用练习用剑攻击相邻的守卫。样例让 `champion` 对应鲍伊，`guardian` 对应塔罗斯。Achilles 放在背包里，这次普通攻击仍然无效。把它装备上才满足特殊条件，接下来能否命中还要看战斗规则。

这样就能把武器加成、人物本身的力量和目标的特殊免疫分开。至于正式战役中的战斗是否平衡，还得另看。
[装备规则（英文源）](../../../../../remake/docs/domain/gameplay-rules.md#authored-battle-weapon-equipment) · [塔罗斯的受伤条件（英文源）](../../../../../remake/docs/domain/gameplay-rules.md#finite-taros-physical-effectiveness) · [装备检查（英文源）](../../../../../remake/docs/verification/battle-ui.md#auxiliary-commands)

<a id="数据驱动能做什么不能做什么"></a>
<a id="5-分层追踪速查表设计问题-机制切片-技术来源"></a>
<a id="5-分层追踪速查表设计问题--机制切片--技术来源"></a>

### 这项改动该交给谁？

- **改加成或射程**，可以用格式 7 的独立样例武器表。它支持非诅咒武器，用 `classMask` 限定职业，射程在 1–3 格内设置。格式 8 的连贯样例不能用这张表。独立样例的道具效果只支持恢复、解毒与撤退。
- **改战役里的价格、诅咒或法杖发动效果**，要走[战役物品（英文源）](../../../../../remake/docs/content/campaign-items.md)的生成和校验流程，保留私有原始输入不动。如果武器数值正确，画面却看不见武器，还要查战斗场景中的职业和武器素材。
- **改加成的算法**，要改引擎规则。当前对局按规则计算实际装备的效果，Godot 负责显示预览和传达玩家的选择。如果预览变了，确认后还是旧值，反馈时请把所选槽位、确认后的状态和改过的定义一起列出。

[玩法规则（英文源）](../../../../../remake/docs/domain/gameplay-rules.md) · [内容配置（英文源）](../../../../../remake/docs/content/profiles-and-trust.md) · [实现架构（英文源）](../../../../../remake/docs/architecture.md) · [ADR 0019（英文源）](../../../../decisions/0019-state-and-content-driven-remake-engine.md)

### 确定性的真正前提

两个样例有意改了数值，比较时要看上面的差异是否出现。若要重复验证**同一个**样例，须保持已校验的内容定义、规则版本、完整初始状态、两路随机种子和游戏实际接受的指令一致。指令还包括逻辑时钟步进、文本轮询、动画与音乐的完成顺序。探索时轮询文本可能推进主随机数序列，所以两人按键顺序相同，结果仍可能不同。即使游戏状态能复现，录屏也未必逐帧一致。[会话与脚本程序（英文源）](../../../../../remake/docs/application/session-and-programs.md)

<a id="12-调整一段剧情演出或战斗布阵"></a>
<a id="为什么剧情标记推不出完整存档"></a>

## 选起点，先看这次必须保留什么

练习场没有战役存档。想知道读档后那把剑还在不在，得知道谁带着它、装备在哪一格。剧情标记能决定镇上该出现哪些人，却推不出装备槽位、练过的等级、金币、当前 HP、行动队列或随机数状态。

| 要回答的问题 | 每次选一个启动起点 | 能看出什么 |
| --- | --- | --- |
| 一句对白或一组站位对不对？ | `--scenario <path>`，可用 [harbor-arrival（英文源）](../../../../../remake/content/authored/harbor-arrival.json) 或 [early-ranged（英文源）](../../../../../remake/content/authored/early-ranged.json) | 查看独立样例。除非明确指定，否则不会载入私有素材。 |
| 剧情开场对不对？ | `--campaign-field <path>`，可用 [slade-join（英文源）](../../../../../remake/tools/showcase_starts/slade-join.json) 或 [castle-quake（英文源）](../../../../../remake/tools/showcase_starts/castle-quake.json) | 按配置重建在场角色与临时随行者，使用初始属性、固定种子和零金币。此前的成长和购物经历都没带过来。 |
| 某张地图或某场战斗的初始状态对不对？ | `--field <path>` 或 `--battle <path>` | 检查私有内容指定的起点。若改的是上一个场景如何过渡到这里，还得从前面走一遍。 |
| 旧档还能读取吗？ | `--save <seed-copy>` | 直接读取隔离的只读副本。加 `--save-output` 可另写 `staged-save.json`。这条路跳过了标题与女巫菜单。 |

[航前起点（英文源）](../../../../../remake/docs/application/pre-voyage-campaign.md#proposed-non-battle-debug-starts) · [场景设置（英文源）](../../../../../remake/docs/application/pre-voyage-campaign.md#showcase-starts-and-continuity) · [战役标记（英文源）](../../../../../remake/docs/content/campaign-flags.md) · [探索起点（英文源）](../../../../../remake/docs/application/session-and-programs.md#exploration-start-setup)

<a id="3-存档兼容隔离保护与剧情标记-完整存档"></a>
<a id="3-存档兼容隔离保护与剧情标记--完整存档"></a>
<a id="14-核对旧存档或安全测试冷启动续玩隔离副本-vs-完整旅程"></a>

## 重启游戏后，剑还装备着吗？

验证战役改动时，先用 `--entry --journey` 开始一段隔离的旅程。需要带入编号测试档时，加 `--fixture-slot <slotN.json>` 复制一份。记下成员、槽位、装备状态和攻击力。在游戏里保存并正常退出。在同级新运行目录中用 `--entry --continue-journey <first-run>` 重启，到女巫菜单选**继续**。核对刚才记下的值，再试下一步行动。自动化运行始终与玩家日常存档隔离。
[玩家档案、测试档与运行目录（英文源）](../../../../operations/local-private-inputs.md#player-profiles-fixtures-and-runs) · [冷启动续玩步骤（英文源）](../../../../../remake/docs/verification/debug-port.md#development-default)

### 当前支持的常规存读档边界

**现在退出，下次能从这里继续吗？** 离开前请手动保存。若保存不可用，先看自己正处在哪种情况。

- **步行探索时。** 等对话、服务或场景切换结束。乘坐载具时先下来，等队伍停稳，再选**系统菜单 → 保存**。这样会保留原有的撤退返回点，读档后会回到保存时站立的位置。
- **在教堂。** 选择**记录冒险（Record）**，等神父说完话。游戏会按步行探索的条件检查，符合条件才打开保存界面。选好槽位并确认。若该教堂可设为撤退返回点，只有记录成功后才会更新。按返回会回到场地。[场地与教堂的返回规则（英文源）](../../../../../remake/docs/application/opening-session-lifecycle.md#eligibility-and-return-semantics)
- **战役中的普通战斗。** 等敌方行动、动画与行动结算结束。轮到己方单位时，退出指令选择，撤销预览移动，回到本次行动的起始格，在**移动阶段**保存。要离开可选**保存并退出**。这份存档可重复读取，每次都从该单位的移动阶段继续，本轮此前的行动结果都会保留。
- **奖励战（Battle00）。** 即使回到起始格，系统菜单的**保存**和战场上的**选项 → 退出**也都无法中断存档。若中途离开，下次只能读取之前的存档。[奖励战菜单与返回流程（英文源）](../../../../../remake/docs/application/battle00-terminal-design.md#connected-verification)

游戏内**读档**与保存的操作条件相同。从标题界面进入女巫菜单可选**继续（Continue）**。重制版不支持自动存档、云同步、剧情脚本中途挂起或导入原版 Mega Drive SRAM。[各入口的存读档条件（英文源）](../../../../../remake/docs/godot/host-ui.md#access-by-caller)

<a id="修改内容后旧存档会怎样"></a>

### 如果选了继续却读不进去

先核对校验和、格式、内容与规则标识、已安装的名册版本，以及存档需要的定义是否齐全。单看地图名或格式号相同，无法判断是否兼容。

- 新游戏在首次执行 Map3 入场程序前写入 v1 `new-game`。场地保存与教堂记录写入 v6。战斗中，若重建地图会丢失现场布局变化，就用 v7 保留布局。其余战斗档根据单位数据使用 v2、v4 或 v5。[存档格式（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary)
- 区域场地 v1/v3 和较早的名册版本已停止支持。主档不受支持时，既不能覆盖也不能恢复备份。备份不受支持时也不能写入该槽位。请另选新槽位。[格式保护（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#future-shape-protection-and-binary-rollback)
- 覆盖兼容存档会把原主档转为 `.bak` 备份。若主档可读且游戏能识别具体的兼容性冲突，[覆盖提示（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#overwriting-an-incompatible-primary)可让你另存原主档，同时保留现有备份。保留存档原貌，不要手改。

<a id="4-现代调试工具箱-vs-原版-mega-drive-调试模式"></a>
<a id="13-单独检查暴风雨片头第二幕不必重跑第一幕与女巫界面"></a>

## 如果改的是画面或声音

核对暴风雨片头第二幕，可以用已登记的片头素材，选 `--opening-act 2`。这个入口只播指定的一幕（1–4），播完或跳过后进入标题。若要看第一幕如何接到第二幕、标题如何接到女巫菜单，就从 `--entry` 开始。
[片头流程（英文源）](../../../../../remake/docs/application/opening-session-lifecycle.md) · [私有素材选择（英文源）](../../../../../remake/docs/content/metadata/selection.json)

<a id="15-录制无背景音乐保留音效的演示视频"></a>

### 录制只保留音效的演示视频

Windows 调试启动默认使用隐藏桌面和静音的 Dummy 驱动。手动查看加 `--foreground`，非 Windows 平台必须加。录制时用 `--entry --journey --audio --movie`。把音乐设为 0%，保留两路音效并应用，也可以在新旅程启动时用 `--settings` 指定格式 1 的偏好文件。录制生成的 `movie.ogv` 每秒 60 帧，最多 54,000 帧。用 `--entry --continue-journey <first-run>` 接续时，沿用保存的音量，省去 `--settings`，要录制则再次加上 `--audio --movie`。
[仅音效录制（英文源）](../../../../../remake/docs/godot/audio.md#effects-only-recording) · [各路声音的区别](art-and-audio.md)

<a id="明确区分原版-mega-drive-调试模式-现代重制调试工具"></a>
<a id="明确区分原版-mega-drive-调试模式--现代重制调试工具"></a>
<a id="依据与边界"></a>

## 交给同伴复核时写什么？

写清起始样例或隔离存档、这次想改的一处差异、做了什么、预期值与实测值。改练习用剑时附上空手的读数。查存档时说明续玩后第一次能做什么。跳过的步骤也要说清。

本地调试端口默认关闭。发送操作前，先按启动回执和构建信息[核对连接（英文源）](../../../../../remake/docs/verification/debug-port.md#verify-the-operating-connection)。指令送达后，还得看实际状态是否改变。[本地调试（英文源）](../../../../../remake/docs/verification/debug-port.md)和 [Windows 候选包（英文源）](../../../../../remake/docs/windows-local-candidate.md)各有启动说明。[原版 Mega Drive 调试流程（英文源）](../../../contracts/system/debug-control-flow.md)来自静态研究，玩家能否自然触发仍属**未知**。

[战役覆盖（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace) · [三层证据边界（英文源）](../../../documentation-roadmap.md#three-layer-boundary) · [重制设计地图](../../design-map.md) · [本文英文版](../../../synthesis/themes/engine-content-and-debug.md)
