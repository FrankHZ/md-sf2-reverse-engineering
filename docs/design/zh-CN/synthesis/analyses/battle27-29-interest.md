# Battle27–29 兴趣点

[English](../../../synthesis/analyses/battle27-29-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

以下按 26 至 29 的编号逐场对比，采用美版原版普通难度的首次入战。
从 Pacalon 北行可通往 Tristan。Pangoat 山谷大桥与神殿入口分别判定入战，Battle29 的入战条件不要求打完 Battle28。
[Tristan 路线（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md) ·
[桥战入口判定（英文源）](../../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#both-entrances-unlock-and-ordered-admission)

**已确认。** 按开场已布置的活敌计数。「新增」指上一编号槽位未出现的敌种。
HP / ATT / DEF 中的 ATT 已计入普通难度和装备。Battle27–29 均不在重战敌种升级表内。三战沿用敌种自带装备，没有敌位追加道具或战斗专属行动掉落。
[普通难度数值与敌群口径](battle24-26-interest.md#对比口径)

**推断的对比等级。** 沿用[数量加权较低中位数和经验衰减档](battle-growth-baseline.md#用于两档等级对比)。
各战首领单列。Battle27 的两只 Wyvern 让普通敌群最高达到 Lv26，唯一同级的 Wizard 单列。
大桥只有一名 Lv28 Master Monk，比普通敌群最高高两级。神殿外有三名 Master Monk，因此列入普通敌群。
桥战高档下，这名 Master Monk 仍给 30 基础击杀经验，到有效 Lv34 才进入 10 的档位。
表中各战高档对最高等级的普通敌人均为 10 基础击杀经验。

| 战斗 | 普通敌人等级分布 | 单列敌人 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 27 | Lv23 ×6、Lv24 ×6、Lv26 ×2 | Lv24 Lizardman（首领）、Lv26 Wizard | 24 / 32 |
| 28 | Lv22 ×4、Lv23 ×1、Lv24 ×2、Lv25 ×4、Lv26 ×3 | Lv26 Wizard（首领）、Lv28 Master Monk | 24 / 32 |
| 29 | Lv25 ×4、Lv26 ×5、Lv27 ×2、Lv28 ×3 | Lv27 Dark Knight（首领） | 26 / 34 |

样例采用存活且出战的英雄鲍伊。假定剑士显示 Lv20 时在教堂普通转职，沿用 Lv20 的继承属性投影。
再加上英雄显示 Lv4/12 或 Lv6/14 的累计成长，分别对应有效 Lv24/32 或 Lv26/34。
低档已在有效 Lv22 学会 `BOLT 1`，高档自有效 Lv31 掌握 `BOLT 2`。各档均保留 `EGRESS`。
[转职与学法术](battle-growth-baseline.md#两个普通转职样例)

两档均装备 Great Sword（ATT +29，英雄可用）。首次到达旱灾状态的 Pacalon 时，
零基索引 10 的武器柜台已出售此剑，早于 Battle27。算例假定在此购买并装备。
此前的 Buster Sword（ATT +26，英雄可用）仍可继续使用。
[Pacalon 库存（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[前一阶段的 Buster Sword](battle24-26-interest.md#对比口径)

## Battle27 对比 Battle26

**已确认。** Pacalon 北路增加飞行吐息敌人，仍由击倒首领 Lizardman 触发清场。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **15 → 16**。新增两只 Wyvern（**2/16**，12.5%）。其余 14 名为 4 名 Dark Sniper、3 名 Lizardman、3 名 Dark Soldier、3 名 Dark Bishop 和 1 名 Wizard。Lesser Demon 退出。Wyvern 为 **46 / 72 / 39**，比 Lesser Demon 高 **6 / 11 / 2**。它的暴击可施毒，且弱冰、强抗火。 |
| 吐息与法术 | Wyvern 有 0 MP，掌握 `FLAME 1`（0 MP，射程 1，半径 0，火系威力 16）。普通且未混乱的敌方攻击指令在 0 MP 时也能选用吐息。吐息会与物理攻击竞争，且绕过通常的法术沉默检查。强化后对无火抗目标的非暴击伤害为 **16–20**。Wizard 沿用 `BLAZE 3`，三名 Dark Bishop 配有 `AURA 1` 和 `BLAST 3`。 |
| 胜利与地形 | 鲍伊存活时，击倒第一名 Lizardman 可清场。开场没有中立对象。Map74 从 (2,16) 起取 32×48 战区，使用独立地形，交战背景随地形选取。我方模板集中在南端，通往首领所在的北侧途中有四个区域会激活指定敌群。 |

[布阵、地形和敌人定义（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) ·
[首领清场（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md#conditional-terminal-handling)

## Battle28 对比 Battle27

**已确认。** 大桥保留 Wyvern，加入高 ATT 的 Worm，并换由施法者担任首领。救援演出和战斗分别按各自条件执行。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **16 → 16**。九个敌位属于上战未出现的敌种（**9/16**，56%），为 4 只 Worm、回归的 4 只 Lesser Demon 和 1 名 Master Monk。七个敌位沿用旧种，为 3 只 Wyvern，另有 Wizard、Dark Soldier、Lizardman、Dark Sniper 各 1 名。Worm 为 **45 / 75 / 40**，暴击可施毒。 |
| 法术 | 39 MP 的 Master Monk 接替 Dark Bishop 的范围治疗，掌握 `HEAL 4`（20 MP，射程 0–1，单体完全恢复）和 `DISPEL 1`（5 MP，射程 1–2，半径 1）。治疗 AI 从初始已学阶数选取时，若目标缺失至少 29 HP，可以选到四阶。其 MP 查询用的条目与法术本身的耗魔有别，还须找到可施法的位置。`DISPEL 1` 能过支援筛选。Lesser Demon 带回 `BLAZE 3`，它学会的 `BOOST 2` 仍过不了支援筛选。 |
| 大桥与演出 | 桥战已解锁时，可从 Map74 的 (50,31) 或 (52,31) 传送进入。Map47 的 26×38 战区有独立地形、固定桥梁背景和三个激活区域。我方布阵模板在西北。三只 Worm 和各一名 Lizardman、Dark Sniper 使用没有单独移动指令的哨兵流程。救援演出会请求震动与撞击音效，战后演出会移动一个视觉投射物。这些脚本没有桥身坍塌、HP 伤害或倒计时。 |
| 胜利 | 开场女子在战斗中为 HP0 中立对象，不计入活敌。Wizard 为 **37 / 59 / 40**。鲍伊存活时，击倒他可触发首领清场。Cameela 出现在后续演出里。 |

[桥战入口、战斗和演出（英文源）](../../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)

## Battle29 对比 Battle28

**已确认。** 神殿外新增两种重型近战敌人，并保留大桥的吐息和治疗法术。

| 变化 | 首次战斗事实 |
| --- | --- |
| 敌群 | **16 → 15**。新增 Dark Knight 与两名 Orc Lord（**3/15**，20%）。其余十二名为 4 只 Worm、3 只 Wyvern、3 名 Master Monk、2 名 Wizard。Dark Knight 为 **50 / 76 / 48**，持 Chrome Lance。Orc Lord 为 **46 / 73 / 44**，持 Heavy Lance。两种长枪均攻击相邻目标。 |
| 法术 | 三名 Master Monk 沿用 `HEAL 4` 与 `DISPEL 1`。两名 13 MP 的 Orc Lord 也掌握 `DISPEL 1`。普通支援指令的范围评分至少需要两名符合条件的施法者。两名 Wizard 保留 `BLAZE 3`，三只 Wyvern 保留 `FLAME 1`。 |
| 首领与地形 | 开场的祭司显露出 Dark Knight 的身份。正式布阵将 Dark Knight 放在首个敌人槽位。鲍伊存活时，击倒他可触发首领清场。Master Monk 是支援敌人。Map0 的 32×38 神殿外战区使用独立地形、固定神殿背景和四个激活区域。我方布阵模板位于 Dark Knight 和身边援手以南。 |

[开场、正式敌阵与地形（英文源）](../../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) ·
[首领清场（英文源）](../../../../research/chapters/northern-travel-mitula/battle29-outcomes-and-shrine-exterior-route.md#conditional-terminal-and-escape-returns)

## 两档强度对比

**推断。** 物理项为防守方有效地形效果 0% 时命中的普通单击。法术项按所列属性抗性结算。
击数从满 HP 起算，省略暴击、追击、状态与治疗。比较 Lesser Demon 与 Wyvern 时固定 Battle27 的鲍伊属性。
大桥使用同一等级和装备假设。
[物理结算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术结算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与对阵 | `L_ref` | `L_grind` |
| --- | --- | --- |
| 27–28 鲍伊（HP / ATT / DEF） | `HERO` Lv4 · 48 / 60 / 32 | `HERO` Lv12 · 65 / 68 / 51 |
| 27 Battle26 Lesser Demon → 鲍伊 | 23–29 伤害 · 2–3 击 | 8–10 伤害 · 7–9 击 |
| 27 Wyvern → 鲍伊 | 30–40 伤害 · 2 击 | 17–21 伤害 · 4 击 |
| 27 Wyvern `FLAME 1` → 无火抗的鲍伊 | 16–20 伤害 · 3 击 | 16–20 伤害 · 4–5 击 |
| 28 Worm → 鲍伊 | 33–43 伤害 · 2 击 | 18–24 伤害 · 3–4 击 |
| 28 鲍伊 → Wizard | 16–20 伤害 · 2–3 击 | 22–28 伤害 · 2 击 |
| 29 鲍伊（装备后 ATT / MP） | `HERO` Lv6 · 62 / 16 | `HERO` Lv14 · 70 / 19 |
| 29 鲍伊 → Dark Knight | 12–14 伤害 · 4–5 击 | 18–22 伤害 · 3 击 |
| 29 鲍伊的最高阶 `BOLT` → 无雷抗的 Dark Knight | `BOLT 1`（8 MP）· 13–17 伤害 | `BOLT 2`（15 MP）· 16–20 伤害 |

鲍伊较高的 DEF 降低了 Wyvern 的物理伤害，吐息的伤害区间相同。
按各自样例等级，击倒桥战 Wizard 所需的命中次数少于 Dark Knight。
Battle29 高档若沿用 Buster Sword，击倒 Dark Knight 需命中 3–4 击，换 Great Sword 为 3 击。

**未知。** 自然路线、到场等级、随机成长、购买选择、可达路线、接敌地形效果、实际施法和行动顺序仍待确定。
战区、地形选取和布阵描述的是初始场地。

## 来源简表

原版源码锁定 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
所链接的英文研究页保留美版原版证据。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌阵、地形和胜利 | `spriteset27.asm` 至 `spriteset29.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm` 和 `CountRemainingCombatants`。 |
| 演出与法术 | `bbcs_28`、`abcs_battle28`、`bbcs_29`、`spelldefs.asm`、`spellelements.asm`、`GetNextUsableAttackSpell`、`DetermineHealingSpellLevel`、`command/support.asm` 和 `AdjustSpellPower`。 |
| 装备与成长 | `Map2_EntityEvent7`、`shopinventories.asm` 索引 10、`itemdefs.asm` 63/64/77/79、`allystats00.asm` 和 `growthcurves.asm`。英雄 Lv4/6/12/14 的线性分子为 26/44/97/114。 |
