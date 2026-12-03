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

public sealed class Battle35OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE35_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0");
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var admitted = (ExplorationReadAccepted)read;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), admitted.Definition);
        Assert.Null(catalog.Error);
        return admitted;
    });

    private static GameSession Enter(int refuge)
    {
        // Post-crash, living Bowie/Peter active, Zynk following, Battle35 intro seen.
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 399, 436, 440, 442, 443,
            484, 485, 532, 533, 534, 830, 833, 836, 999];
        var session = StartAt(Candidate.Value, 76, new(62, 17), flags, facing: 2, egress: refuge);
        Accept(session, new Move(ExplorationDirection.West));
        Complete(session, until: state => state.CanDebugWinBattle);
        Assert.Equal("battle-35", session.Current.Battle.Definition.Encounter);
        Assert.Contains(435, session.Current.Story.Flags);
        Assert.DoesNotContain(535, session.Current.Story.Flags);
        Assert.Equal(new MapId($"map-{refuge}"), session.Current.Story.EgressMap);
        // If Peter acts first, finish his ordinary turn without moving him.
        for (int turn = 0; session.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12);
            Stay(session);
            Complete(session, until: state => state.CanDebugWinBattle);
        }
        return session;
    }

    [PrivateInputFact(Bundle)]
    public void VictoryReturnsToTheMovedFirstActiveMemberAndTheCompletedZoneAllowsWalking()
    {
        var session = Enter(45);
        var start = session.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.West)));
        Stay(session);
        Complete(session, until: state => state.CanDebugWinBattle);
        var entry = session.Current;
        var members = MapPartyMembership.Rebuild(entry.Story.Flags, session.Definition.Exploration!.PartyFlags!);
        var first = Assert.Single(entry.Battle.Actors, a => a.Deployment.Initialization?.AllyPartyMember == members.Active.First());
        Assert.Equal(Bowie, first.Actor);
        Assert.Equal(new MapPosition(start.X - 1, start.Y), first.Position);
        var anchor = new FieldReturnAnchor(new("map-76"), new(first.Position!.X + 16, first.Position.Y + 12), first.Facing);
        var carried = entry.Battle.Actors.Where(a => a.IsAlly).ToDictionary(a => a.Actor, a => a.SourceLoadout!.Items);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "outcome-program-started" && e.Detail == "Victory");
        Complete(session);
        var field = session.Current.Exploration!;
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Assert.Equal(entry.Story.EgressMap, session.Current.Story.EgressMap);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.DoesNotContain(435, session.Current.Story.Flags);
        Assert.Contains(535, session.Current.Story.Flags);
        Assert.Contains(485, session.Current.Story.Flags);
        Assert.Contains(76, session.Current.Story.Flags);
        var returned = MapPartyMembership.Rebuild(session.Current.Story.Flags, session.Definition.Exploration.PartyFlags!);
        Assert.Equal(members.Active, returned.Active);
        Assert.Equal(members.Joined, returned.Joined);
        Assert.DoesNotContain(26, returned.Joined);
        foreach (var (actor, items) in carried)
            Assert.Equal(items, field.Party.Actors.Single(a => a.Actor == actor).SourceLoadout!.Items);
        Assert.Equal(entry.Battle.ItemCustody!.OnceFlags, field.Party.ItemCustody!.OnceFlags);
        Assert.Equal(entry.Battle.ItemCustody.Deals, field.Party.ItemCustody.Deals);
        Assert.Equal(entry.Battle.ItemCustody.Depot, field.Party.ItemCustody.Depot);
        // East walks back onto the marked zone in the formation's column.
        Accept(session, new Move(ExplorationDirection.East));
        Complete(session);
        Assert.Equal(anchor.Map, session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(anchor.Position.X + 1, anchor.Position.Y), session.Current.Exploration.PlayerEntity.Position);
        Assert.DoesNotContain(435, session.Current.Story.Flags);
        Assert.Null(session.Current.Story.EnteringBattle);
    }

    [PrivateInputFact(Bundle)]
    public void HeatAxeBelongsToTheEnemyFiveDropRow()
    {
        var battle = Enter(45).Current.Battle;
        var drops = Assert.IsType<EnemyItemDropDefinition>(battle.Definition.ItemDrops);
        Assert.Equal((byte)133, drops.EnemySlots[new("enemy-5")]);
        Assert.Equal(new EnemyDropRow(35, 133, 40, 13), Assert.Single(drops.Rows));
    }

    [PrivateInputFact(Bundle)]
    public void PaidEgressReturnsToTheRecordedDojo() => Retreat(45, new(12, 25));

    [PrivateInputFact(Bundle)]
    public void PaidEgressReturnsToTheRecordedMounChurch() => Retreat(31, new(20, 8));

    private static void Retreat(int refuge, MapPosition position)
    {
        var session = Enter(refuge);
        var leader = session.Current.Battle.GetActor(Bowie);
        var spell = new SpellRef("egress", 1);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(spell));
        Accept(session, new SelectTarget(Bowie));
        Accept(session, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
        Assert.Equal(BattleRetreatPhase.Text, text.Phase);
        Assert.Equal(Bowie, text.Actor);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal(leader.Mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
        Accept(session, new CompleteTextReveal(text.Token));
        Accept(session, new Acknowledge(text.Token));
        Complete(session);
        var field = session.Current.Exploration!;
        var map = new MapId($"map-{refuge}");
        Assert.Equal(new FieldReturnAnchor(map, position, 1), new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Assert.Equal(map, session.Current.Story.EgressMap);
        Assert.DoesNotContain(535, session.Current.Story.Flags);
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session);
        Assert.Equal(map, session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(position.X, position.Y + 1), session.Current.Exploration.PlayerEntity.Position);
    }
}
