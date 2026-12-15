# Battle27–29 兴趣点

[English](../../../synthesis/analyses/battle27-29-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**看见首领就往前冲，队友还来得及帮忙吗？** Pacalon 北路上，先看飞来的 Wyvern 能在援手赶到前打掉多少 HP。
大桥上，若能一鼓作气击倒 Wizard，就值得越过守敌。
神殿前，得再算一次敌人有多少机会把伤治好。

桥战有独立入口，进神殿外战区不要求先打桥战。
三战都能在鲍伊存活时靠击倒首领清场。
以下**推断**按美版普通难度首次入战比较，假定鲍伊在剑士 Lv20 普通转职，已在 Pacalon 购买并装备 Great Sword。
低档和高档分别用[两组英雄属性](#对比口径)，[伤害表](#两档强度对比)从满血和满 MP 起算，物理单击按防守方有效地形效果 0% 算，省略治疗和特殊效果。
能否先出手、能否赶到都要看实战。

## Battle27 对比 Battle26

伏击战只有一名 Lizardman，北路十六敌里却有三名。只有从 `(15,19)` 出发的那名是首领。若绕过另外两名向北推进，别让先头队员走出治疗范围。途中有四个触发区，还有两只会飞的 Wyvern。

同一个 48 HP 的鲍伊，挨上一战 Lesser Demon 两下普通攻击，最低损失 46 HP，还有机会站住。
换成 Wyvern，两下至少造成 60 点伤害。
若第一击打满 40，剩下 8 HP，即使下一次只挨吐息也会倒。
走之前先替治疗者找个下一次行动能帮上忙的位置。

高档鲍伊有 65 HP、51 DEF，挨 Wyvern 三下普通攻击最多损失 63 HP。
但 `FLAME 1` 对无火抗目标始终能打出 16–20 点伤害。
它只打相邻一人，威力 16，不耗 MP，还能绕过通常的沉默检查。
Wyvern 可能改用普通攻击。
若不能及时治疗，又无法避免它贴身，就考虑回头合击。
它弱冰、强抗火，选法术也要跟着换。

[布阵、地形和敌人定义（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) ·
[首领清场（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md#conditional-terminal-handling)

## Battle28 对比 Battle27

桥上还有三只 Wyvern，救人时又有震动和打击声。
先别急着分兵。
开场女子在战斗中是 HP 为 0 的中立角色，后来的 Cameela 和战后飞过的投射物属于演出。
这些演出没有让桥坍塌、扣除 HP 或启动倒计时。
十六敌中，真正能让战斗提早结束的是从 `(11,24)` 出发的 **Wizard**。

急不急，要看眼前的 Worm。
四只中有三只使用哨兵指令，没有单独的移动命令。
若让它们有机会打到鲍伊，低档两击就倒，高档也只需三四击。
Wizard 有 37 HP、40 DEF，低档拿 Great Sword 每击 16–20，打两下可能还差 5 点，值得留人补击。
高档每击 22–28，两击就够。
若沿用 Buster Sword，低档 57 ATT 打出 13–17，需要三击，高档 65 ATT 打出 19–25，仍是两击。
高档换剑并不能再省一次命中。

若准备把攻击分给几个目标，先看看 Master Monk 能不能赶到。
它有 39 MP，`HEAL 4` 耗 20 MP，可在 0–1 格内为单人回满 HP。
按初始所学阶数，目标损失至少 29 HP 时就可能选到这一阶。
[选阶时的 MP 检查（英文）](../../../../research/battle/battle-ai.md#healing-spell-level-decision)与实际耗费有出入，还要找到能施法的位置。
低档鲍伊用 Great Sword 打完两击后，若 Wizard 还活着，已至少损失 32 HP。
此时补足剩下的伤害，可能省去从头再打的工夫。

[桥战入口、战斗和演出（英文源）](../../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)

## Battle29 对比 Battle28

神殿外十五敌中，真正的首领是开场时由祭司变身的 Dark Knight。
它有 50 HP、48 DEF，三名 Master Monk 都能治疗，其中一名开场就在它身边。
高档鲍伊用 Great Sword 打两下共 36–44 点，足以让首领有机会得到全额治疗，却一定打不倒它。
若没有队友能及时补足剩下的 6–14 点伤害，先牵制治疗者就有了理由。

**换剑还是用雷？** 对这个无雷抗的目标，得看换剑到底能少打几次。

- 低档沿用 Buster Sword（59 ATT）每击 9–11，要五六击。
换 Great Sword（62 ATT）每击 12–14，要四五击。
`BOLT 1` 每次 13–17，但 16 MP 全用完也只能打出 26–34 点，仍得有人补击。
- 高档 Buster Sword（67 ATT）每击 15–19，要三四击。
Great Sword（70 ATT）每击 18–22，三击够了。
`BOLT 2` 每次 16–20，耗 15 MP，19 MP 放一次就只剩 4。
若能贴身专打首领，用剑能省下 MP。
若够不着，或能同时打中援军，射程 1–3 格、半径 2 的雷击才更有吸引力。

Dark Knight 与两名 Orc Lord 的长枪都只打相邻目标。
若打算让多名施法者一起上前，要留意三名 Master Monk 和两名 Orc Lord 都会 `DISPEL 1`，范围内至少有两名符合条件的施法者就可能招来沉默。
能接力集火，也得给彼此留点距离。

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
| 27 Battle26 Lesser Demon（61 ATT）→ 鲍伊 | 23–29 伤害 · 2–3 击 | 8–10 伤害 · 7–9 击 |
| 27 Wyvern（72 ATT）→ 鲍伊 | 30–40 伤害 · 2 击 | 17–21 伤害 · 4 击 |
| 27 Wyvern `FLAME 1` → 无火抗的鲍伊 | 16–20 伤害 · 3 击 | 16–20 伤害 · 4–5 击 |
| 28 Worm（75 ATT）→ 鲍伊 | 33–43 伤害 · 2 击 | 18–24 伤害 · 3–4 击 |
| 28 鲍伊 → Wizard | 16–20 伤害 · 2–3 击 | 22–28 伤害 · 2 击 |
| 29 鲍伊（装备后 ATT / MP） | `HERO` Lv6 · 62 / 16 | `HERO` Lv14 · 70 / 19 |
| 29 鲍伊 → Dark Knight | 12–14 伤害 · 4–5 击 | 18–22 伤害 · 3 击 |
| 29 鲍伊的最高阶 `BOLT` → 无雷抗的 Dark Knight | `BOLT 1`（8 MP）· 13–17 伤害 | `BOLT 2`（15 MP）· 16–20 伤害 |

**未知。** 自然路线、到场等级、随机成长、购买选择、可达路线、接敌地形效果、实际施法和行动顺序仍待确定。
战区、地形选取和布阵描述的是初始场地。

## 对比口径

本篇按 26 至 29 的编号逐场对比，采用美版原版普通难度的首次入战。
从 Pacalon 北行可通往 Tristan。Pangoat 山谷大桥与神殿入口分别判定入战，Battle29 的入战条件不要求打完 Battle28。
[Tristan 路线（英文源）](../../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md) ·
[桥战入口判定（英文源）](../../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#both-entrances-unlock-and-ordered-admission)

**已确认。** 按开场已布置的活敌计数。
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

## 来源简表

原版源码锁定 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
所链接的英文研究页保留美版原版证据。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌阵、地形和胜利 | `spriteset27.asm` 至 `spriteset29.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm` 和 `CountRemainingCombatants`。 |
| 演出与法术 | `bbcs_28`、`abcs_battle28`、`bbcs_29`、`spelldefs.asm`、`spellelements.asm`、`GetNextUsableAttackSpell`、`DetermineHealingSpellLevel`、`command/support.asm` 和 `AdjustSpellPower`。 |
| 装备与成长 | `Map2_EntityEvent7`、`shopinventories.asm` 索引 10、`itemdefs.asm` 63/64/77/79、`allystats00.asm` 和 `growthcurves.asm`。英雄 Lv4/6/12/14 的线性分子为 26/44/97/114。 |
