# SF2 重制版 — 上手指南（Quickstart）

> - **Language / 语言：** [English](quickstart.md) | 简体中文
> - **键位与玩法说明：** [玩家操作手册](player-guide.zh-CN.md)（[English Player Guide](player-guide.md)）
> - **内容/代码分工与调试概念：** [现代引擎、内容协作与调试支持](../../docs/design/zh-CN/synthesis/themes/engine-content-and-debug.md)

先按你的身份选一条路线直接跑起来，需要深入细节时再点开对应的英文技术文档。**没有私密战役素材完全不影响构建引擎或游玩公开自制样例。**

| 你想做什么 | 需要准备什么 | 直接跳转 |
| --- | --- | --- |
| **直接试玩已打包的本地 Windows 版** | 解压好的本地候选包目录（含 `Sf2Remake.exe` 及相邻资源） | [路线 A · 已打包玩家](#路线-a--试玩已打包的本地-windows-版) |
| **找铁匠打造武器、取货** | 当前战役，两种渡海方式都可以 | [矮人村](#矮人村) |
| **开发或测试公开自制场景** | Git 仓库 + `uv` + .NET SDK `10.0.405` + Godot `4.7.2` Mono（无需私密输入） | [路线 B · 公共样例开发者](#路线-b--开发或运行公开自制场景) |
| **运行所选私密战役或打包 Windows 候选版** | 路线 B 工具 + 本机忽略配置 `local/private-inputs.ps1` + 已配置的共享素材根目录 | [路线 C · 私密内容协作者](#路线-c--使用完整私密战役与本地打包) |

---

## 路线 A · 试玩已打包的本地 Windows 版

无需安装 Git、Python、.NET SDK 或 Godot 编辑器。

1. **解压到独立本地目录**（不要放在任何 Git 仓库内），并保持以下各项位于同一目录：
   - `Sf2Remake.exe`
   - `Sf2Remake.pck`
   - `data_Sf2.Remake.Godot_windows_x86_64/`
   - `content/`
   - 当前版本另有 `mods/`
2. **双击 `Sf2Remake.exe`** 默认走原版渡海。要启用连续渡海，在 PowerShell 运行
   `& .\Sf2Remake.exe -- --mod continuous-voyage@4`。去掉参数重启即可恢复原版。
   **两种走法都包含矮人村和[结局城堡路线](application/ending-granseal-return.md#walking-to-the-castle)。** 请分开使用存档目录。即使还没到码头，读档也要选相同的战役版本和渡海方式。
   [旧档](application/campaign-ending-publication.md#rollback)请用原构建、原内容和对应存档目录。
   上一版结局包用 `continuous-voyage@3`，旧村庄版用 `continuous-voyage@2`，带组合标记的隧道版用 `continuous-voyage@1` 开启连续渡海。无标记旧档请用原安装版本。存档不会跨版本或渡海方式迁移。
3. **存档与设置位置：** 默认情况下，偏好设置与编号存档保存在 `%LOCALAPPDATA%/Sf2Remake/saves/local-candidate/`（内分 `sf2-preferences/` 与 `sf2-opening/`）。复制安装目录**不会**一并复制存档。
4. **可选——沿用匹配的玩家档案：** 若想沿用已有玩家档案（`<operator-root>/local/player-data/saves/<profile>`），在启动命令行里先设置 `SF2_SAVE_ROOT` 为其上级 `saves` 目录、`SF2_SAVE_NAMESPACE` 为 `<profile>`（或在仓库内使用 `remake/tools/select_save_profile.ps1`），再启动 `Sf2Remake.exe`。切勿把存档目录设在安装目录或 Git 仓库内部。
5. **查看键位与操作：** 阅读[玩家操作手册](player-guide.zh-CN.md)，或在游戏内打开 **设置 → 操作 → 操作帮助（Settings → Controls → Help）**。

### 我手里的版本能玩到哪里？

**本地 Windows 包**读取程序旁的 `content/`。先查看 [`candidate.json`](windows-local-candidate.md#identify-your-build)
中的 `sourceCommit` 和 `sourceDirty`，再向打包者核实是否替换过素材包。仓库改动不会自动更新本地目录。
换版本需另取新导出的私密包，不可公开分发。

**仓库当前选择**包含[四个内容包](content/metadata/selection.json)。
[所选私密内容](application/campaign-ending-publication.md)已覆盖 Battle27、女巫告别和奖励战 Battle00 的结束界面。

**实际验证过哪些片段？** 在 [Battle27 的 Godot 受控实测](application/battle27-tristan-approach.md#bounded-reproduction-and-actual-results)中，
一次进入了移动阶段，另一次在取胜后回到 Map74。后期部分章节只在独立的引擎会话中验证过。
另一次 [Godot 短程实测](application/battle00-terminal-design.md#connected-verification)进入 Battle00，使用 EGRESS 后返回标题。
[分章实测记录](capability-status.md#campaign-feature-trace)和[待验证范围](application/remaining-campaign-risk-baseline.md#risks-in-blocking-order)
仍未证实全程自然取胜、同一存档连续走完后期或在 Godot 中完整演出结局。

---

### 矮人村

1. **先去矮人矿洞（Map30）拿 Dry Stone。** 离开克里德的宅邸后，回帕尔梅西亚西南部（Map68），
   从 (57,25) 向上走一步进矿洞。拿大炮时，记得面向 (8,10) 那一格，选**探索菜单 → 搜索**。矿洞不通矮人村。
2. **回格兰斯开路。** 把石头和秘银（Mithril，可在帕卡隆城堡找到）放在队员背包里，后备队员也行。存在仓库的先从**探索菜单 → 仓库 → 取出**。
   打完赤色男爵，到格兰斯郊野（Map77）河边，**站在 (43,42) 面朝左**，打开**道具**，选持有人，再选**使用道具**，
   确认 Dry Stone。等能走动了，向左走三步就进村了。路会一直开着，石头也还在。
3. **进村找铁匠（Map29）。** 从南门 (15,20) 先向上，再往左上方走，踩 (8,10) 的楼梯。
   换层后向左经过村民，再向下走，右转上楼梯。向左再向上，走 (3,3) 的楼梯。村民挡路就等他走开。
   到铁匠铺后，站在 (38,5) 面朝右交谈。
4. **最多留四单未领。** 依次选持有人、一块完好的秘银、符合条件的转职队员（如 HERO）。交材料和订武器的可以是两个人。
   每件 **5,000 金币**。铁匠在收款时按顾客的职业选定武器。读取付款后保存的进度，成品也不会变。
5. **出村再进。** 从 (38,5) 向左两步、上一步、左一步过楼梯，再向上三步回到格兰斯。向左一步重新进村，再找铁匠交谈。
   原地等、换层、再交谈或读档都不会让武器完工。**先取完再补单**，一旦付款，所有未领的武器都要等下次回村才能拿。
6. **逐件选领取人。** 谁有空位都能领。铁匠按订单格顺序交货，跳过空格。按返回可把这件留到以后再领。背包满了就换人，或退出对话腾一格。
   能用这件武器的人可以当场装备，其他人可以只拿着。旧武器受诅咒卸不下来时，新武器会留在背包里。

[矿洞拾取](application/dwarven-mine-cannon.md#acceptance-and-resources) ·
[进村与存档](evidence/dwarven-village-publication.md#debug-and-save-locations) ·
[铁匠规则](application/dwarven-village-smithing.md#smith-service)

---

## 路线 B · 开发或运行公开自制场景

未配置私密输入**不会**阻挡本路线。

### 1. 所需固定工具版本

- **Python 环境：** `uv`（管理锁定依赖环境，请勿把依赖安装到系统 Python）。
- **.NET SDK：** `10.0.405`（由 [`remake/global.json`](../global.json) 锁定）。
- **.NET 运行时：** 该 SDK 已包含游戏、测试和工具所需的 .NET 10 运行时。
- **Godot 编辑器：** `4.7.2-stable` Mono（`4.7.2.stable.mono.official.ed1daf0bf`，由 [`remake/toolchain.json`](../toolchain.json) 锁定）。

### 2. 配置当前命令行并同步依赖

在仓库根目录用 PowerShell 执行。不要提交本机路径，也不要修改系统注册表 `PATH`。

仅使用公开内容时，在新的 PowerShell 7 窗口指定以下绝对路径。

```powershell
$env:DOTNET_BIN = '<dotnet.exe 的绝对路径>'
$env:DOTNET_CLI_HOME = '<共享 dotnet-cli-home 的绝对路径>'
$env:GODOT_BIN = '<Godot_v4.7.2-stable_mono_win64.exe 的绝对路径>'
& ./src/sf2tool/worktree.ps1 -Public
```

已登记本机模板的协作者可以直接运行 `& ./src/sf2tool/worktree.ps1` 加载工作区配置。

### 3. 运行引擎单测并编译 Debug 适配器

在独立 PowerShell 7 进程按[受控构建步骤](development-and-verification.md#locked-net-workflow)配置隔离目录并编译 Debug。只在首次使用或资源变化时导入。完成后退出该进程，人工试玩另开窗口。
公开场景沿用上面三个路径，在受控命令中加 `-Public`。公开单测和 Release 编译按需选用。

### 4. 启动公开自制场景试玩

完成上述 Debug 编译后，直接用 Godot 打开可见交互窗口（无需私密媒体或玩家存档目录）：

```powershell
& $env:GODOT_BIN --path remake/game -- --authored-package (Resolve-Path -LiteralPath 'remake/content/authored/harbor-arrival.json').Path
```

`remake/content/authored/` 下还有 `garden-watch.json`、`early-ranged.json`、`stone-court.json`、`battle-equipment.json` 等公开样例包可供切换。

**可选——带本地调试端口启动公开样例：**

```powershell
python remake/tools/debug_dev.py --port 42332 --run-dir '<Git 仓库外的全新空目录>' `
  --scenario remake/content/authored/harbor-arrival.json --foreground
```

> **人类看画面/听声音提示：** 为避免自动化检查抢焦点，`debug_dev.py` 在 Windows 上默认运行于**独立隐藏桌面**且使用**静音 `Dummy` 音频驱动**。人工查看画面或手操时请加 `--foreground`，需要听声音再加 `--audio`。`--scenario` 默认不会自动加载私密共享素材（除非显式传入 `--selection` 或 `--shared-root`）。

---

## 路线 C · 使用完整私密战役与本地打包

### 1. 恢复本机工作区配置（私密素材只读）

按[本地配置说明](../../docs/operations/local-private-inputs.md#fresh-worktree-setup)登记模板。人工试玩在新窗口运行 `& ./src/sf2tool/worktree.ps1`。

受追踪的四角色运行时选包文件 [`remake/docs/content/metadata/selection.json`](content/metadata/selection.json)（`gameplay`、`opening`、`entry`、`display-catalog`）会基于 `$env:SF2_SHARED_INPUT_ROOT` 解析所选私密战役资源。
缺少素材包时，先查看[已验证的恢复范围](content/asset-pipeline-workflow.md#from-the-selected-roles-back-to-custody)。

### 2. 编译 Debug 适配器（及首次资源导入）

在独立 PowerShell 7 进程按[受控构建步骤](development-and-verification.md#locked-net-workflow)配置隔离目录并编译 Debug。只在首次使用或资源变化时导入。完成后退出该进程，人工试玩另开窗口。

### 3. 普通人工试玩启动（与调试入口分开）

开发态启动**没有默认存档文件夹**——先选定位于 Git 仓库外的玩家档案目录，再把四角色选包写入当前进程环境后正常启动 Godot：

```powershell
& ./remake/tools/select_save_profile.ps1 -ProfileDirectory '<operator-root>/local/player-data/saves/<profile>'

# 将受追踪的四角色媒体选包解析到当前命令行
$media = uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($k in $media.Keys) { [Environment]::SetEnvironmentVariable($k, $media[$k], 'Process') }

& $env:GODOT_BIN --path remake/game
# 如需连续渡海，在上一行命令末尾加 -- --mod continuous-voyage@4
```

普通启动不会开启本地调试端口（`SF2_DEBUG_PORT` 未设置），且**调试自动胜利（Debug Auto Victory）**默认关闭。

### 4. 启动显式调试起点（严格隔离真实存档）

切勿把 `debug_dev.py` 指向真实玩家档案。每次都指定一个位于 Git 仓库外、**尚不存在的**全新 `--run-dir`，人工观看/听音时加上 `--foreground` 与 `--audio`：

```powershell
# 直接查看暴风雨片头第 2 幕
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/storm-act2' --opening-act 2 --foreground --audio

# 检查只读存档副本（不修改原副本；--save-output 将保存写到日志旁 staged-save.json）
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/save-check' --save '<seed-copy>' --save-output --foreground

# 启动命名受控战役场景（默认初值、0 金币）
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/slade-check' --campaign-field remake/tools/showcase_starts/slade-join.json --foreground

# 完整片头 → 标题 → 女巫入口检查
# 连续渡海可在 --entry、--save 或 --campaign-field 命令末尾直接加 --mod continuous-voyage@4
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/entry-check' --entry --foreground --audio
```

完整 v2 端口命令、`--journey` / `--continue-journey` / `--fixture-slot` 与 `--movie --audio` 录屏规则见[本地游戏调试端口（英文源）](verification/debug-port.md)。

### 5. 构建本地 Windows 候选包

按[本地 Windows 候选包指南（英文源）](windows-local-candidate.md#build-and-run)执行可复现打包：

```powershell
uv run --locked python -m sf2tool.remake_windows_package `
  --templates "$env:SF2_SHARED_INPUT_ROOT/toolchains/godot-4.7.2/Godot_v4.7.2-stable_mono_export_templates.tpz" `
  --output "$PWD/local/windows-candidate-<label>"
```

每次打包都必须换用全新的 `<label>`（目标目录、ZIP 与日志目录均不可预先存在），并预留约 4.74 GB 以上可用磁盘空间。

---

## 常见报错速查

| 现象 | 常见原因 | 处理方式 |
| --- | --- | --- |
| 找不到 `DOTNET_BIN` / `GODOT_BIN` 或版本不匹配 | 当前命令行选错了安装目录 | 按[受控构建步骤](development-and-verification.md#locked-net-workflow)核对绝对路径是否匹配 `remake/global.json` 和 `remake/toolchain.json`。 |
| 点击 New Game 提示 `new-game-content-required` | 当前窗口未加载私密四角色环境变量 | 按路线 C 解析 `sf2tool.remake_media_selection`（需已设 `SF2_SHARED_INPUT_ROOT`），或改走路线 B 启动公开样例包。 |
| 存档或 New Game 拒绝目标路径 | 缺少存档目录、目录位于 Git 仓库或安装目录内，或经过符号链接/目录联接 | 将 `SF2_SAVE_ROOT` 与 `SF2_SAVE_NAMESPACE` 指向 Git 仓库及安装目录之外的真实文件夹（人工游玩可用 `select_save_profile.ps1`）。 |
| `debug_dev.py` 启动后看不到窗口也没声音 | Windows 默认策略（独立隐藏桌面 + 静音 `Dummy` 音频驱动） | 加上 `--foreground` 显示窗口，需要听声音再加 `--audio`。非 Windows 平台必须加 `--foreground`。 |
| `debug_dev.py` 参数报错直接退出 | 目标参数冲突或 `--run-dir` 已存在 | `--run-dir` 必须尚不存在且位于 Git 外；7 个起点参数必须恰好选 1 个；`--save-output` 须配 `--save`；`--journey`/`--continue-journey` 须配 `--entry`；`--fixture-slot` 须配 `--entry --journey` 及 `slotN.json`；`--movie` 须配 `--audio`。 |
| `remake_windows_package` 失败 | 目标目录/日志重名或磁盘剩余空间不足 | 更换全新的 `--output` 名称并确认至少约 4.74 GB 可用空间；排障日志保留在 `local/windows-package/<name>-logs/`。 |
| 退出时出现 ObjectDB 残留警告或偶发原生退出异常 | 已知的 Godot/原生退出边界（[`#1716`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716)，用户已主动停止继续排查，**并非**已证实彻底修复） | 退出前务必先完成存档；存档成功后的退出告警不代表丢档，重启新进程用 Continue 即可核验。 |

---

## 延伸阅读

- [玩家操作手册](player-guide.zh-CN.md)（[English Player Guide](player-guide.md)）—— 键位、菜单、商店/教堂/车队、设置与存读档边界
- [本地 Windows 候选包（英文源）](windows-local-candidate.md) —— 当前打包/运行步骤、档案隔离与历史验收记录
- [现代引擎、内容协作与调试支持](../../docs/design/zh-CN/synthesis/themes/engine-content-and-debug.md) —— 配置/代码分工、确定性与调试工具概念
- [开发与验证（英文源）](development-and-verification.md#locked-net-workflow) —— 锁定 `.NET` 工作流与提交级验证规划器
- [重制能力状态（英文源）](capability-status.md#campaign-feature-trace) —— 当前可玩战役边界总表
