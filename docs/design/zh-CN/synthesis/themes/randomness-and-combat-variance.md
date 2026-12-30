# L2 · 随机数流与战斗方差机制拆解

本页完整拆解美版《光明力量 II》（*Shining Force II*）的伪随机数流架构、战斗与成长全流程的概率检定规则，以及 1993 年原版战斗界面的可见/隐藏信息边界。所有原版机制均绑定固定 68000 反汇编基线（`SF2DISASM` 提交 `c834c652b6862bc5679fd7f69a38a7093206efc6`）与主仓 H2/H3 测试夹具。具体整型伤害步骤、属性刷新顺序与敌方 AI 决策链请对照[核心战斗数值与成长速查](battle-numbers.md)、[战术战斗循环](tactical-battle-loop.md)与[战斗 AI 机制拆解](battle-ai-mechanics.md)。

## 1. 双伪随机数流与种子所有权

**已确认**（见 `code/common/tech/randomnumbergenerator.asm` 与 `code/common/tech/thinkingairng.asm`）：《光明力量 II》在工作 RAM 中维护了**两条彼此独立的线性同余生成器（LCG）**，对外共暴露六项服务入口：

| 服务入口 | ROM 地址 | 静态直接调用点 | 状态操作数与递推公式 | 有界输出与边界行为 |
| --- | ---: | --- | --- | --- |
| `GenerateRandomNumber` | `0x1600` | 131 处直接调用 | 16 位 `RANDOM_SEED`（`$FFDEA4`）：`s' = (13 × s + 7) & 0xFFFF` | `range <= 32767` 时返回 `floor(s' × range / 65536)`；**`range == 0` 仍会推进 `RANDOM_SEED`** 并返回 `0` |
| `GenerateRandomOrDebugNumber` | `0x1674` | 26 处直接调用 | 回退时共用 `RANDOM_SEED` | 开启 `DEBUG_MODE_TOGGLE` 时按右/上/左/下优先级直接返回 `0/1/2/3` 且**不推进 `RANDOM_SEED`**；关闭调试或无方向键输入时落回 `GenerateRandomNumber` |
| `GenerateRandomNumberUnderD6` | `0x1AD0B4` | 6 处经 `j_` 别名 | 通过 `GenerateRandomValueSigned` 读写 `RANDOM_SEED_COPY`（`$FFDFB0`）高字节 | 低字节范围 `0, 1, 128..255` 更新一次字节后立即返回 `0`；`2..127` 循环重试直至无符号字节 `< range`（`0..range-1`），不动 `RANDOM_SEED` |
| `GenerateRandomValueSigned` | `0x1AD090` | 由 `UnderD6` 调用 | 大端字 `$FFDFB0` 高字节 `b`：`b' = (signExtend(b) × 541 + 12345) & 0xFF` | 将结果写回 `$FFDFB0` 高字节，保持低字节不变 |
| `WaitForRandomValueToMatch` | `0x1628` | 0 处直接调用 | 经 `GenerateRandomValueUnsigned` 读写 `RANDOM_SEED_COPY` 整字 | 静态调用图中未使用；已由受限 H3 矩阵覆测 |
| `GenerateRandomValueUnsigned` | `0x1652` | 由 `WaitFor...` 调用 | `$FFDFB0` 整字：`w' = (w × 541 + 12345) & 0xFFFF`，返回低字节 | 常规战斗调用者不使用，独立于思考 AI 单字节通道 |

**已确认**（跨流耦合，见 `code/common/scripting/text/textfunctions_1.asm` 与 `code/common/menus/diamondmenu.asm`）：`ParseSpecialTextSymbol`（`symbol_wait1` / `@wait2`）与 `ExecuteDiamondMenu` 会调用主随机 `GenerateRandomNumber(256)`，并把返回字节写入 **`RANDOM_SEED_COPY` 的高字节**（保留其低字节）。因此，思考 AI 抽签从不推进 `RANDOM_SEED`，但文本等待与菱形菜单轮询会周期性地用主随机流覆写思考 AI 种子字节。

