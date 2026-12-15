# Battle39–41 兴趣点

[English](../../../synthesis/analyses/battle39-41-interest.md) ·
[逐场战斗索引](battle-design-index.md) ·
[成长基准](battle-growth-baseline.md)

**换上 Force Sword，能不能赶在同伴倒下前结束战斗？** 先看拿旧剑打 Hydra 需要几次命中，
再看新剑能把 200 HP 的 Odd Eye 压到几剑。到了塔上，即使首领两剑就可能倒下，也得看谁能先打到卡辛。

三战都能在鲍伊存活时靠击倒首领清场。以下**推断**按美版普通难度首次入战，
假定鲍伊、贾哈和卡辛在 Lv20 普通转职并出战。[两档等级](#对比口径)各按[指定装备](#两档强度对比)计算，
从满血起算，物理取地形减伤 0% 的普通命中，法术取中性抗性，期间无人治疗。击数不能直接换成整轮回合数。

## Battle39 对比 Battle38

还是 Map66，神殿前的战区从 32 格宽缩到 23 格，九颗自爆石消失了。
开场 14 名活敌中，唯一的新面孔是首领 Hydra。它只有 70 HP，比 Geshp 少了 110，
没有法术，每轮也只有一次行动机会。但它有 62 DEF，低档鲍伊用 Great Sword
每剑只能打掉 10–12 HP，仍要 **6–7 剑**。

让贾哈替鲍伊挡一次，能多撑多久？Hydra 的 120 ATT 打在低档贾哈身上是 35–45 点，
比打鲍伊少 8–10 点，但贾哈只有 64 HP，两人都撑不过两次。高档贾哈才有机会挨过第三击。
若首领还会再动，能让两个满血的人各挨一下，就比让一个人硬扛两下更可靠。

[开场与地形（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) ·
[首领清场与掉落（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md)

## Battle40 对比 Battle39

开场 20 名活敌中，两只 Hydra 都只是普通敌人。首领 Odd Eye 有 200 HP、119 ATT、54 DEF。
先检查鲍伊手里的剑。从神殿取得 Force Sword 后，持有并选用它就能打开恶魔之首，
剑不会消耗，也不会自动装备。

同是低档 Lv18 勇者，换剑把 ATT 从 74 提到 91。用 Great Sword 要 **10–13 剑**，
换上 Force Sword 只要 **6–7 剑**，与上一战打 Hydra 相同。高档也从 7–9 剑降到 5–6 剑。
可是 Odd Eye 每轮有两次行动机会，中间可能轮到别的单位。
低档鲍伊挨两下普通攻击就会倒。若多人上前合击，还要防 0 MP 的雷属性光束
`ODDEYE 1`（射程 1–3，半径 1）一次打中多人，每人损失 19–25 HP。

向北推进时，前两个区域各能触发一次改变地图布局的场景。移动与地形效果仍按独立的战斗地形计算。
若想拿 Counter Sword，击倒 Odd Eye 还得满足掉落条件，包括一次在 32 个结果中抽到 0。

[开场与敌阵（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) ·
[区域、布局与行动队列（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md) ·
[首领清场与掉落（英文源）](../../../../research/chapters/final-confrontations-ending/battle40-outcomes-and-odd-eye-aftermath.md)

## Battle41 对比 Battle40

塔外仍有 20 名活敌。首领 Reaper 只有 82 HP、110 ATT、49 DEF，每轮只有一次行动机会。
低档鲍伊用 Force Sword 两剑能打 **68–88** 点。若只打出下限，还差 14 点，
能否有人补上，决定了值不值得冒着 `MUDDLE 2`（射程 1–2，半径 2）造成混乱的风险靠拢。

这次先看卡辛离谁最近。Demon Master 从一名增至三名，`FREEZE 4` 从 1–3 格外就能打掉
48–62 HP。低档卡辛在上一战有 53 HP，这一战有 56 HP，两战都可能一击倒下。高档 73 HP 才稳过一发。
若不能及时收尾，先让卡辛避开冰法。前排也要防两只 Chaos Dragon 贴身用
`SNOW 2`（0 MP），每次打掉鲍伊 27–35 HP。若 Blue Shaman 用半径 2 的 `AURA 3`
把伤治好，原先算好的两三剑就未必够了。

[开场、地形与区域（英文源）](../../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) ·
[首领清场与 Holy Staff（英文源）](../../../../research/chapters/final-confrontations-ending/battle41-outcomes-and-ancient-tower-stairway.md)

## 对比口径

**已确认。** 按美版普通难度首次入战的活敌计数，含首领。敌方 ATT 和 DEF 已计入难度与装备。
[Battle38 对照](battle36-38-interest.md#battle38-对比-battle37)

**推断。** `L_ref` 取普通开场敌按数量加权的较低中位数，`L_grind` 取其中最高等级加 6。
后者对应击倒最高等级普通敌仍有非零基础击杀经验的最后一档。三位首领均单列。
[对比等级与经验](battle-growth-baseline.md#用于两档等级对比)

| 战斗 | 普通开场敌等级与数量 | 首领 | 有效 `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 39 | Lv35 ×3、Lv36 ×3、Lv38 ×7 | Lv39 Hydra | 38 / 44 |
| 40 | Lv36 ×5、Lv38 ×6、Lv39 ×2、Lv40 ×5、Lv42 ×1 | Lv80 Odd Eye | 38 / 48 |
| 41 | Lv39 ×5、Lv40 ×8、Lv41 ×2、Lv42 ×4 | Lv41 Reaper | 40 / 48 |

## 两档强度对比

**推断。** 假定鲍伊、贾哈（Jaha） 和卡辛（Kazin）存活并出战，均在显示 Lv20 进行
普通教会转职，由 `SDMN / WARR / MAGE` 分别转为 `HERO / GLDT / WIZ`。
继承的 HP / MP / 基础 ATT / DEF 投影依次为 **42 / 14 / 28 / 25**、
**32 / 0 / 27 / 32**、**26 / 40 / 13 / 18**。按显示等级（有效等级减 20）叠加转职后累计
成长。累计增量只取整一次，省略逐级随机成长和其一点修正。Pacalon 的常规武器柜台可买到
Great Sword（ATT +29）、Large Axe（+25）和 Indra Staff（+25）。贾哈与卡辛始终拿同一把
武器。鲍伊在 Battle39 用 Great Sword，随后假定队伍在神殿搜索取得 Force Sword（+46），
并由鲍伊装备它参加 Battle40 与 41 的两档比较。开启恶魔之首只需选用持有的剑，
这一操作不会消耗剑或自动装备。Battle40 另列 Great Sword 算例，在相同等级下看换装的差别。
[成长与转职](battle-growth-baseline.md#跨过转职节点) ·
[贾哈加入（英文源）](../../../../research/chapters/grans-opening/battle01-to-battle02-content-route.md) ·
[卡辛加入（英文源）](../../../../research/chapters/grans-opening/battle03-to-battle04-content-route.md#hawel-house-content-and-caller-state) ·
[Pacalon 库存（英文源）](../../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Force Sword 取得和使用（英文源）](../../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#map42-attraction-extraction-and-mandatory-inventory)

| 战斗 | `L_ref` / `L_grind` 对应的显示等级 | 鲍伊 HP / MP / ATT / DEF | 贾哈 HP / ATT / DEF | 卡辛 HP / MP / ATT / DEF |
| --- | --- | --- | --- | --- |
| 39 | 18 / 24 | 77 / 20 / 74 / 65 → 90 / 21 / 80 / 79 | 64 / 71 / 75 → 75 / 78 / 91 | 53 / 65 / 47 / 41 → 64 / 74 / 50 / 49 |
| 40 | 18 / 28 | 77 / 20 / 91 / 65 → 98 / 23 / 101 / 88 | 64 / 71 / 75 → 82 / 83 / 101 | 53 / 65 / 47 / 41 → 73 / 80 / 52 / 54 |
| 41 | 20 / 28 | 81 / 20 / 93 / 69 → 98 / 23 / 101 / 88 | 67 / 74 / 80 → 82 / 83 / 101 | 56 / 68 / 48 / 43 → 73 / 80 / 52 / 54 |

三场的低档与高档中，鲍伊分别学会 `BOLT 2` 和 `BOLT 3`，卡辛两档均已学会 `BLAZE 4`。

物理攻击命中，且防守方有效地形效果按 0% 时，从 `max(ATT − DEF, 1)` 起算。
下列敌方法术对无相应抗性的目标，从强化后的 `floor(基础威力 × 5/4)` 起算。
光束、`FREEZE 4`、`SNOW 2` 的基础威力分别为 20、50、28。
若起算伤害为 `d`，两次随机扣减各最多减去 `floor(d/8)`。表中列出每击伤害及从满血
打倒目标所需的最少到最多命中次数，省略治疗、暴击、追加攻击和反击。比如 Hydra 命中
Lv18 勇者时从 `120 − 65 = 55` 起算，两次最多各减 6 点。
[物理伤害计算（英文源）](../../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[法术伤害计算（英文源）](../../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| 战斗与交手 | `L_ref` 每击伤害 · 命中次数 | `L_grind` 每击伤害 · 命中次数 |
| --- | --- | --- |
| 39 Hydra → 鲍伊 | 43–55 · 2 | 31–41 · 3 |
| 39 Hydra → 贾哈 | 35–45 · 2 | 23–29 · 3–4 |
| 39 鲍伊 → Hydra | 10–12 · 6–7 | 14–18 · 4–5 |
| 40 Odd Eye 物理 → 鲍伊 | 42–54 · 2 | 25–31 · 4 |
| 40 Odd Eye 光束 → 鲍伊 | 19–25 · 4–5 | 19–25 · 4–6 |
| 40 鲍伊 → Odd Eye，Force Sword | 29–37 · 6–7 | 37–47 · 5–6 |
| 40 鲍伊 → Odd Eye，Great Sword | 16–20 · 10–13 | 24–30 · 7–9 |
| 40/41 Demon Master `FREEZE 4` → 卡辛 | 48–62 · 1–2 | 48–62 · 2 |
| 41 Reaper → 鲍伊 | 31–41 · 2–3 | 18–22 · 5–6 |
| 41 鲍伊 → Reaper | 34–44 · 2–3 | 40–52 · 2–3 |
| 41 Chaos Dragon `SNOW 2` → 鲍伊 | 27–35 · 3 | 27–35 · 3–4 |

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
