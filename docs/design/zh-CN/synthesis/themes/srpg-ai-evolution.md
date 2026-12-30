# L2 · 战棋 AI 的真相与 30 年机制演化

**当你踏入一场战棋战斗，感到敌军正在死守隘口、引诱前锋冒进或分波压上时，这种紧张感究竟有多少来自「聪明的 AI」？** 1993 年运行在 Mega Drive 上的《光明力量 II》（*Shining Force II*）没有任何博弈搜索树、多回合规划器或小队协同算法，但它的 45 场战斗在三十多年后依然节奏紧凑。把完整的 68000 AI 子系统逐行拆开后，会看到一条至今仍在支配现代战棋的底层真相：**撑起关卡节奏的主力从来不是深算几步的「聪明 AI」，而是空间触发多边形、移动指令与分波闸门。**

这篇 L2 设计专题以美版《光明力量 II》已验证源码基线（`SF2DISASM` 提交 `c834c652b6862bc5679fd7f69a38a7093206efc6`）为 100% 源码实证标本，再横向追踪近三十年现代战棋如何保留、演化或重构它的六根核心支柱。玩家侧的行动顺序与真实伤害结算可对照阅读[战术战斗循环](tactical-battle-loop.md)与[核心战斗数值与成长速查](battle-numbers.md)。

## 1. 决策流水线全景：没有搜索树，只有九道闸门

**已确认**（覆盖 `code/gameflow/battle/ai` 全部 26 个汇编文件、5,991 行源码）：敌方轮到行动时从不模拟玩家下一回合的反制。相反，整轮准备阶段与 `StartAiControl` 会把行动中的敌人依次送过一条顺序闸门链，只要其中任意一步接管了本次行动，流水线便立即停止。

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

这条流水线把战棋 AI 清晰拆成了两块完全不同的策划工作面：

1. **宏观关卡节奏层（指令集分派之前）：** 多边形触发区域、隐藏/重生波次、待机巡逻微动、击杀阈值 `SWARM` 闸门、主/副移动指令与临时地形雕刻。这一层决定敌人**什么时候参战**、**守住什么阵型**。
2. **微观战术决策层（指令集内部）：** 16 套 AI 指令集配方、轻量估伤模型、4×4 难度×激活列优先级脚本矩阵、治疗/辅助触发闸门与双随机流抽签。这一层决定已经苏醒的敌人**这一回合具体打谁、出什么招**。

## 2. 宏观关卡节奏：区域多边形、移动指令、巡逻与涌入

**已确认**（遍历全部 45 场美版战斗编成 `BattleSpriteset00` 至 `BattleSpriteset44`）：全流程共声明了 **500** 个己方布阵模板、**627** 个敌方配置单位、**133** 个 AI 触发区域与 **37** 个 AI 路径点。下表基于固定源码基线对全部 45 场战斗做完备量化普查，直接证明了《光明力量 II》的节奏压迫感几乎完全由空间与波次编排撑起，而非自由漫游的战斗 AI。

| 全流程 45 战 / 627 敌宏观编排指标 | 实证计数 | 占比 / 范围 | 策划意义 |
| --- | ---: | --- | --- |
| 至少配置 1 个 AI 触发多边形的战斗 | 40 / 45 | 88.9% | 全作仅第 02、16、20、22、39 战零区域 |
| 使用 AI 触发区域或 `SWARM` 击杀阈值的战斗 | 43 / 45 | 95.6% | 5 场零区域战斗中有 3 场（16、20、22）正好就是全部 3 场 `SWARM` 战；仅第 02 与第 39 战两者皆无 |
| 受至少 1 个 AI 触发区域门控的敌方单位 | 301 / 627 | 48.0% | 223 个仅主区域 + 78 个主副双区域 |
| 受 AI 指令集 15 `SWARM` 门控的敌方单位（均配 `15/15` 无区域） | 20 / 627 | 3.2% | 第 16 战 8 名、第 20 战 3 名、第 22 战 9 名 |
| 合计被空间或击杀波次暂缓出击的敌人 | 321 / 627 | 51.2% | 全作**超过一半**的敌人不会在第一回合直接全员压上 |
| 开战即自由行动（既无区域门控也非 `SWARM`）的敌人 | 306 / 627 | 48.8% | 共 `326` 名敌人为 `15/15` 无区域，扣除 20 名 `SWARM` 后剩 306 名首发单位 |
| 带有明确主移动指令（Move Order）的敌人 | 312 / 627 | 49.8% | 191 名 `FOLLOW_ENEMY`（含 3 条槽位 16 的 `144\|0` 编码）、79 名 `FOLLOW_TARGET`（76 名盯鲍伊、3 名盯莎拉）、42 名 `MOVE_TO` 路径点 |
| 配有副移动指令作为后备方案的敌人 | 28 / 627 | 4.5% | 主跟随目标倒下时自动提拔副指令（21 条 `FOLLOW_ENEMY`、6 条 `FOLLOW_TARGET`、1 条 `MOVE_TO`） |
| 声明了至少 1 个 AI 路径点的战斗 | 34 / 45 | 75.6% | 全作共 37 个锚点坐标（单场 `0–2` 个；第 00、29、43 战各 2 个） |
| 非开场出场模式（`HIDDEN` / `RESPAWN \| HIDDEN`） | 34 / 627 | 5.4% | 25 名 `HIDDEN` 伏兵（分布于第 15、30、35、38、42、44 战）+ 9 名模式 3 `RESPAWN \| HIDDEN`（仅第 44 战） |