```mermaid
flowchart TD
    MS["16 位主随机流：RANDOM_SEED ($FFDEA4)"] --> TO["整轮出手顺序：AGI 浮动 + RNG(3)-1"]
    MS --> CB["物理交战：停手、闪避、暴击、浮动、诅咒、连击/反击"]
    MS --> SP["法术与状态：法术暴击、抗性 RNG(8)、SPOIT RNG(3)"]
    MS --> AT["回合后自然解除：STUN RNG(2)、SLEEP/MUDDLE/SILENCE 掩码抽签"]
    MS --> RW["奖励与成长：EXP RNG(16)x2、稀有掉落 RNG(32)、损坏 RNG(4)、升级 RNG(128)x2"]
    MS --> AIM["AI 主随机调用：脚本 3 RNG(3)、攻击类别 RNG(6)"]
    MS -->|"文本等待与菱形菜单：GenerateRandomNumber(256)"| TC["8 位思考随机流：RANDOM_SEED_COPY 高字节 ($FFDFB0)"]
    TC --> AIS["AI 思考随机调用：待机 RNG(8)/RNG(2)、法术与道具 RNG(2)、Burst Rock RNG(6)"]
```

## 2. 战斗与成长全流程随机检定清单

### 2.1 整轮出手顺序（先攻浮动）

**已确认**（静态源码与运行实测：`GenerateBattleTurnOrder`，`0x25544`；`sf2-turn-order-boundaries-v1`，`tests/fixtures/h3/turn-order-boundaries-v1.json`）：每个整轮回合开始时遍历所有已上阵且存活的单位（先 30 个己方槽，再 30 个敌方槽）重建 `BATTLE_TURN_ORDER`：

1. 取 `base = currentAGI & 0x7F`，令 `spread = base >> 3`（即 `floor(base / 8)`）。
2. 连续两次调用 `GenerateRandomNumber(spread)`（`+rng1 - rng2`），再加上 `GenerateRandomNumber(3) - 1`。即便 `base < 8`（`spread == 0`），前两次调用返回 `0` 但**照常推进 `RANDOM_SEED`**。
3. 以 `(combatant, score)` 写入队列，`score` 截断为 **8 位有符号字节**（`-128..127`）。
4. 若原始 `currentAGI >= 128`（第 7 位置位），追加第二次行动条目：基数为 `base2 = floor(base × 5 / 6)`，得分为 `base2 + RNG(base2 >> 3) - RNG(base2 >> 3)`（不含 `RNG(3) - 1`）。
5. 按**有符号字节**降序稳定冒泡排序；同分保留插入顺序（己方在敌方前、槽位小者在前）。`AGI 127` 向上浮动成无符号 `135` 时会卷绕为有符号 `-121`，反而排到队尾。

### 2.2 物理攻击结算链（停手、闪避、暴击、浮动、诅咒与追击）

**已确认**（涵盖 `code/gameflow/battle/battleactions/` 静态源码与受限 H3 夹具）：一次普通物理攻击按顺序最多触发八道基于 `RANDOM_SEED`（经 `GenerateRandomOrDebugNumber`）的概率检定：

