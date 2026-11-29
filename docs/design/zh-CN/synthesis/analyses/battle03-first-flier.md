# L2 · Battle03：推进北区前先化解首个飞行威胁

[English](../../../synthesis/analyses/battle03-first-flier.md) ·
[逐场分析索引](battle-design-index.md) ·
[Battle04：同地形反置伏击](battle04-galam-ambush.md) ·
[渡海前覆盖审计（英文源）](../../../synthesis/analyses/pre-voyage-battle-model-coverage.md)

**玩家要解决的问题（推断）：** 前往哈维尔（Hawel）小屋的路上，初期小队迎来**首个飞行敌人**——具备 `FLYING` 移动、普通难度 `ATT 15` 与 `CRITICAL_SLEEP` 特性的 `HUGE_BAT`；同时西北方已有三名地面敌人开场即活跃，更北侧的 **Region 0（`Y <= 15`）** 内还潜伏着两名待命敌兵。即便玩家先去了耶尔（Yeel）村，**卡辛（Kazin）此时也只是地图上的临时随行向导（`F72`），尚未正式入队参战**。本战的核心取舍在于：是稳守 `Y = 15` 以南先解决蝙蝠与主动逼近的敌军，还是抢先北压拆散中路地面敌群——但代价是可能提前踩响 Region 0 并拉断治疗支援线。

## 1. 战场范围、进入条件与出战名册边界

**已确认静态**（[Battle03 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md)、[Battle02→03 准入（英文源）](../../../synthesis/chapters/grans-opening/battle02-outcome-through-battle03.md)、[Battle03→04 结算（英文源）](../../../synthesis/chapters/grans-opening/battle03-outcome-through-battle04.md)）：

- **槽位与坐标域：** 原版 0 基槽位 `03`（`BATTLE_TO_HAWEL_HOUSE`），地图 `Map66`，战区局部尺寸 **`22×30`**、原点 **`(0,0)`**，选用地形 `BattleTerrain03`（随后会被 [Battle04](battle04-galam-ambush.md) 复用）。下文坐标均为**战区局部坐标**（48×48 网格中 `offset = y * 48 + x`）；因原点为 `(0,0)`，在 `X0–21, Y0–29` 内数值与 Map66 坐标重合，但占格、移动消耗与射程仍严格服从战区局部规则。
- **胜负与撤退：** `leaderPresence = 0`——必须清空全部 **6** 名在场存活敌人才能获胜（没有斩首清场）；鲍伊（Bowie）HP 归 0 立即判负。本战不适用 Battle01 的经验减半规则。全新非挂起入场且 `F453` 未置位时，`bbcs_03` 会直接写入 `EGRESS_MAP = MAP_YEEL`（无论玩家此前是否去过耶尔）；败北或付费施放撤离（`EGRESS`）/使用天使之翼（`Angel Wing`）均按当前撤退点返回，且不写入完成标记 `F503`。
- **出战模板 ≠ 实际人数（卡辛不参战）：** `BattleSpriteset03` 声明了 **12** 个位于东南侧的己方站位模板（`X15–18, Y19–24`，前 4 格为 `(17,20)`、`(18,20)`、`(17,21)`、`(18,21)`）。模板数只是容量上限而非 12 人入队：常规到达哈维尔小屋前，已加入军团的队员最多 **4** 人（鲍伊、莎拉、Chester、贾哈）。在耶尔让卡辛带路只设置 `F72`，**不会**设置入队标记 `F4`，卡辛要到哈维尔小屋（`Map43`）才正式入队。开场前已倒下的普通出战队员保持倒下，不会自动复活。

## 2. 敌方职责、攻击力换算与区域压力

以下为首次普通难度入场（`F503` 清空、`difficulty 0`）的**已确认静态**编队。全部 6 名敌人均为 `ATTACKER1`（AI 指令集 6）、`NONE/NONE` 指令、`STARTING` 出场且无法术。源码基础 `ATT` 在普通难度下按 `floor(baseATT × 5 / 4)` 换算一次（`SUPER` 难度连续截断两次）：

| 槽位 / ID | 敌方单位 | 起始 `(x,y)` | HP | 源码基础 ATT → 普通（SUPER） | DEF / AGI / MOV | 移动类型与关键特性 | 激活条件 |
| --- | --- | --- | ---: | --- | --- | --- | --- |
| 2 / `130` | `HUGE_BAT` | `(8,26)` | 11 | `12` → **15**（`18`） | `8 / 8 / 6` | `FLYING`；风属性弱点；`CRITICAL_SLEEP`；携带 `Herb 0` 但 AI 不可用 | `15/15`（立即活跃） |
| 3 / `131` | `HUGE_RAT` | `(13,12)` | 10 | `10` → **12**（`15`） | `8 / 7 / 6` | `STEALTH` | `15/15`（立即活跃） |
| 4 / `132` | `OOZE` | `(9,14)` | 9 | `9` → **11**（`13`） | `6 / 5 / 4` | `REGULAR`；冰抗 / 火弱点 | `15/15`（立即活跃） |
| 5 / `133` | `OOZE` | `(14,16)` | 9 | `9` → **11**（`13`） | `6 / 5 / 4` | `REGULAR`；冰抗 / 火弱点 | `15/15`（立即活跃） |
| 0 / `128` | `HUGE_RAT` | `(6,7)` | 10 | `10` → **12**（`15`） | `8 / 7 / 6` | `STEALTH` | Region 0（`0/15`） |
| 1 / `129` | `OOZE` | `(5,8)` | 9 | `9` → **11**（`13`） | `6 / 5 / 4` | `REGULAR`；冰抗 / 火弱点 | Region 0（`0/15`） |

