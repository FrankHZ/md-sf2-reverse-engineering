# Battle39–41 兴趣点

[English](../../../synthesis/analyses/battle39-41-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

## 对比口径

**已确认。** 比较美版原版普通难度下首次入战的敌阵。新敌种指上一战开场没有的敌种。
开场活敌计入首领，隐藏槽另列。敌方 HP / ATT / DEF 使用难度和装备修正后的当前 ATT 和 DEF。
[Battle38 对照](battle36-38-interest.md#battle38-对比-battle37)

**推断。** `L_ref` 取普通开场敌按数量加权的较低中位数，`L_grind` 取其中最高等级加 6。
后者对应击倒最高等级普通敌仍有非零基础击杀经验的最后一档。三位首领均单列。
[对比等级与经验](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 普通开场敌等级与数量 | 首领 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 39 | Lv35 ×3、Lv36 ×3、Lv38 ×7 | Lv39 Hydra | 38 / 44 |
| 40 | Lv36 ×5、Lv38 ×6、Lv39 ×2、Lv40 ×5、Lv42 ×1 | Lv80 Odd Eye | 38 / 48 |
| 41 | Lv39 ×5、Lv40 ×8、Lv41 ×2、Lv42 ×4 | Lv41 Reaper | 40 / 48 |

## Battle39 对比 Battle38

**已确认。** 开场活敌从 **11 增至 14**，只有 Hydra 是新敌种（**1/14**）。
其余 13 名非首领敌人沿用上一战的敌种。Dark Gunner 和 White Dragon 各从两只增至三只，
Cyclops 和 Minotaur 各从一只增至两只。Chaos Wizard 仍有 `BLAZE 4`，九块隐藏的自爆石退场。
Hydra 的 **70 / 120 / 62** 对比 Geshp 的 **180 / 116 / 51**，攻击和防御略高，血量少了 110，
也少了上一战首领的 `FREEZE 4`。它没有法术，使用普通首领 AI，只有一条行动队列记录。

神殿进路仍在户外的 Map66，战场从原点 (17,0) 的 32×32 改为原点 (17,20) 的 23×32，
使用单独的 39 号战斗地形。Hydra 开场位于战场局部坐标 (8,24)。
Battle39 没有激活区域，也没有常规隐藏刷怪流程。Bowie 存活且 Hydra 倒下时可扫除残敌。
Evil Bishop（槽 2）的 Evil Ring 和 Minotaur（槽 8）的 Holy Thunder 各有条件掉落。
Evil Ring 开场在物品栏里未装备，未给敌人增加 ATT。
[开场与地形（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) ·
[首领清场与掉落（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md)

## Battle40 对比 Battle39

**已确认。** 开场活敌从 **14 增至 20**。Odd Eye、一名 Demon Master、三名 Chaos Warrior
和两只 Demon 都是上一战开场没有的敌种（**7/20**）。Hydra 变为两名普通敌人，仍是
**70 / 120 / 62**。Demon Master 带回单体 `FREEZE 4`（12 MP，射程 1–3），
飞行的 Demon 带来范围法术 `BOLT 2`（15 MP，射程 1–3，半径 2），
Chaos Warrior 持有 `ATTACK 1`。

Odd Eye 有 **200 / 119 / 54**、160 MP 和两条分别计分的行动队列记录，
中间可以插入其他单位的行动记录。它的 0 MP 雷属性光束 `ODDEYE 1`
射程 1–3、半径 1，按普通法术伤害结算，一次可打中多个目标。

Map54 使用原点 (0,0) 的 32×44 战场、40 号战斗地形和 Odd Eye 专用战斗背景。
我方开场布阵位于四个激活区域以南。前两个区域各自对应一个场景标记，
回合开始的调度可依条件运行场景并复制地图块。战斗移动和地形效果仍读取独立地形数组。
区域置旗、记录场景标记和敌人实际行动是三个事件。Bowie 存活且 Odd Eye 倒下时
可扫除残敌。Evil Bishop 的 Fairy Tear 与 Odd Eye 的 Counter Sword 各有条件掉落，
后者还要求一次范围为 32 的随机抽取得到 0。
[开场与敌阵（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) ·
[区域、布局与行动队列（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md) ·
[首领清场与掉落（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-outcomes-and-odd-eye-aftermath.md)

## Battle41 对比 Battle40

**已确认。** 开场仍有 **20** 名活敌。新敌种是 Reaper、一名 Blue Shaman 和两只
Chaos Dragon（**4/20**）。Hydra 从两只增至五只，Demon Master 从一名增至三名。
接替两只 White Dragon 的 Chaos Dragon 为 **83 / 116 / 48**，对比前者的
**66 / 106 / 50**。两种龙的吐息都只打相邻目标且不耗 MP，`SNOW 1` 升为 `SNOW 2`
后，法术基础威力从 20 升至 28。Blue Shaman 的范围治疗从 `AURA 2` 升至 `AURA 3`
（11 → 15 MP，半径同为 2，基础治疗 15 → 30）。`BLAST 3` 换成了单体
`BLAST 4`（8 MP，射程 1–2，基础威力 30）。

Reaper 为 **82 / 110 / 49**，只有一条行动队列记录，可造成混乱的 `MUDDLE 2`
耗 11 MP、射程 1–2、半径 2。古代之塔外侧是 Map56 上原点 (0,0) 的 32×36 战场，
使用 41 号战斗地形。十二个开场布阵点都在五个矩形激活区域之外。只有一只 Demon 和
两只 Chaos Dragon 的指令带区域条件。本战没有区域场景。Bowie 存活且 Reaper 倒下时
可扫除残敌。Blue Shaman 装备的 Holy Staff 另有条件掉落。
[开场、地形与区域（英文源）](../../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) ·
[首领清场与 Holy Staff（英文源）](../../../../research/chapters/final-confrontations-ending/battle41-outcomes-and-ancient-tower-stairway.md)

## 两档强度对比

**推断。** 假定鲍伊（Bowie）、Jaha 和卡辛（Kazin）存活并出战，均在显示 Lv20 进行
普通教会转职，由 `SDMN / WARR / MAGE` 分别转为 `HERO / GLDT / WIZ`。
继承的 HP / MP / 基础 ATT / DEF 投影依次为 **42 / 14 / 28 / 25**、
**32 / 0 / 27 / 32**、**26 / 40 / 13 / 18**。按显示等级（有效等级减 20）叠加转职后累计
成长。累计增量只取整一次，省略逐级随机成长和其一点修正。Pacalon 的常规武器柜台可买到
Great Sword（ATT +29）、Large Axe（+25）和 Indra Staff（+25）。Jaha 与卡辛始终拿同一把
武器。鲍伊在 Battle39 用 Great Sword，随后假定队伍在神殿搜索取得 Force Sword（+46），
并由鲍伊装备它参加 Battle40 与 41 的两档比较。开启恶魔之首只需选用持有的剑，
这一操作不会消耗剑或自动装备。Battle40 另列 Great Sword 算例，在相同等级下看换装的差别。
[成长与转职](battle-growth-baseline.md#跨过转职节点) ·
[Jaha 加入（英文源）](../../../../research/chapters/grans-opening/battle01-to-battle02-content-route.md) ·
[卡辛加入（英文源）](../../../../research/chapters/grans-opening/battle03-to-battle04-content-route.md#hawel-house-content-and-caller-state) ·
[Pacalon 库存（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Force Sword 取得和使用（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#map42-attraction-extraction-and-mandatory-inventory)

| 战斗 | `L_ref` / `L_grind` 对应的显示等级 | 鲍伊 HP / MP / ATT / DEF | Jaha HP / ATT / DEF | 卡辛 HP / MP / ATT / DEF |
| --- | --- | --- | --- | --- |
| 39 | 18 / 24 | 77 / 20 / 74 / 65 → 90 / 21 / 80 / 79 | 64 / 71 / 75 → 75 / 78 / 91 | 53 / 65 / 47 / 41 → 64 / 74 / 50 / 49 |
| 40 | 18 / 28 | 77 / 20 / 91 / 65 → 98 / 23 / 101 / 88 | 64 / 71 / 75 → 82 / 83 / 101 | 53 / 65 / 47 / 41 → 73 / 80 / 52 / 54 |
| 41 | 20 / 28 | 81 / 20 / 93 / 69 → 98 / 23 / 101 / 88 | 67 / 74 / 80 → 82 / 83 / 101 | 56 / 68 / 48 / 43 → 73 / 80 / 52 / 54 |

三场的低档与高档中，鲍伊分别持有 `BOLT 2` 和 `BOLT 3`，卡辛两档均已学会 `BLAZE 4`。

物理攻击命中，且防守方有效地形效果按 0% 时，从 `max(ATT − DEF, 1)` 起算。
下列敌方法术对无相应抗性的目标，从强化后的 `floor(基础威力 × 5/4)` 起算。
若起算伤害为 `d`，两次随机扣减各最多减去 `floor(d/8)`。表中列出每击伤害及从满血
打倒目标所需的最少到最多命中次数，省略治疗、暴击、追加攻击和反击。比如 Hydra 命中
Lv18 勇者时从 `120 − 65 = 55` 起算，两次最多各减 6 点。
[物理伤害计算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术伤害计算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与交手 | `L_ref` 每击伤害 · 命中次数 | `L_grind` 每击伤害 · 命中次数 |
| --- | --- | --- |
| 39 Hydra → 鲍伊 | 43–55 · 2 | 31–41 · 3 |
| 39 Hydra → Jaha | 35–45 · 2 | 23–29 · 3–4 |
| 39 鲍伊 → Hydra | 10–12 · 6–7 | 14–18 · 4–5 |
| 40 Odd Eye 物理 → 鲍伊 | 42–54 · 2 | 25–31 · 4 |
| 40 Odd Eye 光束 → 鲍伊 | 19–25 · 4–5 | 19–25 · 4–6 |
| 40 鲍伊 → Odd Eye，Force Sword | 29–37 · 6–7 | 37–47 · 5–6 |
| 40 鲍伊 → Odd Eye，Great Sword | 16–20 · 10–13 | 24–30 · 7–9 |
| 40/41 Demon Master `FREEZE 4` → 卡辛 | 48–62 · 1–2 | 48–62 · 2 |
| 41 Reaper → 鲍伊 | 31–41 · 2–3 | 18–22 · 5–6 |
| 41 鲍伊 → Reaper | 34–44 · 2–3 | 40–52 · 2–3 |
| 41 Chaos Dragon `SNOW 2` → 鲍伊 | 27–35 · 3 | 27–35 · 3–4 |

Battle39 用 Hydra 更重的普攻取代 Geshp 的高血量与冰法。Battle40 的首领血量为三战最高，
还有第二条行动记录，同时玩家已有明显的武器升级可选。Battle41 首领耐久回落，
但 `FREEZE 4` 施法者增多，吐息和治疗也变强。

**未知。** 自然到达时的等级和成长、实际持有与装备、接战处的地形效果、真实 AI 选择
和行动顺序、玩家实际触发的区域和取得的掉落，以及场景和演出的完成情况。
[重制版能力状态（英文源）](../../../../../remake/docs/capability-status.md)

## 源码索引

英文研究保留美版原版的取证出处。固定源码为 SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`。

| 核对项 | 固定源码 |
| --- | --- |
| 开场敌阵、布局和首领 | `spriteset38.asm`–`spriteset41.asm`、`enemydefs.asm`、`battlemapcoords.asm`、`terrainentries.asm`、`custombackgrounds.asm`、`enemyleaderpresence.asm`。 |
| 技能、区域和掉落 | `spelldefs.asm`、`spellelements.asm`、`castspell.asm`、`AdjustSpellPower`、`GenerateBattleTurnOrder`、`regionactivatedcutscenes.asm`、`enemyitemdrops.asm`。 |
| 我方属性投影 | `allystats00.asm`、`allystats03.asm`、`allystats04.asm`、`growthcurves.asm`、`promotions.asm`、`itemdefs.asm`、`shopinventories.asm`（从 0 计的索引 10）。 |