| 阶段 | 源码例程 | 随机调用与命中条件 | 精确概率 / 公式 |
| --- | --- | --- | --- |
| 1. 攻击前停手 | `initbattlesceneproperties.asm` | `CURSE`：`RNG(4)`；`STUN`：`RNG(4)` | 每项生效异常各 `1/4`（`25%`）概率无法出手 |
| 2. 闪避 | `determinedodge.asm` | 目标处于 `SLEEP`/`STUN` 时跳过；混乱攻击者 → `RNG(2)==0`；目标为 `FLYING`/`HOVERING` 且攻击者非弓系 → `RNG(8)==0`；其余 → `RNG(32)==0` | **`0%` / `3.125%` / `12.5%` / `50%`** 四档分类表——**AGI 完全不影响闪避**；闪避成功直接跳过第 3–5 步 |
| 3. 特殊/常规暴击或异常 | `determinecriticalhit.asm` 与 `table_CriticalHitDefinitions` | 4 位暴击武艺索引 16 项表（`RNG(n)==0`）；`MMNK`/`RBT` 特殊暴击（`1/16`）强制 `range = 1` | 索引 `0–7`：`1/32, 1/16, 1/8, 1/4` × `+50%`（`>>1`）或 `+25%`（`>>2`）；索引 `8`：`0%`；索引 `9–15`：`1/4` 附加毒/眠/麻/乱/缓/吸魔/沉默（`+0%` 伤）；`Gisarme` 将非免疫暴击转为即死斩首 |
| 4. 双掷向下伤害浮动 | `inflictdamage.asm` | `range = floor(d / 8) + 1`；连续两次 `RNG(range)` | `final = max(d - rng1 - rng2, 1)`——以 `d` 为上限向下的对称三角分布（最大衰减 `2 × floor(d / 8)`） |
| 5. 己方诅咒反噬 | `inflictcursedamage.asm` | 带 `CURSE` 的己方攻击者：`RNG(2) != 0` | `1/2`（`50%`）概率承受 `floor(final / 8) + 1` 点反噬伤害；敌方直接跳过 |
| 6. 二连击 | `determinedoubleandcounter.asm` | 2 位连击武艺（`0..3`）→ `RNG(32/16/8/4) == 0` | `3.125% / 6.25% / 12.5% / 25%`；目标倒下、攻击者混乱或同阵营时拒收 |
| 7. 反击 | `determinedoubleandcounter.asm` | 目标的 2 位反击武艺（`0..3`）→ `RNG(32/16/8/4) == 0` | `3.125% / 6.25% / 12.5% / 25%`；浮动前伤害折半；目标阵亡、超射程、睡眠、麻痹、同阵营或特例排除（`Burst Rock`、`Kraken Head`、`Prism Flower`、`Zeon Guard` 及攻击 `Taros`）均拒收 |
| 8. 混乱自击守卫 | `battleactions` 行动检查 | 仅混乱且选中自身时：`RNG(2)`（`0` 执行，`1` 停手） | `50%` 自伤 vs `BATTLEACTION_MUDDLED` 停手；鲍伊与敌 128 号槽受保护且不耗随机数 |

### 2.3 法术暴击、异常抗性阈值与回合后自然解除

**已确认**（见 `sf2enums.asm`、`castspell.asm`、`calculatespelldamage.asm` 与 `processafterturneffects.asm`）：

| 法术 / 状态类别 | 随机规则 | 已确认概率与特例 |
| --- | --- | --- |
| 攻击法术暴击 | `RNG(n) == 0` 在共用向下浮动前追加 `floor(adjustedPower / 4)` | 源码枚举分母：`1/32`（`BLAZE`、`FREEZE`、`BLAST`、`DAO`、`APOLLO`）、`1/16`（`FLAME_BREATH`、`NEPTUN`）、`1/8`（`BOLT`、`ATLAS`、`BUBBLE_BREATH`）、`0`（`DEMON_BREATH`）；`BLAZE` 已获运行实测 |
| 共用法术伤害浮动 | `InflictDamage`：`range = floor(d / 8) + 1`，`max(d - rng1 - rng2, 1)` | 与物理攻击共用双掷向下浮动；`HEAL`/`AURA` 不掷浮动 |
| 状态法术（`SLEEP`、`MUDDLE 2`、`DESOUL`、`DISPEL`） | `RNG(8) >= 5 + setting`（`setting` 为 2 位 `STATUS` 抗性 `0..3`） | 抗性 `0/1/2/3` 对应命中率：**`3/8`（`37.5%`）、`2/8`（`25%`）、`1/8`（`12.5%`）、`0/8`（`0%` 免疫）**；目标不会法术时 `DISPEL` 亦强设阈值 `8` |
| `SLOW` 与 `MUDDLE 1` 特例 | `SLOW` 抗性 `0` → 阈值 `0`（`100%` 必中），`1/2/3` → `6/7/8`；`MUDDLE 1` 无视抗性取阈值 `5`（`3/8`），仅当已带 `MUDDLE 2` 位（`0x0008`）时改判阈值 `8` | 状态法术并不共用同一张抗性阈值表 |
| `SPOIT` 吸魔 | 每目标 `3 + RNG(3)`，受目标当前 MP 封顶 | 均匀抽取 `3、4、5` MP；不受 `SILENCE` 阻断 |
| 回合后 `STUN` 解除 | `GenerateRandomNumber(2) == 0` | 回合结束时 `1/2`（`50%`）概率解除 `STUN` |
| 回合后 `SLEEP`、`MUDDLE`、`SILENCE` 解除 | `GenerateRandomNumber(counter × unit)` 与位掩码相与 `== 0` | 精确位掩码概率为：**计数 3 时 `1/3`、计数 2 时 `1/2`、计数 1 时 `100%`**（计数 1 必然无法含掩码最低位；源码注释所写 `1/4, 1/3, 1/2` 整体偏小一档）；`SLOW`/`ATTACK`/`BOOST` 确定性递减（`3→2→1→0`） |

