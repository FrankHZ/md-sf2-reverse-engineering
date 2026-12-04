using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class ExplorationProgramLinker
{
    internal static void Link(ExplorationDefinition definition)
    {
        if (definition.Visuals?.EndingCredits is { } credits)
            Require(definition.PartyFlags?.MemberCount == credits.MemberPortraits.Count,
                "credits-member-count", "endingCredits.memberPortraits");
        void Target(ProgramLocation? location)
        {
            if (location is not { } target) return;
            Require(definition.Programs.TryGetValue(target.Program, out var program) && target.Instruction >= 0 &&
                target.Instruction < program.Instructions.Count, "unresolved-program-target", "program.target");
        }
        foreach (var map in definition.Maps.Values.SelectMany(map => new[] { map }.Concat(map.Setups.Values.Select(setup =>
            new ExplorationMapDefinition(map.Map, map.Layout, map.Traversal, setup.Entities, setup.Events, setup.OnLoad,
                inputProgram: setup.InputProgram, population: setup.Population, search: setup.Search)))))
        {
            if (definition.Visuals is { } visuals)
            {
                Require(visuals.Maps.TryGetValue(map.Map, out var visual), "missing-map-visual", "presentation.maps");
                Require(map.Layout.Words.All(word => (word & 0x3FF) < visual!.Blocks.Count), "map-block-binding", "presentation.blocks");
                Require(map.Search is not { Chests.Count: > 0 } search ||
                    new[] { search.ClosedChest, search.OpenChest }.All(word => (word & 0x3FF) < visual!.Blocks.Count),
                    "search-chest-block-binding", "presentation.blocks");
                var sprites = map.Population is { } population
                    ? map.Entities.Where(entity => entity.Sprite >= population.AllyCount).Select(entity => entity.Sprite)
                        .Concat(population.Followers.Where(follower => follower.Character >= population.AllyCount).Select(follower => (int?)follower.Sprite))
                        .Concat((population.AllySprites ?? []).SelectMany(sprite => sprite.ReferencedSprites())).Append(population.PlayerSprite)
                    : map.Entities.Select(entity => entity.Sprite);
                Require(sprites.All(sprite => sprite is null || visuals.Sprites.ContainsKey(sprite.Value)), "missing-sprite-visual", "presentation.sprites");
            }
            Target(map.OnLoad); Target(map.InputProgram);
            foreach (var description in map.Search?.Descriptions ?? []) Target(description.Program);
            foreach (var route in map.Battles)
            {
                Target(route.BeforeProgram); Target(route.StartProgram); Target(route.LoadProgram);
                if (route.ResetAfterBonus is { } bonus)
                {
                    Target(bonus.After); Target(bonus.Defeated); Target(bonus.Defeat);
                    Require(route.BeforeProgram == new ProgramLocation("ms-empty", 0) && route.StartProgram == route.BeforeProgram &&
                        bonus.Defeated == route.BeforeProgram && bonus.After == new ProgramLocation("abcs-battle00", 0) &&
                        bonus.Defeat == new ProgramLocation("source-ordinary-defeat", 0) &&
                        route.LoadProgram == new ProgramLocation("source-battle-load", 0), "bonus-hooks", "map.battle");
                }
                if (route.Outcome is not { } outcome) continue;
                Target(outcome.AfterProgram); Target(outcome.DefeatedProgram); Target(outcome.DefeatProgram); Target(outcome.ReturnProgram);
                Require(definition.Maps.ContainsKey(outcome.EgressMap), "missing-map", "map.battle.outcome.egress");
                if (outcome.CompletedDefeatMap is { } handoff)
                    Require(definition.Maps.ContainsKey(handoff) && route.UnlockedFlag is not null && route.CompletedFlag is not null,
                        "completed-defeat-route", "map.battle.outcome.completedDefeatMap");
            }
            foreach (var entry in map.Events)
            {
                Target(entry.Program);
                if (entry.DestinationMap is { } destination) Require(definition.Maps.ContainsKey(destination), "missing-map", "event.map");
                if (entry.Entity is { } entity)
                    Require(map.Entities.Any(row => row.Entity == entity) || (map.Population is not null &&
                        entity.Value.StartsWith("entity-", StringComparison.Ordinal) && int.TryParse(entity.Value.AsSpan(7), out int identity) &&
                        identity is >= 0 and < 32 or >= 128 and < 160), "missing-entity", "event.entity");
            }
        }
        foreach (var program in definition.Programs.Values)
        {
            // A bounded caller may stop at a real call into an unsupported entry. It cannot
            // fall through. Admitting the target later also requires supplying the caller tail.
            var last = program.Instructions[^1];
            bool stopsInCallee = last is CallProgram callAtBoundary &&
                definition.Programs.TryGetValue(callAtBoundary.Target.Program, out var targetProgram) &&
                callAtBoundary.Target.Instruction == 0 && targetProgram.Instructions[0] is UnsupportedInstruction;
            Require(last is RequestBonusBattle or EndProgram or EndScene or ReturnProgram or JumpProgram or UnsupportedInstruction || stopsInCallee,
                "unresolved-program-fallthrough", "program.instructions");
            foreach (var instruction in program.Instructions)
                switch (instruction)
                {
                    case EndingInstruction or RequestBonusBattle:
                        Require(definition.Visuals?.EndingWitch is not null, "missing-ending-witch", "presentation.endingWitch");
                        break;
                    case PlayEndingCredits:
                        Require(definition.Visuals?.EndingCredits is not null, "missing-ending-credits", "presentation.endingCredits");
                        break;
                    case PlayEndingKiss:
                        Require(definition.Visuals?.EndingKiss is not null, "missing-kiss-picture", "presentation.endingKiss");
                        break;
                    case JumpProgram jump: Target(jump.Target); break;
                    case BranchHasItem branch: Target(branch.Target); break;
                    case BranchPackSpace branch: Target(branch.Target); break;
                    case TryAddPartyItem add: Target(add.FullTarget); break;
                    case BranchRemovedPartyMember branch: Target(branch.Target); break;
                    case BranchAlive branch: Target(branch.Target); break;
                    case BranchFlag branch: Target(branch.Target); break;
                    case BranchInteractionFacing branch: Target(branch.Target); break;
                    case BranchPhysicalFacing branch: Target(branch.Target); break;
                    case ChooseYesNo choice: Target(choice.NoTarget); break;
                    case BranchEntityCoordinates branch: Target(branch.Target); break;
                    case CallProgram call: Target(call.Target); break;
                    case SourceRandomBattle random: Target(random.OnRequest); break;
                    case SetEgressMap egress: Require(definition.Maps.ContainsKey(egress.Map), "missing-map", "program.egressMap"); break;
                    case RandomTextCursor random:
                        Require(random.First + random.Count <= 65535 && Enumerable.Range(random.First, random.Count).All(definition.Texts.ContainsKey),
                            "missing-dialogue-text", "program.text"); break;
                    case TransferToMap transfer: Require(definition.Maps.ContainsKey(transfer.Map), "missing-map", "program.map"); break;
                    case QueueMapWarp warp: Require(definition.Maps.ContainsKey(warp.Map), "missing-map", "program.map"); break;
                    case ParkRaft park:
                        Require(definition.Maps.ContainsKey(park.Berth.Map) && (definition.Visuals is null || definition.Visuals.Sprites.ContainsKey(61)),
                            "raft-berth-binding", "program.raft"); break;
                    case LoadSceneMap load: Require(definition.Maps.ContainsKey(load.Map), "missing-map", "program.map"); break;
                    case InitializeTacticalBase headquarters when definition.Visuals is { } visuals:
                        Require(visuals.Sprites.ContainsKey(headquarters.DeadSprite), "missing-sprite-visual", "program.deadSprite"); break;
                    case SetEntitySprite { Ally: false } sprite when definition.Visuals is { } visuals:
                        Require(visuals.Sprites.ContainsKey(sprite.Sprite), "missing-sprite-visual", "program.sprite"); break;
                    case AddMapEntity add when definition.Visuals is { } visuals:
                        Require(add.Sprite == 255 && add.Entity.Value.StartsWith("entity-", StringComparison.Ordinal) &&
                            int.TryParse(add.Entity.Value.AsSpan("entity-".Length), out int member) && member is >= 0 and < 30
                            ? visuals.Sprites.ContainsKey(190) : visuals.Sprites.ContainsKey(add.Sprite), "missing-sprite-visual", "program.sprite"); break;
                    case LoadSceneEntities load when definition.Visuals is { } visuals:
                        var sprites = load.Entities.Where(entity => entity.Sprite >= load.Population.AllyCount).Select(entity => entity.Sprite)
                            .Concat((load.Population.AllySprites ?? []).SelectMany(sprite => sprite.ReferencedSprites()))
                            .Concat(load.Population.Followers.Where(follower => follower.Character >= load.Population.AllyCount).Select(follower => (int?)follower.Sprite))
                            .Append(load.Population.PlayerSprite);
                        Require(sprites.All(sprite => sprite is null || visuals.Sprites.ContainsKey(sprite.Value)), "missing-sprite-visual", "presentation.sprites"); break;
                }
        }
    }
}
