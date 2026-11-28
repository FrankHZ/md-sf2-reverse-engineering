# SF2 重制版 — 上手指南（Quickstart）

> - **Language / 语言：** [English](quickstart.md) | 简体中文
> - **键位与玩法说明：** [玩家操作手册](player-guide.zh-CN.md)（[English Player Guide](player-guide.md)）
> - **内容/代码分工与调试概念：** [现代引擎、内容协作与调试支持](../../docs/design/zh-CN/synthesis/themes/engine-content-and-debug.md)

先按你的身份选一条路线直接跑起来，需要深入细节时再点开对应的英文技术文档。**没有私密战役素材完全不影响构建引擎或游玩公开自制样例。**

| 你想做什么 | 需要准备什么 | 直接跳转 |
| --- | --- | --- |
| **直接试玩已打包的本地 Windows 版** | 解压好的本地候选包目录（含 `Sf2Remake.exe` 及相邻资源） | [路线 A · 已打包玩家](#路线-a--试玩已打包的本地-windows-版) |
| **开发或测试公开自制场景** | Git 仓库 + `uv` + .NET SDK `10.0.204` + Godot `4.7.2` Mono（无需私密输入） | [路线 B · 公共样例开发者](#路线-b--开发或运行公开自制场景) |
| **运行完整私密战役或打包 Windows 候选版** | 路线 B 工具 + 本机忽略配置 `local/private-inputs.ps1` + 已配置的共享素材根目录 | [路线 C · 完整私密内容协作者](#路线-c--使用完整私密战役与本地打包) |

---

## 路线 A · 试玩已打包的本地 Windows 版

无需安装 Git、Python、.NET SDK 或 Godot 编辑器。

1. **解压到独立本地目录**（不要放在任何 Git 仓库内），并保持以下四项位于同一目录：
   - `Sf2Remake.exe`
   - `Sf2Remake.pck`
   - `data_Sf2.Remake.Godot_windows_x86_64/`
   - `content/`
2. **启动 `Sf2Remake.exe`**（双击或在 PowerShell 中运行）。
3. **存档与设置位置：** 默认情况下，偏好设置与编号存档保存在 `%LOCALAPPDATA%/Sf2Remake/saves/local-candidate/`（内分 `sf2-preferences/` 与 `sf2-opening/`）。复制安装目录**不会**一并复制存档。
4. **可选——跨构建共用一份玩家档案：** 若想沿用已有玩家档案（`<operator-root>/local/player-data/saves/<profile>`），在启动命令行里先设置 `SF2_SAVE_ROOT` 为其上级 `saves` 目录、`SF2_SAVE_NAMESPACE` 为 `<profile>`（或在仓库内使用 `remake/tools/select_save_profile.ps1`），再启动 `Sf2Remake.exe`。切勿把存档目录设在安装目录或 Git 仓库内部。
5. **查看键位与操作：** 阅读[玩家操作手册](player-guide.zh-CN.md)，或在游戏内打开 **设置 → 操作 → 操作帮助（Settings → Controls → Help）**。

> **当前可玩范围：** 私密 Windows 候选包**没有渡海前硬性演示墙**；当前连贯主线已覆盖到 **Battle26、首次旱灾状态 Pacalon 城镇与城堡，以及南出 `Map71`**（`Battle27` 及后续章节尚未可玩，详见[重制能力状态（英文源）](capability-status.md#campaign-feature-trace)）。本地私密候选包仅限本机验证，不包含公开分发许可。

---

## 路线 B · 开发或运行公开自制场景

未配置私密输入**不会**阻挡本路线。

### 1. 所需固定工具版本

- **Python 环境：** `uv`（管理锁定依赖环境，请勿把依赖安装到系统 Python）。
- **.NET SDK：** `10.0.204`（由 [`remake/global.json`](../global.json) 锁定）。
- **Godot 编辑器：** `4.7.2-stable` Mono（`4.7.2.stable.mono.official.ed1daf0bf`，由 [`remake/toolchain.json`](../toolchain.json) 锁定）。

### 2. 配置当前命令行并同步依赖

在仓库根目录用 PowerShell 执行。不要提交本机路径，也不要修改系统注册表 `PATH`。

**方式 1 — 纯公开检出（没有 `local/private-inputs.ps1`）：** 直接在当前窗口指定三个绝对路径：

```powershell
$env:DOTNET_BIN = '<dotnet.exe 的绝对路径>'
$env:DOTNET_CLI_HOME = '<共享 dotnet-cli-home 的绝对路径>'
$env:GODOT_BIN = '<Godot_v4.7.2-stable_mono_win64.exe 的绝对路径>'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'

uv sync --locked
```

**方式 2 — 已配置的本机工作区：** 若本机已登记忽略文件 `local/private-inputs.ps1`，直接加载即可：

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv sync --locked
```

### 3. 运行引擎单测并编译 Debug 适配器

以下两条命令均使用锁定模式，**不依赖任何私密输入**，用于核验引擎单元测试与 **Release** 适配器编译：

```powershell
uv run sf2 verify engine
uv run sf2 verify adapter
```

由于 `uv run sf2 verify adapter` 编译的是 **Release** 配置（且直接运行 `$env:GODOT_BIN` 或 `debug_dev.py` 都不会自动编译 C#），启动 Godot 之前必须在 `remake/` 目录下构建 **Debug** 宿主。首次在新检出运行（尚无 `remake/game/.godot/` 导入缓存，或受追踪资源/PO 变更后）还需执行一次无头资源导入（详见[宿主设置（英文源）](verification/host.md)）：

```powershell
Push-Location remake
try {
    & $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode
    & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
} finally { Pop-Location }

# 首次在新检出启动（或受追踪资源/PO 更新后）执行一次导入：
& $env:GODOT_BIN --headless --path remake/game --editor --import --quit
```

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

按[本地私密输入（英文源）](../../docs/operations/local-private-inputs.md#fresh-worktree-setup)从本机登记模板恢复被忽略的 `./local/private-inputs.ps1`（切勿手改权威私密素材目录 `private-media/` 或共享只读输入）：

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv sync --locked
```

受追踪的四角色运行时选包文件 [`remake/docs/content/metadata/selection.json`](content/metadata/selection.json)（`gameplay`、`opening`、`entry`、`display-catalog`）会基于 `$env:SF2_SHARED_INPUT_ROOT` 自动解析完整私密战役资源。

### 2. 编译 Debug 适配器（及首次资源导入）

```powershell
Push-Location remake
try {
    & $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode
    & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
} finally { Pop-Location }

# 首次在新检出启动（或受追踪资源/PO 更新后）执行一次导入：
& $env:GODOT_BIN --headless --path remake/game --editor --import --quit
```

*（仅需核验 Release 编译而不启动 Godot 时，运行 `uv run sf2 verify adapter` 即可。）*

### 3. 普通人工试玩启动（与调试入口分开）

开发态启动**没有默认存档文件夹**——先选定位于 Git 仓库外的玩家档案目录，再把四角色选包写入当前进程环境后正常启动 Godot：

```powershell
& ./remake/tools/select_save_profile.ps1 -ProfileDirectory '<operator-root>/local/player-data/saves/<profile>'

# 将受追踪的四角色媒体选包解析到当前命令行
$media = uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($k in $media.Keys) { [Environment]::SetEnvironmentVariable($k, $media[$k], 'Process') }

& $env:GODOT_BIN --path remake/game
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
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/entry-check' --entry --foreground --audio
```

完整 v2 端口命令、`--journey` / `--continue-journey` / `--fixture-slot` 与 `--movie --audio` 录屏规则见[本地游戏调试端口（英文源）](verification/debug-port.md)。

### 5. 构建本地 Windows 候选包

按[本地 Windows 候选包指南（英文源）](windows-local-candidate.md#build-and-run)执行可复现打包：

```powershell
uv run python -m sf2tool.remake_windows_package `
  --templates "$env:SF2_SHARED_INPUT_ROOT/toolchains/godot-4.7.2/Godot_v4.7.2-stable_mono_export_templates.tpz" `
  --output "$PWD/local/windows-candidate-<label>"
```

每次打包都必须换用全新的 `<label>`（目标目录、ZIP 与日志目录均不可预先存在），并预留约 4.74 GB 以上可用磁盘空间。

---

## 常见报错速查

| 现象 | 常见原因 | 处理方式 |
| --- | --- | --- |
| 找不到 `DOTNET_BIN` / `GODOT_BIN` 或版本不匹配 | 当前命令行未加载本机忽略配置 | 运行 `. ./local/private-inputs.ps1`（或手动指向 `10.0.204` 与 `4.7.2` Mono 绝对路径），并设置 `$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'`。 |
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