全作空间编排最密集的是 **Battle 44（Fairy Woods 计时试炼）**，单场埋设了 **14 个 AI 触发区域**、**5** 名 `HIDDEN` 伏兵，并独占全作全部 **9** 个模式 3 隐藏重生槽位；其次是 **Battle 34（Cameela，6 个区域）**，以及并列 **5 个区域** 的 **Battle 18（塔罗斯神殿）** 与 **Battle 41（古塔外）**。

### 2.1 多边形触发器怎样塑形关卡：Battle 01 实战拆解

**已确认**（见 `battleloop/triggerregions.asm`）：每个 AI 区域是一条 12 字节记录，仅支持两种几何形态——**类型 3**（三角形）与**类型 4**（沿顶点 2–4 对角线拆成两个三角形的四边形）。每轮回合开始时，`ActivateEnemies` 调用 `TriggerRegionsAndActivateEnemies`，通过 `AreAnyAlliesInTriangle` 对场上每名存活己方单位做边线包含检测（**踩在多边形边界上同样算触发**）。区域一旦触发便置位持久战斗标志（`F90`–`F105`，仅在全新开战时清零），确保被唤醒的波次不会中途缩回。

看一看玩家在《光明力量 II》中遇到的**第一场战斗——Battle 01（古塔）**。场上 6 只 Gizmo 面板完全一致（5 HP、7 ATT、5 DEF、5 AGI、5 MOV、悬浮移动），没有任何属性或法术差异；但关卡策划仅靠三块重叠的四边形，就无声地完成了整部战棋的「拉怪分流」启蒙课：

| Battle 01 触发区域 | 四边形顶点 `(x, y)` | 绑定此区域的敌人 | 玩家踏入后的实战后果 |
| --- | --- | --- | --- |
| 区域 0（西侧斜楔） | `(0,0) → (0,19) → (15,7) → (15,0)` | 敌 5（`ATTACKER2`，位于 `(6,5)`） | 沿西翼推进时仅唤醒 1 只 Gizmo |
| 区域 1（东侧斜楔） | `(0,0) → (0,7) → (15,19) → (15,0)` | 敌 3–4（`ATTACKER1` `(8,3)`、`ATTACKER2` `(9,5)`） | 沿东翼推进时仅唤醒 2 只 Gizmo |
| 区域 2（北侧横截线） | `(0,0) → (0,12) → (15,12) → (15,0)` | 敌 0–2（三只 `ATTACKER1`：`(7,3)`、`(9,4)`、`(6,4)`） | 跨过 `y <= 12` 横线即唤醒后排三只；若直冲中路 `(8,12)` 会同时触发全部 3 块区域 |

**已确认**（受控运行实测）：鲍伊（Bowie）、莎拉（Sarah）与 Chester 起始站位 `(8,18)`、`(9,18)`、`(7,18)` 正好落于底部未触发的安全三角区内，三块区域全未点亮（`regionFlags: [false, false, false]`）。把鲍伊直接移至 `(8,12)`，恰好踩在区域 2 的南边线上并同时身处区域 0 与区域 1 内部，瞬间将三块区域标志全部翻为 `true`，点亮全部 6 只 Gizmo 的主激活位（`sf2-battle01-region-activation-v1`，`tests/fixtures/h3/battle01-region-activation-v1.json`）。配套的副区域受控实测同时证明：若敌人配置了副触发区域，踩中后其主/副激活位会一并置位为 `bitfield 8291`（`sf2-battle01-secondary-activation-v1`，`tests/fixtures/h3/battle01-secondary-activation-v1.json`）。

