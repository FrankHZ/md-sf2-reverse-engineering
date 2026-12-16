using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle43EntryTests
{
    internal const string Bundle = "SF2_PRIVATE_BATTLE43_WORLD";
    internal static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate =
        new(() => Battle42OutcomeTests.ReadWorld(Bundle));

    internal static void FinishLoad(GameSession session, bool seen)
    {
        Assert.Equal(seen, session.Current.Story.Flags.Contains(493));
        foreach (var kind in new[] { PresentationCueKind.FadeOut, PresentationCueKind.BattleLoad, PresentationCueKind.FadeIn })
        {
            var wait = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.Equal(kind, wait.Cue.Kind);
            var result = Accept(session, new CompletePresentation(wait.Token, kind));
            if (kind == PresentationCueKind.FadeIn)
            {
                Assert.Contains(result.Observations, e => e.Kind == "battle-loaded");
                Assert.Equal(!seen, result.Observations.Any(e => e.Program?.Program == "ms-empty"));
            }
        }
        Complete(session, until: s => s.CanDebugWinBattle);
    }

    internal static void ConfirmFirstMenu(GameSession session, bool completed = false)
    {
        var state = session.Current;
        var battle = state.Battle;
        Assert.Equal("battle-43", battle.Definition.Encounter);
        Assert.Equal(16, battle.Actors.Count(a => !a.IsAlly && a.Initialized));
        Assert.Equal(new[] { 0, 7, 28 }, state.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, state.Story.PartyLists.Active);
        Assert.Contains((ushort)67, battle.GetActor(new("ally-7")).SourceLoadout!.Items);
        Assert.Equal(61u, battle.Gold);
        Assert.Contains((byte)18, battle.ItemCustody!.OnceFlags);
        Assert.Equal(1, battle.ItemCustody.Deals[97]);
        Assert.Equal(new DepotStack(0, 1), Assert.Single(battle.ItemCustody.Depot));
        Assert.Equal(new MapId("map-56"), state.Story.EgressMap);
        var elis = Assert.Single(session.Definition.ScenesFor(battle.Definition)!.FieldDeath!.Neutrals!);
        Assert.Equal(new NeutralBattleSprite(204, 11, 15, 3, 543, LyingLeft: true), elis);
        Assert.Equal(completed, state.Story.Flags.Contains(elis.CompletedFlag));
        Assert.Equal(!completed, state.Story.Flags.Contains(443));
        Assert.Contains(493, state.Story.Flags);
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void SeenOpeningKeepsTheUnlockDuringOrdinaryZeonEntry()
    {
        var session = Battle42OutcomeTests.AtStairs(Candidate.Value.World, 443, 493, 542);
        var move = Accept(session, new Move(ExplorationDirection.North));
        var entry = Accept(session, new AdvanceSimulation(move.Snapshot.Story.Wait!.Token, 60));
        Assert.Contains(entry.Observations, e => e.Kind == "battle-selected" && e.Detail == "battle-43");
        Assert.DoesNotContain(entry.Observations, e => e.Program?.Program == "ms-empty");
        FinishLoad(session, seen: true);
        ConfirmFirstMenu(session);
    }

    [PrivateInputFact(Bundle)]
    public void CompletedZeonInstallsTheFieldLayoutAndReachesTheFirstMenu()
    {
        var session = Battle42OutcomeTests.AtStairs(Candidate.Value.World, 443, 542, 543);
        var move = Accept(session, new Move(ExplorationDirection.North));
        var entry = Accept(session, new AdvanceSimulation(move.Snapshot.Story.Wait!.Token, 60));
        Assert.Contains(entry.Observations, e => e.Kind == "battle-selected" && e.Detail == "battle-43");
        Assert.Equal("battle-43", session.Current.Story.EnteringBattle!.Encounter);
        Assert.DoesNotContain(443, session.Current.Story.Flags);
        Assert.Contains(543, session.Current.Story.Flags);
        FinishLoad(session, seen: false);
        Battle43OutcomeTests.CheckLayout(session.Current.Battle.Layout!,
            session.Definition.Exploration!.Maps[new("map-59")].Layout, 54);
        ConfirmFirstMenu(session, completed: true);
    }

    [Fact]
    public void ClearingBasePreservesCurrentUntilTheNextMapLoadsItsPalette()
    {
        var session = ExplorationTextWaitTests.StartFieldText("A", configure: document =>
        {
            document["world"]!["maps"]![0]!["basePalette"] = JsonNode.Parse("""{"color2":1092,"color3":546}""");
            document["start"]!["display"] = JsonNode.Parse("""
                {"period":3,"base":{"color2":1092,"color3":546},"current":{"color2":1092,"color3":546},"visibility":"base-restored"}
                """);
            document["world"]!["programs"]![0]!["instructions"] = JsonNode.Parse("""
                [{"op":"clear-base-palette"},{"op":"wait-ticks","ticks":1},
                 {"op":"transfer","map":"quay","position":{"x":1,"y":1},"facing":1,"loadMode":"rebuild"},{"op":"end"}]
                """);
        });
        Assert.IsType<TickWait>(session.Current.Story.Wait);
        var display = session.Current.Story.Display!;
        Assert.True(display.Base.Black);
        Assert.Equal(new PalettePair(1092, 546), display.Current);
        Assert.Equal(FullFadeVisibility.BaseRestored, display.Visibility);
        Complete(session);
        display = session.Current.Story.Display!;
        Assert.Equal(new PalettePair(1092, 546), display.Base);
        Assert.Equal(display.Base, display.Current);
        Assert.Equal(FullFadeVisibility.BaseRestored, display.Visibility);
    }
}
