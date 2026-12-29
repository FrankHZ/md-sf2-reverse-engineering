using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Application.Runtime.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class BattleEntry
{
    internal static ExplorationBattleRoute? First(ScenarioDefinition definition, StoryState story,
        ExplorationMapDefinition map, SessionRules rules, MapPosition? position = null) =>
        map.Battles.FirstOrDefault(route => route.MatchesPosition(position) && Selects(definition, story, route, rules));
    internal static bool Selects(ScenarioDefinition definition, StoryState story, ExplorationBattleRoute? route,
        SessionRules rules) => route is not null && route.ResetAfterBonus is null &&
        (route.UnlockedFlag is null || story.Flags.Contains(route.UnlockedFlag.Value)) &&
        (route.CompletedFlag is null || !story.Flags.Contains(route.CompletedFlag.Value) || EnterCompleted(definition, rules));

    private static bool EnterCompleted(ScenarioDefinition definition, SessionRules rules)
    {
        var policy = rules.SourceStory;
        return BattleProgressionRules.Invoke(policy.Identity, "completed-battle-admission",
            () => policy.EnterCompletedBattle(definition));
    }

    internal static SessionSnapshot Continue(ScenarioDefinition definition, SessionSnapshot current, List<SessionObservation> observations,
        SessionRules rules)
    {
        var story = current.Story;
        if (story.Continuation == ProgramContinuation.MapLoaded)
        {
            foreach (var route in current.Exploration?.Definition.Battles ?? [])
            {
                if (route.ResetAfterBonus is not null || !route.MatchesPosition(current.Exploration!.PlayerEntity.Position)) continue;
                if (route.UnlockedFlag is { } unlocked && !story.Flags.Contains(unlocked)) continue;
                if (route.CompletedFlag is { } completed && story.Flags.Contains(completed))
                {
                    bool enter = EnterCompleted(definition, rules);
                    current = ProgramRunner.Commit(current, current.Active,
                        story.Copy(null, flags: route.UnlockedFlag is { } flag ? ProgramRunner.Flags(story, flag, false) : story.Flags,
                            continuation: ProgramContinuation.MapLoaded), observations, "battle-already-completed", route.Encounter);
                    story = current.Story;
                    if (!enter) continue;
                }
                return Select(current, story, route, observations);
            }
            return current.WithStory(story.Copy(null, continuation: ProgramContinuation.FieldInput));
        }

        var selected = story.EnteringBattle ?? throw new BattleRuleException("entry-route", "entry");
        if (story.Continuation == ProgramContinuation.BattleLoadFinished)
        {
            // LoadBattle replaces the field camera. A warp from a still-scrolling field
            // can skip the before program on re-entry, leaving its destinations armed.
            var view = story.LogicalView;
            if (view is { Scrolling: true })
                view = view with { AX = new(view.AX.Position), AY = new(view.AY.Position),
                    BX = new(view.BX.Position), BY = new(view.BY.Position), HideWindows = false };
            // The field return can skip its reveal when the script cleared BASE to an
            // already black CURRENT. Once the battle loader has finished, the field
            // pair is at its base. Keep both colors and leave any other fade alone.
            var display = story.Display;
            if (selected is { LoadProgram: not null, Outcome: not null } &&
                display is { Visibility: FullFadeVisibility.Black, Base.Black: true, Current.Black: true,
                    Scene: null, Special: null, Colors: null })
                display = display with { Visibility = FullFadeVisibility.BaseRestored };
            bool skipStart = selected.IntroFlag is { } flag && story.Flags.Contains(flag);
            current = ProgramRunner.Commit(current, current.Active,
                story.Copy(skipStart ? null : selected.StartProgram,
                    flags: selected.IntroFlag is { } intro ? ProgramRunner.Flags(story, intro, true) : story.Flags,
                    continuation: ProgramContinuation.BattleStartFinished, display: display, logicalView: view,
                    clearCameraEntity: true, clearCameraTarget: true),
                observations, "battle-loaded");
            return BattleEntryProgram.Begin(definition, current, observations);
        }

        var world = current.Exploration ?? throw new BattleRuleException("entry-mode", "entry");
        if (!definition.Encounters.TryGetValue(selected.Encounter, out var encounter))
            throw new BattleRuleException("missing-encounter", "entry.encounter");
        var baseEncounter = encounter;
        uint main = world.Party.MainSeed;
        if (selected.RepeatUpgradeLevel is { } upgrade && selected.CompletedFlag is { } done && story.Flags.Contains(done))
        {
            var leader = encounter.Deployments.Single(row => row.Initialization?.AllyPartyMember == 0);
            var carried = world.Party.Actors.FirstOrDefault(row => row.Actor == leader.Actor);
            int quotient = RepeatEnemySelection.Quotient(carried?.Progress?.Level ?? leader.Definition.Level,
                carried?.Progress?.ClassId ?? leader.Definition.Growth?.ClassId ?? 0, upgrade);
            if (quotient > 0)
            {
                var ids = new List<byte>();
                foreach (var row in encounter.Deployments.Where(row => row.Faction == BattleFaction.Enemy))
                {
                    if (row.SourceEnemy is not { } original || row.Replacements is null)
                        throw new BattleRuleException("repeat-enemy-upgrade", "encounter.placements", true);
                    ids.Add(RepeatEnemySelection.Select(original, row.Definition.Mover, quotient, ref main));
                }
                encounter = RepeatEnemySelection.Bind(encounter, ids);
            }
        }
        if (world.Party.NewBattle is not null && story.Flags.Contains(88))
            throw new BattleRuleException("suspended-battle-entry", "entry.flags", true);
        MapPartyLists? partyLists = story.PartyLists;
        ActorRef[]? active = null;
        if (world.Party.NewBattle is not null && definition.Exploration!.PartyFlags is { } membership)
        {
            partyLists = MapPartyMembership.Rebuild(story.Flags, membership);
            if (encounter.Initialization?.AllyFormation is { Count: > 0 } formation && partyLists.Active.Count > formation.Count)
            {
                // InitializeAllAlliesBattlePositions removes excess active flags before the round.
                // Dead members count towards the limit even though they consume no position.
                var excess = partyLists.Active.Skip(formation.Count).Select(member => membership.ActiveStart + member).ToHashSet();
                story = story.Copy(story.Cursor, flags: story.Flags.Where(flag => !excess.Contains(flag)));
                partyLists = MapPartyMembership.Rebuild(story.Flags, membership);
            }
            var members = encounter.Deployments.Where(row => row.Faction == BattleFaction.Ally).ToDictionary(
                row => row.Initialization?.AllyPartyMember ?? throw new BattleRuleException("party-member-binding", "entry.party", true), row => row.Actor);
            active = partyLists.Active.Select(member => members.TryGetValue(member, out var actor) ? actor :
                throw new BattleRuleException("party-member-definition", "entry.party", true)).ToArray();
        }
        bool bonus = selected.ResetAfterBonus is not null;
        bool retainEnemy = encounter.Encounter == "battle-32" && story.Flags.Contains(23);
        var enemyCarry = world.Party.RetainedEnemy143;
        if (retainEnemy)
            encounter = (enemyCarry ?? throw new BattleRuleException("retained-enemy-missing", "entry.party")).Bind(encounter);
        var actors = world.Party.Actors;
        if (definition.EncounterStarts.TryGetValue(selected.Encounter, out var defaults))
        {
            var carried = world.Party.Actors.ToDictionary(input => input.Actor);
            if (bonus) BonusBattleEntry.RequireParty(definition, world.Party, encounter);
            var starts = defaults.Actors.ToDictionary(input => input.Actor);
            actors = encounter.Deployments.Select(deployment =>
            {
                if (retainEnemy && deployment.ProcessingOrder == 143) return enemyCarry!.Start();
                if (deployment.Faction == BattleFaction.Ally && carried.TryGetValue(deployment.Actor, out var input))
                    return input with { PositionOverride = null };
                var start = starts[deployment.Actor];
                return ReferenceEquals(encounter, baseEncounter) || deployment.Faction != BattleFaction.Enemy ? start :
                    start with { Hp = deployment.Definition.MaxHp, Mp = deployment.Definition.MaxMp };
            }).ToArray();
        }
        var input = new BattleStartInput(selected.Encounter, actors, main,
            world.Party.ThinkingSeed, world.Party.Gold,
            world.Party.NewBattle is { } policy ? policy with { SkipIntro = false, BeforeBattleRouted = true,
                RefreshCarriedParty = bonus, AlreadyRefreshedAllies = !bonus && policy.AlreadyRefreshedAllies,
                RosterOnly = !bonus && policy.RosterOnly } : null, active, world.Party.ItemCustody,
            storyFlags: story.Flags,
            deathCredit: world.Party.DeathCredit ?? (encounter.Poison ? new BattleDeathCredit(null) : null), retainedEnemy143: enemyCarry);
        // Validate and compute the whole initialization before publishing its flags or actor state.
        var battle = BattleTurnFlow.Start(encounter, input);
        var flags = input.NewBattle is null ? story.Flags : story.Flags.Where(flag => flag is < 90 or > 105).ToArray();
        battle = BattleMapLayout.Install(battle, BattleMapLayout.Select(definition, encounter), flags);
        if (bonus)
            return ProgramRunner.Commit(current, new ActiveBattle(battle, null),
                story.Copy(selected.LoadProgram, flags: flags, partyLists: partyLists,
                    continuation: ProgramContinuation.BattleLoadFinished), observations, "battle-initialized");
        // Capture after the before-program's entity work, at the validated mode switch.
        // Source population returns through InitExploration's established speed reset.
        var retained = world.Party.Actors.Where(actor => !encounter.Deployments.Any(row => row.Actor == actor.Actor)).ToArray();
        var player = new FieldPlayerBinding(world.Player,
            world.Population is null ? world.PlayerEntity.Motion.XSpeed : (ushort)32,
            retained.Length == 0 ? null : Array.AsReadOnly(retained), RetainedEnemySlot.Capture(battle, enemyCarry),
            input.NewBattle?.EnemyTargeting ?? EnemyTargeting.Normal);
        return ProgramRunner.Commit(current, new ActiveBattle(battle, null),
            story.Copy(selected.LoadProgram, flags: flags, partyLists: partyLists, continuation: ProgramContinuation.BattleLoadFinished,
                fieldPlayer: player, fairyWoods: selected.Encounter == FairyWoodsTrial.Encounter ? story.FairyWoods.Start() : null),
            observations, "battle-initialized");
    }

    internal static SessionSnapshot Select(SessionSnapshot current, StoryState story, ExplorationBattleRoute route,
        List<SessionObservation> observations)
    {
        if (route.Unavailable) throw new BattleRuleException("battle-entry-unavailable", route.Encounter, true);
        if (route.CompletedFlag is { } completed && story.Flags.Contains(completed) && route.UnlockedFlag is { } unlocked)
            story = story.Copy(story.Cursor, flags: ProgramRunner.Flags(story, unlocked, false));
        var field = current.Exploration!;
        if (field.Party.NewBattle is not null && story.Flags.Contains(88))
            throw new BattleRuleException("suspended-battle-entry", "entry.flags", true);
        bool introSeen = route.IntroFlag is { } intro && story.Flags.Contains(intro);
        var active = field.TravelMode == FieldTravelMode.Raft
            ? new ActiveExploration(field.WithTravelMode(FieldTravelMode.Walking)) : current.Active;
        current = DialogueSegmentSkip.Stop(current, observations, "battle-admission");
        return ProgramRunner.Commit(current, active,
            story.Copy(introSeen ? null : route.BeforeProgram, continuation: ProgramContinuation.BeforeBattleFinished,
                flags: field.Party.NewBattle is null ? story.Flags : ProgramRunner.Flags(story, 399, true),
                enteringBattle: route, clearSegmentSkip: true), observations, "battle-selected", route.Encounter);
    }
}
