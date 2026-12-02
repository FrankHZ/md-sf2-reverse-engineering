# Battle15–17 兴趣点

[English](../../../synthesis/analyses/battle15-17-interest.md) ·
[逐战索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

采用美版原版 Normal 难度的首次战斗阵容。14 → 15、15 → 16、16 → 17
是按战斗编号选定的对照。乘筏路线先遇 Kraken，再在 Hassan 附近登陆。
Battle16 入战不要求先完成 14 或 15。Battle17 的入战也不要求完成
Battle14/15、获得 Rohde 同意或持有阿喀琉斯之剑。Map69 扫描时若
Battle09 的解锁标志仍在，还会优先选择 Battle09。因此可以先打 Kraken，
也可以在绕路取木板和剑之前进入西路战。原版正常流程可在何时最早徒步
抵达神祠、玩家实际走哪条路线，均为 **未知**。
[沙漠入战（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#map70-request-cooldown-and-ordered-admission) ·
[Kraken 入战（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#map49-and-fresh-versus-suspended-lifetime) ·
[Hassan 登陆（英文源）](../../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#selected-map69-to-hassan-request) ·
[西路入战（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#ordered-map69-selection-and-entry-lifetimes)

敌方三项数值依次是 **HP / 最终 ATT / DEF**。Normal 的 ATT 按
`floor(基础 ATT × 5 / 4) + 已装备武器的 ATT 加成` 计算。数量按入战时
已布置的存活敌人计，“保留”按敌种归类。每战各有地形载荷，解码到 48×48
数组。战斗活动区和战斗背景由各自的表项选择。活动区与布阵表确定开场结构，
实际通路、首次接敌和接敌格的地形效果均为 **未知**。

### 两档等级参照

`L_ref` 取普通敌人等级按数量加权的低中位数，`L_grind` 取普通敌人最高
等级加六。第二台 Arrow Launcher 计入普通敌人，首领那一台和 Kraken
头部单列。八条腿和两条臂计入 Kraken 战的普通敌人等级分布。列出 Battle14
供前战对照。
[经验档位和等级选取](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 普通敌人等级与数量 | 单列首领 | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 14 | Lv10 ×4、Lv11 ×4、Lv12 ×4、Lv14 ×3 | — | 11 / 20 |
| 15 | Lv12 ×5、Lv14 ×4、Lv15 ×4、Lv17 ×1 | Lv17 Arrow Launcher | 14 / 23 |
| 16 | Lv14 ×8、Lv16 ×2 | Lv18 Kraken 头部 | 14 / 22 |
| 17 | Lv12 ×2、Lv14 ×4、Lv15 ×4、Lv16 ×2、Lv17 ×2 | — | 15 / 23 |

在 `L_grind` 档，等级最高的普通敌人恰好落在等级差 +6 的基础击杀经验
档（10 点）。Battle16 的 Lv22 算例对 Kraken 头部仍是 +4 档（30 点）。
中位数用于构造对照，+6 用来标示经验衰减档。真实玩家队伍等级和升到较高档
所需时间为 **未知**。Battle14 和 Battle17 完成后重新初始化
时可替换敌种。Battle15 和 Battle16 未列入替换名单。

### 合法队员、装备与命中

采用已入队、出战且存活的 Bowie（`SDMN`）、Sarah（`PRST`）和
Jaha（`WARR`，须先招募）。三人均从 Lv1 加入。Lv20 起可转职，算例采用
延后转职的路线。三人保持初始职业升到 Lv22–23 合法，各算例的显示等级与经验
有效等级相同。每场两档固定装备。Battle15 和 Battle16 采用贝多配置。
Battle17 假设已在 Hassan 早期柜台购物，并列出沿用贝多武器的结果。队伍可能
先遇到 Kraken，再到 Hassan。若先在 Hassan 购物再去殿堂，Battle15 也可
使用这些升级武器。
[招募（英文源）](../../../synthesis/chapters/grans-opening/battle01-return-through-battle02.md) ·
[等级上限（英文源）](../../../contracts/party/level-up.md) ·
[贝多购物](battle12-14-interest.md#两档合法等级与普通装备) ·
[成长参数](battle05-07-interest.md#属性和命中次数的复算)

| 队员 | 贝多武器 / ATT 加成 | Hassan 早期可购升级 / ATT 加成 |
| --- | --- | --- |
| Bowie | 长剑（Long Sword）/ +12 | 钢剑（Steel Sword）/ +16 |
| Sarah | 铜杖（Bronze Rod）/ +8 | 铁杖（Iron Rod）/ +12 或力量杖（Power Stick）/ +15 |
| Jaha | 中斧（Middle Axe）/ +13 | 力量斧（Power Axe）/ +17 |

Hassan 早期柜台出售力量杖。Battle14 的条件掉落也可获得这件武器。
Bowie 走完木板、树洞和取剑分支后可装备阿喀琉斯之剑（+19）。
玩家实际购物和装备为**未知**。

在 SF2DISASM 固定版本 `c834c652b6862bc5679fd7f69a38a7093206efc6` 中，
`Map10_EntityEvent9` 选择贝多库存（索引 5），`Map9_EntityEvent5` 选择
Hassan 早期库存（索引 6）。`GetShopInventoryAddress` 从零开始计数，对应
`shopinventories.asm` 中的 “Weapon shop 6” 和 “Weapon shop 7” 注释。
装备来源为 `itemdefs.asm` 第 35–36、59–61、87–89 条。Hassan 后期库存
（索引 7）的商人在 Battle18 完成前会于地图初始化时移出地图。
[Hassan 人物与初始化（英文源）](../../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#fresh-hassan-population-init-and-conditional-control) ·
[Power Stick 掉落（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#terminal-power-stick-victory-and-retreats)

沿用[累计成长投影](battle-growth-baseline.md#用累计曲线估算基础属性)。Lv14/15/22/23
的 `LINEAR` 分子为 114/123/185/194，`EARLY` 分子为 129/138/197/206，分母均为
256。例如 Lv14 Jaha 的 HP 为 `9 + floor((32 × 129 + 128) / 256) = 25`。
Sarah 在 Lv14–15 会 `HEAL 2`，在 Lv22–23 会 `HEAL 3`，两档均会
`DETOX 2`。实际成长点数会波动。

每格先列我方队员的 **HP / 装备后 ATT / DEF**，有标注时也列 Sarah 的 MP。
在射程内普通命中、受击方有效地形效果为 0% 时，令
`d = max(ATT − DEF, 1)`。两次向下随机扣减后的范围为
`max(1, d − 2 × floor(d / 8))` 至 `d`。用满 HP 除以伤害两端后分别
向上取整，得到所需命中次数。表中次数排除治疗、状态、暴击、连击、反击和法术伤害。
[整数结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[伤害下限与地形效果](../themes/battle-numbers.md#2-物理伤害地形防御与追击)

## Battle15 对比 Battle14

**推断。** 古代殿堂保留沙漠战的法术档位，新增更强的两格射击和
飞行近战敌人。胜利条件从全灭变为首领清场。沿首胜路线，木板来自
战后单独的探索宝箱交互。

| 变化 | 已确认的首次战斗事实 |
| --- | --- |
| 阵容 | **新增 6/15**：4 只 Gargoyle **29/38/23**、2 台 Arrow Launcher **33/35/24**。**保留敌种占 9/15**：5 只 Golem **24/35/24**（多 1）、2 名 Master Mage **28/25/18**（多 1）、2 名 Black Monk **30/33/18**（数量相同）。原来的 4 只 Zombie **27/32/20**、2 只 Evil Cloud **22/30/18**、2 名 Death Archer **27/28/19** 退场。 |
| 数值变化 | Arrow Launcher 用钢箭接替 Death Archer 的铁箭，同样只能射两格，增加 **6 HP / 7 ATT / 5 DEF**。Gargoyle 能飞行，且以 38 ATT 成为最高。各项全阵上限由 **30/35/24 → 33/38/24**。 |
| 法术 | 14 MP 的 Master Mage 从一名增到两名，均会 `BLAZE 2`（6 MP，射程 1–2，半径 1，威力 10）。两名 19 MP 的 Black Monk 延续 `HEAL 2`（5 MP，射程 0–2，半径 0，威力 15）和 `BLAST 1`（2 MP，射程 1，半径 0，威力 6）。 |
| 胜利条件 | 128 号 Arrow Launcher 使用 `LEADER` AI。独立的首领规则在败敌钩子读到 Bowie 存活且 128 号 HP 为 0 时清除剩余敌人。Battle14 要求 Bowie 存活并全灭。 |
| 室内与陷阱 | Map50 的 32×24 古代殿堂活动区接替 Map70 的 32×32 沙漠活动区，战斗背景由大地图改为固定神殿背景。殿堂有两处激活区和一处固定移动点。Power Water 宝箱的隐藏 Golem 入战时在场外且 HP 为 0，没有区域生成条件。美版战斗菜单用错坐标表的步长，场内没有可让该箱出现 Search 选项的位置。若以其他方式进入有物品的宝箱处理且成功初始化，Golem 会携带 Power Water，当前搜索动作会派发其对开箱者的攻击。实际领到道具还须满足单独的击杀掉落条件。 |
| 木板 | 首胜返回殿堂。北侧 (14,2) 的宝箱在探索时提供木板（Wooden Panel），背包须有空位。在 Ribble 树前正确使用会开启另一侧入口并消耗一块木板。剑的宝箱位于 Ribble 侧房间。木板与战斗陷阱各有独立宝箱标志和交互。 |

[沙漠阵容与结果（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[殿堂阵容（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#formation-definitions-and-hidden-golem) ·
[美版陷阱边界（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#chest-triggered-spawn-and-power-water-drop) ·
[殿堂胜利条件（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#terminal-victory-retreat-and-normal-suspend) ·
[木板、树洞和剑（英文源）](../../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md)

| 对比 | `L_ref` Lv14 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle14 Death Archer → Sarah | 24/23/14 · 26 MP · 12–14 伤害 · 2 击 | 34/29/20 · 36 MP · 6–8 伤害 · 5–6 击 |
| Arrow Launcher → Sarah | 24/23/14 · 26 MP · 17–21 伤害 · 2 击 | 34/29/20 · 36 MP · 13–15 伤害 · 3 击 |
| Bowie → Arrow Launcher | 32/33/18 · 7–9 伤害 · 4–5 击 | 47/44/28 · 16–20 伤害 · 2–3 击 |

**推断。** 高档算例拉开了远程压力。Arrow Launcher 击倒同等级的
Sarah 要命中三次，旧 Death Archer 要五到六次。击倒首领那一台会走独立清场规则。
自然施法选择与接敌地形为 **未知**。

## Battle16 对比 Battle15

**推断。** 河道战将压力集中在一个头部和十条肢体上。头部的行动门槛
和额外回合影响它何时可能构成威胁。击倒头部可以按殿堂战同类的首领规则清除肢体。

| 变化 | 已确认的首次战斗事实 |
| --- | --- |
| 阵容 | **11/11 全新，保留 0**：8 条 Kraken 腿 **24/38/26**、2 条 Kraken 臂 **30/42/28**、单列头部 **35/50/29**。普通肢体的 HP/ATT/DEF 上限为 **30/42/28**，殿堂普通敌人为 **33/38/24**。腿的 38 ATT 已追平 Gargoyle。 |
| 攻击与法术射程 | 臂的攻击射程为 1–2，头部为 1–3。腿的通用空手射程为 1，AI 构建候选时用 0–1。殿堂法术退场，头部的 `AQUA 1` 是单目标吐息，消耗 0 MP，射程 1–3，威力 13。头部未混乱、物理与吐息都可选且没有道具候选时，攻击选择器优先吐息。 |
| 等待与行动 | 三条腿使用普通攻击者 AI。另五条腿、两条臂和头部使用 `SWARM`。仍满 HP 时，HP 为 0 的敌人数低于各自门槛就等待。头部的门槛是任意五名敌人为 HP0。受伤可绕过当前一次检查。只有头部每轮有两个行动条目（先手计算基数 25 和 20），走到普通 AI 时各自仍受等待检查。 |
| 胜利条件 | 独立的首领存在规则指向 128 号头部。Bowie 存活时，败敌钩子及后续死亡处理可将存活肢体移出剩余敌人数统计。HP0 人数门槛控制 AI。死亡处理后剩余敌人数为 0 时才判定胜利。 |
| 河道与移动 | Map49 采用 30×30 的活动区和固定河道背景。入战演出表现木筏与河怪相遇。没有激活区，所有部位都是水栖。普通水栖移动只允许水地形。Kraken 为攻击站位做的反向寻路另有费用表，可在最终路径检查前考虑其他地形。实际路线和施法位置为 **未知**。 |

[Kraken 部位与射程（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#all-eleven-enemy-rows-and-three-complete-definitions) ·
[等待（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#zero-regions-exact-defeated-count-and-swarm-waiting) ·
[移动（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#complete-streams-live-arm-orders-and-movement) ·
[行动条目（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#head-sprite-identity-round-generation-and-control-endpoint) ·
[河道演出（英文源）](../../../../research/chapters/southern-travel-creed/south-parmecia-through-kraken-battle16-entry.md) ·
[胜利判定（英文源）](../../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#outcome-selection-and-return-state)

| 对比 | `L_ref` Lv14 | `L_grind` Lv22 |
| --- | --- | --- |
| 腿 → Jaha | 25/34/24 · 12–14 伤害 · 2–3 击 | 34/42/34 · 4 伤害 · 9 击 |
| 头部 → Jaha | 25/34/24 · 20–26 伤害 · 1–2 击 | 34/42/34 · 12–16 伤害 · 3 击 |
| Bowie → 头部 | 32/33/18 · 4 伤害 · 9 击 | 45/43/27 · 12–14 伤害 · 3 击 |

**推断。** Lv14 Jaha 可能被头部一次高伤害普通命中击倒。
到了 Lv22，腿每击只造成 4 点伤害，头部每次普通命中仍可造成 12–16 点。
头部实际行动、法术目标及队伍如何达到胜利判定为 **未知**。

## Battle17 对比 Battle16

**推断。** Hassan 西侧回到常规敌阵。头部的 50 ATT 和额外行动
退场。Soulsower 的 DEF 和 ATT 都比两种肢体高。再次需要全灭，远射、范围
法术和治疗重新分布在敌阵中。

| 变化 | 已确认的首次战斗事实 |
| --- | --- |
| 阵容 | **相对 Battle16 全新 14/14，保留 0**。其中十二个位置复用 Battle15 的敌种和数值：4 只 Gargoyle **29/38/23**、2 只 Golem **24/35/24**、2 台 Arrow Launcher **33/35/24**、2 名 Master Mage **28/25/18**、2 名 Black Monk **30/33/18**。另外两只为 Soulsower **27/43/32**。 |
| 数值与特殊攻击 | 相对 Kraken 肢体，普通阵容各项上限由 **30/42/28 → 33/43/32**。Soulsower 比臂多 **1 ATT / 4 DEF**、少 3 HP，暴击可施加 `STUN`，DEF 还比头部高 3。 |
| 法术与胜利 | `AQUA 1` 退场。两名法师和两名僧侣恢复殿堂战的 `BLAZE 2`、`HEAL 2` 与 `BLAST 1`。Bowie 须存活且十四名敌人都须清除。128 号是 Soulsower，没有首领清场。 |
| 地形与再入战 | 恢复大地图战斗背景。与 Battle09 共用 Map69，采用不同的 30×32 活动区，原点 (0,31)，并各有独立地形载荷。布阵表定义两个激活区。此战只把区域 0 分配给一组 Golem 和 Soulsower。表内是首战基础阵容，完成后重新初始化可替换敌种。 |

[西路阵容（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#all-fourteen-enemy-rows-and-six-complete-bases) ·
[激活区（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#both-regions-exact-projections-and-assigned-standby) ·
[重战替换（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#f517-and-actual-repeat-definition-selection) ·
[胜利条件（英文源）](../../../../research/chapters/southern-travel-creed/hassan-departure-and-battle17-outcomes.md#end-conditions-and-firstrepeated-outcome-returns)

下表采用 Battle17 的钢剑和力量斧配置。Kraken 腿一行也用 Battle17 的 Jaha 属性，以便单独比较敌人。

| 对比 | `L_ref` Lv15 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle16 腿 → Jaha | 26/39/25 · 11–13 伤害 · 2–3 击 | 35/47/36 · 2 伤害 · 18 击 |
| Soulsower → Jaha | 26/39/25 · 14–18 伤害 · 2 击 | 35/47/36 · 7 伤害 · 5 击 |
| Bowie → Soulsower | 34/38/19 · 6 伤害 · 5 击 | 47/48/28 · 12–16 伤害 · 2–3 击 |

**推断。** Hassan 的普通商店升级即可缓解高 DEF 带来的压力。以下依次列
Lv15 / Lv23。Bowie 沿用长剑时造成 2 / 10–12 点伤害，需要 14 / 3 击。
改用表中的钢剑后，需要 5 / 2–3 击。Jaha 沿用中斧时造成 3 / 9–11 点
伤害，需要 9 / 3 击。换力量斧后，伤害增至 7 / 13–15 点，所需命中降至
4 / 2–3 击。若 Bowie 先走完分支并装备阿喀琉斯之剑，伤害为 7–9 / 15–19 点，
需要 3–4 / 2 击。实际分支顺序、Soulsower 的首批目标与升级重战后的阵容
为**未知**。
