# L2 · 现代引擎、内容协作与调试支持

这份指南面向策划与协作者，帮助你不用先读 C# 源码或底层协议，就能直接回答三个日常问题：**一项改动该改内容配置还是改引擎规则**、**改动如何影响旧存档以及怎样保护存档**、**调试时应该从哪个起点进入**。下文先给出五个真实工作情境的具体做法与边界，再说明职责分工与技术查阅入口。

## 1. 五个常见工作情境

下面每个例子都只使用占位路径（`<runs>`、`<seed-copy>`）或仓库公开样例路径；切勿把自动化调试运行指向真实玩家的日常存档目录。

### 1.1 调整武器数值 vs 改动私密战役装备或新增效果（区分配置档边界）

- **公开独立样例包的实验范围：** 引擎为私密战役实现的规则，**不会**自动变成公开样例包里的通用配置开关。在独立战斗样例包（例如 `remake/content/authored/battle-equipment.json`）中，武器表只开放**非诅咒**武器的 `attackBonus`、射程（`minimumRange`/`maximumRange`，`1`–`3`）与 `classMask`（且连贯样例包不支持自定义武器表）。如果调高或调低某名角色初始已装备武器的 `attackBonus`，还必须同步把该角色的初始 `attack` 改为 `baseAttack` 加上该装备加成，否则载入校验会直接报错。同样，独立样例包的 `items` 条目仅支持恢复、解毒与撤离，不开放任意装备发动法术或诅咒武器。
- **私密战役内容 vs 新增引擎规则：** 完整原版装备机制（如诅咒、特殊攻击概率、按锁定源码推导的商店售价，以及 `Indra Staff`、`Black Ring` 这类按源码形态绑定的发动效果）属于**私密战役管线**。**不要**直接手改权威私密输入，也不要试图在私密商店 JSON 里硬写价格覆盖；涉及私密战役的内容调整必须经由对应的生成工具与校验流程重建。至于两套配置档都尚未支持的新机制（如秘银锻造或未接入的法术家族），则需要先改引擎代码；不支持的能力会在载入阶段或运行触发到对应分支时明确报错，不会静默回退。
- **预期结果与限制：** 符合独立样例包规则的改动会在下次启动对局时生效，不碰 C# 代码也不碰私密数据；私密战役装备若要在战斗演出中显示，仍需对应战斗场景包具备该职业与武器的美术资源。
- **技术来源：** [玩法规则与组合（英文源）](../../../../../remake/docs/domain/gameplay-rules.md) · [配置与信任边界（英文源）](../../../../../remake/docs/content/profiles-and-trust.md) · [战役物品索引（英文源）](../../../../../remake/docs/content/campaign-items.md)。

### 1.2 调整一段剧情演出或战斗布阵

