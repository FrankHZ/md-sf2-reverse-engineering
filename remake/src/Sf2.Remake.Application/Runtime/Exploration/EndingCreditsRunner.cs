using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

public enum EndingCreditsPhase { AwaitMount, EntryFade, LeadIn, PortraitIn, PortraitOut, WaitStaff,
    TailHold, ExitFade, BlackHold, AwaitRemoval }
public sealed record CreditsMember(int Member, byte ClassId, int Portrait);

public sealed record EndingCreditsWait(WaitToken Token, int Period) : ProgramWait(Token)
{
    public EndingCreditsPhase Phase { get; init; } = EndingCreditsPhase.AwaitMount;
    public int Age { get; init; }
    public int StaffCursor { get; init; }
    public ushort ForegroundV { get; init; }
    public short BackgroundH { get; init; }
    public short BackgroundV { get; init; }
    public IReadOnlyList<CreditsLine?> Rows { get; init; } = Array.AsReadOnly(new CreditsLine?[16]);
    public IReadOnlyList<CreditsMember> Members { get; init; } = [];
    public int MemberIndex { get; init; } = -1;
    public CreditsMember? Portrait => MemberIndex < 0 ? null : Members[MemberIndex];
    public bool Running => Phase is not (EndingCreditsPhase.AwaitMount or EndingCreditsPhase.AwaitRemoval);
    public int PortraitOffset => Phase switch
    {
        EndingCreditsPhase.PortraitIn => -7 + Math.Min(7, Age / Period),
        EndingCreditsPhase.PortraitOut => -Math.Min(7, Age / Period),
        EndingCreditsPhase.WaitStaff => -Math.Min(7, (44 + Age) / Period),
        _ => -7,
    };
    public int DisplayOffset => Phase switch
    {
        EndingCreditsPhase.AwaitMount or EndingCreditsPhase.BlackHold or EndingCreditsPhase.AwaitRemoval => -7,
        EndingCreditsPhase.EntryFade => -7 + Math.Min(7, Age / Period),
        EndingCreditsPhase.ExitFade => -Math.Min(7, Age / Period),
        _ => 0,
    };
}

internal static class EndingCreditsRunner
{
    internal static StoryState Begin(StoryState story, WaitToken token)
    {
        if (story.Display is not { Period: > 0, Visibility: FullFadeVisibility.Black } display)
            throw new BattleRuleException("credits-entry-display", "story.display", true);
        return story.Copy(story.Cursor, new EndingCreditsWait(token, display.Period),
            portraitWindow: new ClosedPortraitWindow());
    }

    private static EndingCreditsWait Planes(EndingCreditsWait wait, EndingCreditsDefinition credits, long tick)
    {
        if ((tick & 1) != 0) return wait;
        wait = wait with { BackgroundH = unchecked((short)(wait.BackgroundH - 1)) };
        if (wait.StaffCursor == credits.Staff.Count) return wait;
        int v = wait.ForegroundV;
        if ((v & 15) == 0)
        {
            var rows = wait.Rows.ToArray();
            rows[(((v >> 3) + 28) & 31) / 2] = credits.Staff[wait.StaffCursor];
            wait = wait with { Rows = Array.AsReadOnly(rows), StaffCursor = wait.StaffCursor + 1 };
        }
        return wait with { ForegroundV = unchecked((ushort)(v + 1)) };
    }

    private static IReadOnlyList<CreditsMember> Resolve(ScenarioDefinition definition, BattleStartInput party,
        MapPartyLists lists, EndingCreditsDefinition credits)
    {
        if (lists.Joined.Count == 0) throw new BattleRuleException("credits-empty-force", "story.party", true);
        // Prefer the current encounter's initial class. Other encounters supply bindings for reserves.
        var carried = party.Actors.ToLookup(a => a.Actor);
        var bindings = definition.Encounters[party.Encounter].Deployments.Concat(
            definition.Encounters.Values.SelectMany(e => e.Deployments))
            .Where(d => d.Faction == BattleFaction.Ally && d.Initialization?.AllyPartyMember != null && carried.Contains(d.Actor))
            .DistinctBy(d => (d.Initialization!.AllyPartyMember, d.Actor)).ToLookup(d => d.Initialization!.AllyPartyMember!.Value);
        List<CreditsMember> roster = [];
        foreach (int member in lists.Joined)
        {
            var rows = bindings[member].ToArray();
            if (rows.Length != 1 || carried[rows[0].Actor].ToArray() is not [var actor])
                throw new BattleRuleException("credits-member-identity", $"party.member[{member}]", true);
            byte classId = actor.Progress?.ClassId ?? rows[0].Definition.Growth?.ClassId
                ?? throw new BattleRuleException("credits-member-class", $"party.member[{member}]", true);
            roster.Add(new(member, classId, credits.ClassPortraits.GetValueOrDefault(classId, credits.MemberPortraits[member])));
        }
        return roster.AsReadOnly();
    }

