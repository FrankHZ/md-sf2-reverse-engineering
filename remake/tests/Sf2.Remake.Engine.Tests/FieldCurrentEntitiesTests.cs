using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class FieldCurrentEntitiesTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TalkUsesThePhysicalSlotListAfterResetOrScriptReplacement(bool resetList)
    {
        var npc = new EntityRef("ferryman");
        var session = Start("harbor-arrival", document =>
        {
            document["start"]!["flags"]!.AsArray().Add(77);
            document["world"]!["maps"]![0]!["onLoad"] = JsonNode.Parse("""{"program":"install","instruction":0}""");
            var setup = JsonNode.Parse("""
                {"id":"install","instructions":[
                    {"op":"follow","entity":"ferryman","leader":"traveler","x":24,"y":0},
                    {"op":"present","kind":"CameraWait","resource":null,"entity":null,"position":null}
                ]}
                """)!;
            var steps = setup["instructions"]!.AsArray();
            steps.Add(JsonNode.Parse(resetList ? """{"op":"clear-current-entities"}""" :
                """{"op":"motion","entity":"ferryman","actions":[{"op":"idle"}],"wait":false}"""));
            steps.Add(JsonNode.Parse("""{"op":"end"}"""));
            document["world"]!["programs"]!.AsArray().Add(setup);
        });

        var before = session.Current.Exploration!;
        var listed = before.Entities[npc];
        Assert.Contains(listed.Slot, before.CurrentEntities);
        Assert.Equal(before.PlayerEntity.Slot, listed.Follower!.LeaderSlot);
        var wait = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(wait.Token, wait.Cue.Kind));
        Assert.True(session.Current.CanWaitAtInput);
        var after = session.Current.Exploration!;
        Assert.Equal(before.Aliases, after.Aliases);
        Assert.Same(before.Layout, after.Layout);
        Assert.Same(before.Party, after.Party);
        Assert.Contains(77, session.Current.Story.Flags);
        if (resetList)
        {
            Assert.Empty(after.CurrentEntities);
            Assert.Equal(before.AllEntities, after.AllEntities);
            Assert.Equal(npc, session.QueryExplorationInteraction());
            Accept(session, new Interact(npc));
            Assert.IsType<DialogueWait>(session.Current.Story.Wait);
        }
        else
        {
            Assert.Contains(listed.Slot, after.CurrentEntities);
            Assert.Null(after.Entities[npc].Follower);
            Assert.True(after.Entities[npc].IsScriptIdle);
            Assert.Null(session.QueryExplorationInteraction());
            Assert.Equal("interaction-range-or-facing", Send(session, new Interact(npc)).Failure?.Code);
        }
    }
}