- **测试独立探索或战局布局（公开样例包）：** 若只想快速验证一段对话分支、地形防护或敌我站位，不想牵动私密战役存档，可直接编辑或复制公开样例包（如 `remake/content/authored/harbor-arrival.json` 或 `remake/content/authored/early-ranged.json`），用 `debug_dev.py --scenario <路径>` 启动到一个位于 Git 仓库外的全新临时 `--run-dir`。
- **测试私密战役中段剧情（命名受控起点）：** 若要查看特定战役节点（例如加拉姆卫兵拦截或格兰希尔城堡地震），可用 `debug_dev.py --campaign-field <路径>` 指定现有受控起点（如 `remake/tools/showcase_starts/slade-join.json` 或 `castle-quake.json`）。
- **预期结果与限制：** 命名受控起点会根据声明的剧情标记与地图配置重建在场角色和临时随行，但使用源码默认初始属性、0 金币与固定随机种子——它只能验证当前剧情场景和地图配置，**不能**用来证明自然养成后的队伍数值、自带装备或前期连贯流程。
- **技术来源：** [展示起点与连贯性（英文源）](../../../../../remake/docs/application/pre-voyage-campaign.md#showcase-starts-and-continuity) · [会话与脚本程序（英文源）](../../../../../remake/docs/application/session-and-programs.md#exploration-start-setup)。

### 1.3 单独检查暴风雨片头第二幕（不必重跑第一幕与女巫界面）

- **为何选择此起点：** 只想核对暴风雨片头第二幕的调度或淡入淡出效果时，不必每次重看第一幕、标题与女巫界面。使用 `debug_dev.py --opening-act 2` 搭配全新的 `--run-dir` 和 `--port` 即可直接播放第二幕（通过受追踪的四角色配置 `remake/docs/content/metadata/selection.json` 与本机配置的共享输入根目录自动定位已登记的片头包）。
- **预期结果与限制：** 第 `1`–`4` 幕按正常顺序编号，启动时播放常规片头音乐并从黑屏开始，播完或按跳过（Skip）后进入标题界面。默认在 Windows 隐藏独立桌面、静音（`Dummy` 音频驱动）下运行；需要肉眼看画面或手测跳过时加 `--foreground`，确实要听声音再加 `--audio`。若要核验完整的“第一幕 → 第二幕 → 标题 → 女巫”连贯流程，请换用全新运行目录加 `--entry`——跳过前面段落不代表被跳过的流程已通过检查。
- **技术来源：** [本地游戏调试端口（英文源）](../../../../../remake/docs/verification/debug-port.md#development-default) · [开局会话生命周期（英文源）](../../../../../remake/docs/application/opening-session-lifecycle.md)。

### 1.4 核对旧存档或安全测试冷启动续玩（隔离副本 vs 完整旅程）

- **快速验证只读存档副本：** 先把当前仍受支持的存档复制一份到运行目录之外，再用 `debug_dev.py --save <副本路径>` 启动。游戏会直接恢复该存档局面、跳过标题与女巫界面，且不改动原始副本；若测试中需要验证“保存”输出，可加 `--save-output`，让游戏把新存档写到日志旁的独立 `staged-save.json`。
- **测试完整女巫读档与跨进程续玩：** 若要按真实玩家流程走完女巫选槽、游戏内保存、退出再冷启动读档，先用 `debug_dev.py --entry --journey --fixture-slot <slotN.json>` 把带编号的测试存档复制到全新运行的隔离目录，操作保存并正常退出后，再新建同级 `--run-dir` 并用 `debug_dev.py --entry --continue-journey <首次运行目录>` 续接。
- **预期结果与限制：** `--save` 遇到损坏或不兼容的存档会直接报错拒绝，不会偷偷修补剧情标记，关闭错误面板后该调试实例直接退出。所有自动化调试运行（`local/runs/`）与真实玩家存档目录（`local/player-data/saves/<profile>/`）保持严格隔离。
- **技术来源：** [玩家档案、测试夹具与运行目录（英文源）](../../../../operations/local-private-inputs.md#player-profiles-fixtures-and-runs) · [战斗存读档（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary)。

### 1.5 录制“无背景音乐、保留音效”的演示视频

- **为何需要组合参数：** 默认调试启动使用静音驱动（游戏内音频逻辑和观测照常运行，但没有实际音频输出）。开启视频录制（`--movie`）时，启动器**强制要求**显式加上 `--audio` 启用真实音频驱动，但 `--audio` 本身不会改动游戏内已保存的音量设置。
- **静音 BGM、保留音效的做法：** 可以在游戏内打开 **设置 → 音频（Settings → Audio）**，把**音乐（Music）**设为 **0%**，保持**系统与探索音效**和**战斗音效**为 **100%** 并应用；或者在全新 `debug_dev.py --entry --journey --audio --movie` 启动时，用 `--settings` 传入一份格式 1 偏好模板（`{"formatVersion":1,"musicVolume":0,"systemEffectsVolume":100,"battleEffectsVolume":100}`）。
- **预期结果与限制：** 录制会在 `--run-dir` 下生成 60 fps 的 `movie.ogv`（最长 54,000 帧），可在 Windows 隐藏桌面完成录制。将音乐总线静音后，有限时长乐曲仍会正常汇报播放完成，不会卡住剧情等待。后续若用 `--entry --continue-journey` 接续同一旅程，仍需带上 `--audio`（录视频时再加 `--movie`），且**不要**再传 `--settings`（续接会沿用该旅程已保存的可编辑偏好）。
- **技术来源：** [仅音效录制说明（英文源）](../../../../../remake/docs/godot/audio.md#effects-only-recording) · [本地游戏调试端口（英文源）](../../../../../remake/docs/verification/debug-port.md#development-default)。

## 2. 引擎、内容、状态与呈现的分工

重制版采用“Godot 托管的确定性模块化单体”结构（详见[重制实现架构（英文源）](../../../../../remake/docs/architecture.md)与 [ADR 0019（英文源）](../../../../decisions/0019-state-and-content-driven-remake-engine.md)）。从策划协作角度看，只需记住四块清晰职责：

1. **游戏规则层：** 负责移动消耗、地形防护、物理交战、法术、升级成长、物品与 AI 优先级等纯确定性计算；规则合法性永远不依赖特定测试编号或固定通关剧本。
2. **唯一运行时会话：** 由单一核心会话统一掌管当前全部游戏状态（探索、剧情脚本、商店/教堂/车队服务、战斗行动与存读档），所有玩家操作都要按当前状态版本校验，非法或过期操作直接拒绝，不会留下半套改动或乱跳的随机数。
3. **内容载入与校验：** 在开局前一次性读取外部公开样例包或私密战役资源，核验引用完整性、规则能力支持度与私密来源身份，并把**可复用的静态定义**（地图、角色、装备、法术、脚本）与**单次开局的动态初始值**（当前 HP/MP、剧情标记、站位、随机种子）分开存放。私密开发与本地打包通过受追踪的四角色配置 `remake/docs/content/metadata/selection.json`（`gameplay`、`opening`、`entry`、`display-catalog`）配合本机共享输入根目录（`SF2_SHARED_INPUT_ROOT`）统一选包。
4. **Godot 呈现与输入：** 把键盘、手柄或鼠标输入转成语义游戏指令，负责地图、立绘、界面与音频渲染，并在动画或音轨真正播完时回报完成；界面层不私藏第二套游戏规则或剧情状态。

### “数据驱动”能做什么、不能做什么

- **能做什么：** 在具体配置档实际开放的字段范围内（例如独立样例包的非诅咒武器 `attackBonus`/射程、地形图例、布阵、对话与已支持拾取），可以直接在数据文件中迭代，不必往引擎里塞场景特判分支。
- **不能做什么：** “数据驱动”既不等于“所有设计改动都免写代码”，也不等于“私密战役里已实现的规则都自动开放成公开样例 JSON 开关”。私密战役里的诅咒武器、源码推导售价或特定装备发动效果，必须经由私密内容生成管线与校验边界处理，不能自由手改权威私密输入；至于尚未实现的新机制、新脚本指令或未接入服务（如秘银锻造），则需先修改引擎代码，未受支持的数据会在载入阶段或实际运行触发时明确拒绝，不会静默回退。

### 确定性的真正前提

只有当以下五项前提**全部一致**时，两次运行才会得出完全相同的游戏状态与结果：

1. 完全相同的已校验内容定义与规则版本；
2. 完全相同的初始状态（队伍、血蓝、装备、剧情标记、站位、行动队列）；
3. 完全相同的双路随机种子；
4. 完全相同的已接受**语义指令流——包括逻辑模拟时钟步进、文本轮询以及演出/音乐完成顺序**，而不仅仅是按键或选项顺序相同（例如探索服务步进会推进地图角色动作，文本轮询每次也会推进主随机种子）；
5. 过程中未遇到未支持能力或内容校验报错。

正因为逻辑时钟与完成时机同样属于语义输入，即便初始状态、种子和按键顺序完全一样，只要服务步进时机或演出完成顺序不同，结果仍可能分岔。同样，物理按键时机、窗口焦点、帧率节奏与真实墙钟录屏画面**不会**自动逐帧一致；跨不同引擎版本、修改内容定义后或手工篡改存档内部字段后，也不保证结果一致。

## 3. 存档兼容、隔离保护与“剧情标记 ≠ 完整存档”

### 当前支持的常规存读档边界

**现在退出，下次能从这里继续吗？** 离开前请手动保存。若保存不可用，先看自己正处在哪种情况。

- **步行探索时。** 等对话、服务或场景切换结束。乘坐载具时先下来，等队伍停稳，再选**系统菜单 → 保存**。这样会保留原有的撤退返回点，读档后会回到保存时站立的位置。
- **在教堂。** 选择**记录冒险（Record）**，等神父说完话。游戏会按步行探索的条件检查，符合条件才打开保存界面。选好槽位并确认。若该教堂可设为撤退返回点，只有记录成功后才会更新。按返回会回到场地。[场地与教堂的返回规则（英文源）](../../../../../remake/docs/application/opening-session-lifecycle.md#eligibility-and-return-semantics)
- **战役中的普通战斗。** 等敌方行动、动画与行动结算结束。轮到己方单位时，退出指令选择，撤销预览移动，回到本次行动的起始格，在**移动阶段**保存。要离开可选**保存并退出**。这份存档可重复读取，每次都从该单位的移动阶段继续，本轮此前的行动结果都会保留。
- **奖励战（Battle00）。** 即使回到起始格，系统菜单的**保存**和战场上的**选项 → 退出**也都无法中断存档。若中途离开，下次只能读取之前的存档。[奖励战菜单与返回流程（英文源）](../../../../../remake/docs/application/battle00-terminal-design.md#connected-verification)

游戏内**读档**与保存的操作条件相同。从标题界面进入女巫菜单可选**继续（Continue）**。重制版不支持自动存档、云同步、剧情脚本中途挂起或导入原版 Mega Drive SRAM。[各入口的存读档条件（英文源）](../../../../../remake/docs/godot/host-ui.md#access-by-caller)

### 修改内容后，旧存档会怎样？

存档格式取决于[记录类型（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#future-shape-protection-and-binary-rollback)。新游戏先写入 v1 `new-game` 初始档，再执行一次 Map3 入场程序。场地保存与教堂记录都写入 v6。战斗中，若按存档状态重建地图会丢失现场的布局变化，就用 v7 保留实际布局。其余战斗存档按单位数据使用 v2、v4 或 v5。若 v7 布局数据长度有误，或 v2、v4、v5 中出现布局数据，读档就会失败。[战斗存档格式选择与恢复（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary)

续玩时，游戏会先核对校验和、格式、内容与规则标识以及已安装的名册版本，再替换当前旅程。

- **已退役的格式。** 区域场地 v1/v3 和较旧的名册版本已停止支持。Creed 示例描述的是当时的读档规则。若主档格式不受支持，既不能普通覆盖，也不能用备份恢复。若备份格式不受支持，也无法写入该槽位。请另选新槽位。
- **开发验证起点：** 按[战役标记及分章表（英文源）](../../../../../remake/docs/content/campaign-flags.md)声明会话开始前的状态。验证存读档时，通过游戏正常保存，再用新进程续玩该档。
- **内容变更。** 若内容不兼容或所需定义缺失，游戏会拒绝续玩。覆盖兼容存档会把原主档转为 `.bak` 备份。若主档可读且游戏能识别具体的兼容性冲突，[覆盖提示（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#overwriting-an-incompatible-primary)可让你另存原主档，同时保留现有备份。
- **真实存档与调试隔离：** 玩家日常存档放在 `local/player-data/saves/<profile>/`（迁移前独立备份放 `local/player-data/backups/`），只读回归存档夹具放 `local/player-data/fixtures/<scenario>/slotN.json`，所有自动化调试运行必须落在 Git 仓库外的全新 `local/runs/<owner>/<run>/`。

### 为什么剧情标记推不出完整存档

剧情标记只能决定一张地图**该加载哪套居民、门窗状态或事件分支**，却无法唯一推导：

- 哪件道具在谁的背包或已装备（以及车队仓库、特卖里存了什么）；
- 队伍各人的等级、成长属性、当前 HP/MP、已学法术与金币；
- 当前双路随机种子或一次性战斗掉落记录；
- 正在执行的脚本游标、场上已移动的 NPC 或战斗行动队列。

需要跳到战役中段检查时，请直接引用现有[航前调试起点与展示表（英文源）](../../../../../remake/docs/application/pre-voyage-campaign.md#proposed-non-battle-debug-starts)与[战役 Flag 索引（英文源）](../../../../../remake/docs/content/campaign-flags.md)，不要自己拼凑一套新前置，也不要手工改写已保存快照里的标记（手改快照会破坏地图配置与已捕获现场角色之间的对应关系）。

## 4. 现代调试工具箱 vs 原版 Mega Drive 调试模式

### 重制版现代调试：默认设置、安全边界与真实启动参数

- **普通玩家默认关闭：** 只有进程显式设置环境变量 `SF2_DEBUG_PORT`（`1`–`65535`）时本地调试端口才会开启，且仅监听本机回环 `127.0.0.1`。本地 Windows 导出候选版在显式配置 `SF2_DEBUG_PORT` 与独立 `SF2_SAVE_ROOT`/`SF2_SAVE_NAMESPACE` 后同样可用，但**不代表**任意对外发行包都开放同样能力。
- **`remake/tools/debug_dev.py` 的安全默认：** 每次启动必须指定**恰好一个明确起点**、一个**位于 Git 仓库外且尚不存在的全新 `--run-dir`**（路径中不能含符号链接或目录联接）以及有效 `--port`。在 Windows 上默认运行于**独立隐藏桌面**、开启后台时钟并使用**静音 `Dummy` 驱动**；非 Windows 平台目前必须加 `--foreground`。
- **发语义指令、不是作弊注入器：** v2 端口允许读取实时状态、投影、局部布局与音频（`observe ...`），并提交与正常玩家规则完全一致的语义操作（`field`、`story`、`battle`、`menu`、`opening skip`、`witch skip`），没有中途改血改标记的作弊指令；当后台运行关闭且失焦暂停时，可用 `clock run N` 按 1–120 帧步进推进普通帧时钟。

| 启动起点（每次必选且互斥） | 载入内容 | `debug_dev.py` 中的实际参数组合规则 |
| --- | --- | --- |
| `--save <路径>` | 直接恢复只读存档副本（不经过标题与女巫界面） | 可配 `--save-output` 将保存结果写到日志旁 `staged-save.json`；可配 `--settings`、`--foreground`、`--audio`、`--movie`（须同时加 `--audio`）。 |
| `--scenario <路径>` | 启动独立公开样例包 | 除非显式传入 `--selection` 或 `--shared-root`，否则**不会**自动挂接私密共享媒体；可配 `--settings`、`--foreground`、`--audio`、`--movie`（须加 `--audio`）。 |
| `--field <路径>` / `--battle <路径>` | 独立私密受控探索或战斗起点 | 配置 `SF2_SHARED_INPUT_ROOT` 时自动解析受追踪四角色选包；可配 `--settings`、`--foreground`、`--audio`、`--movie`（须加 `--audio`）。 |
| `--campaign-field <路径>` | 受控完整战役场景起点（如 `slade-join.json`、`castle-quake.json`） | 使用与 New Game 相同的私密选包；按声明的标记建立初始队伍，属性为默认初值、金币为 0。 |
| `--entry` | 显式进入片头 → 标题 → 女巫完整入口流程 | 唯一允许搭配 `--journey`（生成可编辑偏好）或 `--continue-journey <同级首次运行>`（沿用上次运行存档与偏好；与 `--journey`/`--settings` 互斥）的起点。`--fixture-slot <slotN.json>` 必须与 `--entry --journey` 同用。 |
| `--opening-act <1..4>` | 单独播放第 1–4 幕片头后进入标题 | 需要已登记的 `SF2_PRIVATE_OPENING_CONTENT`（由 `selection.json` + `SF2_SHARED_INPUT_ROOT` 解析）；可配 `--foreground`、`--audio`、`--movie`（须加 `--audio`）。 |

### 明确区分：原版 Mega Drive 调试模式 ≠ 现代重制调试工具

原版美版 ROM 内部保留了历史开发入口：`DebugModeBattleTest`、`CheatModeConfiguration` 与 `DebugModeActionSelect`（例如一次性把其余 29 名队友全部加入、把鲍伊属性设为 99 或直接切入战斗测试）。这些内容属于**原版逆向研究证据**，记录在[原版调试控制流合同（英文源）](../../../contracts/system/debug-control-flow.md)中，其正常玩家可达性、界面呈现与运行后果大多为**未知**——它们**不是**重制版的现代调试功能，也不要求重制版向玩家开放作弊菜单。

## 5. 分层追踪速查表（设计问题 → 机制切片 → 技术来源）

| 策划关心的问题 | 对应机制切片 | 权威英文技术来源 | 当前支持与明确限制 |
| --- | --- | --- | --- |
| 改配置还是改引擎代码？ | 内容校验、配置档与确定性规则 | [玩法规则（英文源）](../../../../../remake/docs/domain/gameplay-rules.md) · [配置与信任（英文源）](../../../../../remake/docs/content/profiles-and-trust.md) · [战役物品（英文源）](../../../../../remake/docs/content/campaign-items.md) | 仅可在对应配置档实际开放的字段内修改（如独立样例包非诅咒武器的 `attackBonus`/射程及同步初始 `attack`）；私密战役道具与售价须经所属生成管线重建，不可手改权威输入；不支持的能力在载入或运行触发时拒绝。 |
| 谁管状态、确定性靠什么？ | 单一核心会话、模块化单体与可抛弃呈现层 | [实现架构（英文源）](../../../../../remake/docs/architecture.md) · [ADR 0019（英文源）](../../../../decisions/0019-state-and-content-driven-remake-engine.md) · [会话与程序（英文源）](../../../../../remake/docs/application/session-and-programs.md) | 仅在内容、规则版本、初始状态、随机种子及包含逻辑时钟与演出/音乐完成顺序在内的完整语义指令流全一致时保证确定性；物理按键时机、焦点、帧节奏、录屏画面、跨版本或手工改档均不保证一致。 |
| 旧存档兼容与怎样防覆盖？ | 场地与战斗快照、档案隔离 | [场地保存条件（英文源）](../../../../../remake/docs/application/opening-session-lifecycle.md#eligibility-and-return-semantics) · [支持的格式（英文源）](../../../../../remake/docs/application/battle-save-and-continue.md#future-shape-protection-and-binary-rollback) · [本地私密输入（英文源）](../../../../operations/local-private-inputs.md#player-profiles-fixtures-and-runs) | 核对记录类型与已安装的名册版本。若主档或备份格式不受支持，请另选新槽位。 |
| 调试从哪起、怎么隔离与录屏？ | 本地 v2 端口、`debug_dev.py`、仅音效录屏与本地导出 | [调试端口（英文源）](../../../../../remake/docs/verification/debug-port.md) · [航前调试起点（英文源）](../../../../../remake/docs/application/pre-voyage-campaign.md#proposed-non-battle-debug-starts) · [音频录制（英文源）](../../../../../remake/docs/godot/audio.md#effects-only-recording) · [Windows 候选包（英文源）](../../../../../remake/docs/windows-local-candidate.md) | 玩家默认关闭；Windows 默认隐藏桌面 + 静音；起点互斥、无作弊改值指令；非 Windows 须 `--foreground`；录屏上限 54,000 帧 @ 60 fps 且须配 `--audio`。 |
| 原版 ROM 里的调试菜单呢？ | 原版静态调试控制流合同 | [原版调试控制流（英文源）](../../../contracts/system/debug-control-flow.md) | 仅属**已确认静态**原版结构证据；自然触发、界面与运行效果仍为**未知**，与重制现代调试完全分立。 |

## 依据与边界

- **证据含义**：**已确认**代表有明确静态源码、实现或运行观察支撑；**未知**代表尚未证实的原版或运行边界（例如原版 ROM 调试可达性、人耳听感验收、从未激活隐藏窗口的被动启动表现等）。详见[三层证据边界（英文源）](../../../documentation-roadmap.md#three-layer-boundary)。
- **范围说明**：当前实际可玩战役边界以[重制能力状态（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)为准。本页定位为策划与协作者的 L2 导航入口，不替代完整人类快速上手手册（`#2385`）、批量工程文档瘦身（`#2383`）或界面交互 L2 总览（`#2386`）。
- **发布边界**：本入口的权威源维护于主仓（`#2358`），Wiki 副本经独立评审后的发布流程同步。返回[重制设计地图](../../design-map.md)，或对照[英文规范源](../../../synthesis/themes/engine-content-and-debug.md)。