**推断**（策划拆解）：无需为第一关写任何特化 AI 脚本，三块重叠凸多边形就把 6 只面板一模一样的小怪编排成了「左路单挑 1 只、右路接 2 只、中路莽进瞬间 1 打 6」的教科书级空间教学。玩家自然游玩中的真实行进路线与逐轮交互时序仍为**未知**。参见[Battle01、Taros 与棋盘](../analyses/battle-design-analysis-pilot.md#battle01让小队彼此照应)。

### 2.2 待机巡逻：怎样让未激活的守卫「看起来像活人」

**已确认**（静态源码）：尚未被触发区域唤醒的敌人并非僵死不动。`StartAiControl` 在强制把行动设为 `STAY` 之前，仍会调用 `DetermineAiStandbyMovement`。系统先用思考随机流掷一次 `RNG(8)`：掷出 `2`、`4`、`6` 时原地不动，其余五个点数（`0, 1, 3, 5, 7`）则进入 `ValidateAiStandbyEligibility` 检查。

该资格表根据「主指令、副指令、主触发区、副触发区」四个布尔值构成 16 种组合，静态输出为 **11 种原地待机**、**4 种常规巡逻移动** 与 **1 种移动指令巡逻**。进入常规巡逻后，单位读取自身内存字节（低 4 位记录 `3` 或 `4` 步循环模式，首次通过 `RNG(2)` 初始化；高 4 位记住上一次相对偏移索引，下次抽签自动排除，避免在两格间原地抽搐），围绕出生坐标在 3 点三角 `(0,-1), (-1,1), (1,1)` 或 4 点十字环内小幅踱步。由于行动字段依然写死为 `STAY` 而移动路径被保留，守卫看起来就在原地警戒巡逻，却不会越界追人。

拿这套 16 态真值表核对全作 627 个零售敌方配置，会得到一个很关键的定量事实：在 301 名区域门控敌人中，共有 **125 名（41.5%）** 不带任何移动指令，因此能在未激活期间随机巡逻（103 名仅主区域 + 22 名双区域）；另外 **176 名** 因携带主移动指令而保持原地静默。至于唯一会踩进缺陷分支的 `(primaryOrder=true, secondaryOrder=false, primaryTrigger=false, secondaryTrigger=true)` 组合，全作 627 名敌人中恰好 **0 名命中**。自然长流程里待机踱步的实际观察频次仍为**未知**。

### 2.3 击杀阈值涌入（SWARM）：三场无区域关卡的节奏替身

**已确认**（静态源码）：在三场玩家开局便与敌方大阵近距离对峙的零区域特色战里，SF2 用 **AI 指令集 15（`SWARM`）** 替代了多边形区域。`SWARM` 单位**仅在同时满足三个条件时**原地等待（强制 `STAY` 并截断移动串）：自身仍处于满血（`currentHP == maxHP`）、当前属于三场硬编码战斗之一（`16`、`20`、`22`）、且其槽位对应的阈值字节非零并大于 `CountDefeatedEnemies` 的返回计数：

| 战斗编号与名称 | `SWARM` 单位 / 敌方总数 | 完整槽位阈值表（`槽位 0..N-1`） | 实际被计数槽位（`CountDefeatedEnemies`） | 因己方长度缺陷被漏计的敌方槽位 |
| --- | ---: | --- | --- | --- |
| `16` Kraken | 8 / 11 | `5, 4, 2, 2, 3, 0, 0, 4, 1, 3, 0`（头部槽位 0 阈值为 `5`） | `128..138`（检测 11 次，恰好覆盖全部 11 敌） | 无（`allies = 12 → 11` 次循环刚好覆盖全员） |
| `20` Harpy Pond（鹰身女妖之池） | 3 / 12 | `3, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 1`（鹰身女妖 128/134/139） | `128..138`（检测 11 次） | 敌 `139`（本身阈值为 `1` 的鹰身女妖）被排除在计数之外 |
| `22` Chessboard（国际象棋盘） | 9 / 16 | `0, 0, 0, 6, 1, 3, 0, 1, 3, 6, 6, 1, 0, 3, 3, 0`（三档波次 `1 / 3 / 6`） | `128..138`（检测 11 次） | 敌 `139..143`（五名兵，含两名开局即活跃的 set-7 兵）阵亡从不增加计数 |

这里藏着一个非常巧妙的系统联动：因为等待判定严格依赖 `currentHP == maxHP`，**玩家只要蹭掉等待中 `SWARM` 敌人 1 点血，它下回合就会立刻苏醒参战**；反过来，若敌方治疗者把它奶回满血，它甚至可能重新退回等待态（静态代码**已确认**，自然多回合重入待机仍为**未知**）。而在 Battle 22 棋盘战中，计数循环误读己方子段长度的缺陷，反而衍生出了一条高阶战术分岔：先击杀漏计区的五名兵（`139..143`）可以削减敌方火力而不推高 1/3/6 涌入计数器。详见[Battle22 SWARM 规则（英文源）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md#zero-regions-swarm-count-and-re-waiting)。

### 2.4 临时地形雕刻：没有编队 AI，怎样硬造出「阵型感」

**已确认**（静态源码）：《光明力量 II》没有小队阵型规划器，但护卫依然会紧贴首领、守桥重甲也不会为了追残血而轻易脱岗。背后的核心技法是 `ai/command/movementhelperfunctions.asm` 里的**临时地形雕刻**。进入寻路前，`StartAiControl` 与 `aiCommand_MoveOrder` 会在 48×48 战场地形数组的指定格子上临时写入第 6、7 位阻挡标记（永久墙体 `0xFF` 保持不变），并在**任何退出路径上无条件清除这两位**（包含 `SWARM` 等待与特殊攻击者）：

- **`regular`（模式 0）：** 标准寻路，不叠加临时阻挡。
- **`block-non-movable`（模式 1——`HEALER3/4`、`ATTACKER3`、`SUPPORT`）：** 以移动指令目的地为起点生成移动网格，把网格不可达格临时标上第 6–7 位，并叠加象限遮罩（在四个方向矩形中封死三块，仅敞开朝向目的地的那一象限；注意实测位义为 bit 0 = 目的地在左、bit 1 = 目的地在下，与源码注释完全相反）。
- **`block-and-carve`（模式 2——`HEALER5/6`、`CRITICAL`、`LEADER`）：** 先把全图所有非永久地形**全部封成临时墙**，再仅以移动指令锚点为中心向外雕刻出 **曼哈顿距离 0–2 环**（`1 + 4 + 8 = 13` 格）；若该单位记录了上一个交战目标，则放宽为牵绳追击变体，雕刻 **0–4 环**（`13 + 12 + 16 = 41` 格）。

**推断**（策划拆解）：`block-and-carve` 本质上是现代 Boss 拴绳半径（Tether / Leash Radius）的 1993 年原型。与其在寻路器里塞一堆「别离国王太远」的权重公式，SF2 直接把全图其余格子临时变成墙，让标准寻路在 13 格或 41 格的「气泡」里自由找最优落脚点，算完再把隐形墙擦掉。

## 3. 微观战术决策：AI 指令集、估伤打分、难度矩阵与双随机流

当敌人通过触发区域、待机与 `SWARM` 闸门后，`StartAiControl` 会按顺序执行该单位的**AI 指令集（Commandset）**——一条按优先级排列的字节指令表——并在**第一条返回成功的命令处立刻结束循环**。

### 3.1 纸面 16 套 AI 指令集，实战只用了 10 套

**已确认**（源自 `data/battles/global/aicommandsets.asm` 与 45 战全量编成普查）：引擎共定义了 16 条 AI 指令集指针（配套一张 18 字节寻路模式表），所有由 AI 托管的己方单位一律走指令集 `6`（`ATTACKER1`）。但在全流程 **627** 名敌方单位的实际配置中，有 **6 套指令集一次也没被使用**，而 `ATTACKER1/2/3`（`442` 名，70.5%）加上 `SENTRY`（`59` 名，9.4%）就合计覆盖了全作 **501 / 627（79.9%）** 的敌人：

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

表面看只是 16 行配置，细拆却有两处极精巧的结构设计：
- 第一，`SENTRY`（`8`，59 名敌人）实现原地炮台/固守哨兵的方式极其朴素——只是**从命令链里删掉了 `MOVE`**（`ATTACK1 → HEAL1 → SUPPORT → STAY`）。
- 第二，`ATTACKER2/3`、`LEADER` 与 `SWARM` 都把 `MOVE_ORDER` 排在独立 `ATTACK` **之前**；而 `aiCommand_MoveOrder` 自身在移动前会先检测攻击机会，从而让护卫和首领既能痛击踏入防区的玩家，又不会丢掉自己的阵位锚点。

### 3.2 估伤打分与真实结算的刻意解耦

**已确认**（静态源码）：AI 评估目标时**绝不调用**战斗演出的真实结算函数。在 7.67 MHz 的 68000 上，若对几十个落脚格与法术中心逐一跑完整浮动、闪避、会心、二连击与反击逻辑，不仅帧时吃不消，还会把随机噪声灌进目标评分。因此 SF2 使用了一套极简的确定性估伤模型：

| 攻击类别 | AI 静态估伤公式 | 与真实战斗结算的刻意差异 |
| --- | --- | --- |
| 普通物理攻击 | `floor(max(currentATT - currentDEF, 1) × landMult / 256)`，其中 `landMult` 为 `256`（地形 0）、`230`（地形 1）或 `205`（地形 2+） | 先截断保底 1 **再**乘以地形系数，导致 `1 × 230 >> 8 = 0`、`1 × 205 >> 8 = 0`——AI 可能估出 **0** 伤害，即便真实结算保底打 1；忽略伤害浮动、会心、二连击与反击 |
| 法术 / 物品法术 | 从法术基础威力出发，仅套用抗性修正：小抗 `-floor(power/4)`、大抗 `floor(power/2)`、弱点 `+floor(power/4)` | 不走完整法术浮动、异常状态触发或强化法力分支；范围法术直接把每个受击目标的得分相加 |

两类估伤随后都将预测剩余 HP 截断至不小于 `0`（`r = max(0, currentHP - estimate)`），直接送入下面的目标优先级脚本矩阵。

### 3.3 4×4 难度与激活列矩阵：Normal / Hard / Super / Ouch 到底改了什么

**已确认**（静态源码，见 `code/gameflow/battle/getdifficulty.asm`、`ai/command/attack/prioritizetargets.asm` 与 `battleloop/initializecombatants.asm`）：`GetDifficulty` 将全局标志 `F78 + 2 × F79` 组合为 `0..3`（依次对应 `NORMAL`、`HARD`、`SUPER`、`OUCH`）。这一个数值同时控制**两套系统**：16 指针表 `pt_TargetPriorityScripts`（索引为 `difficulty × 4 + activationColumn`）以及敌方基础攻击力倍率 `AdjustEnemyBaseAttForDifficulty`。

要看懂四个难度为何在体感上天差地别，先看全作 627 名实装敌人在四个激活列（`enemydefs.asm` 中的 `PRIORITYMOD_0`–`3`）上的真实分布：
- **第 0 列：** `5 / 627`（**0.8%**）——全作只有 Dark Smoke 与 Willard 两种敌人定义使用 `PRIORITYMOD_0`。
- **第 1 列：** `28 / 627`（**4.5%**）——11 种敌人定义（多为 King、Kraken Head 等首领或精英）。
- **第 2 列：** **`539 / 627`（`86.0%`）**——103 种敌人定义中的 79 种，**外加全部 AI 托管己方单位**（己方强制走第 2 列）。
- **第 3 列：** `55 / 627`（**8.8%**）——11 种敌人定义（以牧师、主教等治疗单位为主）。

把这个 **86.0% 压在第 2 列** 的人口分布，映射回美版真实难度矩阵：

| 美版难度（`F78 + 2×F79`） | 第 0 列（0.8%） | 第 1 列（4.5%） | 第 2 列（86.0% + 己方） | 第 3 列（8.8%） | 装备前敌方基础 ATT（`Q(a) = floor(5a/4)`） | 实际战局行为变化 |
| --- | :---: | :---: | :---: | :---: | --- | --- |
| `0` Normal | 脚本 1 | 脚本 2 | **脚本 3** | 脚本 4 | `Q(a)`（乘一次） | **86.0% 的敌人**每次打分掷 `RNG(3)`：2/3 概率无视斩杀，只按 `max(19 - 2×moveCost, 1)` 挑最近/最好走的目标随便打 |
| `1` Hard | 脚本 1 | 脚本 2 | **脚本 1** | 脚本 4 | `Q(a)`（乘一次） | **基础攻击零膨胀**，仅将 **86.0% 的敌人**从散漫的脚本 3 切为确定性斩杀（`+15`）+ 集火上次目标（`+2`） |
| `2` Super | **脚本 2** | **脚本 2** | **脚本 2** | **脚本 2** | **`Q(Q(a))`（乘两次！）** | 95.5% 敌人升级为全残血集火（`脚本 2`），**同时**连续套用两次 `5/4` 基础攻击（装备前约 1.56 倍基础 ATT） |
| `3` Ouch | **脚本 2** | **脚本 2** | **脚本 2** | **脚本 2** | **`Q(a)`（仅乘一次！）** | 与 `Super` 共享完全相同的全员脚本 2 大脑，但基础 ATT **只乘一次 `5/4`**——面板攻击力反而低于 `Super`！ |

四套打分脚本的源码公式如下（设 `L = 1 + 15 × [r == 0]`、`P = 2 × [目标 == AI_LAST_TARGET]`）：
- **脚本 1：** `L + P`（非混乱己方再叠加 `0..4` 职业修正）。
- **脚本 2：** `L + P + [3r <= currentHP] + [5r <= maxHP]`（外加己方职业修正）。尽管源码注释写着「小于」，两条阈值的进位比较均包含等于（`<=`）。
- **脚本 3：** 对每个目标掷 `RNG(3)`；掷 `0` 给 `L`，掷 `1` 或 `2` 则直接给 `max(19 - 2 × movementCost, 1)`，无职业修正、也不看上次集火记忆。
- **脚本 4：** `L + [5r <= maxHP]`，不看集火记忆，也不加职业修正。

**已确认**（`Super` 与 `Ouch` 倒挂的源码真相）：`AdjustEnemyBaseAttForDifficulty` 在执行 `cmpi.w #DIFFICULTY_SUPER,d1` 后，紧接着写了**两条连续的相等跳转（`beq.s @Continue`、`beq.w @Done`）**。因为第二条 `beq` 复测的是刚刚判定失败的同一个 Z 标志位，`@Done` 永远不会被跳入——导致 `@Continue` 中的 `floor(5a/4)` 在**全部四个难度**上都会执行一次！随后程序再判断一次 `DIFFICULTY_SUPER`，于是**只有 `Super (2)` 会把 `floor(5a/4)` 乘上第二遍**。在自然通关里 `Super` 与 `Ouch` 的综合体感强弱因队伍成长而异，整体仍为**未知**。

### 3.4 治疗、辅助闸门与机制型敌人直通车

**已确认**（静态源码）：在非攻击命令上，SF2 并没有通用效用评分，而是靠极窄的硬闸门保证行为可控：

- **治疗（`aiCommand_Heal`）：** 混乱施法者直接退出。系统最先检查**治愈之雨（Healing Rain，`ITEM 8`）**并绕过常规 AI 使用位——但前提是 0 号敌方槽位（`COMBATANT_ENEMIES_START`）已跌至半血及以下（`2 × HP <= maxHP`）。查遍全部 103 种敌人定义，`BLUE_SHAMAN_0`（敌 102）是**全作唯一**携带治愈之雨的敌人定义，实装于 Battle 43（15 号位，且编成中额外带有一件治愈之雨，0 号位为泽翁 Zeon）与 Battle 44（1 号位，0 号位为 `BUBBLING_OOZE`）。若未触发治愈之雨，命令仅接受 `HEAL`（至少 3 MP）或 `AURA`（至少 7 MP），失败再回退普通恢复道具（若法术与道具同时走到行动装载阶段，则道具胜出）。同阵营目标需满足 `3 × currentHP <= 2 × maxHP`（恰好 2/3 即达标），按缺血量选等级（`0–2` 不放、`3–14` 放 1 级、`15–28` 会 3 级则放 3 级否则 1 级、`29+` 优先 4 级→3 级→1 级），急救权重则把 `CRITICAL/LEADER` 排在最高 `13`、`Healer` `12`、`Mage` `11`、弓手 `10/9/8`、飞行 `7/6`，一路递减至水栖 `1`，再按每名范围受众累加 `priority + 4` 并存为单字节。
- **辅助（`aiCommand_Support`）：** 严格限敌方使用（混乱直接待机）。它**只看 0 号槽起找到的第一个辅助法术**，只要该法术不是精确的 **`MUDDLE 2`**（`0x47`，要求范围至少命中 3 人）或 **`DISPEL 1`**（`0x06`，要求范围至少命中 2 名持有可用攻击或治疗法术的目标），就直接待机，不再继续向后扫描。即便算出了最高分中心格，只要该格找不到合法施法站位，命令也会直接待机，不会退而求其次尝试第二名。更惊人的是，`enemydefs.asm` 中有 4 种敌人（携带 `ATTACK` 的 `DARK_SOLDIER` 18、`CHAOS_WARRIOR` 34；携带 `BOOST 2` 的 `DEVIL_SOLDIER` 23、`LESSER_DEMON` 45）被这道放行闸门彻底锁死，常规 `aiCommand_Support` 下**永远放不出这两个增益法术**。
- **激活后、指令集分发前的特殊攻击者截胡（`StartAiControl`）：**
  - **Prism Flower（`93`，Battle 36）与 Zeon Guard（`38`，Battle 43）：** `ProcessLineAttackerAi` 先用**仅己方**占位表（`BuildTargetsArrayWithAllies`），按 `laserbattles.asm` 里的固定方向在 48×48 全网格上扫出一条贯穿射线（无视墙体、地形与可见裁剪框）。只要射线上有至少 1 名己方单位，就提交行动 `6`（棱镜激光）并截断移动串；光有敌人在射线上绝不会触发开火。但等到 `WriteBattlesceneScript` 真正发射行动 `6` 时，`DetermineTargetsByAction` 却改用**全员占位表**（`BuildTargetsArrayWithAllCombatants`）重建射线——导致**已确认的敌方友军误伤**（例如 Battle 43 中 Guard 132 向右开火会穿透 Horseman 131 与 Arch Demon 137，Guard 135 向左开火会打到 Blue Shaman 143）。
  - **Burst Rock（自爆石，`32`，Battle 38）：** `ProcessExploderAi` 调用 `PopulateTargetsListForSpell` 计算 `SPELL_B_ROCK` 范围（曼哈顿距离 1–2 的 12 个格子，不含自身原点），但该函数直接用 `BuildTargetsArrayWithAllCombatants` **覆盖掉了**己方占位表。于是只要周围 2 格内有敌方单位（哪怕是另一块 Burst Rock），就会触发思考随机 `RNG(6) == 4` 的自爆检定（对自己发动行动 `4`，基础伤害 18）。其余未引爆的情况会执行 `MOVE1`，再强行把行动改写为 `STAY` 同时保留移动路径，让岩石一步步逼近。

### 3.5 双随机流抽签、AQUA 1 直通与平分决胜

**已确认**（静态源码，并经 Battle 01 行动选择 14 例 H3 运行时矩阵复现：`sf2-battle-ai-action-choice-runtime-v1`，`tests/fixtures/h3/battle-ai-action-choice-v1.json`）：当 `aiCommand_Attack` 算完可达的物理、法术与攻击道具候选列表后，`DetermineBattleactionForAttackAiCommand` 使用**两条彼此独立的随机流**裁定最终行动类别：

| 非空可行行动组合 | 裁定规则与所用随机流 | 已确认的运行时 / 静态细节 |
| --- | --- | --- |
| 三者皆空 | `STAY`，目标 `-1`，优先级 `0` | 不消耗任何随机数 |
| 仅物理可行 | 物理攻击 | 不消耗任何随机数 |
| 仅法术 / 仅道具可行 | 选中唯一可行的特殊类别 | 常规分支在发现物理列表为空前，仍会先消耗并丢弃一次主 `RNG(6)` |
| 物理 + 普通法术 | 主 `RNG(6)`：`2, 4` → 法术（2/6）；`0, 1, 3, 5` → 物理（4/6） | 让敌方法师在平砍与施法间自然穿插，而不是机械复读法术 |
| 物理 + `AQUA 1` 法术（`0x28`） | **必放 `AQUA 1`**（绕过 `RNG(6)`） | 直接将 `ATTACK_COMMAND_SPELL` 与 `0x0028` 整字比较且不屏蔽等级位：命中 `KRAKEN_HEAD`（87，`AQUA 1`），而 `BUBBLING_OOZE`（16，`AQUA 2` = `0x68`）则落回常规 `RNG(6)` |
| 物理 + 攻击道具 | 主 `RNG(6)`：`3, 5` → 道具（2/6）；`0, 1, 2, 4` → 物理（4/6） | 与法术概率相同，仅中奖点数略有平移 |
| 法术 + 攻击道具（不论物理是否可行） | **直接忽略物理**；思考随机流按 `(seed × 541 + 12345) & 0xFF` 迭代 `RANDOM_SEED_COPY` 字节直至 `< 2`：`0` → 法术，`1` → 道具 | 独立于主战斗 `RANDOM_SEED`，防止 AI 犹豫干扰核心战斗随机序列 |

确定行动类别后，目标筛选从初始最高分 `0` 出发按**有符号字节**比较优先级，将返回的优先级截断上限为 `15`，并按**输入逆序**保留所有并列最高分目标。若敌方达到关键优先级 `15+`，先按移动类型选取四张 32 职业排序表之一（施法强制用法师表），只保留顺位最靠前的一组职业。仍并列时再按有符号字节比较移动消耗——在常规 `0–127` 范围内会选中**移动数值最大**的候选（而非最小），若移动值也相等则由后收集到的目标胜出。

## 4. 七处源码级怪癖与缺陷：给现代战棋 AI 工程的七记警钟

下面七条全部在 68000 源码中**已确认**。它们不只是复古考据趣闻，每一条都精准对应现代战棋 AI 在赶工迭代中最容易复发的工程暗坑：

| 序号 | 源码级已确认的 SF2 怪癖或缺陷 | 在原版中的机制后果 | 给现代战棋 AI 工程的启示 |
| --- | --- | --- | --- |
| 1 | **`AdjustEnemyBaseAttForDifficulty` 连续两条 `beq`** | 全部四个难度都乘了一次 `floor(5a/4)`；仅 `Super (2)` 再乘第二遍（约 `1.56×`），导致 `Ouch (3)` 的敌方基础攻击反而低于 `Super`。 | 难度参数必须数据驱动，并用自动化不变式测试校验各档难度的单调递增关系。 |
| 2 | **治疗估级左移 5 位缺陷与缺失 2 级（`DetermineHealingSpellLevel`）** | MP 回退查表时将候选等级左移 `5` 位而非 `6` 位，且未屏蔽原字节里的等级位；还把 2 级直接折回 1 级（仅外层调用者在 `>= 11 MP` 且已学会 3 级以上时才会单独补回 2 级）。 | 绝不要把位压缩存储格式直接混进决策算术；UI 与 AI 必须共用同一套强类型 `GetSpellCost(spell, level)` 接口。 |
| 3 | **被锁死的 `ATTACK` / `BOOST 2` 辅助分支与 255 饱和** | 入口只放行 `MUDDLE 2` 与 `DISPEL 1`，4 种敌人的增益法术形同虚设；休眠代码还错用 `DISPEL 2` 算范围，并用 `addi #1` 冲掉了 `cmpi #255` 的标志位，导致命中一人即饱和到 `255`。 | 在 CI 中加入数据可达性检查：敌人配置表里挂出的每个法术/道具，都必须有可达且通过测试的 AI 评估器。 |
| 4 | **有符号字节优先级比较（`128–255` 变负）** | 范围法术把多名高分目标累加进单字节时一旦越过 `127`，就会在有符号比较里翻成负数，反倒输给 1 分单目标甚至无解待机。 | 效用分数一律用宽整型累加，或在输出前显式做正上限饱和截断。 |
| 5 | **攻击道具遇错即停 vs 治疗道具跳过继续 & 己方强制混乱过滤** | 0 号格放了一件未装备且无 AI 标记的物品，就会让 `GetNextUsableAttackItem` 直接返回 `ITEM_NOTHING` 而看不到 1 号格里的合法攻击道具；己方攻击法术则无条件经过 6 法术混乱白名单（`BLAZE/FREEZE/BOLT/BLAST/KATON/RAIJIN`）。 | 背包筛选应写成无副作用的全集合纯谓词（遍历全部槽位），各品类保持一致的跳过语义。 |
| 6 | **`CountDefeatedEnemies` 误读己方子段长度** | 循环从敌方 128 号槽起算，却用 `allies - 1` 当作上限，致使 Battle 20 漏计敌 `139`、Battle 22 漏计五名兵（`139..143`）。 | 用强类型阵营集合（`battle.Enemies.Count`）取代裸内存子段偏移常量。 |
| 7 | **莎拉（`ally 1`）法师表硬编码、待机 X 拷 Y、坐标 48 边界与注释反转** | `AdjustTargetPriority` 判断 `lastTarget == 1`（莎拉）即强切法师表；待机移动指令分支把 X 坐标同时写进 X 和 Y，且预检放行 `0..47` 网格外的坐标 `48`；象限注释与实测位义相反。 | 禁止通用 AI 出现魔法角色 ID，所有网格边界在统一地图接口层校验，永远以行为测试而非注释为准。 |

## 5. 三十年机制演化：现代战棋如何改造 SF2 的六根支柱

把《光明力量 II》的 1993 年已确认架构，与现代战棋（如现代《火焰纹章》、*Triangle Strategy*、*Into the Breach*、*XCOM*、《铃兰之剑》等）在玩家侧可公开观察到的机制并置对照，属于设计综合层面的**推断**——我们只比较公开可见的规则与交互反馈，不对任何闭源现代游戏的内部代码做臆测。三十年过去，SF2 的六根支柱几乎全部留了下来，但几乎每一根都完成了从**黑盒脚本**到**玩家可读战术契约**的演化：

| 设计支柱 | SF2（1993，已确认） | 现代战棋演化形态（公开可见机制 / 推断） | 保留了什么 vs 改变了什么 | 现代化的隐性设计代价 |
| --- | --- | --- | --- | --- |
| **1. 关卡节奏与仇恨触发** | 40/45 战使用不可见的 3/4 顶点触发多边形（共 133 块）；3 战使用 `SWARM` 击杀阈值；51.2% 敌人开局暂缓出击。 | **可见危险区、拉怪范围预览、小队视野激活（Pod Activation）与援军落点预警**（如《火焰纹章》红框攻击范围、*XCOM* 遇敌小队激活、《铃兰之剑》危险格与援军标记）。 | **保留：** 分波控场仍是战棋关卡设计的绝对核心。**改变：** 靠试错背板的隐形边界，演化成玩家可主动检视的明牌信息。 | 边界全透明会削弱初见伏击的戏剧冲击，倒逼策划改用回合倒计时、多线目标或明牌援军来制造压迫感。 |
| **2. 决策透明度与随机性** | 隐藏估伤打分 + 脚本 3 的 `RNG(3)` 游离 + `RNG(6)` 4:2 物理/法术抽签 + 独立思考随机字节。 | **确定性索敌连线与显式意图预告**（*Into the Breach* 提前一整回合明示敌军攻击与击退方向；现代《火焰纹章》移动预览即显示敌军锁敌红线）。 | **保留：** 浅层 1 步战术评估依旧压倒深层搜索树。**改变：** 决策层的隐性掷骰让位于可反制的确定性意图。 | 高度确定性让战棋变得像精密残局解谜，但也折损了 SF2 那种「战场摩擦带来意外变数」的有机史诗感。 |
| **3. 微观决策架构** | 刚性「首个成功即停」AI 指令集（`ATTACKER1/3` 占 61.2%）+ 4 条手写优先级脚本（`1..4`）。 | **可组合效用 AI（Utility AI）与职业原型曲线**（将斩杀、击退地形杀、夹击、异常联动、治疗急救做成可加权评分因子，仍以 1 步评估和有限协同为主）。 | **保留：** 与重型战斗结算解耦的轻量启发式打分。**改变：** 僵硬顺序表升级为可扩展的数据驱动权重系统。 | 效用 AI 若调得过于理性、回合回合死盯脆皮集火，玩家只会感到「赖皮」；现代策划在普通难度下依旧要**主动给 AI 限速**（就像 SF2 的脚本 3 那样）。 |
| **4. 难度阶梯设计** | `Hard` 不加一分攻击，仅把 86.0% 敌人从脚本 3 切到脚本 1；`Super` 全员脚本 2 + 两次 `5/4` ATT；`Ouch` 因缺陷回落至单次 `5/4` ATT。 | **多维难度阶梯：** 更紧的集火策略、高难专属敌方技能/被动、增派编成与更紧目标回合，尽量避免单纯把敌人变成高血高攻「海绵」。 | **保留：** SF2 从 `Normal` 到 `Hard` 靠行为提质而非数值注水的理念领先了三十年。**改变：** 现代作品把高难变化外显到敌方词条上，让玩家看懂「难在哪里」。 | 在小网格战棋里，纯 AI 智商提升的天花板并不高——一旦敌人已经会集火残血，更高难度仍需靠技能词条与关卡编成撑出层次。 |
| **5. 阵型维持与站位约束** | `FOLLOW_ENEMY`（191）、`FOLLOW_TARGET`（79）、`MOVE_TO`（42），叠加 `block-and-carve` 临时地形位 6–7 造出 13 / 41 格活动气泡。 | **影响力图（Influence Maps）、拴绳半径、守备区域与护卫标签**，直接接入关卡编辑器的巡逻样条与威胁热力图。 | **保留：** 策划始终需要声明式地表达「守桥 / 护送法师」。**改变：** 往地形网格写临时墙位被独立的空间影响力层取代。 | 影响力图更易维护，但纯软权重容易让守卫被风筝「漏岗」，往往仍须搭配类似 `block-and-carve` 的硬性活动半径限制。 |
| **6. 机制 Boss 与特殊脚本** | 按敌人 ID 与道具槽位硬编码截胡（`Prism Flower 93`、`Zeon Guard 38`、`Burst Rock 32`、`Kraken` 专属移动消耗、治愈之雨 8 号道具 / 0 号敌槽闸门）。 | **数据驱动的 Boss 阶段状态机、明牌范围预警与机制化友军误伤/位移解谜**（*Into the Breach* 直接把敌方友伤做成了玩家核心武器）。 | **保留：** 令人难忘的战役依然靠「有意打破常规 AI」出彩。**改变：** 写死在主分发器里的特例变成了可复用机制模块，意外友伤升级为刻意设计。 | 把 Boss 特例硬编码进核心 AI 入口无法支撑大型长线项目；数据化阶段触发与清晰范围预警是现代必备基础设施。 |

横跨三十年，最反直觉的延续其实是这一点：**现代战棋几乎从不靠把搜索树算深三步来赢过《光明力量 II》。** 在战术网格上，一个冷酷的 3 步极大极小 AI 很快就会学会第二回合全员集火秒掉你的主角或奶妈——这带来的是挫败而不是戏剧张力。三十年来真正进化的，是**可读性、可编排性与设计意图的外显**：把隐形多边形变成可读的威胁图，把黑盒随机摇摆变成可博弈的意图预告，把整场战斗的三幕节奏牢牢交回关卡策划手中。

## 6. 可复用的战棋 AI 策划自查清单

以下 8 条为基于本拆解提炼的**推断**型工程与策划检查清单，可直接用于新战棋项目的 AI 设计评审：

1. **先定关卡分波预算，再调微观打分权重：** 在微调目标评分公式前，先定好第 1–2 回合与中后盘各自投入多少兵力（SF2 通过区域与击杀闸门暂缓了 **51.2%** 的敌方兵力）。
2. **明确拉怪与伏兵的「信息可见性契约」：** 只要关卡存在触发区或援军，就必须显式决定玩家在行动前能否预览边界；若游戏主打精密策略解谜，切忌留下一踩即炸的隐形多边形。
3. **把「集火严格度」做成独立的难度杠杆：** SF2 的 `Normal → Hard` 证明，改变敌人斩杀与补刀的可靠度（86% 敌人从脚本 3 切到脚本 1）比单纯拉高攻防倍率优雅得多。
4. **保留轻量估伤与真实结算的解耦，但严测边界下限：** 近似估伤是极佳的工程取舍，前提是地形/抗性截断不会算出荒谬的 `0` 伤假象，范围累加也不会发生有符号溢出。
5. **在构建期校验「敌人配置 → AI 可达性」：** 只要配置表给敌人挂了法术、道具或 AI 指令集，CI 就必须验证 AI 评估器确实能合法选中它，杜绝 SF2 那样 6 套闲置指令集与 4 种被锁死的增益法术敌人。
6. **把阵型拴绳与输出评分拆开维护：** 为关卡策划提供声明式的守点、护卫与活动半径约束（即 `MOVE_TO`、`FOLLOW_ENEMY` 与 `block-and-carve` 的现代等价物），避免重甲前排为了追诱饵丢掉隘口。
7. **把友军误伤与占位过滤统一到同一套规则口径：** 若机制攻击（激光、自爆、击退）在决策时只看敌对阵营、结算时却波及全员，应将其升级为明牌可利用的机制，而非两个辅助函数口径不一留下的意外。
8. **为难度曲线、背包顺序与退化状态补齐不变式测试：** 自动化校验难度单调性、背包筛选与槽位顺序无关、网格坐标不越界，以及目标列表为空或跟随目标阵亡时的安全退回。

## 7. 证据依据、验证夹具与开放边界

本文全部原版事实均绑定美版零售 ROM（`SHA-256: 9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`）与 `ShiningForceCentral/SF2DISASM` 提交 `c834c652b6862bc5679fd7f69a38a7093206efc6`。涉及现代战棋的演化对比与策划清单均明确标为**推断**，仅基于公开可见的玩家侧机制，不代表对第三方闭源实现的断言。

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

[English Source](../../../synthesis/themes/srpg-ai-evolution.md) · [重制设计地图](../../design-map.md) · [战术战斗循环](tactical-battle-loop.md)