### 2.4 战利品、道具损坏、AI 抽签与升级保底

**已确认**（静态源码与 H2/H3 夹具）：

- **行动经验浮动（`giveexpandgold.asm`）：** 在（如适用）Battle 01 折半之后，顺序执行两次 `RNG(16)`——第一次掷 `0` 加 `1`，第二次掷 `0` 减 `1`（净 `+1` 与 `-1` 各占 `15/256`，`226/256` 不变），保底不低于 `1` EXP。金币从不浮动。
- **敌方道具掉落（`dropenemyitem.asm`、`sf2-enemy-item-drops-v1`）：** 跨越 `22` 场战斗的 `30` 条记录中，`27` 条在持有且标志位（`0–29`）未置位时必掉；**3** 件硬编码首领武器（`TAROS_SWORD`、`IRON_BALL`、`COUNTER_SWORD`）需过 `RNG(32) == 0`（`3.125%`）。即便一次性掉落标志已置位，这三件物品仍会先消耗一次 `RNG(32)` 再因标志跳过发放。
- **使用装备损坏（`breakuseditem.asm`）：** 己方使用可损坏道具时，完好装备按 `RNG(4) == 0`（`25%`）概率裂损；再次使用已裂损装备则确定性销毁。
- **AI 决策抽签：** `脚本 3` 逐目标掷 `RNG(3)`、攻击类别掷 `RNG(6)`（`AQUA 1` 绕过）走主 `RANDOM_SEED`；待机（`RNG(8)`、`RNG(2)`）、法术与道具二选一（`RNG(2)`）及 `Burst Rock`（`RNG(6)==4`）走 `RANDOM_SEED_COPY`。详见[战斗 AI 机制拆解](battle-ai-mechanics.md#35-行动类别双随机流aqua-1-直通与平分决胜)。
- **升级成长随机与保底（`levelup.asm`、`sf2-calculate-stat-gain-startup-v1`）：** 每项启用成长曲线（依次为 HP、MP、ATT、DEF、AGI；`NONE` 曲线不耗随机数）调用两次 `GenerateRandomNumber(128)`：`randomizedGain = floor((projectedDelta + rng1 - rng2 + 128) / 256)`。若 `current + randomizedGain < expectedMinimum`，追加 **`+1` 最低期望保底补偿**（防止长期成长大幅跌破曲线；30 级起 `projectedDelta` 改为固定 `384 = 1.5 × 256` 并对照存储预测值）。

## 3. 1993 原版战斗界面的可见与隐藏信息边界

**已确认**（见 `code/common/menus/landeffectwindow.asm`、`memberscreen.asm` 与 `code/gameflow/battle/battlefunctions/`）：在确认提交战斗行动前，1993 原版战场界面仅打开五类窗口——`BattlefieldMiniStatusWindow`、`LandEffectWindow`、`BattleEquipWindow`、`MemberScreen` 以及（仅 Battle 44）`TimerWindow`：

| 信息类别 | 1993 原版战场 UI 可见性 | 源码级精确事实与偏差 |
| --- | --- | --- |
| 当前 HP、MP、LV、EXP、ATT、DEF、AGI、MOV、魔法、物品、异常状态 | **可见** | 由 `BattlefieldMiniStatusWindow` 与 `MemberScreen`（`memberscreen.asm`）呈现 |
| 地形防御效果读数（`LAND EFFECT`） | **可见——但高于实际减伤** | `landeffectwindow.asm` 直接执行 **`mulu.w #15,d0`** 显示 **`0% / 15% / 30%`**，但 `calculatedamage.asm` 实际乘数为 `256/256`、`230/256`（减伤 **≈10.2%**）、`205/256`（减伤 **≈19.9%**） |
| 战果预测（预计伤害 / 斩杀预览） | **隐藏** | `battlefunctions` 中不存在任何确认前战果预测窗口 |
| 闪避、暴击、二连击、反击与异常附加概率（武艺字节） | **隐藏** | 打包武艺字节在 `MemberScreen` 与目标小卡上均不显示 |
| 元素与状态抗性（`0..3` 四档设置） | **隐藏** | 打包抗性字在战场检视与队员详情页均不可见 |
| 本轮精确出手顺序队列（`BATTLE_TURN_ORDER`） | **隐藏** | 仅聚焦当前行动单位；玩家只能看到原始 `AGI`，看不到已随机排好的队列 |
| 状态法术命中率、剩余异常计数（`1–3`）与 AI 触发区 | **隐藏** | 异常仅显示存在状态，不显示剩余层数或命中 `%`；AI 多边形与难度脚本均不可见 |

## 4. 源码级已确认的随机数怪癖与确定性陷阱

以下七项全部在固定 68000 源码与 H2/H3 夹具中**已确认**：

| 序号 | 源码级已确认的怪癖或陷阱 | 在美版原版中的机制后果 |
| --- | --- | --- |
| 1 | **`GenerateRandomNumber(0)` 照常推进 `RANDOM_SEED`** | 低敏捷单位（`AGI < 8`，`spread = 0`）排先攻时虽两次均返回 `0`，但依然消耗两次主随机种子推进。 |
| 2 | **`LandEffectWindow` 的 `mulu.w #15,d0` 显示夸大** | 界面显示平原 `15%`、森林/草地 `30%`，而实际整数乘数（`230/256`、`205/256`）仅减伤约 `10.2%` 与 `19.9%`。 |
| 3 | **回合后解除注释与位掩码算术不符（`processafterturneffects.asm`）** | `SLEEP`/`MUDDLE`/`SILENCE` 提前解除判定 `(RNG(counter × unit) & mask) == 0`，实际概率为 **`1/3`、`1/2`、`100%`**，而非源码注释所称的 `1/4, 1/3, 1/2`。 |
| 4 | **`GenerateRandomNumberUnderD6` 注释矛盾与长重试链** | 实际返回值域为 `0..range-1`（并非下界 `2`），`0, 1, 128..255` 立即返回 `0`，且在大端 `$FFDFB0` 高字节上可能触发长重试（如 `random-services-v1.json` 实测 57 步）。 |
| 5 | **文本/菱形菜单高字节覆写与音乐/帧节奏耦合** | `symbol_wait1`、`@wait2` 与 `ExecuteDiamondMenu` 会以 `GenerateRandomNumber(256)` 覆写 `$FFDFB0` 高字节，菜单轮询与等待时序会同时改变主随机与后续思考 AI 抽签。 |
| 6 | **稀有掉落已置位仍耗 `RNG(32)` + 不可达 `RNG(3)` 尾支** | `dropenemyitem.asm` 对 `TAROS_SWORD`/`IRON_BALL`/`COUNTER_SWORD` 先掷 `RNG(32)` 再检一次性标志位，且无条件跳过了一段死代码 `j_IsBattleUpgradable` + `RNG(3)`。 |
| 7 | **先攻有符号字节卷绕与 `INCREASE_DOUBLE` 武艺掩码缺陷** | `AGI 127` 掷出原始字节 `135` 会翻成 `-121` 排至队尾；装备 `Ninja Katana`（`INCREASE_DOUBLE`）会抹掉 `NINJ` 原有的 `1/8` 反击位并重置回 `1/32`（`0x94 → 0x24`）。 |

## 5. 证据依据、验证夹具与开放边界

本页全部原版事实均绑定美版零售 ROM（`SHA-256: 9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`）与 `ShiningForceCentral/SF2DISASM` 提交 `c834c652b6862bc5679fd7f69a38a7093206efc6`。未经运行复现的跨调用时序、完整多回合分布与未测装备/职业组合仍按静态链记为**推断**，未在运行边界确立的项标为**未知**。

| 证据范围 | 状态 | 主仓规范所有者与可执行测试夹具 | 明确的开放边界（**未知**） |
| --- | --- | --- | --- |
| 16 位主随机流、调试方向覆写与六入口随机服务 | **已确认**（静态 + H3 运行时） | [随机服务合同（英文源）](../../../contracts/system/randomness.md) · [技术服务研究（英文源）](../../../../research/system/technical-services.md#rng-service-contract) · `sf2-rng-generate-random-number-v1`（`tests/fixtures/h3/rng-v1.json`） · `sf2-rng-debug-override-v1`（`tests/fixtures/h3/debug-rng-v1.json`） · `sf2-random-services-matrix-runtime-v1`（`tests/fixtures/h3/random-services-v1.json`） | 自然全流程文本/菜单/AI 调用时序与跨调用方种子副本生命周期 |
| 整轮出手顺序随机、二动与有符号字节卷绕 | **已确认**（静态 + H3 运行时） | [战斗生命周期合同（英文源）](../../../contracts/battle/battle-control-lifecycle.md#turn-order-construction) · [随机数与战斗计算（英文源）](../../../../research/battle/runtime-rng-and-battle-math.md#confirmed-statically-and-at-runtime-turn-order-score) · `sf2-turn-order-boundaries-v1`（`tests/fixtures/h3/turn-order-boundaries-v1.json`） | 状态修正后的敏捷交互与多名 `AGI >= 128` 单位同轮共存 |
| 物理闪避、地形效果、暴击、浮动、连击/反击与追击条件 | **已确认**（静态 + 受限 H3 运行时） | [物理交战合同（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) · `sf2-physical-damage-land-archer-v1`（`tests/fixtures/h3/physical-damage-v1.json`） · `sf2-physical-damage-application-v1`（`tests/fixtures/h3/physical-damage-application-v1.json`） · `sf2-successful-airborne-dodge-v1`（`tests/fixtures/h3/dodge-v1.json`） · `sf2-attack-chain-double-counter-v1`（`tests/fixtures/h3/attack-chain-v1.json`） | 已测项之外的完整暴击/异常表实机覆盖与二次/反击暴击资格 |
| 法术抗性、暴击、状态阈值与回合后自然解除 | **已确认**（静态 + 受限 H3 运行时） | [法术结算合同（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline) · `sf2-spell-damage-resistance-v1`（`tests/fixtures/h3/spell-damage-resistance-v1.json`） · `sf2-after-turn-status-lifecycle-v1`（`tests/fixtures/h3/after-turn-status-lifecycle-v1.json`） | 自然多回合完整状态生命周期与未测法术/吐息族 |
| 经验浮动、稀有首领掉落、道具损坏与升级保底 | **已确认**（静态 + 受限 H3 运行时） | [行动脚本研究（英文源）](../../../../research/battle/battle-actions.md) · [升级成长合同（英文源）](../../../contracts/party/level-up.md#confirmed-original-sequence) · `sf2-enemy-item-drops-v1`（`tests/fixtures/h2/enemy-item-drops-v1.json`） · `sf2-enemy-item-drop-behavior-v1`（`tests/fixtures/h3/enemy-item-drop-behavior-v1.json`） · `sf2-calculate-stat-gain-startup-v1`（`tests/fixtures/h3/stat-gain-v1.json`） | 全量可损坏装备的实机损坏频次与自然通关掉落分布 |

[English Source](../../../synthesis/themes/randomness-and-combat-variance.md) · [随机性与信息透明 30 年演化分析](../analyses/srpg-randomness-and-transparency.md) · [核心战斗数值与成长速查](battle-numbers.md) · [重制设计地图](../../design-map.md)
