using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle43OutcomeTests
{
    private static readonly ActorRef Bowie = new("ally-0");
    private static readonly EntityRef Zeon = new("entity-128");
    private static readonly MapId Gate = new("map-59"), Church = new("map-56");
    private static readonly int[] Followers = [67, 70, 71, 76];

    private static GameSession Enter(bool completed = false)
    {
        var world = Battle43EntryTests.Candidate.Value.World;
        var session = Battle42OutcomeTests.AtStairs(world, completed ? [443, 542, 543] : [443, 542]);
        Accept(session, new Move(North));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-43", session.Current.Battle.Definition.Encounter);
        Assert.Contains(493, session.Current.Story.Flags);
        Assert.Equal(!completed, session.Current.Story.Flags.Contains(443));
        Assert.Equal(completed, session.Current.Story.Flags.Contains(543));
        for (int turn = 0; session.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12, "Bowie did not reach movement input");
            Stay(session);
            Complete(session, until: s => s.CanDebugWinBattle);
        }
        return session;
    }

    internal static void CheckLayout(WorkingMapLayout actual, WorkingMapLayout source, int sourceY)
    {
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 7; x++)
                Assert.Equal(source[12 + x, sourceY + y], actual[10 + x, 3 + y]);
    }

    [PrivateInputFact(Battle43EntryTests.Bundle)]
    public void ZeonsDefeatedHookAndAftermathPostTheEndingWarpBeforeSettlement()
    {
        var s = Enter();
        var from = s.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(s, Accept(s, new Move(North)));
        Stay(s);
        Complete(s, until: state => state.CanDebugWinBattle);
        var before = s.Current;
        Assert.Equal(new MapPosition(from.X, from.Y - 1), before.Battle.GetActor(Bowie).Position);
        var slots = before.Battle.Definition.Initialization!.SourceCombatants;
        Assert.Equal(new EnemyDropRow(43, 143, 8, 19), Assert.Single(before.Battle.Definition.ItemDrops!.Rows));
        var shaman = before.Battle.GetActor(slots[143]);
        Assert.Equal((byte)102, shaman.Deployment.SourceEnemy);
        Assert.Equal(new ushort[] { 225, 8, 8, 127 }, shaman.SourceLoadout!.Items);

        var win = Accept(s, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Program?.Program == "edcs-battle43" && e.Detail == nameof(RemovePendingDeath));
        Assert.Contains(win.Observations, e => e.Kind == "enemy-defeated-program-finished");
        Assert.DoesNotContain(win.Observations, e => e.Kind is "exp" or "kills" or "item-received" or "field-death-started");
        var defeated = s.Current.Story.DefeatedScene!;
        var enemy = defeated.Battle.GetActor(slots[128]);
        Assert.Equal(0, enemy.Hp);
        Assert.Equal(before.Battle.GetActor(slots[128]).Position, enemy.Position);
        Assert.DoesNotContain(enemy.Actor, defeated.Deaths.Actors);
        var field = s.Current.Exploration!;
        Assert.True(field.TryResolveEntity(Zeon, out var retained));
        Assert.True(retained.Visible);
        Assert.Equal((251, enemy.Position), (retained.Sprite, retained.Position));

        var camera = Assert.IsType<ViewWait>(s.Current.Story.Wait);
        Accept(s, new AdvanceSimulation(camera.Token, 600));
        Assert.Equal((8 * 384, 2 * 384), (s.Current.Story.LogicalView!.AX.Position, s.Current.Story.LogicalView.AY.Position));
        Present(s, PresentationCueKind.SoundFade);
        Wait(s, 40);
        int blasts = 0;
        foreach (int count in new[] { 3, 2, 2, 3, 3, 3, 3, 0 })
        {
            Sound(s, "SFX_BIG_DOOR_RUMBLE", 93, 0xBD);
            for (int i = 0; i < count; i++)
            {
                Sound(s, "SFX_BLAST_SPELL", 114, 0xCB);
                var flash = Assert.IsType<PresentationWait>(s.Current.Story.Wait).Cue;
                Assert.Equal(("white-pulses", 24), (flash.Resource, flash.DurationTicks));
                var delivered = Present(s, PresentationCueKind.FlashWhite);
                blasts++;
                var live = s.Current.Exploration!;
                Assert.Equal(blasts < 5, live.Aliases.ContainsKey(Zeon));
                Assert.Equal(blasts < 5, live.AllEntities.Single(e => e.Slot == retained.Slot).Visible);
                if (blasts is 8 or 11 or 14 or 17)
                {
                    Assert.Single(delivered.Observations, e => e.Detail == nameof(CopyMapLayout));
                    CheckLayout(live.Layout, field.Layout, 54 - (blasts - 8) / 3 * 5);
                }
                Assert.Equal(blasts < 16 ? 0 : blasts < 19 ? 3 : 5, live.Quake);
            }
        }
        Wait(s, 120);
        Fade(s, PresentationCueKind.FadeOut, FullFadeColor.White);
        Wait(s, 40);
        var tail = Fade(s, PresentationCueKind.FadeIn, FullFadeColor.White);
        var posted = new OrdinaryWarp(Gate, new(12, 11), 1, MapLoadMode.Rebuild);
        var writes = tail.Observations.Where(e => e.Detail is nameof(QueueMapWarp) or nameof(SetMapQuake) or nameof(WriteFlag));
        var instructions = writes.Select(e => s.Definition.Programs[e.Program!.Value.Program].Instructions[e.Program.Value.Instruction]);
        Assert.Equal<StoryInstruction>([new QueueMapWarp(Gate, posted.Position, posted.Facing), new SetMapQuake(0),
            .. Followers.Select(flag => new WriteFlag(flag, false))], instructions);
        Assert.True(writes.Last().Sequence < tail.Observations.First(e => e.Kind == "after-battle-join").Sequence);
        Assert.Equal([("after-battle-join", "0"), ("battle-unlock-cleared", "443"), ("battle-completed-set", "543")],
            tail.Observations.Where(e => e.Kind is "after-battle-join" or "battle-unlock-cleared" or "battle-completed-set")
                .Select(e => (e.Kind, e.Detail)));
        Assert.Equal(posted, s.Current.Story.ScriptWarp);
        Assert.Equal(0, s.Current.Exploration!.Quake);
        CheckEnding(s, before, new(Gate, posted.Position, posted.Facing), first: true);
    }

    private static SessionResult Present(GameSession s, PresentationCueKind kind)
    {
        var cue = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal(kind, cue.Cue.Kind);
        return Accept(s, new CompletePresentation(cue.Token, kind));
    }

    private static void Sound(GameSession s, string resource, int command, int timer)
    {
        var wait = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal(resource, wait.Cue.Resource);
        var audio = s.Definition.Exploration!.Visuals!.Audio;
        var music = audio[s.Current.Story.Music!.Cue];
        Assert.Equal((36, 0xCD), (music.Command, music.TimerB));
        string selected = ExplorationAudio.SelectCue(audio, command, music.TimerB);
        Assert.Equal($"{resource}_TIMER_{timer:X2}", selected);
        Assert.Equal((command, timer), (audio[selected].Command, audio[selected].TimerB));
        Assert.True(audio[selected].SampleFrames > 0);
        Present(s, PresentationCueKind.Sound);
    }

    private static void Wait(GameSession s, int ticks)
    {
        var wait = Assert.IsType<TickWait>(s.Current.Story.Wait);
        Assert.Equal(ticks, wait.Remaining);
        Accept(s, new AdvanceSimulation(wait.Token, ticks));
    }

    private static SessionResult Fade(GameSession s, PresentationCueKind kind, FullFadeColor color, bool frontier = false)
    {
        var fade = Assert.IsType<FullFadeWait>(s.Current.Story.Wait);
        Assert.Equal((kind, color), (fade.Kind, fade.Color));
        Accept(s, new AdvanceSimulation(fade.Token, 600));
        var finish = new CompletePresentation(fade.Token, kind);
        return frontier ? Send(s, finish) : Accept(s, finish);
    }

    private static void CheckEnding(GameSession s, SessionSnapshot before, FieldReturnAnchor destination, bool first)
    {
        var returned = Fade(s, PresentationCueKind.FadeOut, FullFadeColor.Black, frontier: true);
        Assert.Equal(SessionStopReason.Unsupported, returned.StopReason);
        Assert.Equal("program-opcode", returned.Failure?.Code);
        Assert.Contains("cs_615E6", returned.Failure!.Field);
        Assert.Equal(new ProgramLocation("cs-615e6", 0), returned.Snapshot.Story.Cursor);
        Assert.Single(returned.Observations, e => e.Kind == "map-transferred" && e.Detail == Gate.Value);
        Assert.Contains(returned.Observations, e => e.Program?.Program == "ms-map59-flag543-initfunction" && e.Detail == nameof(CallProgram));
        Assert.False(s.Current.CanWaitAtInput);
        Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow);
        var field = s.Current.Exploration!;
        Assert.Equal("ms-map59-flag543", field.Definition.Body.Setup!.Value);
        Assert.Equal(destination, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        CheckLayout(field.Layout, s.Definition.Exploration!.Maps[Gate].Layout, 54);
        Assert.True(field.TryResolveEntity(Zeon, out var effect));
        Assert.Equal((178, new MapPosition(63, 63)), (effect.Sprite, effect.Position));
        if (first)
        {
            Assert.Equal(11, field.Definition.Entities.Count);
            foreach (var fixedActor in field.Definition.Entities)
            {
                Assert.True(field.TryResolveEntity(fixedActor.Entity, out var actor));
                Assert.Equal((fixedActor.Position, fixedActor.Facing), (actor.Position, actor.Motion.Facing));
            }
            Assert.Equal(new MapPosition(14, 11), field.Entities[new("entity-7")].Position);
            Assert.Equal(new MapPosition(11, 10), field.Entities[new("entity-28")].Position);
            Assert.Equal(new MapPosition(11, 15), field.Entities[new("entity-132")].Position);
        }
        var expected = before.Story.Flags.Except(first ? [443, .. Followers] : Array.Empty<int>()).Append(543);
        Assert.Equal(expected.Distinct().Order(), s.Current.Story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, s.Current.Story.PartyLists.Active);
        Assert.Equal(Church, s.Current.Story.EgressMap);
        var party = field.Party;
        Assert.Equal(before.Battle.Gold, party.Gold);
        foreach (var actor in before.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(actor.SourceLoadout!.Items, party.Actors.Single(a => a.Actor == actor.Actor).SourceLoadout!.Items);
        foreach (var member in before.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(member.SourceLoadout?.Items, party.Actors.Single(a => a.Actor == member.Actor).SourceLoadout?.Items);
        Assert.Contains((ushort)67, party.Actors.Single(a => a.Actor == new ActorRef("ally-7")).SourceLoadout!.Items);
        Assert.Equal(before.Battle.ItemCustody!.OnceFlags, party.ItemCustody!.OnceFlags);
        Assert.Equal(before.Battle.ItemCustody.Deals, party.ItemCustody.Deals);
        Assert.Equal(before.Battle.ItemCustody.Depot, party.ItemCustody.Depot);
    }

    [PrivateInputFact(Battle43EntryTests.Bundle)]
    public void CompletedZeonSkipsBothProgramsAndRebuildsAtTheBattleAnchor()
    {
        var s = Enter(completed: true);
        var before = s.Current;
        var leader = before.Battle.GetActor(Bowie);
        var anchor = new FieldReturnAnchor(Gate, leader.Position!, leader.Facing);
        var win = Accept(s, new DebugWinBattle());
        Assert.DoesNotContain(win.Observations, e => e.Program?.Program is "edcs-battle43" or "abcs-battle43");
        Assert.Null(s.Current.Story.ScriptWarp);
        Assert.Equal(anchor, s.Current.Story.OutcomeReturn);
        CheckEnding(s, before, anchor, first: false);
    }

    [PrivateInputFact(Battle43EntryTests.Bundle)]
    public void UnfinishedZeonRetreatPaysEgressAndRestoresTheCurrentChurch()
    {
        var s = Enter();
        var before = s.Current;
        var spell = new SpellRef("egress", 1);
        Accept(s, new Confirm());
        Accept(s, new SelectSpell(spell));
        Accept(s, new SelectTarget(Bowie));
        Accept(s, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(s.Current.BattleRetreat);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal(before.Battle.GetActor(Bowie).Mp - 8, s.Current.Battle.GetActor(Bowie).Mp);
        Assert.False(text.Revealed);
        Accept(s, new CompleteTextReveal(text.Token));
        Assert.True(s.Current.BattleRetreat!.Revealed);
        Accept(s, new Acknowledge(text.Token));
        Complete(s);
        Assert.Equal(before.Story.Flags.Order(), s.Current.Story.Flags.Order());
        var church = s.Current.Exploration!;
        Assert.Equal((Church, new MapPosition(42, 38), 3), (church.Map, church.PlayerEntity.Position, (int)church.PlayerEntity.Motion.Facing));
        Accept(s, new Move(East));
        Complete(s);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(new MapPosition(43, 38), s.Current.Exploration!.PlayerEntity.Position);
    }
}