    private static EndingCreditsWait Load(EndingCreditsWait wait, ref SessionSnapshot current, List<SessionObservation> observations)
    {
        var world = current.Exploration!;
        var party = world.Party;
        var x = BattleRandom.NextMain(party.MainSeed, 64);
        var y = BattleRandom.NextMain(x.After, 96);
        foreach (var draw in new[] { x, y })
        {
            world = world.WithParty(party.WithSeeds(draw.After, party.ThinkingSeed));
            current = ProgramRunner.Commit(current, new ActiveExploration(world), current.Story, observations, "credits-portrait-rng");
            observations[^1] = observations[^1] with { Before = draw.Before, After = draw.After,
                RandomRange = draw.Range, RandomValue = draw.Value };
        }
        return wait with { MemberIndex = wait.MemberIndex + 1, BackgroundH = (short)(128 + x.Value),
            BackgroundV = (short)-(32 + y.Value), Phase = EndingCreditsPhase.PortraitIn, Age = 0 };
    }

    internal static SessionSnapshot Tick(ScenarioDefinition definition, SessionSnapshot current, EndingCreditsWait wait,
        List<SessionObservation> observations)
    {
        current = ExplorationDispatcher.Service(definition, current, observations, "ending-credits-service", entityEnabled: false);
        var credits = definition.Exploration!.Visuals!.EndingCredits!;
        if (wait.Phase != EndingCreditsPhase.EntryFade)
            wait = Planes(wait, credits, current.Story.SimulationTick);
        wait = wait with { Age = wait.Age + 1 };
        int fadeDuration = 8 * wait.Period + 1;
        switch (wait.Phase)
        {
            case EndingCreditsPhase.EntryFade when wait.Age == fadeDuration:
                wait = wait with { Phase = EndingCreditsPhase.LeadIn, Age = 0 };
                break;
            case EndingCreditsPhase.LeadIn when wait.Age == 120:
                var lists = MapPartyMembership.Rebuild(current.Story.Flags, definition.Exploration.PartyFlags!);
                try { wait = wait with { Members = Resolve(definition, current.Exploration!.Party, lists, credits) }; }
                catch (BattleRuleException error) { throw new MapTransfer.FadeServiceFailure(current, error); }
                current = current.WithStory(current.Story.Copy(current.Story.Cursor, wait, partyLists: lists));
                wait = Load(wait, ref current, observations);
                break;
            case EndingCreditsPhase.PortraitIn when wait.Age == 180:
                wait = wait with { Phase = EndingCreditsPhase.PortraitOut, Age = 0 };
                break;
            case EndingCreditsPhase.PortraitOut when wait.Age == 44:
                wait = wait.MemberIndex + 1 < wait.Members.Count ? Load(wait, ref current, observations)
                    : wait with { Phase = EndingCreditsPhase.WaitStaff, Age = 0 };
                break;
            case EndingCreditsPhase.TailHold when wait.Age == 180:
                wait = wait with { Phase = EndingCreditsPhase.ExitFade, Age = 0 };
                break;
            case EndingCreditsPhase.ExitFade when wait.Age == fadeDuration:
                wait = wait with { Phase = EndingCreditsPhase.BlackHold, Age = 0 };
                break;
            case EndingCreditsPhase.BlackHold when wait.Age == 120:
                wait = wait with { Phase = EndingCreditsPhase.AwaitRemoval, Token = new(current.ObservationSequence + 1), Age = 0 };
                break;
        }
        if (wait.Phase == EndingCreditsPhase.WaitStaff && wait.StaffCursor == credits.Staff.Count)
            wait = wait with { Phase = EndingCreditsPhase.TailHold, Age = 0 };
        return ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor, wait),
            observations, "ending-credits-progress");
    }
}
