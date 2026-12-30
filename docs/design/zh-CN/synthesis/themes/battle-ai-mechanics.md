# L2 · 战斗 AI 机制拆解

本页完整拆解美版《光明力量 II》（*Shining Force II*）敌方（及 AI 托管己方）单次行动回合的决策机制，从整轮开始时的区域检测一路追踪至激活、待机、AI 指令集分发、打分、双随机流裁定、临时地形寻路与退出清理。所有原版机制均绑定已验证的 68000 反汇编源码基线（`SF2DISASM` 提交 `c834c652b6862bc5679fd7f69a38a7093206efc6`）与 H2/H3 测试夹具。玩家侧出手顺序、行动提交与真实伤害公式请对照[战术战斗循环](tactical-battle-loop.md)与[核心战斗数值与成长速查](battle-numbers.md)。

## 1. 决策执行流水线总览

**已确认**（覆盖 `code/gameflow/battle/ai` 全部 26 个汇编文件、5,991 行源码）：AI 回合不运行多步博弈搜索或小队协同规划。整轮准备阶段与 `StartAiControl` 会将当前行动单位送过一条顺序闸门链，只要任意分支接管本次行动，流水线便立即结束。

```mermaid
flowchart TD
    R["整轮准备：ActivateEnemies 与 TriggerRegionsAndActivateEnemies"] --> S["进入 StartAiControl"]
    S --> SW{"AI 指令集 15 SWARM 且满血并处于第 16/20/22 战？"}
    SW -->|"已击倒计数未达阈值"| SWW["强制待机并终止移动路径"]
    SW -->|"满足条件或非 SWARM"| REG{"配置了触发区域且尚未激活？"}
    REG -->|"未激活"| STB["执行待机巡逻 RNG(8) -> 强制行动为待机"]
    REG -->|"已激活或无区域限制 (15/15)"| SP{"是否特殊攻击者？（Prism Flower 93、Zeon Guard 38、Burst Rock 32）"}
    SP -->|"射线型敌人 93 / 38"| LA["仅检测己方射线 -> 选定行动 6 激光或待机"]
    SP -->|"Burst Rock 32（自爆石）"| BR["全员 B_ROCK 范围检测 -> 思考随机 RNG(6)=4 自爆，否则 Move1+待机"]
    SP -->|"常规敌人"| ORD["若主跟随目标已倒下则提升副移动指令"]
    ORD --> PREP["寻路准备模式：施加临时地形雕刻（第 6–7 位）"]
    PREP --> CMD["AI 指令集循环：ExecuteAiCommand（首个成功即停）"]
    CMD -->|"攻击 / 治疗 / 辅助"| ACT["行动筛选、估伤打分、4×4 优先级脚本、双随机流与平分决胜"]
    CMD -->|"移动 / 移动指令"| MOV["生成移动路径（常规、封锁不可达或全封雕刻）"]
    SWW --> CLN["退出清理：所有出口一律清除临时地形阻挡位 6–7"]
    STB --> CLN
    LA --> CLN
    BR --> CLN
    ACT --> CLN
    MOV --> CLN
```

按职责边界，整条流水线分为两层：

1. **激活、分波与阵位控制层（AI 指令集分发之前）：** 触发多边形、隐藏/重生波次、待机巡逻、击杀阈值 `SWARM` 等待、特殊攻击者截胡、移动指令提拔以及寻路前的临时地形雕刻。这一层决定敌人**何时进入交战**以及**允许在多大范围内活动**。
2. **行动选择层（AI 指令集内部）：** 16 套 AI 指令集序列、法术/道具筛选器、轻量估伤模型、4×4 难度×激活列优先级脚本矩阵、治疗/辅助放行闸门、双随机流类别抽签以及目标平分决胜。这一层决定已激活的敌人**本回合执行哪条命令、选中哪名目标**。

## 2. 激活、分波与阵位控制机制

**已确认**（遍历全部 45 场美版战斗编成 `BattleSpriteset00` 至 `BattleSpriteset44`）：全流程共声明 **500** 个己方布阵模板、**627** 个敌方配置单位、**133** 个 AI 触发区域与 **37** 个 AI 路径点。下表汇总全作 45 战在分波门控与移动指令上的完整分布：