构成真实战术压力的四个结构要点：

1. **西南飞行 + 西北地面的双向逼近：** 4 名 `15/15` 敌人从第 1 整轮回合起就绕过区域待命——`HUGE_BAT 130` 从**西南 `(8,26)`** 凭借 `FLYING` 跨地形直扑（不受地面普通移动惩罚减速），而 `OOZE 133/132` 与 `HUGE_RAT 131` 从**西北（`Y12–16`）**推进。
2. **Region 0（`F90`）触发线：** Region 0 是含边界矩形 **`X0–19, Y0–15`**。全新入场的己方模板全部落在 `Y19–24`，因此**开场零区域触发**。只要任一存活己方北移踩进 `Y <= 15`（例如绕到 `OOZE 133` `(14,16)` 北侧追击 `HUGE_RAT 131`），就会唤醒北侧 `HUGE_RAT 128` 与 `OOZE 129`。注意未激活时 `NONE` 指令仍允许两敌在原点附近做局部待命走动（`STAY` 不等于原地锁死）。
3. **蝙蝠背包里的草药不会自奶也不保证掉落：** 源码中 `HUGE_BAT 130` 虽声明了 `MEDICAL_HERB|USABLE_BY_AI|UNUSED_ITEM_DROP`（`0x6000`），但初始化调用 `AddItem` 会用 `0x807F` 掩码清除两个标志位，最终只存入未装备的普通 `Herb 0`——原版 AI 物品选择逻辑既**不会用它回血**，也不因原声明位而保证掉落。
4. **完成后重战的独立边界：** Battle03 位于 `list_RandomBattles` 中。已完成后重战（`F503` 置位）且鲍伊有效等级 `>= 13` 时会触发敌人替换，而原版飞行排除表存在已知的 count-0 越界扫描缺陷（`65,536` 字节），重战替换结果属**未知**，不在本首次入场分析范围内。

## 3. 改变决策的最小条件算术：为何蝙蝠最关键

**明确前提假设：** 普通难度（`difficulty 0`）、首次入场（`F503` 清空），鲍伊/莎拉/Chester/贾哈存活出战，按[物理交战规则（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline)计算普通单次命中（`max(ATT − DEF, 1)` → 目标地形防御截断：档位 `0` 为 `256/256`，档位 `1` 为 `230/256` → 两次 `RNG(floor(damage/8)+1)` 向下浮动）。因自然通完 Battle01–02 后的等级分布为**未知**，这里并列两组**明确声明的参考配置**（均不冒充“自然玩家等级”）：

- **1 级下限参考**（沿用 [`battle01-to-battle02-party.json`（英文源）](../../../../../remake/reference/inputs/battle01-to-battle02-party.json) 已装备刷新行）：鲍伊 `12 HP / DEF 4 / ATT 9`、莎拉 `11 HP / DEF 5`、贾哈 `9 HP / DEF 7 / ATT 14`。
- **战后承接参考**（受控 Battle02 胜后快照 [`yeel-to-battle03-return-v1`（英文源）](../../../../../remake/reference/inputs/yeel-to-battle03-party.json)）：鲍伊 3 级 `16 HP / DEF 6 / ATT 11 / AGI 7`、莎拉 2 级 `12 HP / DEF 6 / MP 11 / AGI 6`、贾哈 3 级 `12 HP / DEF 10 / ATT 16 / AGI 6`（该快照中 Chester 初始为 `0 HP`，复活另计）。

