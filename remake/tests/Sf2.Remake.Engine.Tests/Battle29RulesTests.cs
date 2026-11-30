using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle29RulesTests
{
    [Fact]
    public void PackedRearAdvancesAndWrapsWithoutOwningTheCameraWait()
    {
        var session = ExplorationTextWaitTests.StartFieldText("A{W1}");
        var world = session.Current.Exploration!;
        var initial = session.Current.Story.LogicalView!;
        var area = initial.Area with
        {
            Layer = 255, ForegroundX = 0, ForegroundY = 0, MaxX = 20,
            BackgroundX = 24, BackgroundY = 0,
            ParallaxAX = 256, ParallaxAY = 256, ParallaxBX = 16, ParallaxBY = 256,
            AutoscrollAX = 0, AutoscrollAY = 0, AutoscrollBX = 0, AutoscrollBY = 1,
        };
        var view = initial with
        {
            Area = area, TargetSlot = null, AX = new(0), AY = new(0), BX = new(24 * 384),
            BY = new(24575, 24576, 1),
        };

        var directed = ExplorationViewRunner.SetDestination(view, new(1, 0));
        Assert.Equal(24 * 384 + 24, directed.BX.Destination);
        Assert.Equal(view.BY, directed.BY);
        Assert.True(directed.Scrolling);

        var first = ExplorationViewRunner.Tick(world, directed, new(2, 0, 48));
        Assert.Equal(48, first.AX.Position);
        Assert.Equal(24 * 384 + 3, first.BX.Position);
        Assert.Equal(new LogicalViewAxis(0, 1, 1), first.BY);

        var settled = first with { AX = new(384), BX = new(24 * 384 + 24) };
        var next = ExplorationViewRunner.Tick(world, settled, new(2, 0, 48));
        Assert.False(next.Scrolling);
        Assert.Equal(new LogicalViewAxis(1, 2, 1), next.BY);
        Assert.Throws<BattleRuleException>(() => ExplorationViewRunner.Validate(area with { BackgroundX = 12 }));
    }

    [Fact]
    public void WorkingLayoutAppliesAnOpenedChestAfterOverlappingFlagCopies()
    {
        var words = new ushort[WorkingMapLayout.WordCount];
        words[2] = 0x1234;
        var initial = new WorkingMapLayout(words);
        var map = new ExplorationMapDefinition(new("authored-projection"), initial,
            new([new(0, 0, 7, 7)]), [], [],
            layoutEvents: new([], [new(100, new(2, 0, 3, 0, 1, 1))], new([])),
            search: new([new(new(3, 0), 101, 2, null)], [], [], 0xd801, 0xd802));

        Assert.Equal(0x1234, FieldLayout.Load(map, [100])[3, 0]);
        Assert.Equal(0xd802, FieldLayout.Load(map, [100, 101])[3, 0]);
        Assert.Equal(0, map.Layout[3, 0]);
    }
}
