# L0 · 重制愿景

阿喀琉斯之剑（Achilles Sword）放在其他队员的行囊里，就足以让 Rohde 向你提出同行的建议。可要是一直把剑放在那里，鲍伊（Bowie）的普通攻击就伤不了塔罗斯（Taros）。**打开宝箱以后很久，还能从同一件宝物上发现新用处。这是重制想保留的乐趣。**

在 Ribble，站对位置，面朝那棵树使用 Wooden Panel，通道就会打开。剑还在宝箱里，得有人腾出一个空位才能带走。Rohde 第一次找这把剑时，军团里谁带着都行。你可以拒绝他的提议。答应了，他就会同行，队伍也有机会挑战塔罗斯。

到了战场上，只有亲自装备这把剑的鲍伊才能用普通攻击伤到塔罗斯。谁来替他开路？他往前走多远，队友还照应得上？首次取胜后，队伍得到车队（Caravan）。等你亲自登车，镇上解开的一道谜，终于换来了一种新的旅行方式。[塔罗斯与车队](synthesis/themes/story-progression.md#完整示例taros-与-caravan) · [怎样保护鲍伊](synthesis/analyses/battle-design-analysis-pilot.md#taros保护能对首领造成伤害的角色)

[项目（英文源）](../../../README.md#project-goals)以研究原版设计为主。重制版让我们能把这些规则放在一起验证。先让另一名队员带着剑去见 Rohde，再比较鲍伊装备这把剑前后的攻击结果，就能发现还原时有没有漏掉条件。判断原版究竟怎么做，仍要查原版证据。

## 保真与现代化

谁能行动、要付什么代价、失手会怎样、结束后在哪里继续，都以美国零售版为参照。重制要让你看得清鲍伊装备了什么、上前有哪些路可走。何时让他冲上去，仍由你拿主意。[玩法总览](synthesis/gameplay-overview.md)从一次更短的出行讲起，看看队伍沿途要做哪些选择。

**自己找路。** 渡海登船前，可以打开引导，回顾剧情已经交代的目标，知道目的地时还能看到去处。也可以关掉提示自己探索。选命令时，图标旁有本地化名称，当前选项有清晰标记，需要付费或不能执行时会说明原因。已支持的内容提供英文和简体中文。首个本地里程碑采用默认键盘布局 A 手动游玩，布局 C 作为补充。[目标引导（英文源）](../../../remake/docs/godot/objective-guidance.md) · [界面设计（英文源）](../../../remake/docs/godot/ui-design-language.md) · [键盘布局范围（英文源）](../../decisions/0010-map3-battle01-product-acceptance.md#current-keyboard-scope)

**留点时间想一想。** 轮到己方队员移动时，撤回试走的一步，就可以查看地形和已出现的单位。在空地上还能调出战场地图，看清全局。退出查看，仍轮到原来的队员行动。想下次再决定？在支持的战斗里，趁这名队员还在起点准备移动时存档，就能从这里继续。在支持的场景里，队伍站稳、可以自由步行时存档，会记住这次到访的位置和在场的人。乘车或乘筏时先下来，遇到过场或战斗行动则等它结束再存。[战场检视与地图（英文源）](../../../remake/docs/godot/presentation.md#battle-inspection-and-on-demand-map-1633) · [战斗存档与继续（英文源）](../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary) · [场地存档与恢复（英文源）](../../../remake/docs/application/opening-session-lifecycle.md#unified-settled-field-snapshots)

**按自己的节奏玩。** 一次展开整句，还可以停下来读，确认后才继续。允许跳过战前演出时，必要事件仍会发生，接下来由玩家操作。战斗速度可调整部分消息的显示，战斗结果照常结算。在允许加速的探索和战斗中，按住加速键（默认 Shift）即可提速，默认 1.5 倍，最高 3 倍，松手恢复正常。[文字与语音（英文源）](../../../remake/docs/godot/audio.md#accepted-fast-text-speech-policy) · [跳过战前演出（英文源）](../../../remake/docs/application/session-and-programs.md#battle-entry-skip-agreement) · [战斗速度（英文源）](../../../remake/docs/godot/presentation.md#battle-speed-and-selective-messages-1650) · [按住加速（英文源）](../../../remake/docs/godot/modernization-design.md#held-15-acceleration-1619)

[首个里程碑（英文源）](../../decisions/0010-map3-battle01-product-acceptance.md#current-acceptance-amendment)要求能一路操纵鲍伊，从探索进入第一场战斗，经历必要的场景和战斗效果，回到场地后还能迈出下一步。无需逐帧、逐像素或逐段声波复现原版硬件输出。在支持的地方，玩家可以[主动等待（英文源）](../contracts/milestones/map3-battle01-continuous-scenario.md#evidenced-gameplay-waits)。[音乐播放的延迟（英文源）](../contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy)不会额外推进游戏时间，因此随机结果可能与原版不同。

## 待定的产品选择

远程使用城镇服务还在提议阶段，是否开放这条捷径仍为**未知**。扩大引导范围、确定发布范围或主动调整平衡，也需要各自决定。

新增高清美术、扩充调色盘和另建 AI 美术呈现层暂缓。[现有画质选项](synthesis/themes/art-and-audio.md)保留，继续改善界面可读性、操作和反馈。

含原版私有素材的内容仅限本地使用，公开版本需要项目自制或已取得相应授权的素材。[远程城镇服务提议（英文源）](../../../remake/docs/godot/modernization-design.md#local-services-and-battle-overview-1543) · [高清美术范围（英文源）](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1699) · [素材与分发（英文源）](../../../remake/docs/content/profiles-and-trust.md#redistribution)

[设计地图](design-map.md)通往各项玩法与具体规则。[冒险范围（英文源）](../../../remake/docs/application/remaining-campaign-risk-baseline.md)与[当前重制支持范围（英文源）](../../../remake/docs/capability-status.md)记录哪些部分已经可以游玩。