| 条件交手（`HUGE_BAT` 普通 ATT `15`、HP `11`、DEF `8`） | 地形档位 `0`（`256/256`） | 地形档位 `1`（`230/256`） | 战术含义（**推断**） |
| --- | --- | --- | --- |
| 蝙蝠 → 1 级鲍伊（`DEF 4`、`12 HP`） | `11` → 浮动 `range 2` → **`9–11`** | `floor(11×230/256)=9` → **`7–9`** | 挨一下即进入任意补刀斩杀线；两下直接阵亡判负。 |
| 蝙蝠 → 1 级贾哈（`DEF 7`、`9 HP`） | `8` → 浮动 `range 2` → **`6–8`** | `floor(8×230/256)=7` → **`7`** | 即使 1 级最高防前排，也扛不住蝙蝠两记普通攻击。 |
| 蝙蝠 → 3 级贾哈（`DEF 10`、`12 HP`） | `5` → 浮动 `range 1` → **`5`** | `floor(5×230/256)=4` → **`4`** | 单挑可吃两下（`12 → 7 → 2` 或 `12 → 8 → 4`），但一旦叠加中路敌军或被 `SLEEP` 跳过回合仍极危险。 |
| 3 级贾哈（`ATT 16`）→ 蝙蝠（`DEF 8`、`11 HP`） | `8` → 浮动 `range 2` → **`6–8`** | `floor(8×230/256)=7` → **`7`** | 即使 3 级贾哈也需**两次命中**（或队友补刀）才能清掉 11 HP 的蝙蝠。 |

- **先手与催眠叠加风险：** `HUGE_BAT` 的 `AGI 8`（`spread = 1`，得分 `8 + RNG(3) − 1 = 7..9`）高于 `OOZE`（`4..6`），面对初期 `AGI 4–8` 的小队经常抢先出手。一旦 `CRITICAL_SLEEP` 附加催眠（`SLEEP`），受害者在个人行动回合会被 `ExecuteIndividualTurn` 判为无法行动（`NoAction`），相当于少掉一名输出或莎拉的治疗（`HEAL 1`，3 MP、射程 `0–1`）。除已确认的悬停闪避（`RNG(8)==0`）与 `SLEEP 1` 法术合同外，`HUGE_BAT` 自身物理闪避与催眠触发概率分支仍为**未知**。

## 4. 两种有条件应对与代价

1. **推断应对一：稳守 `Y = 15` 以南，先集火清理蝙蝠与逼近的 `15/15` 先锋。**
   全队保持在 `Y >= 16`，不踩进 Region 0（`X0–19, Y0–15`），待 `HUGE_BAT 130` 与中路 `15/15` 敌群主动靠拢后，在莎拉 `HEAL 1` 够得着的紧凑阵型内单轮集火清掉 11 HP 的蝙蝠，避免它反复发动带催眠威胁的攻击。
   - *代价与风险：* 推进较慢；若西南蝙蝠与西北 `OOZE 133` / `HUGE_RAT 131` 在同一整轮回合夹击，必须主动护住莎拉与鲍伊，不能指望地形阻挡能卡住 `FLYING` 单位。
2. **推断应对二：开局先向西北压上，趁蝙蝠尚未合围前削减中路 `15/15` 敌群。**
   主动派前排迎击 `(14,16)` 与 `(13,12)` 附近的地面敌人，争取在蝙蝠从 `(8,26)` 飞抵前先减员 1–2 名敌军，降低多线同时受击压力。
   - *代价与风险：* 只要北移触及 `Y <= 15` 就会立刻触发 **Region 0（`F90`）**，惊动北侧 `HUGE_RAT 128` 与 `OOZE 129`；若蝙蝠转头切向落单后排（莎拉或鲍伊）或令前排陷入 `SLEEP`，前后脱节会导致治疗衔接不上。

## 5. 重制现状、证据边界与仍留未知

- **已确认于重制版（与原版证据分立）：** 当前本地私密重制（[渡海前战役（英文源）](../../../../../remake/docs/application/pre-voyage-campaign.md#ordinary-new-game-through-the-battle03-return)、[能力状态（英文源）](../../../../../remake/docs/capability-status.md#campaign-feature-trace)）已支持普通 New Game 经耶尔（卡辛 `F72` 随行）或直接从 Map66 进入 Battle03，实测覆盖 `EGRESS`（8 MP）与败北返回耶尔（`Map5`）、存活队员战后解除催眠以及胜利返回 `Map66` 前往哈维尔小屋。重制版**未实装**原版 `F503` 完成后重战的敌人升级替换。
- **仍为未知（不阻断本 L2 判断）：** 自然经过 Battle02 后的真实等级/装备/血量；`BattleTerrain03` 上 AI `MOVE1` 在多轮中的具体选格路径；`HUGE_BAT` 的精确飞行闪避与 `CRITICAL_SLEEP` 概率分支；完成重战时飞行越界扫描结果；原版硬件时序与断电存读档表现。

**主要英文 L3 权威来源：**
[Battle03 初始化与控制（英文源）](../../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) ·
[Battle02→03 准入（英文源）](../../../synthesis/chapters/grans-opening/battle02-outcome-through-battle03.md) ·
[Battle03→04 结算（英文源）](../../../synthesis/chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[物理交战合同（英文源）](../../../contracts/battle/combat-resolution.md) ·
[战场寻路合同（英文源）](../../../contracts/battle/battlefield-navigation.md) ·
[战斗生命周期合同（英文源）](../../../contracts/battle/battle-control-lifecycle.md)
