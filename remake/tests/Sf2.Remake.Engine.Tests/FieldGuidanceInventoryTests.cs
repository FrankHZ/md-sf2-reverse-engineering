using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class FieldGuidanceInventoryTests
{
    [Fact]
    public void DiscardChangesTheMatchingRuleAndTwoLiveMatchesStillFailClosed()
    {
        var s = FieldInventoryTests.Session(custody: new([], new Dictionary<byte, byte>()));
        var field = s.Current.Exploration!;
        FieldGuidanceRule rule = new(field.Map, field.Definition.Setup?.DefaultSetup, [], [], null, "carried", null,
            "destination", "route", HeldItem: (61, true));
        var missing = rule with { ObjectiveKey = "missing", HeldItem = (61, false) };
        var content = s.Definition.Exploration!;
        content.Guidance = [rule, missing];
        var before = s.Current;
        Assert.Equal("carried", s.QueryFieldGuidance()?.ObjectiveKey);
        Assert.Same(before, s.Current);
        content.Guidance = [rule, missing, rule with { HeldItem = null }];
        Assert.Null(s.QueryFieldGuidance());
        content.Guidance = [rule, missing];
        Accept(s, new FieldDrop(FieldInventoryTests.Recipient, 0, 189));
        Assert.Equal("missing", s.QueryFieldGuidance()?.ObjectiveKey);
    }
}
