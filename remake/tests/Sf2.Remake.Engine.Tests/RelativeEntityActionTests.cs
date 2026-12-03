using System.Text.Json.Nodes;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class RelativeEntityActionTests
{
    [Fact]
    public void ScriptCanLeaveTheFieldAndResumeWhilePlayerStepsRespectTheEdge()
    {
        var session = Start("harbor-arrival", document =>
        {
            document["start"]!["position"]!["y"] = 0;
            document["start"]!["program"] = JsonNode.Parse("""{"program":"invitation","instruction":0}""");
            document["world"]!["programs"]![0]!["instructions"] = JsonNode.Parse("""
                [{"op":"motion","entity":"ferryman","wait":true,"installation":"SlotTimer",
                  "actions":[{"op":"move","x":0,"y":-2},{"op":"face","facing":0},{"op":"idle"}]},
                 {"op":"set-flag","flag":900,"value":true},{"op":"end"}]
                """);
        });
        ExplorationEntity Ferryman() => session.Current.Exploration!.Entities[new("ferryman")];
        Complete(session, until: _ => Ferryman().WaitingForMotion);
        Assert.Equal(384, Ferryman().Motion.Y);
        Assert.Equal(-384, Ferryman().Motion.YDestination);
        Assert.False(session.Current.CanWaitAtInput);
        Assert.DoesNotContain(900, session.Current.Story.Flags);
        Complete(session);
        Assert.Equal(-384, Ferryman().Motion.Y);
        Assert.False(Ferryman().Motion.IsMoving);
        Assert.Equal(0, Ferryman().Motion.Facing);
        Assert.Contains(900, session.Current.Story.Flags);

        var edge = new MapPosition(1, 0);
        var blocked = Accept(session, new Move(ExplorationDirection.North));
        Assert.Contains(blocked.Observations, row => row.Kind == "movement-blocked");
        Assert.Equal(edge, session.Current.Exploration!.PlayerEntity.Position);
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session);
        Assert.Equal(new MapPosition(1, 1), session.Current.Exploration!.PlayerEntity.Position);
    }
}