| 全流程 45 战 / 627 敌分波与编排指标 | 实证计数 | 占比 / 范围 | 各战斗编成精确分布 |
| --- | ---: | --- | --- |
| 至少配置 1 个 AI 触发多边形的战斗 | 40 / 45 | 88.9% | 全作仅第 02、16、20、22、39 战零区域 |
| 使用 AI 触发区域或 `SWARM` 击杀阈值的战斗 | 43 / 45 | 95.6% | 第 16、20、22 战正好是全部 3 场 `SWARM` 战；仅第 02 与第 39 战两者皆无 |
| 受至少 1 个 AI 触发区域门控的敌方单位 | 301 / 627 | 48.0% | 223 个仅主区域 + 78 个主副双区域 |
| 受 AI 指令集 15 `SWARM` 门控的敌方单位（均配 `15/15` 无区域） | 20 / 627 | 3.2% | 第 16 战 8 名、第 20 战 3 名、第 22 战 9 名 |
| 合计被空间或击杀波次暂缓出击的敌人 | 321 / 627 | 51.2% | 在被触发或受伤前不进入常规交战 |
| 开战即自由行动（既无区域门控也非 `SWARM`）的敌人 | 306 / 627 | 48.8% | 共 `326` 名敌人为 `15/15` 无区域，扣除 20 名 `SWARM` 后剩 306 名首发单位 |
| 带有明确主移动指令（Move Order）的敌人 | 312 / 627 | 49.8% | 191 名 `FOLLOW_ENEMY`（含 3 条槽位 16 的 `144\|0` 编码）、79 名 `FOLLOW_TARGET`（76 名盯鲍伊、3 名盯莎拉）、42 名 `MOVE_TO` 路径点 |
| 配有副移动指令作为后备方案的敌人 | 28 / 627 | 4.5% | 主跟随目标倒下时自动提拔（21 条 `FOLLOW_ENEMY`、6 条 `FOLLOW_TARGET`、1 条 `MOVE_TO`） |
| 声明了至少 1 个 AI 路径点的战斗 | 34 / 45 | 75.6% | 全作共 37 个锚点坐标（单场 `0–2` 个；第 00、29、43 战各声明 2 个） |
| 非开场出场模式（`HIDDEN` / `RESPAWN \| HIDDEN`） | 34 / 627 | 5.4% | 25 名 `HIDDEN` 伏兵（分布于第 15、30、35、38、42、44 战）+ 9 名模式 3 `RESPAWN \| HIDDEN`（仅第 44 战） |

按区域数量统计，配置最密集的是 **Battle 44（Fairy Woods 计时试炼）**，单场包含 **14 个 AI 触发区域**、**5** 名 `HIDDEN` 伏兵以及全作仅有的 **9** 个模式 3 隐藏重生槽位；其次是 **Battle 34（Cameela，6 个区域）**，以及并列 **5 个区域** 的 **Battle 18（塔罗斯神殿）** 与 **Battle 41（古塔外）**。

### 2.1 AI 触发多边形（附 Battle 01 实例）

**已确认**（见 `battleloop/triggerregions.asm`）：每个 AI 区域占 12 字节，支持两种几何形状——**类型 3**（三角形）与**类型 4**（沿顶点 2–4 对角线拆成两个三角形的四边形）。每轮回合开始时，`ActivateEnemies` 调用 `TriggerRegionsAndActivateEnemies`，经 `AreAnyAlliesInTriangle` 对场上每名存活己方单位做边线包含检测（边界线上同样算命中）。一旦触发即置位持久战斗标志（`F90`–`F105`，全新开战时清零），并激活绑定该区域索引的所有敌人。

**Battle 01（古塔）** 展示了重叠凸多边形如何拆分完全同质的敌人：场上 6 只 Gizmo 属性一致（5 HP、7 ATT、5 DEF、5 AGI、5 MOV、悬浮移动），但三块重叠四边形将它们划入不同唤醒组：

| Battle 01 触发区域 | 四边形顶点 `(x, y)` | 绑定此区域的敌人 | 踏入后的激活效果 |
| --- | --- | --- | --- |
| 区域 0（西侧斜楔） | `(0,0) → (0,19) → (15,7) → (15,0)` | 敌 5（`ATTACKER2`，位于 `(6,5)`） | 仅踏入西翼时唤醒 1 只 Gizmo |
| 区域 1（东侧斜楔） | `(0,0) → (0,7) → (15,19) → (15,0)` | 敌 3–4（`ATTACKER1` `(8,3)`、`ATTACKER2` `(9,5)`） | 仅踏入东翼时唤醒 2 只 Gizmo |
| 区域 2（北侧横截线） | `(0,0) → (0,12) → (15,12) → (15,0)` | 敌 0–2（三只 `ATTACKER1`：`(7,3)`、`(9,4)`、`(6,4)`） | 跨过 `y <= 12` 唤醒后排三只；站到 `(8,12)` 时同时触发全部 3 块区域 |

