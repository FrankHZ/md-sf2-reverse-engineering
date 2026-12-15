# 战斗设计分析 · 三种战术压力

前排再往前走就能打到敌人，其他人该跟上吗？塔里，一个人往前冲，就可能惊动所有敌人。到了神殿，队友都能开路，最后能用普通攻击打伤塔罗斯的却只有鲍伊。再到棋盘，哪怕只是擦伤一枚棋子，都可能多一个对手。

以下是根据原版规则作的**推断**。假设用得上的队员都存活出战，武器已装备，施法和用药也有足够的 MP 和物品。行动能否选到目标见[战术篇](../themes/tactical-battle-loop.md)，队伍有哪些人手和装备见[成长与经济](../themes/progression-and-economy.md)。实际路线、出手顺序、队伍成长与支援时机仍为**未知**，这些打法也不能证明原作者的意图。

## Battle01：让小队彼此照应

鲍伊（Bowie）、莎拉（Sarah）和 Chester 在 16×20 的塔内战区并排出发，起点是 `(8,18)`、`(9,18)`、`(7,18)`。对面[六只 Gizmo（英文）](../../../../research/chapters/grans-opening/battle01-placement.md) 都能悬浮，基础 HP 5、ATT 7，DEF、AGI、MOV 都是 5。看上去一样，四只用 `ATTACKER1`，两只用 `ATTACKER2`，分属三个有重叠的触发区。想赢就得全部击败。

**受控测试已确认**，三个起点都没触发敌人。只把[鲍伊直接移到 `(8,12)`（英文）](../../../../../tests/fixtures/h3/battle01-region-activation-v1.json)，三个区域就全部触发，六只敌人全部激活。一个人前进就可能改变全队处境。测试没有给出走到那里的路线和敌人进攻顺序。即使还在待命，敌人也可能[排进行动顺序（英文）](../../../../../tests/fixtures/h3/battle01-turn-order-v1.json)。

**推断。** 前排迈步前，给第二个攻击手找一个能补刀的位置，再给莎拉留一个能治疗的位置。若有人跟不上，可以少走几步，或先用治疗（`HEAL 1`）或随身的药草（Medical Herb）恢复。这样会少一次进攻，还要花 MP 或用掉药草，可鲍伊一倒下，其他人还活着也会输。若两人都跟得上，就有机会合力击倒一只，让它少出一次手。一起走会慢些，挤得太紧也会占掉彼此需要的格子。[开篇至 Battle01（英文）](../../../synthesis/chapters/grans-opening/opening-through-battle01.md#6-winning-battle-and-the-after-program) · [战场寻路（英文）](../../../contracts/battle/battlefield-navigation.md#movement-initialization-and-admission)

## Taros：保护能对首领造成伤害的角色

塔里谁补最后一下都行。到了神殿，先看**谁装备着阿喀琉斯之剑（Achilles Sword）**。[拿到剑（英文）](../../../synthesis/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md)只是放进背包。要用普通物理攻击伤到塔罗斯（Taros），得由鲍伊亲自装备并选择攻击。换别人拿剑、鲍伊改用法术或物品，都过不了这道检查。即使条件齐全，出手仍可能落空。[物理交战（英文）](../../../contracts/battle/combat-resolution.md) · [塔罗斯与车队](../themes/story-progression.md#完整示例taros-与-caravan)

[Battle18 神殿（英文）](../../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md)的战区为 26×32，十二个可用起点集中在 `X11–13, Y27–30`，塔罗斯在 `(12,8)`。起点都没碰到五个触发区，可塔罗斯、他身边的三敌（`(11,9)`、`(13,9)`、`(14,10)`）和沿途三敌（`(5,24)`、`(19,21)`、`(16,19)`）都不用等区域触发就能行动。

十三名支援敌人中，两名 Master Mage 会 `BLAZE 2`，一名 Black Monk 会 `HEAL 2` 和 `BLAST 1`，实际治疗检查要求 5 MP，选出的却是 `HEAL 1`。还有三只会飞的 Gargoyle、两台恰好能射两格的 Arrow Launcher、三只 Golem 和两只可能造成眩晕的 Soulsower。具体出手和目标要看当时的局面。

**推断。** 若沿途的敌人会截断治疗，先清掉够得着的威胁。代价是多花行动，绕路还可能惊动更多敌人。等鲍伊能在队友照应下攻击，就值得考虑留下护卫直取首领。鲍伊存活且[击倒塔罗斯触发清场（英文）](../../../../research/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md)，就能省去逐个清敌的工夫。治疗者要跟得上，也要看谁会一起挨法术。塔罗斯移动力为 0，每轮却有两次行动机会，物理射程 1–2 格，还能用剑施放射程 1–3 格、半径 2 的 `BOLT 2`。获胜不保证掉剑，取得车队和实际登车也各有条件。

## 棋盘：决定何时扩大交战

Battle22 的 King 在 `(15,5)`，同样能靠击倒首领取胜。这回动手之前，还得看**打了这枚棋子，又会有谁加入战斗**。[30×30 的棋盘（英文）](../../../synthesis/chapters/southern-travel-creed/battle22-initialization-and-roster.md)上，十二个己方起点在 `X13–23, Y17–18`，十六枚敌棋早已摆在 `X9–23, Y5–6`。这里没有触发区，七枚开场就能尝试正常行动，另外九枚遵循[等待规则（英文）](../../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md#zero-regions-swarm-count-and-re-waiting)。

| 你动了哪枚棋子 | 下次检查待命时会怎样 |
| --- | --- |
| 打伤一枚待命棋子 | HP 不满时它就能正常行动。回满后，若击倒数还不够，它又会等待。 |
| 击倒 `(13,6)` 的 Pawn 或任一非 Pawn 棋子 | 击倒数增加。达到 1、3、6 时，分别有更多棋子能在满血时出击。 |
| 击倒另外五枚 Pawn 中的任一枚 | 少一名敌人，击倒数不变。这里只数 128–138 号位中 HP 归零的棋子，跳过 139–143。 |

**推断。** 若暂时只够得着一翼，先集中火力解决眼前的威胁。打伤好几枚待命棋子，可能让它们一起出击。近处一枚不计数的 Pawn 也许更值得先打。可 Bishop 能治疗，击倒一枚计数的棋子又可能让其他棋子出动。分兵前，先看下一批敌人够得着谁。

六枚 Pawn 只能贴身打，两枚 Knight 打 1–2 格，两枚 Rook 射 2–3 格。三枚 Queen 会 `FREEZE 2`，两枚 Bishop 会 `BLAST 2` 和最高到 `HEAL 3` 的治疗。King 会 `BLAZE 2`，每轮有两次行动机会。若能顶住这些威胁持续进攻，[击倒 King 且鲍伊存活（英文）](../../../synthesis/chapters/southern-travel-creed/battle22-outcomes-and-desktop-return.md)就有机会清场。起点居中不代表一路畅通，King 也未必留在原地。获胜和拿到 Cotton Balloon 还隔着后续事件。

塔里，前排落单就值得等一等。神殿里，即使还有护卫，也可能该把支援都留给鲍伊。到了棋盘，决定帮谁出这一击之前，还得看这一击会给谁出手的机会。

[英文分析、原版数据与规则依据](../../../synthesis/analyses/battle-design-analysis-pilot.md#evidence-review-and-what-this-pilot-leaves-open)
