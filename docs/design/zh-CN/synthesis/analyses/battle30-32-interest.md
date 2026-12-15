# Battle30–32 兴趣点

[English](../../../synthesis/analyses/battle30-32-interest.md) ·
[逐场索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**谁能跟鲍伊一起上前，谁又能留在后面接应？** 在神殿里，治疗者跟得太紧会一起挨雷。
回到 Pacalon，站开了也可能被不同的冰法师盯上。到了通往 Moun 的路上，连谁会出手帮忙都可能在战斗中改变。

三战都能在鲍伊存活时靠击倒首领清场。以下**推断**按美版普通难度首次入战，
假定鲍伊在剑士 Lv20 普通转职，已买下并装备 Great Sword。
[两档等级](#对比口径)用来比较同一选择的代价。[伤害与击数](#两档强度对比)从满血算起，
物理攻击按地形减伤 0% 的普通命中、法术按中性抗性计算，期间无人治疗，出手顺序另看实战。

## Battle30 对比 Battle29

神殿外要防敌人把伤治好。进了神殿，先看我方治疗者能不能安全出手。开场仍是 15 名活敌，
我方在 Zalbard 一行南面。Zalbard（80 HP、91 ATT、50 DEF）每轮有两次行动机会。
他的 `BOLT 2` 能瞄准 1–3 格外，波及半径 2 格内的同伴。只让前锋和治疗者隔开一格，仍可能两人都中招。

低档鲍伊有 54 HP。单挨一道雷只损失 16–20 HP，可一旦贴身，Zalbard 的普通攻击就能打掉 40–52 HP。
如果治疗前两种攻击各中一次，最低也有 **56** 点。高档鲍伊有 69 HP，同样两击最多损失 **56** 点。
能撑过这两击，队友就有机会先补一剑。两次行动之间也可能轮到别人，Zalbard 未必这样出招。

还要看两只会飞的 Harpy Queen。它们的 `FREEZE 2` 射程 1–2、半径 1，伤害 13–15，物理暴击还可能造成沉默。
第三只虽列有 Mithril，却在场外且 HP 为 0，两项区域触发条件都没设，首次入战时通常无法出场。
即便要拿掉落，也得让敌人实际持有道具，再通过符合条件的行动击倒它。

[布阵、Zalbard 与神殿（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) ·
[隐藏槽判定与行动（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-activation-and-first-turn-dispatch.md) ·
[胜利与 Mithril（英文源）](../../../../research/chapters/northern-travel-mitula/battle30-outcomes-and-mitula-scene.md)

## Battle31 对比 Battle30

救出 Mitula 后回到雨后的 Pacalon。15 名活敌里，Harpy Queen 从两只增至四只，
另有一名 Necromancer 能从 1–3 格外施放 `FREEZE 3`（半径 1，伤害 18–22）。
若三只 Harpy Queen 各用一次 `FREEZE 2` 打中同一人，再加一次 `FREEZE 3`，即使每次只打中一人，合计也有
**57–67** 点，足以打倒低档鲍伊。分散后还得看前锋落在几名施法者的射程内。

若能避开交叉火力，直取持 Great Axe 的 Devil Soldier 就很划算。
他只有 60 HP、48 DEF，低档鲍伊要 4–5 剑，打 Zalbard 却要 7–8 剑。

若要靠治疗撑过这段路，先看出战名单。
Frayja 从城堡一路跟来，也在开场露面，此时仍是随行者，不能参战。直到 Battle33 开场才正式入队。

[Pacalon 与敌阵（英文源）](../../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) ·
[清场与返回（英文源）](../../../../research/chapters/northern-travel-mitula/battle31-outcomes-and-battle32-admission.md) ·
[Frayja 随行（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md#independent-state-lifetimes-and-interrupted-prefixes) ·
[后续入队（英文源）](../../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md)

## Battle32 对比 Battle31

斧手得贴身才能攻击，Bow Master 的 Assault Shell 却能打到 2–3 格外。
首领只有 46 HP，但有 87 ATT、53 DEF，低档鲍伊仍要 4–5 剑，自己只要挨两箭就会倒。
即使贴到弓手身边避开这把武器的射程，也要看四名持 Chrome Lance 的 Pegasus Knight 能否靠近，
以及两名 Necromancer 能否用 `FREEZE 3` 支援。

这里沿用 Battle27 的 Map74 战区和地形，两处触发区却牵涉贾罗（Jaro）倒戈。
首次开场我方在两区之外，贾罗算在 16 名活敌中。共用演出标记未置位时，任一区域激活都能触发演出。
转换完成，我方贾罗以自己的 HP 和属性接替敌方贾罗，加入出战队，由 AI 控制。
若其余敌人都还活着，就剩 15 名。别把他算作能听令补上最后一击的人。

若已能击倒 Bow Master，无需等贾罗倒戈。首次胜利剧情完整结束后，贾罗正式入队、解除 AI 控制，转入后备。

[敌人定义与共用地形（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) ·
[区域门槛与阵营转换（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) ·
[胜利和 Jaro 入队（英文源）](../../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## 对比口径

**已确认。** 按美版普通难度首次入战、剧情改变敌阵前的活敌计数，隐藏槽单列。Battle32 假定贾罗尚未入队。敌方 ATT 已计入难度与装备。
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

样例采用存活且出战的勇者鲍伊。假定剑士显示 Lv20 时在教堂普通转职，沿用基准的继承属性投影。
有效 Lv27/34 使用勇者显示 Lv7/14 的累计成长，有效 Lv30/36 使用显示 Lv10/16。
全程装备 Great Sword（ATT +29，勇者可用）。旱灾期间和恢复降雨后，Pacalon 零基索引 10
的武器柜台均出售此剑。算例假定已经购买。低档掌握 `EGRESS` 和 `BOLT 1`，高档已在有效 Lv31 学会 `BOLT 2`。
[转职与学法术](battle-growth-baseline.md#两个普通转职样例) ·
[Pacalon 库存（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary)

## 两档强度对比

**推断。** 物理项为防守方有效地形效果 0% 时命中的普通单击。法术伤害按指定阶数和属性抗性结算。
Bow Master 的 87 ATT 对低档鲍伊的 46 DEF，起算伤害为 41，两次随机扣减各最多减 5。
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

Zalbard 有 65 MP，若全部用来施放每次 15 MP 的 `BOLT 2`，也只能用四次。若四次都只打 16 点，高档鲍伊还剩 5 HP。表中的第五击需要额外的 MP。

**未知。** 自然到场等级、随机成长、购买选择、各战区的实际路线、接敌地形、实际施法和行动顺序仍待确定。
Battle32 算例采用倒戈前的敌阵，不代表任何一次游玩的触发时机。

## 来源简表

原版源码锁定 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。
所链接的英文研究页保留美版原版证据。

| 核对项 | 固定版本源码 |
| --- | --- |
| 敌阵、地形和胜利 | `spriteset30.asm` 至 `spriteset32.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm` 和 `CountRemainingCombatants`。 |
| 特殊角色与法术 | `PopulateEnemySpawns`、`GenerateBattleTurnOrder`、`regionactivatedcutscenes.asm`、`rbcs_battle32`、`csub_JaroJoinForce`、`abcs_battle32`、`spelldefs.asm` 和 `AdjustSpellPower`。 |
| 装备与成长 | `Map2_EntityEvent7`、`shopinventories.asm` 索引 10、`itemdefs.asm` 28/39/49/64/79、`allystats00.asm` 和 `growthcurves.asm`。勇者 Lv7/10/14/16 的线性分子为 52/79/114/132。 |