**已确认**（受控运行实测）：鲍伊（Bowie）、莎拉（Sarah）与 Chester 起始位于 `(8,18)`、`(9,18)`、`(7,18)`，落在三块区域之外（`regionFlags: [false, false, false]`）。将鲍伊移至 `(8,12)` 会踩中区域 2 南边线并同时身处区域 0 与区域 1 内，使三项区域标志全变为 `true`，并点亮全部 6 只 Gizmo 的主激活位（`sf2-battle01-region-activation-v1`，`tests/fixtures/h3/battle01-region-activation-v1.json`）。配套的副区域受控实测同时验证：触发敌人的副区域时会一并置位主/副激活位（`bitfield 8291`，`sf2-battle01-secondary-activation-v1`，`tests/fixtures/h3/battle01-secondary-activation-v1.json`）。自然多回合下的 Battle 01 完整路线仍为**未知**；参见[Battle01、Taros 与棋盘](../analyses/battle-design-analysis-pilot.md#battle01让小队彼此照应)。

### 2.2 未激活时的待机巡逻

**已确认**（静态源码）：配置了触发区域（`!= 15`）但尚未激活的敌人，会先经 `StartAiControl` 进入 `DetermineAiStandbyMovement`，随后行动字段仍被强制写为 `STAY`。系统先以思考随机流抽取 `RNG(8)`：掷出 `2`、`4`、`6` 时直接原地不动，其余五个值（`0, 1, 3, 5, 7`）进入 `ValidateAiStandbyEligibility`。

该 16 态资格表检查「主指令、副指令、主触发区、副触发区」四个布尔位，静态输出为 **11 种原地待机**、**4 种常规巡逻移动** 与 **1 种移动指令巡逻**。常规巡逻分支读取单位内存字节（低 4 位保存 `3` 或 `4` 步模式，首次由 `RNG(2)` 初始化；高 4 位记住上次相对偏移索引并在下次抽签排除，防止在两格间反复横跳），围绕出生坐标在 3 点三角 `(0,-1), (-1,1), (1,1)` 或 4 点十字环内移动一格。由于行动保持 `STAY` 而移动路径被保留，单位仅原地踱步，不会主动攻击或追击。

以全作 627 条零售敌方记录对照该 16 态表：301 名区域门控敌人中共有 **125 名（41.5%）** 不带任何移动指令，可在待机期间随机踱步（103 名仅主区域 + 22 名双区域）；其余 **176 名** 因带有主移动指令而原地静默。全作 **0 / 627** 敌人命中唯一会触发缺陷分支的 `(primaryOrder=true, secondaryOrder=false, primaryTrigger=false, secondaryTrigger=true)` 组合。自然游玩中的待机巡逻实际频次仍为**未知**。

### 2.3 击杀阈值涌入（SWARM：第 16、20、22 战）

**已确认**（静态源码）：在三场零区域且使用 **AI 指令集 15（`SWARM`）** 的战斗中，`StartAiControl` 会在触发区域之前先检测涌入等待。`SWARM` 单位**仅在同时满足三个条件时**原地等待（强制 `STAY` 并终止移动串）：自身满血（`currentHP == maxHP`）、当前战斗为 `16`、`20` 或 `22`、且其槽位阈值字节非零并大于 `CountDefeatedEnemies` 的返回计数：

| 战斗编号与名称 | `SWARM` 单位 / 敌方总数 | 完整槽位阈值表（`槽位 0..N-1`） | 实际被计数槽位（`CountDefeatedEnemies`） | 因己方长度缺陷被漏计的敌方槽位 |
| --- | ---: | --- | --- | --- |
| `16` Kraken | 8 / 11 | `5, 4, 2, 2, 3, 0, 0, 4, 1, 3, 0`（头部槽位 0 阈值为 `5`） | `128..138`（检测 11 次，覆盖全部 11 敌） | 无（`allies = 12 → 11` 次循环刚好覆盖全员） |
| `20` Harpy Pond（鹰身女妖之池） | 3 / 12 | `3, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 1`（鹰身女妖 128/134/139） | `128..138`（检测 11 次） | 敌 `139`（本身阈值为 `1` 的鹰身女妖）被排除在外 |
| `22` Chessboard（国际象棋盘） | 9 / 16 | `0, 0, 0, 6, 1, 3, 0, 1, 3, 6, 6, 1, 0, 3, 3, 0`（三档阈值 `1 / 3 / 6`） | `128..138`（检测 11 次） | 敌 `139..143`（五名兵，含两名开局活跃的 set-7 兵）阵亡不计入总数 |

由于条件判定依赖 `currentHP == maxHP`，蹭伤等待中的 `SWARM` 单位即可使其在下回合立刻解除等待；反之若敌方治疗将其补回满血且总击倒数仍低于阈值，该单位可重新进入等待（静态代码**已确认**，自然多回合重入等待仍为**未知**）。详见[Battle22 SWARM 规则（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md#zero-regions-swarm-count-and-re-waiting)。

### 2.4 移动指令与临时地形雕刻

**已确认**（静态源码）：每条敌方记录都存有主移动指令（`NONE = 0xFF`、`MOVE_TO = 0x40 | pointIndex`、`FOLLOW_ENEMY = 0x80 | enemySlot` 或 `FOLLOW_TARGET = 0x00 | allyId`）以及可选的副移动指令。寻路准备前，若主跟随目标已阵亡，`StartAiControl` 会把副指令提拔为主指令并将副指令清为 `NONE`。

为了在不改动永久地形的前提下约束守点与护卫走位，`StartAiControl` 与 `aiCommand_MoveOrder` 会在 48×48 战场地形数组的指定格上临时置位**第 6、7 位**（永久阻挡 `0xFF` 不受影响），并在**所有退出路径（`@Done`）无条件清除这两位**：

- **`regular`（模式 0）：** 标准寻路，不施加临时阻挡。
- **`block-non-movable`（模式 1——`HEALER3/4`、`ATTACKER3`、`SUPPORT`）：** 以主移动指令目的地为中心构建移动网格，把不可达格标上第 6–7 位，并叠加象限遮罩（四块方向矩形中封死三块，仅留朝向目的地的通道；实测 bit 0 = 目的地在左、bit 1 = 目的地在下，与源码注释相反）。阻挡辅助函数仅读取主指令，忽略只有副指令的情况。
- **`block-and-carve`（模式 2——`HEALER5/6`、`CRITICAL`、`LEADER`）：** 先把全图所有非永久地形全部标为临时阻挡，再围绕移动指令锚点雕刻放开 **曼哈顿距离 0–2 环**（`1 + 4 + 8 = 13` 格）；若该单位记录了上一个交战目标，则走牵绳追击变体，放开 **0–4 环**（`13 + 12 + 16 = 41` 格）。

## 3. AI 指令集、打分、难度矩阵与行动裁定

通过 `SWARM`、激活/待机、特殊攻击者、副指令提拔与寻路准备后，`StartAiControl` 顺序遍历该单位的**AI 指令集（Commandset）**——由 `ExecuteAiCommand` 逐项分派——并在**第一条返回成功的命令处终止循环**。

### 3.1 16 套 AI 指令集与全流程实装分布

**已确认**（源自 `data/battles/global/aicommandsets.asm` 与 45 战编成普查）：引擎定义 16 条 AI 指令集指针（配 18 字节寻路模式表），AI 托管的己方单位一律走指令集 `6`（`ATTACKER1`）。全作 **627** 名实装敌人中，有 **6 套指令集零使用（`0 / 627`）**，而 `ATTACKER1/2/3`（`442` 名，70.5%）加上 `SENTRY`（`59` 名，9.4%）合计覆盖 **501 / 627（79.9%）**：

| 编号 | 枚举名 | 顺序命令链（首个成功即停止） | 寻路准备模式 | 实装敌人数（共 627） | 占比 |
| ---: | --- | --- | --- | ---: | ---: |
| `0` | `HEALER1` | `HEAL1 → SUPPORT → ATTACK1 → MOVE1 → STAY` | Regular | 16 | 2.6% |
| `1` | `HEALER2` | `MOVE_ORDER1 → HEAL1 → SUPPORT → ATTACK1 → MOVE2 → STAY` | Regular | 0 | 0.0% |
| `2` | `HEALER3` | `HEAL2 → MOVE_ORDER4 → SUPPORT → ATTACK3 → MOVE2 → STAY` | Block-non-movable | 37 | 5.9% |
| `3` | `HEALER4` | `HEAL2 → MOVE_ORDER4 → SUPPORT → ATTACK3 → MOVE1 → STAY` | Block-non-movable | 7 | 1.1% |
| `4` | `HEALER5` | `HEAL3 → MOVE_ORDER5 → SUPPORT → ATTACK2 → MOVE3 → STAY` | Block-and-carve | 11 | 1.8% |
| `5` | `HEALER6` | `HEAL3 → MOVE_ORDER5 → SUPPORT → ATTACK2 → MOVE3 → STAY` | Block-and-carve | 0 | 0.0% |
| `6` | `ATTACKER1` | `ATTACK1 → HEAL1 → SUPPORT → MOVE1 → STAY` | Regular | 250 | 39.9% |
| `7` | `ATTACKER2` | `MOVE_ORDER1 → ATTACK1 → HEAL1 → SUPPORT → MOVE1 → STAY` | Regular | 58 | 9.3% |
| `8` | `SENTRY` | `ATTACK1 → HEAL1 → SUPPORT → STAY` | Regular | 59 | 9.4% |
| `9` | `ATTACKER3` | `MOVE_ORDER3 → ATTACK3 → HEAL2 → SUPPORT → MOVE_ORDER4 → MOVE2 → STAY` | Block-non-movable | 134 | 21.4% |
| `10` | `INACTIVE1` | `STAY` | Regular | 0 | 0.0% |
| `11` | `INACTIVE2` | `STAY`（复用 `AiCommandset10`） | Regular | 0 | 0.0% |
| `12` | `SUPPORT` | `MOVE_ORDER4 → SUPPORT → ATTACK3 → HEAL2 → MOVE1 → MOVE2 → STAY` | Block-non-movable | 0 | 0.0% |
| `13` | `CRITICAL` | `MOVE_ORDER5 → ATTACK2 → HEAL3 → SUPPORT → MOVE_ORDER2 → MOVE3 → STAY` | Block-and-carve | 0 | 0.0% |
| `14` | `LEADER` | `MOVE_ORDER5 → ATTACK2 → HEAL3 → SUPPORT → MOVE_ORDER2 → MOVE3 → STAY`（复用 `AiCommandset13`） | Block-and-carve | 35 | 5.6% |
| `15` | `SWARM` | `MOVE_ORDER1 → ATTACK3 → HEAL2 → SUPPORT → MOVE_ORDER2 → MOVE2 → STAY` | Regular | 20 | 3.2% |

两条关键机制特征决定了这些指令集的实际行为：
- `SENTRY`（`8`，59 名敌人）实现原地固守的方式就是**不含任何 `MOVE` 命令**（`ATTACK1 → HEAL1 → SUPPORT → STAY`）。
- `ATTACKER2/3`、`LEADER` 与 `SWARM` 均将 `MOVE_ORDER` 置于独立 `ATTACK` **之前**，且 `aiCommand_MoveOrder` 在生成纯移动串（`STAY` + 移动路径）前会先尝试攻击机会。`ExecuteAiCommand` 处理命令值 `0–7`、`10–14` 与 `16–19`；保留值 `8, 9, 15` 及未知值直接返回而不选定行动。

### 3.2 AI 估伤模型与真实战斗结算的差异

**已确认**（静态源码）：AI 评估候选目标时不调用战斗演出的真实伤害例程，而是对每个可达目标或范围中心使用轻量确定性估伤：

| 攻击类别 | AI 静态估伤公式 | 与真实战斗结算的差异 |
| --- | --- | --- |
| 普通物理攻击 | `floor(max(currentATT - currentDEF, 1) × landMult / 256)`，其中 `landMult` 为 `256`（地形 0）、`230`（地形 1）或 `205`（地形 2+） | 先截断保底 1 **再**乘地形系数，导致 `1 × 230 >> 8 = 0`、`1 × 205 >> 8 = 0`（估出 **0** 伤，而真实结算保底打 1）；不含伤害浮动、闪避、会心、二连击与反击 |
| 法术 / 物品法术 | 从法术定义基础威力出发，仅套用抗性系数：小抗 `-floor(power/4)`、大抗 `floor(power/2)`、弱点 `+floor(power/4)` | 不走真实法术伤害浮动与异常触发；范围法术直接将每名受击目标的优先级得分相加 |

两条路径均将预测剩余 HP 截断至不小于 `0`（`r = max(0, currentHP - estimate)`），再送入下方目标优先级脚本表。

### 3.3 4×4 难度与激活列脚本矩阵

**已确认**（静态源码，见 `code/gameflow/battle/getdifficulty.asm`、`ai/command/attack/prioritizetargets.asm` 与 `battleloop/initializecombatants.asm`）：`GetDifficulty` 将 `F78 + 2 × F79` 组合为 `0..3`（对应 `NORMAL`、`HARD`、`SUPER`、`OUCH`），同时决定 16 指针表 `pt_TargetPriorityScripts` 的行索引（`difficulty × 4 + activationColumn`）以及 `AdjustEnemyBaseAttForDifficulty` 的敌方基础攻击倍率。

在全作 627 名实装敌人中，激活列（`enemydefs.asm` 的 `PRIORITYMOD_0`–`3`）高度集中在**第 2 列**：
- **第 0 列：** `5 / 627`（**0.8%**）——2 种敌人定义（`DARK_SMOKE`、`WILLARD`）。
- **第 1 列：** `28 / 627`（**4.5%**）——11 种敌人定义（含 `KING`、`KRAKEN_HEAD` 等）。
- **第 2 列：** **`539 / 627`（`86.0%`）**——103 种敌人定义中的 79 种，**外加全部 AI 托管己方单位**（己方强制使用第 2 列）。
- **第 3 列：** `55 / 627`（**8.8%**）——11 种敌人定义（以牧师、主教等治疗单位为主）。

| 美版难度（`F78 + 2×F79`） | 第 0 列（0.8%） | 第 1 列（4.5%） | 第 2 列（86.0% + 己方） | 第 3 列（8.8%） | 装备前敌方基础 ATT（`Q(a) = floor(5a/4)`） | 对全作敌人的机制变化 |
| --- | :---: | :---: | :---: | :---: | --- | --- |
| `0` Normal | 脚本 1 | 脚本 2 | **脚本 3** | 脚本 4 | `Q(a)`（乘一次） | **86.0% 敌人**逐目标掷 `RNG(3)`：1/3 走斩杀打分，2/3 按 `max(19 - 2×moveCost, 1)` 选近身目标 |
| `1` Hard | 脚本 1 | 脚本 2 | **脚本 1** | 脚本 4 | `Q(a)`（乘一次） | 基础 ATT 不变，仅将 **86.0% 敌人**从脚本 3 切为确定性斩杀（`+15`）+ 重复目标（`+2`） |
| `2` Super | **脚本 2** | **脚本 2** | **脚本 2** | **脚本 2** | **`Q(Q(a))`（乘两次）** | 全部 4 列合并为全残血集火（`脚本 2`），同时连续两次应用 `5/4` 基础 ATT（装备前约 1.56 倍） |
| `3` Ouch | **脚本 2** | **脚本 2** | **脚本 2** | **脚本 2** | **`Q(a)`（仅乘一次）** | 与 `Super` 共享完全相同的全员脚本 2 选敌表，但基础 ATT 仅乘一次 `5/4`（低于 `Super`） |

设 `L = 1 + 15 × [r == 0]`、`P = 2 × [目标 == AI_LAST_TARGET]`，四套脚本的单目标打分为：
- **脚本 1：** `L + P`（非混乱己方再叠加 `0..4` 职业修正）。
- **脚本 2：** `L + P + [3r <= currentHP] + [5r <= maxHP]`（外加己方职业修正）。两条阈值比较均含等于（`<=`），与源码注释中的「小于」相反。
- **脚本 3：** 对每个目标掷 `RNG(3)`；`0` 得 `L`，`1` 或 `2` 得 `max(19 - 2 × movementCost, 1)`，不含重复目标加分与职业修正。
- **脚本 4：** `L + [5r <= maxHP]`，不看重复目标记忆，也不加职业修正。

**已确认**（`Super` 与 `Ouch` 攻击倒挂成因）：`AdjustEnemyBaseAttForDifficulty` 执行 `cmpi.w #DIFFICULTY_SUPER,d1` 后紧跟**两条连续相等跳转（`beq.s @Continue`、`beq.w @Done`）**。第二条 `beq` 复测的是同一 Z 标志位，因此 `@Done` 不可达，`@Continue` 中的 `floor(5a/4)` 在**全部四个难度**上均会执行。随后第二次 `cmpi.w #DIFFICULTY_SUPER,d1` 仅在 `difficulty == 2`（`Super`）时重复执行第二遍 `floor(5a/4)`。完整自然游玩下各难度的体感强弱仍为**未知**。

### 3.4 治疗、辅助与特殊攻击者规则

**已确认**（静态源码）：非攻击命令与特殊敌人使用独立放行条件，不走通用攻击打分：

- **治疗（`aiCommand_Heal`）：** 混乱施法者直接退出。系统最先检查**治愈之雨（Healing Rain，`ITEM 8`）**并绕过常规 AI 使用位——前提是 0 号敌方槽位（`COMBATANT_ENEMIES_START`）跌至半血及以下（`2 × HP <= maxHP`）。全部 103 种敌人定义中，`BLUE_SHAMAN_0`（敌 102）是**唯一**携带治愈之雨的定义，实装于 Battle 43（15 号位，编成另带一件治愈之雨，0 号位为泽翁 Zeon）与 Battle 44（1 号位，0 号位为 `BUBBLING_OOZE`）。否则仅接受 `HEAL`（至少 3 MP）或 `AURA`（至少 7 MP），失败再回退普通恢复道具（若法术与道具均到达装载阶段则道具胜出）。同阵营目标需满足 `3 × currentHP <= 2 × maxHP`（恰好 2/3 达标）；按缺血量选等级（`0–2` 跳过、`3–14` 1 级、`15–28` 会 3 级选 3 级否则 1 级、`29+` 4 级→3 级→1 级）；急救权重为 `CRITICAL/LEADER` `13`、`Healer` `12`、`Mage` `11`、弓手 `10/9/8`、飞行 `7/6` 直至水栖 `1`，每名范围受众累加 `priority + 4` 存入单字节。
- **辅助（`aiCommand_Support`）：** 严格限敌方（混乱直接待机）。仅检查 0 号槽起找到的**第一个辅助类法术**，只要不是 **`MUDDLE 2`**（`0x47`，要求范围至少 3 目标）或 **`DISPEL 1`**（`0x06`，要求范围至少 2 名持有可用攻击或治疗法术的目标），就直接待机。平分时选较后候选；若获胜中心格经 `DetermineAttackPosition` 找不到合法施法位，则直接待机而不回退次优格。`enemydefs.asm` 中有 4 种敌人（携带 `ATTACK` 的 `DARK_SOLDIER` 18、`CHAOS_WARRIOR` 34；携带 `BOOST 2` 的 `DEVIL_SOLDIER` 23、`LESSER_DEMON` 45）被此放行闸门阻挡，常规 `aiCommand_Support` 下无法施放。
- **激活后、指令集分发前的特殊攻击者截胡（`StartAiControl`）：**
  - **Prism Flower（`93`，Battle 36）与 Zeon Guard（`38`，Battle 43）：** `ProcessLineAttackerAi` 先用**仅己方**占位表（`BuildTargetsArrayWithAllies`）按 `laserbattles.asm` 固定方向在 48×48 全网格扫出射线（无视地形、墙体与裁剪框）。只要射线上存在己方单位即选行动 `6`（棱镜激光）并截断移动串；仅有敌人时不触发。但在 `WriteBattlesceneScript` 执行行动 `6` 时，`DetermineTargetsByAction` 改用**全员占位表**（`BuildTargetsArrayWithAllCombatants`）重建射线，导致**已确认的敌方友军误伤**（例如 Battle 43 中 Guard 132 击中 Horseman 131 与 Arch Demon 137，Guard 135 击中 Blue Shaman 143）。
  - **Burst Rock（自爆石，`32`，Battle 38）：** `ProcessExploderAi` 调用 `PopulateTargetsListForSpell` 构造 `SPELL_B_ROCK`（曼哈顿距离 1–2 的 12 格，不含原点），但该函数直接以 `BuildTargetsArrayWithAllCombatants` **覆盖**了己方占位表。因此只要 2 格内存在敌方单位（含另一块 Burst Rock），即可触发思考随机 `RNG(6) == 4` 的自爆判定（对自己发动行动 `4`，基础伤害 18）。其余情况执行 `MOVE1`，再强制改写行动为 `STAY` 同时保留移动串。

### 3.5 行动类别双随机流、AQUA 1 直通与平分决胜

**已确认**（静态源码，并经 Battle 01 行动选择 14 例 H3 运行时矩阵复现：`sf2-battle-ai-action-choice-runtime-v1`，`tests/fixtures/h3/battle-ai-action-choice-v1.json`）：`aiCommand_Attack` 算完可达物理、法术与攻击道具列表后，`DetermineBattleactionForAttackAiCommand` 通过**两条独立随机流**决定最终类别：

| 非空可行行动组合 | 裁定规则与所用随机流 | 已确认的静态 / 运行时细节 |
| --- | --- | --- |
| 三者皆空 | `STAY`，目标 `-1`，优先级 `0` | 不消耗随机数 |
| 仅物理可行 | 物理攻击 | 不消耗随机数 |
| 仅法术 / 仅道具可行 | 选中唯一可行的特殊类别 | 常规路径在发现物理列表为空前仍会先抽取并丢弃一次主 `RNG(6)` |
| 物理 + 普通法术 | 主 `RNG(6)`：`2, 4` → 法术（2/6）；`0, 1, 3, 5` → 物理（4/6） | 两者皆可达时在普攻与施法间按 4:2 切换 |
| 物理 + `AQUA 1` 法术（`0x28`） | **必放 `AQUA 1`**（绕过 `RNG(6)`） | 直接将 `ATTACK_COMMAND_SPELL` 与 `0x0028` 整字比较且不屏蔽等级位：命中 `KRAKEN_HEAD`（87，`AQUA 1`），而 `BUBBLING_OOZE`（16，`AQUA 2` = `0x68`）则落回常规 `RNG(6)` |
| 物理 + 攻击道具 | 主 `RNG(6)`：`3, 5` → 道具（2/6）；`0, 1, 2, 4` → 物理（4/6） | 同为 2:4 比例，仅命中点数平移 |
| 法术 + 攻击道具（不论物理是否可行） | **直接忽略物理**；思考随机流按 `(seed × 541 + 12345) & 0xFF` 迭代 `RANDOM_SEED_COPY` 字节直至 `< 2`：`0` → 法术，`1` → 道具 | 独立于主战斗 `RANDOM_SEED` |

确定类别后，目标筛选从初始最高分 `0` 出发按**有符号字节**比较优先级，将返回优先级截断上限为 `15`，并按**输入逆序**收集全部并列最高分目标。敌方达到关键优先级 `15+` 时，先按移动类型选取四张 32 职业排序表之一（施法强制用法师表），仅保留顺位最靠前的职业组。剩余并列按有符号字节比较移动消耗——常规 `0–127` 范围内选中**移动数值最大**的目标，相等时由后收集到的目标胜出。

## 4. 源码级已确认的怪癖与实现缺陷

以下七项全部在固定 68000 源码中**已确认**，直接影响原版保真 AI 的实际表现与边界条件：

| 序号 | 源码级已确认的怪癖或缺陷 | 在美版原版中的机制后果 |
| --- | --- | --- |
| 1 | **`AdjustEnemyBaseAttForDifficulty` 连续两条 `beq`** | 全部四个难度都乘了一次 `floor(5a/4)`；仅 `Super (2)` 乘第二遍（约 `1.56×`），导致 `Ouch (3)` 的敌方基础 ATT 反而低于 `Super`。 |
| 2 | **治疗估级左移 5 位缺陷与缺失 2 级（`DetermineHealingSpellLevel`）** | MP 回退查表时将候选等级左移 `5` 位而非 `6` 位，且未屏蔽原字节等级位；同时把 2 级折回 1 级（仅外层调用者在 `>= 11 MP` 且已学会 3 级以上时才会单独补回 2 级）。 |
| 3 | **被锁死的 `ATTACK` / `BOOST 2` 辅助分支与 255 饱和** | 放行闸门仅接受 `MUDDLE 2` 与 `DISPEL 1`，4 种敌人的增益法术不可达；休眠分支另错用 `DISPEL 2` 算范围，且 `addi #1` 冲掉 `cmpi #255` 标志位，使任一合格目标直接饱和到 `255`。 |
| 4 | **有符号字节优先级比较（`128–255` 按负值处理）** | 范围法术累加超过 `127` 后在有符号比较中变为负数，可能输给 1 分单目标甚至无解待机。 |
| 5 | **攻击道具遇错即停 vs 治疗道具跳过继续 & 己方强制混乱过滤** | 0 号格为未装备且无 AI 标记的物品或非攻击使用法术时，`GetNextUsableAttackItem` 直接返回 `ITEM_NOTHING` 而不继续扫描 1 号格；己方攻击法术无条件经过 6 法术混乱白名单（`BLAZE/FREEZE/BOLT/BLAST/KATON/RAIJIN`）。 |
| 6 | **`CountDefeatedEnemies` 误读己方子段长度** | 循环从敌方 128 号槽起算，却以 `allies - 1` 界定次数，致使 Battle 20 漏计敌 `139`、Battle 22 漏计五名兵（`139..143`）。 |
| 7 | **莎拉（`ally 1`）法师表硬编码、待机 X 拷 Y、坐标 48 与注释反转** | `AdjustTargetPriority` 判断 `lastTarget == 1`（莎拉）即强切法师表；待机移动指令分支将 X 同时写入 X 和 Y 且预检放行 `0..47` 网格外的坐标 `48`（全作 `0 / 627` 敌人触达）；象限位注释与实测位义相反。 |

## 5. 证据依据、验证夹具与开放边界

本页全部原版事实均绑定美版零售 ROM（`SHA-256: 9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`）与 `ShiningForceCentral/SF2DISASM` 提交 `c834c652b6862bc5679fd7f69a38a7093206efc6`。尚未经运行复现的跨函数交互仍按静态链记为**推断**，未在运行边界确立的项标为**未知**。

| 证据范围 | 状态 | 主仓规范所有者与可执行测试夹具 | 明确的开放边界（**未知**） |
| --- | --- | --- | --- |
| AI 子树清单、法术/道具筛选器与停止/跳过不对称 | **已确认**（静态） | [Battle AI 研究（英文源）](../../../../research/battle/battle-ai.md#spell-filtering) · [AI 决策合同（英文源）](../../../contracts/battle/battle-ai-decision.md#canonical-decision-state) · `sf2-battle-ai-static-v1`（`tests/fixtures/h2/battle-ai-static-v1.json`） | 自然游玩中背包排序遮蔽与己方强制过滤的完整调用方表现 |
| 估伤模型、4×4 `pt_TargetPriorityScripts` 矩阵与职业修正表 | **已确认**（静态） | [难度与激活矩阵（英文源）](../../../../research/battle/battle-ai.md#difficulty-and-activation-script-matrix) · [优先级评分合同（英文源）](../../../contracts/battle/battle-ai-decision.md#priority-is-a-scoring-model-not-resolution) · `sf2-battle-ai-priority-static-v1`（`tests/fixtures/h2/battle-ai-priority-static-v1.json`） | 四个难度在自然通关下的综合难度体感；物理高半字节越界（`4–15`）后果 |
| 治疗触发条件、5 位 MP 移位缺陷、治愈之雨与急救权重表 | **已确认**（静态） | [治疗规则（英文源）](../../../../research/battle/battle-ai.md#healing-eligibility-and-entry-choice) · `sf2-battle-ai-healing-static-v1`（`tests/fixtures/h2/battle-ai-healing-static-v1.json`） | 运行时范围治疗单字节溢出与自然多回合治愈之雨触发 |
| 辅助触发条件（`MUDDLE 2` / `DISPEL 1`）与不可达 `ATTACK` / `BOOST 2` | **已确认**（静态） | [辅助规则（英文源）](../../../../research/battle/battle-ai.md#support-admission-and-reachable-scoring) · `sf2-battle-ai-support-static-v1`（`tests/fixtures/h2/battle-ai-support-static-v1.json`） | 调试模式或外挂入口能否直接调用休眠辅助例程 |
| 行动类别双随机流、AQUA 1 直通与平分决胜 | **已确认**（静态 + 受限 H3 运行时） | [最终行动选择（英文源）](../../../../research/battle/battle-ai.md#final-attack-action-and-target-choice) · [行动选择合同（英文源）](../../../contracts/battle/battle-ai-decision.md#final-attack-action-and-target-choice) · `sf2-battle-ai-action-choice-static-v1`（`tests/fixtures/h2/battle-ai-action-choice-static-v1.json`） · `sf2-battle-ai-action-choice-runtime-v1`（`tests/fixtures/h3/battle-ai-action-choice-v1.json`） | 优先级 `127/128/255` 边界、移动值 `> 127` 与关键优先级 `15+` 职业分组的实机复现 |
| Move、Move Order、Kraken 移动消耗与临时地形雕刻 | **已确认**（静态） | [移动与地形辅助（英文源）](../../../../research/battle/battle-ai.md#move-and-move-order-commands) · `sf2-battle-ai-movement-static-v1`（`tests/fixtures/h2/battle-ai-movement-static-v1.json`） | 自然地图上的实际走位路线、图边雕刻效应与混乱无效目标恢复 |
| 16 套 AI 指令集、待机 16 态资格、`SWARM` 与特殊攻击者 | **已确认**（静态） | [顶层控制、涌入与特殊攻击者（英文源）](../../../../research/battle/battle-ai.md#top-level-control-swarm-and-special-attackers) · `sf2-battle-ai-remaining-static-v1`（`tests/fixtures/h2/battle-ai-remaining-static-v1.json`） | 待机巡逻自然频次、坐标 48 下游拒收以及满血重入 `SWARM` 的完整实机周期 |
| 全 45 战编成普查（500 己方、627 敌方、133 区域、37 路径点） | **已确认**（静态） | [战斗编成数据清单（英文源）](../../../../research/battle/battle-spriteset-data.md) · [战斗循环（英文源）](../../../../research/battle/battle-loop.md) · `sf2-battle-spriteset-data-static-v1`（`tests/fixtures/h2/battle-spriteset-data-static-v1.json`） | 受限夹具之外的自然通关全流程敌方行动分布 |
| Battle 01 主/副区域触发激活 | **已确认**（受限 H3 运行时） | [Battle01 布阵研究（英文源）](../../../../research/chapters/grans-opening/battle01-placement.md) · `sf2-battle01-region-activation-v1`（`tests/fixtures/h3/battle01-region-activation-v1.json`） · `sf2-battle01-secondary-activation-v1`（`tests/fixtures/h3/battle01-secondary-activation-v1.json`） | Battle 01 自然多回合玩家走位与敌方后续追击轨迹 |
| 难度攻击倍率与典型战例（第 02、16、20、22、36、38、43 战） | **已确认**（静态） | [Battle02 攻击与激活（英文源）](../../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md#enemy-refresh-entity-load-and-activation) · [Battle16（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) · [Battle20（英文源）](../../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) · [Battle22（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md#zero-regions-swarm-count-and-re-waiting) · [Battle36 激光（英文源）](../../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) · [Battle38 Burst Rock（英文源）](../../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) · [Battle43 守卫激光（英文源）](../../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | 完整自然通关表现、动画演出时序以及未证实的原版作者意图 |

其余 20 项成组模拟器待证问题继续登记于[Battle AI 运行时问题队列（英文源）](../../../../research/battle/battle-ai.md#runtime-question-queue)。如需查阅重制边界或按单场战例继续深挖，可转至[保真与现代化边界（英文源）](../../../contracts/battle/battle-ai-decision.md#fidelity-and-modernization-boundary)与[逐场战例索引](../analyses/battle-design-index.md)。

[English Source](../../../synthesis/themes/battle-ai-mechanics.md) · [战棋 AI 设计与 30 年演化分析](../analyses/srpg-ai-design-and-evolution.md) · [重制设计地图](../../design-map.md) · [战术战斗循环](tactical-battle-loop.md)
