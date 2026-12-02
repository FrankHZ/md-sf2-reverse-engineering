# Battle30–32 兴趣点

[English](../../../synthesis/analyses/battle30-32-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

以下按 29 至 32 的编号逐场对比，采用美版原版普通难度的首次入战。
从神殿外进入内部，救出 Mitula 后回到恢复降雨的 Pacalon，再踏上通往 Moun 的道路。
各战的实际入战取决于所链接研究中的剧情和地图条件。

**已确认。** 按演出改变敌阵之前的活敌计数。「新增」指上一编号槽位的活敌中没有出现的敌种。
HP / ATT / DEF 中的 ATT 已计入普通难度和装备。Battle30 的隐藏槽单独说明。
Battle32 采用 Jaro 尚未入队且正常初始化的首次战斗。
[普通难度数值与敌群口径](battle27-29-interest.md#对比口径)

**推断的对比等级。** 沿用[数量加权较低中位数和经验衰减档](battle-growth-baseline.md#用于两档等级对比)。
首领单列。Battle30 唯一的 Lv28 Master Monk 只比九名 Lv27 敌人高一级，仍计入普通敌群。
Battle31 唯一的 Lv30 Necromancer 比普通敌群最高高两级，因此单列。
Battle32 的两名 Lv30 Necromancer 计入九名 Lv30 普通敌人。Jaro 会按剧情改变阵营，因此单列。
各战高档对最高等级的普通敌人均为 10 基础击杀经验。Battle31 的 Necromancer 此时仍给 30，
到有效 Lv36 才进入 10 的档位。

| 战斗 | 普通敌人等级分布 | 单列敌人 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 30 | Lv15 ×1、Lv26 ×3、Lv27 ×9、Lv28 ×1 | Lv40 Zalbard（首领） | 27 / 34 |
| 31 | Lv23 ×1、Lv27 ×10、Lv28 ×2 | Lv29 Devil Soldier（首领）、Lv30 Necromancer | 27 / 34 |
| 32 | Lv28 ×2、Lv29 ×3、Lv30 ×9 | Lv30 Bow Master（首领）、Lv12 敌方 Jaro | 30 / 36 |

样例采用存活且出战的英雄鲍伊。假定剑士显示 Lv20 时在教堂普通转职，沿用基准的继承属性投影。
有效 Lv27/34 使用英雄显示 Lv7/14 的累计成长，有效 Lv30/36 使用显示 Lv10/16。
全程装备 Great Sword（ATT +29，英雄可用）。旱灾期间和恢复降雨后，Pacalon 零基索引 10
的武器柜台均出售此剑。算例假定已经购买。低档掌握 `EGRESS` 和 `BOLT 1`，高档已在有效 Lv31 学会 `BOLT 2`。
[转职与学法术](battle-growth-baseline.md#两个普通转职样例) ·
[Pacalon 库存（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary)

## Battle30 对比 Battle29

**已确认。** Mitula 神殿内部由 Zalbard 接任首领，加入飞行冰系施法者，维持首领清场条件。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | 开场活敌 **15 → 15**。新增 **4/15**（27%），为 Zalbard、一只 Gargoyle 和两只 Harpy Queen。其余十一名为五名 Dark Knight、两名 Orc Lord、两名 Wizard、一名 Master Monk 和一只 Wyvern。Worm 退出。Harpy Queen 为 **53 / 81 / 39**，暴击可施加沉默。 |
| 法术与首领 | Zalbard 为 **80 / 91 / 50**，有 65 MP，每轮有两个行动条目。他掌握强化 `BOLT 2`（15 MP，射程 1–3，半径 2），对无雷抗目标每次非暴击可造成 **16–20** 伤害。MP 足够且有可达目标时，攻击指令可以选用。每只 Harpy Queen 有 20 MP，掌握强化 `FREEZE 2`（7 MP，射程 1–2，半径 1），对无冰抗目标每次非暴击造成 **13–15** 伤害。 |
| 隐藏槽与胜利 | 第三只 Harpy Queen 声明在隐藏槽中，同时声明 Mithril。开场时它在场外，HP 为 0。两个区域触发项均缺省，因此在原始首次状态下过不了通常的出场判定。Mithril 掉落需要该敌实际持有道具，并发生符合条件的行动击杀。鲍伊存活时，击倒 Zalbard 可清除其余活敌。 |
| 地形 | Map1 的 24×34 战区采用固定神殿内部背景和独立地形。我方布阵模板位于 Zalbard 一组以南。四个区域会激活指定敌人。 |

[布阵、Zalbard 与神殿（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) ·
[隐藏槽判定与行动（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-activation-and-first-turn-dispatch.md) ·
[胜利与 Mithril（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-outcomes-and-mitula-scene.md)

## Battle31 对比 Battle30

**已确认。** 恢复降雨后的 Pacalon 以更多冰系施法者和重装 Devil Soldier 取代 Zalbard 的大范围雷击。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | 开场活敌 **15 → 15**。新增 **3/15**（20%），为 Devil Soldier、Dark Bishop 和 Necromancer。其余十二名为四只 Harpy Queen、三名 Dark Knight、三名 Orc Lord、两名 Master Monk。持 Great Axe 的 Devil Soldier 为 **60 / 84 / 48**。Zalbard、Gargoyle、Wizard 和 Wyvern 退出。 |
| 法术 | 四只 Harpy Queen 掌握 `FREEZE 2`。Necromancer 为 **47 / 75 / 44**，有 42 MP，掌握强化 `FREEZE 3`（12 MP，射程 1–3，半径 1），对无冰抗目标每次非暴击造成 **18–22** 伤害。Dark Bishop 带回 `AURA 1` 和 `BLAST 3`。Devil Soldier 学会的 `BOOST 2` 过不了普通支援指令筛选。 |
| 胜利与 Frayja | 鲍伊存活时，击倒 Devil Soldier 可清场。鲍伊存活且场上活敌计数降到零也会判定胜利。Frayja 从城堡剧情起随行，并在开场出现。这段随行不赋予战斗队员身份，Battle31 胜利也不会让他入队。正式入队发生在后续 Battle33 的开场。 |
| 地形 | Map2 使用 48×32 战区、城镇背景和独立地形，有四个激活区域。正式我方布阵独立于开场的临时布置。 |

[Pacalon 与敌阵（英文源）](../../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) ·
[清场与返回（英文源）](../../../../research/chapters/northern-travel-mitula/battle31-outcomes-and-battle32-admission.md) ·
[Frayja 随行（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md#independent-state-lifetimes-and-interrupted-prefixes) ·
[后续入队（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md)

## Battle32 对比 Battle31

**已确认。** 前往 Moun 的道路用 Pegasus Knight 接替 Harpy Queen，加入远程首领和由区域触发的阵营转换。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | 转换前敌人数 **15 → 16**。新增 **9/16**（56%），为 Bow Master、四名 Pegasus Knight、三只 Cerberus 与敌方 Jaro。其余七名为三名 Devil Soldier、两名 Necromancer 和两名 Master Monk。Bow Master 为 **46 / 87 / 53**，Assault Shell 射程 2–3。Pegasus Knight 为 **65 / 81 / 37**，以 Chrome Lance 攻击相邻目标。 |
| 法术 | 两名 Necromancer 沿用 `FREEZE 3`。Master Monk 保留 `HEAL 4` 和 `DISPEL 1`。Cerberus 为 **51 / 87 / 44**，掌握此前 Wyvern 使用的强化零 MP 吐息 `FLAME 1`。 |
| Jaro 与胜利 | 共用的演出标记未置位时，区域 0 或 1 激活均可触发倒戈演出。首次转换完成后，敌方 Jaro 退出活敌计数，我方 Jaro 带着自己的 HP 和属性接替位置。他加入出战队伍，由 AI 控制。若其他敌人未发生变化，原敌阵还剩十五名。即使没有完成转换，鲍伊存活时击倒 Bow Master 也可触发首领清场。首次胜利演出完整走完后，Jaro 正式入队、解除 AI 控制并转入后备。 |
| 地形 | Map74 使用和 Battle27 一样从 (2,16) 开始的 32×48 战区，槽位 32 的地形指针也指向 BattleTerrain27。Battle32 另有自己的布阵、两个区域形状和倒戈演出。首次我方模板均在两区域外。Jaro 已入队或中断续战时可能保留旧敌槽，活敌计数取决于实际状态。 |

[敌人定义与共用地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) ·
[区域门槛与阵营转换（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) ·
[胜利和 Jaro 入队（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## 两档强度对比

**推断。** 物理项为防守方有效地形效果 0% 时命中的普通单击。法术伤害按指定阶数和属性抗性结算。
击数从满 HP 起算，省略暴击、追击、状态与治疗。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对阵 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 30–31 鲍伊（HP / ATT / DEF） | `HERO` Lv7 · 54 / 63 / 39 | `HERO` Lv14 · 69 / 70 / 55 |
| 30 鲍伊 → Zalbard | 11–13 伤害 · 7–8 击 | 16–20 伤害 · 4–5 击 |
| 30 Zalbard 物理攻击 → 鲍伊 | 40–52 伤害 · 2 击 | 28–36 伤害 · 2–3 击 |
| 30 Zalbard `BOLT 2` → 无雷抗的鲍伊 | 每次 16–20 伤害 · 3–4 击 | 每次 16–20 伤害 · 4–5 击 |
| 31 鲍伊 → Devil Soldier | 13–15 伤害 · 4–5 击 | 18–22 伤害 · 3–4 击 |
| 32 鲍伊（HP / ATT / DEF） | `HERO` Lv10 · 61 / 66 / 46 | `HERO` Lv16 · 73 / 72 / 60 |
| 32 Bow Master → 鲍伊 | 31–41 伤害 · 2 击 | 21–27 伤害 · 3–4 击 |
| 32 鲍伊 → Bow Master | 11–13 伤害 · 4–5 击 | 15–19 伤害 · 3–4 击 |

较高的 DEF 降低了 Zalbard 的物理伤害，雷击的伤害区间相同。
高档下，Bow Master 在距离 2–3 的射击仍只需命中 3–4 次就能击倒满血鲍伊，射程也超过 Devil Soldier 的相邻斧击。

**未知。** 自然到场等级、随机成长、购买选择、各战区的实际路线、接敌地形、实际施法和行动顺序仍待确定。
Battle32 算例采用倒戈前的敌阵，不代表任何一次游玩的触发时机。

## 来源简表

原版源码锁定 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
所链接的英文研究页保留美版原版证据。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌阵、地形和胜利 | `spriteset30.asm` 至 `spriteset32.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm` 和 `CountRemainingCombatants`。 |
| 特殊角色与法术 | `PopulateEnemySpawns`、`GenerateBattleTurnOrder`、`regionactivatedcutscenes.asm`、`rbcs_battle32`、`csub_JaroJoinForce`、`abcs_battle32`、`spelldefs.asm` 和 `AdjustSpellPower`。 |
| 装备与成长 | `Map2_EntityEvent7`、`shopinventories.asm` 索引 10、`itemdefs.asm` 28/39/49/64/79、`allystats00.asm` 和 `growthcurves.asm`。英雄 Lv7/10/14/16 的线性分子为 52/79/114/132。 |
