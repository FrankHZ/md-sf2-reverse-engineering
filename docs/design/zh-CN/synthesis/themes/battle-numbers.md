# L2 · 核心战斗数值与成长速查

[战术篇](tactical-battle-loop.md)里的贾哈（Jaha）有 9 HP。**挨了两击，还等得到治疗吗？** 假设他站在平原上，巨鼠（Huge Rat）咬了两次，每次都是普通一击。他还剩 1 HP。最后这一点能算准，莎拉（Sarah）能补回多少也能算准。可要问她赶不赶得上，敏捷只能告诉你有哪些可能。

| 想查什么 | 能算到哪一步 |
| --- | --- |
| [用哪组属性？](#1-基础属性当前属性状态与装备叠加顺序) | 当前攻防已经算过装备。能不能扛住，看当前 HP。 |
| [一击最多掉多少血？](#2-物理伤害地形防御与追击) | 确定攻击类型后，按伤害没有下浮来算。 |
| [法术能改变这点余量吗？](#3-法术伤害属性抗性与治疗上限) | 挨法术看抗性，治疗最多补回缺少的 HP。 |
| [谁能先动？](#4-敏捷与出手顺序为什么高-agi-也不保证先动) | 比较得分区间，碰到同分再看谁排在前面。 |
| [能指望升级救急吗？](#5-行动经验等级差档位阈值与升级刷新) | 升级可能抬高 HP 上限，当前 HP 原样不动。 |

手算时，每遇到一次 `floor` 就向下取整一次。`n` 为正时，`RNG(n)` 从 `0` 到 `n - 1` 中取一个整数。两次抽取的结果可以不同。

## 1. 基础属性、当前属性、状态与装备叠加顺序

用贾哈的当前防御（7）去挡巨鼠的当前攻击（12）。有这两个数，就能[直接算伤害](#2-物理伤害地形防御与追击)。要是想换件装备或加个状态再试，先重算受影响的属性。

| 属性层级 | 保存什么 | 避免算错的关键区分 |
| --- | --- | --- |
| **存储基础属性与职业初始值** | 存储的最大 HP/MP、基础 ATT/DEF/AGI、**`MOV_BASE`**（由职业加载初始化），以及职业抗性与特殊攻击概率 | 升级、转职或**永久成长消耗品**（如 Power Water、Running Pimento，见[永久成长道具（英文源）](../../../../../remake/docs/domain/permanent-growth-items-design.md#effects-and-feedback)）都会改写存储基础值。刷新时 `InitializeCurrentStats` 复制的是存储的 **`MOV_BASE`**，因此 Running Pimento 不会在普通刷新中被职业默认值抹掉（仅转职重载职业时会改写 `MOV_BASE`）。**基础 ATT 不含已装备武器加成**。 |
| **当前 HP / MP** | 战场上的实时血量与法力 | 升级和属性刷新**不会改动当前 HP/MP**——提高上限不会顺带回血回蓝。 |
| **当前有效属性** | 实际代入战斗公式的 ATT/DEF/AGI/MOV/抗性/特殊攻击概率 | 按“存储基础/职业值 → 状态修正 → 按背包槽位顺序依次结算已装备物品”重算。读取已刷新好的面板或参考队伍数据时，**不要再次叠加武器 ATT**。 |

**已确认的刷新顺序**（[属性刷新规则（英文源）](../../../contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh) · [戒指与刷新规则（英文源）](../../../../../remake/docs/domain/ring-equipment-design.md#original-rules-and-evidence)）：

1. 将存储的基础 ATT、DEF、打包 AGI 与 `MOV_BASE`（以及职业抗性与特殊攻击概率）复制到当前属性（[基础值复制源码（英文源）](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/updatecombatantstats.asm#L293-L304)）。
2. 按**刷新后的基础值**独立计算各状态档位的整数向下取整修正（状态计数 `counter` 为 `1`、`2` 或 `3`，代表档位大小，不是简单的有/无开关）：
   - **强攻（ATTACK）**：`当前 ATT += floor(基础 ATT × counter / 8)`
   - **强化（BOOST）**：`当前 DEF += floor(基础 DEF × counter / 8)`，`当前 AGI += floor(基础 AGI × counter / 8)`
   - **迟缓（SLOW）**：`当前 DEF -= floor(基础 DEF × counter / 8)`，`当前 AGI -= floor(基础 AGI × counter / 8)`
   - **眩晕（STUN）**：`当前 AGI -= 5`，`当前 MOV -= 1`
3. 按**实际携带槽位顺序**遍历 4 格物品栏，对每件已装备物品逐项执行属性增减并各自钳位——原版**不存在固定的“先武器后戒指”顺序**，当多件装备在中间步骤触及 `0` 或上限时，直接合并净增减并不等价（[装备刷新顺序（英文源）](../../../../../remake/docs/domain/equipment-use-repair-design.md#whole-game-equipment-agreement-2268)）。

如果只穿戴一件装备，且中间没碰到上下限，可以直接相加。以斯莱德 THIF 基础 `ATT 47 / DEF 39 / AGI 40 / MOV 7` 为例，满层 ATTACK/BOOST/SLOW + STUN 且仅装备 Thieve's Dagger（`ATT +17, AGI +5`，无中间钳位），刷新为 `ATT = 47 + 17 + 17 = 81`、`DEF = 39 + 14 - 14 = 39`、`AGI = 40 + 15 - 15 - 5 + 5 = 40`、`MOV = 6`。

己方佩戴诅咒装备会在刷新时重新附上诅咒（CURSE）；敌人佩戴诅咒装备时仍享受属性加成，但会抑制诅咒状态写入（[敌人诅咒抑制（英文源）](../../../contracts/party/level-up.md#confirmed-enemy-curse-suppression)）。

**增长上限。** 基础与当前 ATT、DEF、MOV 都以 200 为限。AGI 保留第 7 位，低 7 位的上限分别是基础 100、当前 127。已观察到的当前 DEF、MOV 和 AGI 减法到 0 为止。当前 ATT 减到零以下和其他未实测的情况仍为**未知**。[属性上下限（英文源）](../../../contracts/party/level-up.md#confirmed-stat-clamp-boundaries)

## 2. 物理伤害、地形防御与追击

**估算要留多少 HP，先按这一击的最高伤害算。** 假设普通攻击浮动前的伤害为 `d`，两次抽取合计最多减掉 `2 × floor(d / 8)`。算到 7，最后就挨 7 点。算到 8，按公式可能挨 6 到 8 点。有 8 HP 就得看运气，有 **9 HP** 才一定扛得住这一下。[物理交战规则（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline)

| 步骤 | 整数公式与规则（向零取整） | 边界与注意事项 |
| --- | --- | --- |
| 1. 闪避 | **先于伤害**判定；闪避成功直接跳过全部伤害步骤（地面非弓箭手打浮空目标已确认 `RNG(8) == 0` 闪避）。 | 其余武器/移动类型的完整闪避条件仍为**未知**（[闪避步骤（英文源）](../../../contracts/battle/combat-resolution.md#1-decide-dodge-before-calculating-damage)）。 |
| 2. 基础攻防差 | `damage = max(当前 ATT - 当前 DEF, 1)` | 直接使用已刷新好的当前 ATT 与 DEF（[基础伤害（英文源）](../../../contracts/battle/combat-resolution.md#2-calculate-base-physical-damage-with-integer-arithmetic)）。 |
| 3. 防御方地形效果 | 档位 `0`（面板显示 `0%`）：`floor(damage × 256 / 256)`<br>档位 `1`（面板显示 `15%`）：`floor(damage × 230 / 256)`<br>档位 `2` / 其余（面板显示 `30%`）：`floor(damage × 205 / 256)` | **不能把面板 `15%` / `30%` 直接当减伤乘数**：实际因子是 `230/256 ≈ 89.8%`（约减伤 10.2%）与 `205/256 ≈ 80.1%`（约减伤 19.9%），且取**防御方所站地格**。 |
| 4. 对空加成 | 飞行或浮空目标面对 Brass Gunner / Archer / Centaur Archer / Stealth Archer：`damage += floor(damage / 4)` | 在地形减伤**之后**计算（实测例：`79 → floor(79×205/256) = 63 → 63 + floor(63/4) = 78`）。 |
| 5. 会心一击（暴击） | 已确认特殊攻击定义 0 的首次攻击：`RNG(32) == 0` 时 `damage += floor(damage / 2)`（`78 → 117`）。 | 其余暴击定义以及二连击/反击能否暴击仍为**未知**（[暴击步骤（英文源）](../../../contracts/battle/combat-resolution.md#3-apply-the-confirmed-critical-modifier)）。 |
| 6. 反击减半 | 反击（attack type 2）在随机浮动**之前**减半：`damage = floor(damage / 2)`（`10 → 5`）。 | 仅反击生效（[反击减半（英文源）](../../../contracts/battle/combat-resolution.md#4-apply-counter-half-damage-before-spread)）。 |
| 7. 向下浮动 | `range = floor(damage / 8) + 1`，按同一个范围抽两次，`max(damage - RNG(range) - RNG(range), 1)`。 | Burst Rock 跳过两次抽取，仍有 1 点保底。[浮动步骤（英文源）](../../../contracts/battle/combat-resolution.md#5-apply-the-two-roll-downward-spread) · [伤害下限（英文源）](../../../contracts/battle/spell-resolution.md#4-reuse-the-common-downward-damage-spread) |

| 8. HP 截断与回放 | 临时 HP 扣减并截断到 `0`；演出回放前先恢复快照再写入持久伤害（不是治疗）。 | 更多随机种子与全输入区间的运行时下限边界仍为**未知**。 |

**中途算到 0 怎么办？** 攻防差只有 1，打在平原上，`floor(230 / 256) = 0`。反击把 1 减半，也得 0。此时 `range = 1`，两次都抽到 0。只要命中，最后仍有 **1 点伤害**。闪避成功则跳过伤害计算。[原版浮动与保底（英文源）](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/inflictdamage.asm)

**每一击分开算。** 首次攻击后，可能接着打第二击，再轮到对方反击。第二击按目标剩下的 HP 算，每一击都单独判闪避、算伤害。第一击致命或双方同阵营，都不会再有第二击或反击。混乱的攻击者不能二连击，催眠（SLEEP）、眩晕（STUN）或射程不够的目标不能反击。Burst Rock、Kraken Head、Prism Flower 和 Zeon Guard 不能发起反击，塔罗斯（Taros）出手则没人能反击他。[追击规则（英文源）](../../../contracts/battle/combat-resolution.md#7-construct-follow-up-attacks-in-original-order)

### 手算示例 1：Battle02 站平原还是站道路？（条件推演，**推断**）

沿用[首次接敌战例](../analyses/battle02-first-contact.md)的指定队伍，普通难度，首次开战，四名 1 级队员都满 HP 和 MP，没有异常状态。假设 `(10,13)` 的 131 号巨鼠在治疗前两次攻击贾哈，每次只命中一击，没有暴击、反击、其他伤害或属性变化。攻防差为 `max(12 - 7, 1) = 5`。下面两种结果都小于 8，不会再向下浮动。

| 贾哈脚下的地形 | 每击伤害 | 两击后剩余 HP | 挨两击还能活，最初至少要有多少 HP |
| --- | --- | --- | --- |
| 平原 `(11,13)` | `floor(5 × 230 / 256) = 4` | `9 → 5 → 1` | **9** |
| 道路 `(10,12)` | `floor(5 × 256 / 256) = 5` | `9 → 4 → 0` | **11** |

平原上也**经不起额外 1 点伤害**。自然通过 Battle01 后的队伍、巨鼠实际走哪条路、选谁作目标和随机结果仍为**未知**。[战例条件（英文源）](../../../synthesis/analyses/battle02-first-contact.md)

攻防差为 5 时，照面板的 15% 减伤恰好也算得 4。换成 25 试试。浮动前平原上是 `floor(25 × 230 / 256) = 22`，乘 0.85 却只算得 21。攻防差为 20 时，草地显示 30%，实际是 `floor(20 × 205 / 256) = 16`，乘 0.70 却只算得 14。按面板心算，可能把致命一击当成扛得住的一击。

## 3. 法术伤害、属性抗性与治疗上限

平原上的贾哈缺 8 HP。莎拉若能在射程 0–1 内出手，治疗（HEAL）1 花 3 MP，能补回 `min(15, 9 - 1) = 8 HP`，她原有的 10 MP 还剩 7。道路上的贾哈已经倒下，哪怕治疗 4 也救不回来。

要算挨一道伤害法术会掉多少血，改从威力和目标抗性算起，物理攻防差和地形减伤都用不上。[法术结算规则（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 步骤 | 伤害法术整数规则 | 关键注意与规则来源 |
| --- | --- | --- |
| 1. 转职威力加成 | 施法者职业 ID `>= 12` 时：`adjusted = floor(基础威力 × 5 / 4)`（如 `10 → 12`、`18 → 22`）。 | 未转职保持原威力（[威力调整（英文源）](../../../contracts/battle/spell-resolution.md#1-resolve-base-power-and-caster-adjustment)）。 |
| 2. 召唤术人数分摊 | `DAO`、`APOLLO`、`NEPTUN`、`ATLAS` 对每个目标按目标总数整数均分：`floor(adjusted / 目标数)`（如 `22 / 4 → 5`）。 | 圈住的目标越多、单体威力越低；APOLLO/NEPTUN/ATLAS 完整自然施放路径仍为**未知**。 |
| 3. 属性抗性 | 令 `quarter = floor(adjusted / 4)`，按对应元素的 2 位抗性档位分支：<br>• `0`（中性）：`adjusted`<br>• `1`（轻度抗性）：`adjusted - quarter`<br>• `2`（重度抗性）：`floor(adjusted / 2)`<br>• `3`（**弱点**）：`adjusted + quarter` | 用的是先取整后的 `quarter`，**不是**浮点 `75%` / `125%`。**务必区分使用方**：档位 `3` 对伤害法术是**弱点**，但对催眠、混乱 2、迟缓、封魔、摄魂等状态法术却是**免疫**（`RNG(8)` 门槛 `8` 不可达）（[抗性结算（英文源）](../../../contracts/battle/spell-resolution.md#2-apply-the-element-resistance-with-integer-truncation)）。 |
| 4. 法术暴击 | 烈焰（BLAZE）已确认：`RNG(32) == 0` 时再加一次 `quarter`（`15 → 18`）。 | 其余伤害法术暴击分支仍为**未知**（[法术暴击（英文源）](../../../contracts/battle/spell-resolution.md#3-roll-spell-critical-before-shared-variance)）。 |
| 5. 共用向下浮动 | 复用 `InflictDamage`：`range = floor(damage / 8) + 1`，`max(damage - RNG(range) - RNG(range), 1)`。 | 浮动后最低保留 `1` 点伤害（[共用浮动（英文源）](../../../contracts/battle/spell-resolution.md#4-reuse-the-common-downward-damage-spread)）。 |

**治疗规则**（[治疗 1 与边界（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-heal-1-subset)）：普通治疗（HEAL 1–3）与群体治疗（AURA 1–3）先算转职 `5/4`（例如 `VICR`/`MMNK` 施放治疗 1 为 `15 → 18`，治疗 3 为 `30 → 37`），再以 `缺失 HP = 最大 HP - 当前 HP` 封顶——不会溢出加血，也不能复活 `0 HP` 倒下队友。治疗 4 与群体治疗 4 的威力 `255` 是**满血哨兵值**，跳过转职缩放，直接恢复每个存活目标的全部缺失 HP。[状态法术的门槛、重施与持续时间（英文源）](../../../contracts/battle/spell-resolution.md)

### 手算示例 2：烈焰（BLAZE）2 抗性档位与治疗（HEAL）1 缺失 HP 封顶（原版受控实测，**已确认**）

**2A. 烈焰（BLAZE）2 四档火属性抗性**（`sf2-spell-damage-resistance-v1`，基础威力 `10`，耗 `6 MP`，四个 `100 HP` 目标，受控浮动抽得 `[0, 0]`）：

| 目标火抗档位 | 施法者职业 | `adjusted` → `quarter` | 抗性后威力 | 暴击（`RNG(32)`） | 浮动 `range` | 最终伤害 |
| --- | --- | --- | --- | --- | --- | --- |
| `0`（中性） | 未转职（`0`） | `10` → `2` | `10` | 抽得 `29`（否） | `2`（`0, 0`） | **10** |
| `1`（轻抗） | 未转职（`0`） | `10` → `2` | `10 - 2 = 8` | 抽得 `29`（否） | `2`（`0, 0`） | **8** |
| `2`（重抗） | 未转职（`0`） | `10` → `2` | `floor(10/2) = 5` | 抽得 `29`（否） | `1`（`0, 0`） | **5** |
| `3`（弱点） | 转职（`12`） | `floor(10×5/4) = 12` → `3` | `12 + 3 = 15` | 抽得 `0`（`+3`） | `3`（`0, 0`） | **18** |

最后一行的 18 点伤害同时算了**转职、弱点和暴击**。单算弱点，未转职时威力 10 在浮动前只有 `10 + floor(10 / 4) = 12`。实测指定了四个目标，第四次计算才换成职业 12。转职后自然施放烈焰的完整过程和多目标法术的自然选序仍为**未知**。

**2B. 治疗（HEAL）1 缺失 HP 封顶与治疗者的保底经验**（`sf2-heal1-self-recovery-v1`，Battle 01 受控自施，未转职 `PRST`，治疗 1 威力 `15`、耗 `3 MP`，目标 `95 / 100 HP`）：

1. 缺失 HP 只有 `100 - 95 = 5`，因此实际回复量从 `15` 被截断为 **`5 HP`**（回放后 HP `95 → 100`，MP `20 → 17`）。
2. 施法者是己方 `PRST`（仅 `PRST`/`VICR`/`MMNK` 拿治疗经验），原始比例 `floor(25 × 5 / 100) = 1`，经保底门槛抬升至 **`10`**（单次行动累计上限 `25`）。
3. 同阵营施法**跳过** Battle 01 的经验减半；结算时两次 `RNG(16)` 抽得 `14` 和 `0`，触发 `-1`，最终写入 **`9 EXP`**。

## 4. 敏捷与出手顺序：为什么高 AGI 也不保证先动

知道莎拉能补回 8 HP，还要看她能不能赶在下一击之前出手。每个整轮回合开始时，游戏都会给已出场且存活的单位重新排一次顺序。[出手顺序规则（英文源）](../../../contracts/battle/battle-control-lifecycle.md#turn-order-construction)

1. 取当前敏捷低 7 位：`base = 当前 AGI & 0x7F`，并算扰动幅度 `spread = base >> 3`（即 `floor(base / 8)`）。
2. 计算修正得分：`score = (base + RNG(spread) - RNG(spread) + RNG(3) - 1)`，结果按 **8 位有符号字节（`-128..127`）**回绕。
3. **同轮第二次出手**：若原始 `当前 AGI >= 128`（第 7 位置 1），额外加入第二条队列项，基数 `base2 = floor(base × 5 / 6)`，得分为 `base2 + RNG(base2 >> 3) - RNG(base2 >> 3)`，但**不加** `RNG(3) - 1`。
4. 全部条目按有符号字节**降序稳定冒泡排序**——同分保持入队顺序（己方槽位在敌方之前）。

因为 `RNG(spread)` 取值 `0 .. spread - 1`（`spread == 0` 时恒为 `0`），正常未回绕单位的得分会落在 `[base - spread, base + spread]`（`base < 8` 时为 `[base - 1, base + 1]`）。

### 手算示例 3：敏捷区间重叠、同分先后与有符号字节回绕

1. **Battle02。** 三者的 `spread` 都为 0。用 `AGI + RNG(3) - 1` 就能**推断**[得分区间（英文源）](../../../synthesis/analyses/battle02-first-contact.md#when-does-sarah-actually-get-a-window)。巨鼠（7）得 6–8 分，莎拉（5）得 4–6 分，贾哈（4）得 3–5 分。巨鼠一定先于贾哈。**只有莎拉和巨鼠同得 6 分时，莎拉才能靠己方先入队抢先出手。** 贾哈也能以 5 分赶在 4 分的莎拉前面。这一轮同分抢先，下一轮就未必了。

2. **中段敏捷反超**（由已确认公式**推断**）：到 `AGI 16` 时得分区间变宽。`AGI 16`（`spread = 2`，每次抽 `{0, 1}`）得分跨 **`14..18`**，而 `AGI 14`（`spread = 1`，抽 `{0}`）得分跨 **`13..15`**——因此 `AGI 14` 抽到 `15` 时，会比抽到 `14` 的 `AGI 16` 更先行动。
3. **极端回绕与二次出手**（`sf2-turn-order-boundaries-v1`，Battle 01 种子 `0x0000` 受控实测，**已确认**）：
   - 己方 1 号设为 `AGI 127` 时，原始字节算得 **`135`**，按有符号字节读成 **`-121`**，反而排在得分 `6、5、4` 的低敏敌人之后！
   - 己方 0 号设为 `AGI 128`（第 7 位置 1、`low = 0`）排入**两次出手**，得分 `0` 与 `255`（有符号 `-1`）；同时倒下的己方 2 号与未上场的敌人 128 被排除。

带状态修正的敏捷、多名 `AGI >= 128` 单位同场交互，以及 Battle 01 之外的自然战场回绕情况仍为**未知**。

## 5. 行动经验、等级差档位、阈值与升级刷新

假如莎拉赶上了，补回这 8 HP 能赚多少经验？按 `PRST` 给上限 9 HP 的队友治疗来算，随机浮动前是 `floor(25 × 8 / 9) = 22` 点。这是按本例条件作的**推断**。哪怕这笔经验够她升级，施法后也仍然只有 7 MP。[物理经验（英文源）](../../../contracts/battle/combat-resolution.md#9-award-confirmed-battle-01-exp) · [法术经验（英文源）](../../../contracts/battle/spell-resolution.md#5-accumulate-and-award-attack-spell-exp) · [战中升级（英文源）](../../../contracts/party/level-up.md#confirmed-battle-award-entry)

| 奖励轨 | 累计公式（整数向下取整） | 单次行动上限与修正 |
| --- | --- | --- |
| **伤害与击杀经验** | 有效等级差 `diff = 行动者等级 + (转职 ? 20 : 0) - 目标等级`（职业 ID `>= 12` 为转职）。<br>击杀基准：`diff < 3 → 50`，`3 → 40`，`4 → 30`，`5 → 20`，`6 → 10`，`>= 7 → 0`。<br>伤害经验：`floor(击杀基准 × 最终伤害 / 目标最大 HP)`。致命一击先加伤害经验、再加完整击杀基准。 | 每次累加后均截断到 **`49`** 上限。 |
| **治疗经验** | 仅己方 `PRST`、`VICR`、`MMNK` 且 `目标最大 HP > 0`：每名目标 `max(floor(25 × 回复量 / 目标最大 HP), 10)`。 | 整次行动共用 **`25`** 上限（如群体治疗 2 治疗 3 名伤员时累计 `0 → 10 → 20 → 25`）。 |
| **已实测状态 / 吸魔经验** | 适用于已实测的 `ATTACK 1`、`BOOST 1`、`SLOW 1`、`SLEEP 1`、`MUDDLE 1/2`、`DISPEL 1`、生效 `DETOX` 与 `SPOIT`（含对 `0 MP` 目标放 `SPOIT`）：每名生效目标 `+5`（无效 `+0`）。**例外：**摄魂（`DESOUL`）虽用 `STATUS` 抗性，但即死成功按**击杀经验（上限 `49`）+ 敌人金币**结算，而非固定 `+5`（[DESOUL 奖励（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-desoul-1-resistance-and-multi-target-rewards)）。 | 计入同一次行动累计器；其余状态法术未经单独实测，仍为**未知**。 |
| **最终 EXP 指令** | Battle 01 对敌行动先整除减半 `floor(acc / 2)`（同阵营行动不减半）；随后两次有序 `RNG(16)`：首抽 `0` 加 `1`，次抽 `0` 减 `1`（双 `0` 抵消）。 | 只有发出经验指令才保底 **`1 EXP`**（哪怕累计为 `0`，如转职后用达奥攻击 1 级敌人）。[沉默下施放烈焰（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-silence-cast-gate-and-cost-order)得不到经验。 |
| **金币** | 击杀按 103 条敌人金币表入账，全队余额上限 **`9,999,999`**。 | **不被** Battle 01 减半，也**不参与**随机波动（[金币上限（英文源）](../../../../research/battle/runtime-rng-and-battle-math.md#confirmed-gold-addition-and-cap-boundaries)）。 |

**存储经验与单次阈值升级：**回放 EXP 指令时，角色存储经验先截断到 **`200`**，再**最多检查并扣除一次 `100` 点阈值**——单条指令不会循环连升两级。未转职职业（ID `< 12`）上限 **40 级**，转职职业（ID `>= 12`）上限 **99 级**；满级后凑满 100 EXP 仍会扣掉 100 点但不升级（返回 `255`）。每条非空成长曲线消耗两次 `RNG(128)`，结果低于预期下限才额外加 1（升级前已达 30 级时改为固定 1.5 点基数 `384/256` 对照投影值，见[升级序列（英文源）](../../../contracts/party/level-up.md#confirmed-original-sequence)）。**升级绝不会顺带补满当前 HP 或 MP。**

### 手算示例 4：跨 100 阈值、200 封顶与升级不回血（原版受控实测，**已确认**）

四组 `24 EXP` 指令边界（`sf2-exp-command-boundaries-v1` 与 `sf2-battle-exp-level-up-v1`）：

| 初始状态 | `+24 EXP` 指令 | 饱和后总值 | 结算结果 |
| --- | --- | --- | --- |
| 1 级，`75 EXP` | `75 + 24` | `99`（`< 100`） | 保持 1 级，**`99 EXP`**（不升级） |
| 1 级，`76 EXP` | `76 + 24` | `100`（`>= 100`） | 扣 100 → 升至 2 级，**`0 EXP`**（升 1 级） |
| 鲍伊 1 级，`99 EXP`，HP `12/12`、MP `8/8` | `99 + 24` | `123`（`>= 100`） | 扣 100 → 升至 2 级，**`23 EXP`**，最大 HP `12 → 14`，**当前 HP/MP 仍为 `12/8`** |
| 1 级，`199 EXP` | `199 + 24` | 截断于 **`200`** | 仅扣**一次** 100 → 升至 2 级，余 **`100 EXP`**（仍只升 1 级） |

**带装备刷新与触顶对照**（`sf2-level-up-refresh-v1` / `sf2-level-up-boundaries-v1`）：斯莱德（`THIF`，`39 → 40` 级）初始基础 `ATT 45`、最大 HP `42`、**当前 HP `7`**，已装备短刀（Short Knife，`+5 ATT`）。升到 40 级后基础 ATT 涨到 `47`、最大 HP 涨到 `44`，`UpdateCombatantStats` 从新基础重算出当前 ATT = **`47 + 5 = 52`**（不会把 `+5` 加两次），但**当前 HP 仍停在 `7`**——他依然重伤，必须另行治疗。到达未转职 40 级上限后，再吃一次 `76 + 24` 仍会扣掉 100 EXP（归 `0`）而不再升级。**未知：**除 Battle 01 之外，其余战场的自然经验修正表在自然游玩中的完整表现仍为**未知**。

## 6. 原版事实与已接受的重制边界

上面的公式来自美版原作。重制版的[音乐计时（英文源）](../../../contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy)会影响后续随机结果，即使公式相同，也可能掷出不同的数。读当前属性时还有两处容易算错。

- Ninja Katana 把忍者的特殊攻击数值从 `0x94` 改为 `0x24`，二连击概率从 1/16 提高到 1/8，反击位同时被清空，反击概率从 1/8 降到了 1/32。[装备效果（英文源）](../../../../../remake/docs/domain/equipment-use-repair-design.md#equipment-prowess-and-gisarme-2271)
- 重施强攻、强化或迟缓失败时，状态计数可能已经改变，当前属性却还没变。重制版从战斗存档继续时，强化和迟缓的这点差别会一直保留到下次刷新。下一击照当前有效属性算。[状态法术](../../design-map.md#状态法术) · [重制可玩范围（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)

## 依据与边界

- **英文规范源**：[Core Battle Numbers and Growth Quick Reference（英文规范源）](../../../synthesis/themes/battle-numbers.md)。
- **核心 L3 规则与研究来源（英文源）**：[物理交战（英文源）](../../../contracts/battle/combat-resolution.md) · [法术结算（英文源）](../../../contracts/battle/spell-resolution.md) · [战场寻路（英文源）](../../../contracts/battle/battlefield-navigation.md) · [战斗生命周期（英文源）](../../../contracts/battle/battle-control-lifecycle.md) · [升级与属性刷新（英文源）](../../../contracts/party/level-up.md) · [运行时 RNG 与战斗数学（英文源）](../../../../research/battle/runtime-rng-and-battle-math.md)。
- **关联 L2 专题与战例**：[战术战斗循环](tactical-battle-loop.md) · [成长与经济](progression-and-economy.md) · [Battle02 首次接敌](../analyses/battle02-first-contact.md) · [渡海前七战数值覆盖（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md) · [重制设计地图](../../design-map.md)。
