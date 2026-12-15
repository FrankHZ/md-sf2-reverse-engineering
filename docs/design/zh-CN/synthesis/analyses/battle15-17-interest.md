# Battle15–17 兴趣点

[English](../../../synthesis/analyses/battle15-17-interest.md) ·
[逐战索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**一把更好的剑能让 Bowie 更早结束战斗吗？** 殿堂有两台 Arrow Launcher，得先认准首领。
在河道，提前砍伤 Kraken 头部可能让它更早出手。到了 Hassan 西路，
换剑能省下好几击，却没法再靠击倒一个敌人就取胜。

这里按编号对照 Normal 首战。乘筏可以先遇 Kraken，西路也不要求先拿到木板或剑。
以下**推断**假设队员已出战且暂缓转职，殿堂与河道用贝多装备，西路另试 Hassan 早期武器。
[路线、装备与成长投影](#对比口径)列出各档条件。表内依次是我方 HP / 装备后 ATT / DEF、
伤害与击倒所需命中数。只算满血、有效地形效果 0% 下的普通单击，不计治疗、法术和特殊效果。

## Battle15 对比 Battle14

**殿堂里，两台机器的箭一样危险，击倒它们的收益却不同。** 沙漠要求全灭。
首领在 (14,5) 开场，另一台在 (21,13)。若 Bowie 存活，击倒首领（128 号）后，
战斗会在处理敌人死亡时清掉其余敌人。
若只能打到另一台，击倒它能少挨一路箭，仍得设法接近首领。

两台都只能射击恰好相隔两格的目标。把 Sarah 固定在 Lv14，沙漠的 Death Archer 和这里的机器都能两箭击倒她，
但第一箭后她最少分别剩 10 HP 和 3 HP。若她还要给 Bowie 治疗，先看能否避开射距，
也别漏算飞来的 Gargoyle。到了 Lv23，旧弓手要 5–6 箭，机器仍只要三箭。

Lv14 Bowie 用长剑打掉机器的 33 HP 要 4–5 击。若已在 Hassan 买到并装备钢剑，
ATT 从 33 升至 37，对 DEF 24 每击 11–13 点，三击就够。换剑减少了所需的命中数，
却不能保证 Sarah 在这期间安全。

| 对比 | `L_ref` Lv14 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle14 Death Archer → Sarah | 24/23/14 · 26 MP · 12–14 伤害 · 2 击 | 34/29/20 · 36 MP · 6–8 伤害 · 5–6 击 |
| Arrow Launcher → Sarah | 24/23/14 · 26 MP · 17–21 伤害 · 2 击 | 34/29/20 · 36 MP · 13–15 伤害 · 3 击 |
| Bowie → Arrow Launcher | 32/33/18 · 7–9 伤害 · 4–5 击 | 47/44/28 · 16–20 伤害 · 2–3 击 |

首胜后还得在探索中留出背包空位，从北侧 (14,2) 的宝箱取木板，到 Ribble 树前使用才能开路取剑。
木板箱与陷阱箱彼此独立。美版战斗菜单在场内无法搜索 Power Water 陷阱箱，隐藏 Golem 开场也不在十五敌之内。

[沙漠阵容与结果（英文源）](../../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[殿堂阵容（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#formation-definitions-and-hidden-golem) ·
[美版陷阱边界（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#chest-triggered-spawn-and-power-water-drop) ·
[殿堂胜利条件（英文源）](../../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#terminal-victory-retreat-and-normal-suspend) ·
[木板、树洞和剑（英文源）](../../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md)

## Battle16 对比 Battle15

**河道里，先砍头部一剑会改变它何时行动。** 若 Bowie 存活，击倒 128 号头部可以清掉肢体，
等死亡处理把敌人数降为零就能取胜。满血头部按 `SWARM` 行动时，只要 HP 为 0 的敌人
还不到五个就会等待。任意五个都算。若头部已经受伤，当次检查就能跳过等待。
它每轮有两个行动条目，轮到每一项时仍要分别判断。

Lv14 Bowie 用长剑打头部每击只有 4 点，要九击才够。若队友跟不上，试探性的一剑反而可能
让头部在第五条肢体倒下前就出手。可以先处理逼近的腿和射程 1–2 的臂，
但也要在第五条肢体倒下前给支援者留好位置。三条腿按普通方式行动，另外五条腿和两条臂
各有自己的等待门槛，头部等待时也可能已有肢体在进攻。

下表只比较物理攻击。Lv14 Jaha 能挨住腿的一击，却可能被头部一击打倒。
头部的物理攻击和单体吐息 `AQUA 1` 都能打到 1–3 格。未混乱、两种攻击都能选且无道具候选时，
头部优先用吐息（0 MP，威力 13）。物理伤害表无法预告它实际会打谁、打几次。

| 对比 | `L_ref` Lv14 | `L_grind` Lv22 |
| --- | --- | --- |
| 腿 → Jaha | 25/34/24 · 12–14 伤害 · 2–3 击 | 34/42/34 · 4 伤害 · 9 击 |
| 头部 → Jaha | 25/34/24 · 20–26 伤害 · 1–2 击 | 34/42/34 · 12–16 伤害 · 3 击 |
| Bowie → 头部 | 32/33/18 · 4 伤害 · 9 击 | 45/43/27 · 12–14 伤害 · 3 击 |

[Kraken 部位与射程（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#all-eleven-enemy-rows-and-three-complete-definitions) ·
[等待（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#zero-regions-exact-defeated-count-and-swarm-waiting) ·
[移动（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#complete-streams-live-arm-orders-and-movement) ·
[行动条目（英文源）](../../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#head-sprite-identity-round-generation-and-control-endpoint) ·
[河道演出（英文源）](../../../../research/chapters/southern-travel-creed/south-parmecia-through-kraken-battle16-entry.md) ·
[胜利判定（英文源）](../../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#outcome-selection-and-return-state)

## Battle17 对比 Battle16

**Hassan 西路，试试用新武器对付两只 Soulsower。** 它们的 DEF 32 比头部还高 3 点，
即使击倒 128 号那只，Bowie 也得活到十四敌全灭。先把目标固定在一只满血的 Soulsower（27 HP），
比较同一等级换武器能省几击。

| 装备 | Lv15 伤害 / 命中数 | Lv23 伤害 / 命中数 |
| --- | --- | --- |
| Bowie 长剑 | 2 / 14 | 10–12 / 3 |
| Bowie 钢剑 | 6 / 5 | 12–16 / 2–3 |
| Bowie 阿喀琉斯之剑（先完成取剑分支并装备） | 7–9 / 3–4 | 15–19 / 2 |
| Jaha 中斧 | 3 / 9 | 9–11 / 3 |
| Jaha 力量斧 | 7 / 4 | 13–15 / 2–3 |

Lv15 在 Hassan 换钢剑能省九击，换力量斧能省五击。到了 Lv23，两件升级武器都可能仍需三击。
再看下表，用钢剑与力量斧，连对照用的 Kraken 腿也按西路的 Jaha 属性计算。
Lv15 Jaha 打倒 Soulsower 要四击，自己挨两击就倒，敌人暴击还可能附带 `STUN`。
若没有同伴能接手攻击或及时治疗，单靠换斧仍难撑完这场交锋。
选支援位置还要避开两台 Arrow Launcher 的两格射击，提防两名 Master Mage 的范围火焰。

| 对比 | `L_ref` Lv15 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle16 腿 → Jaha | 26/39/25 · 11–13 伤害 · 2–3 击 | 35/47/36 · 2 伤害 · 18 击 |
| Soulsower → Jaha | 26/39/25 · 14–18 伤害 · 2 击 | 35/47/36 · 7 伤害 · 5 击 |
| Bowie → Soulsower | 34/38/19 · 6 伤害 · 5 击 | 47/48/28 · 12–16 伤害 · 2–3 击 |

[西路阵容（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#all-fourteen-enemy-rows-and-six-complete-bases) ·
[激活区（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#both-regions-exact-projections-and-assigned-standby) ·
[重战替换（英文源）](../../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#f517-and-actual-repeat-definition-selection) ·
[胜利条件（英文源）](../../../../research/chapters/southern-travel-creed/hassan-departure-and-battle17-outcomes.md#end-conditions-and-firstrepeated-outcome-returns)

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

| 战斗 | **已确认**的首次阵容 |
| --- | --- |
| 15 | **新增 6/15**：4 只 Gargoyle **29/38/23**、2 台 Arrow Launcher **33/35/24**。**保留敌种占 9/15**：5 只 Golem **24/35/24**（多 1）、2 名 Master Mage **28/25/18**（多 1）、2 名 Black Monk **30/33/18**（数量相同）。原来的 4 只 Zombie **27/32/20**、2 只 Evil Cloud **22/30/18**、2 名 Death Archer **27/28/19** 退场。 |
| 16 | **11/11 全新，保留 0**：8 条 Kraken 腿 **24/38/26**、2 条 Kraken 臂 **30/42/28**、单列头部 **35/50/29**。普通肢体的 HP/ATT/DEF 上限为 **30/42/28**，殿堂普通敌人为 **33/38/24**。腿的 38 ATT 已追平 Gargoyle。 |
| 17 | **相对 Battle16 全新 14/14，保留 0**。其中十二个位置复用 Battle15 的敌种和数值：4 只 Gargoyle **29/38/23**、2 只 Golem **24/35/24**、2 台 Arrow Launcher **33/35/24**、2 名 Master Mage **28/25/18**、2 名 Black Monk **30/33/18**。另外两只为 Soulsower **27/43/32**。 |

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
