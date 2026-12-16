using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class FieldProgramModTests
{
    [Fact]
    public void OnlyTheSelectedLedgerDelaysTheFlagBeforeReturningToAcceptance()
    {
        var root = Directory.CreateTempSubdirectory("harbor-");
        string path = PathFor("harbor-arrival");
        string file = Path.Combine(root.FullName, "harbor-pause-1.json");
        var pause = new FieldModRelease("harbor-pause", 1);
        try
        {
            File.WriteAllText(file, Script(8));
            Play(new(path), 0);
            if (!OperatingSystem.IsWindows())
            {
                var rejected = AuthoredScenarioPackageReader.HarborArrival(path, root.FullName, pause).Read();
                Assert.Equal("mod-platform", Assert.IsType<ScenarioReadRejected>(rejected).Failure.Code);
                return;
            }
            Play(AuthoredScenarioPackageReader.HarborArrival(path, root.FullName, pause), 8);
            Play(AuthoredScenarioPackageReader.HarborArrival(path, root.FullName), 0);
            File.WriteAllText(file, Script(3));
            Play(AuthoredScenarioPackageReader.HarborArrival(path, root.FullName, pause), 3);
        }
        finally
        {
            File.Delete(file);
            root.Delete();
        }
    }

    private static string Script(int ticks) => $$"""
        {
          "format":1, "id":"harbor-pause", "version":1, "base":"harbor-arrival-v1",
          "requires":[], "capabilities":["field-program-v1"],
          "replacePrograms":[{"id":"ledger","instructions":[
            {"op":"wait-ticks","ticks":{{ticks}}},
            {"op":"set-flag","flag":12,"value":true},
            {"op":"return"}
          ]}],
          "addPrograms":[], "addMaps":[]
        }
        """;

    private static void Play(AuthoredScenarioPackageReader reader, int delay)
    {
        var session = Assert.IsType<SessionStarted>(GameSession.Start(reader)).Session;
        void Answer(bool yes)
        {
            Accept(session, new Interact(new("ferryman")));
            Accept(session, new Acknowledge(Assert.IsType<DialogueWait>(session.Current.Story.Wait).Token));
            Accept(session, new ChooseDialogue(Assert.IsType<ChoiceWait>(session.Current.Story.Wait).Token, yes));
        }

        Answer(false);
        Assert.Equal(SessionStopReason.PlayerInput, session.Current.StopReason);
        Assert.Empty(session.Current.Story.Flags);
        Assert.Equal("quay", session.Current.Exploration!.Map.Value);

        Answer(true);
        Assert.IsType<EntityWait>(session.Current.Story.Wait);
        for (int i = 0; i < 12 && session.Current.Story.Wait is EntityWait motion; i++)
            Accept(session, new AdvanceSimulation(motion.Token));

        for (int left = delay; left > 0; left--)
        {
            Assert.Equal("ledger", session.Current.Story.Cursor!.Value.Program);
            Assert.DoesNotContain(12, session.Current.Story.Flags);
            Assert.DoesNotContain(13, session.Current.Story.Flags);
            Tick(left);
        }
        for (int left = 2; left > 0; left--)
        {
            Assert.Equal("acceptance", session.Current.Story.Cursor!.Value.Program);
            Assert.Contains(12, session.Current.Story.Flags);
            Assert.DoesNotContain(13, session.Current.Story.Flags);
            Tick(left);
        }
        Assert.Contains(13, session.Current.Story.Flags);
        Assert.Equal("yard-map", session.Current.Exploration!.Map.Value);
        Assert.Contains(14, session.Current.Story.Flags);

        void Tick(int remaining)
        {
            Assert.Equal("quay", session.Current.Exploration!.Map.Value);
            var wait = Assert.IsType<TickWait>(session.Current.Story.Wait);
            Assert.Equal(remaining, wait.Remaining);
            Accept(session, new AdvanceSimulation(wait.Token));
        }
    }
}
