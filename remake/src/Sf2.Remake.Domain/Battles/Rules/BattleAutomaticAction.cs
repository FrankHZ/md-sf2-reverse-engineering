using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.Domain.Battles;

internal sealed record BattleAutomaticAction(EngineBattleState Battle, IReadOnlyList<BattleEffect> Effects,
    MapPosition Destination, IReadOnlyList<MapPosition> Path, ActorRef? Target = null, bool QueueOnly = false, BattleActionRef? ChosenAction = null)
{
    internal WeightedMovementGrid? MovementGrid { get; init; }
    internal OffensiveTargetSide Side { get; init; }
    internal bool Guarded { get; init; }

    internal void Validate(EngineBattleState before, ActorRef actorRef)
    {
        static void Require(bool valid)
        { if (!valid) throw new InvalidOperationException("Invalid automatic decision."); }
        var actor = before.GetActor(actorRef);
        bool temporary = BattleControlRules.UsesTemporaryAllyAi(actor);
        Require(Side == (Target is null ? OffensiveTargetSide.Opponents : BattleOffense.AutomaticSide(actor)));
        bool protectedCenter = Side == OffensiveTargetSide.OwnSide && Target is { } center &&
            BattleOffense.IsProtected(before, actor, center);
        bool selfGuard = Side == OffensiveTargetSide.OwnSide && !protectedCenter && Target == actorRef;
        if (Side == OffensiveTargetSide.OwnSide)
            Require(Target is { } ownTarget && BattleOffense.OwnTarget(before, actor, ownTarget));
        if (Guarded)
            Require(Side == OffensiveTargetSide.OwnSide && !QueueOnly && Path.Count == 1 && Destination == actor.Position);
        bool itemAttack = false, healingItem = false;
        bool enemyRain = !actor.IsAlly && actor.Control == BattleControl.Automatic &&
            actor.Definition.ClassRule == BattleClassRule.Ordinary && actor.Deployment.SourceEnemy is not null;
        if ((temporary || enemyRain) && !QueueOnly && Target is not null &&
            ChosenAction is { Kind: BattleActionKind.Item, Spell: null, ItemSlot: { } itemSlot })
        {
            itemAttack = temporary && itemSlot == EnemySpellDecision.AllyAttackItemSlot(before.Definition, actor);
            healingItem = Target == actorRef && itemSlot == EnemySpellDecision.AllyRainSlot(before.Definition, actor);
        }
        bool burst = ChosenAction == new BattleActionRef(BattleActionKind.BurstRock);
        bool rockDecision = BurstRock.IsRock(actor) && actor.Deployment.Initialization is { } orders &&
            (orders.PrimaryRegion == 15 && orders.SecondaryRegion == 15 || (actor.ActivationWord & 1) == 1) &&
            !(orders.AiCommandset == 15 && Effects is [{ Kind: "swarm-wait" }]);
        if (rockDecision)
        {
            Require(before.Regions is { } prior && Battle.Regions?.Tested == 0 &&
                Effects.FirstOrDefault() == new BattleEffect("regions-tested-cleared", actorRef, prior.Tested, 0) &&
                Battle.GetActor(actorRef).PrimaryOrder == actor.PrimaryOrder && Battle.GetActor(actorRef).SecondaryOrder == actor.SecondaryOrder &&
                Battle.GetActor(actorRef).AiMemory == actor.AiMemory && Battle.GetActor(actorRef).ActivationWord == actor.ActivationWord);
            bool occupied = BurstRock.Ring(before, actor.Position!, unit => unit.Hp).Length > 0;
            var draws = Effects.Where(e => e.RandomRange is not null).ToArray();
            Require(draws.Length == (occupied ? 1 : 0) && (!occupied || draws[0] is { Kind: "thinking-rng", RandomRange: 6 }) &&
                burst == (occupied && draws[0].RandomValue == 4) && Target is null && !QueueOnly && !Guarded &&
                (burst ? Path.Count == 1 && Destination == actor.Position : ChosenAction is null));
        }
        Require(!burst || rockDecision);
        Require(burst || itemAttack || healingItem || ChosenAction is null || ChosenAction == new BattleActionRef(BattleActionKind.PrismLaser) ||
            ChosenAction is { } sword && TarosEffectiveness.IsSwordUse(actor, sword) && Target is not null && !QueueOnly ||
            ChosenAction is { Kind: BattleActionKind.AttackSpell or BattleActionKind.Healing or BattleActionKind.SupportSpell, Spell: not null, ItemSlot: null } &&
                Target is not null && !QueueOnly);
        bool firesLaser = ChosenAction?.Kind == BattleActionKind.PrismLaser;
        bool initializedFlowerStay = ChosenAction is null && Target is null &&
            actor.Deployment.Initialization is not null && actor.AiStrategy?.Value == "prism-laser";
        if (firesLaser || initializedFlowerStay)
        {
            Require(firesLaser == Target.HasValue && Path.Count == 1 && Destination == actor.Position && !QueueOnly &&
                PrismLaser.Targets(before, actorRef, alliesOnly: true).FirstOrDefault()?.Actor == Target);
            if (actor.Deployment.Initialization is null)
                Require(ReferenceEquals(Battle, before) && Effects.Count == 0);
            else
                Require(before.Regions is { } prior && Battle.Regions?.Tested == 0 &&
                    Battle.Actors.SequenceEqual(before.Actors) && Effects is [var cleared] &&
                    cleared == new BattleEffect("regions-tested-cleared", actorRef, prior.Tested, 0));
        }
        Require(ReferenceEquals(Battle.Definition, before.Definition) &&
            Battle.Round == before.Round && Battle.Cursor == before.Cursor && Battle.Gold == before.Gold &&
            ReferenceEquals(Battle.ItemCustody, before.ItemCustody) && Equals(Battle.DeathCredit, before.DeathCredit) &&
            ReferenceEquals(Battle.StartPolicy, before.StartPolicy) && ReferenceEquals(Battle.Visuals, before.Visuals) && Battle.Queue.SequenceEqual(before.Queue) &&
            Battle.Actors.Count == before.Actors.Count &&
            (actor.Control == BattleControl.Automatic || temporary) &&
            actor.Hp > 0 && actor.Position is not null);
        Require(before.Regions is null ? Battle.Regions is null : Battle.Regions is { } regions &&
            regions.Flags.SequenceEqual(before.Regions.Flags) && (regions.Tested == before.Regions.Tested || regions.Tested == 0));
        for (int index = 0; index < before.Actors.Count; index++)
        {
            var old = before.Actors[index]; var candidate = Battle.Actors[index];
            Require(ReferenceEquals(candidate.Deployment, old.Deployment) && candidate.Hp == old.Hp &&
                candidate.Initialized == old.Initialized && candidate.SuperBase == old.SuperBase &&
                candidate.Mp == old.Mp && candidate.Exp == old.Exp && candidate.Position == old.Position && candidate.Facing == old.Facing &&
                candidate.Kills == old.Kills && candidate.Defeats == old.Defeats && candidate.Attack == old.Attack &&
                candidate.Status == old.Status && candidate.LastRefreshBits == old.LastRefreshBits && candidate.UsesInitialStats == old.UsesInitialStats && Equals(candidate.Progress, old.Progress) &&
                ReferenceEquals(candidate.SourceLoadout, old.SourceLoadout));
            if (old.Actor != actorRef)
                Require(candidate.LastTarget == old.LastTarget && candidate.AiMemory == old.AiMemory &&
                    candidate.ActivationWord == old.ActivationWord && candidate.PrimaryOrder == old.PrimaryOrder &&
                    candidate.SecondaryOrder == old.SecondaryOrder);
            else if (candidate.LastTarget != old.LastTarget)
                Require(!Guarded && Target is not null && candidate.LastTarget == (ChosenAction?.ItemSlot is not null ? actorRef : Target));
            if (old.Actor == actorRef && (candidate.PrimaryOrder != old.PrimaryOrder || candidate.SecondaryOrder != old.SecondaryOrder))
            {
                Require(old.PrimaryOrder is not null and not 255 && (old.PrimaryOrder.Value & 64) == 0 &&
                    before.Definition.Initialization is { } initialization &&
                    initialization.SourceCombatants.TryGetValue(old.PrimaryOrder.Value, out var followed) &&
                    before.GetActor(followed).Hp == 0 && candidate.PrimaryOrder == old.SecondaryOrder && candidate.SecondaryOrder == 255);
            }
        }
        Require(Path.Count > 0 && Path[0] == actor.Position && Path[^1] == Destination &&
            before.Definition.Contains(Destination));
        int cost = 0;
        for (int index = 1; index < Path.Count; index++)
        {
            var position = Path[index];
            Require(before.Definition.Contains(position) && BattleRange.Contains(Path[index - 1], position, 1, 1));
            int step = BattleTerrainRules.MovementCost(before.Definition.Terrain[position.Y * 48 + position.X], actor.Definition.Mover);
            Require(step > 0); cost += step;
            // Physical routes block living opponents; no-target source movement owns its occupancy policy.
            if (Target is not null)
                Require(!before.Actors.Any(unit => unit.Hp > 0 && unit.Faction != actor.Faction &&
                    unit.Position == position));
        }
        if (cost > actor.Move * 2)
        {
            // The source descending-cost walker can retain an earlier direction bit and
            // travel farther than the destination's propagated cost. Admit that exact path.
            // Reuse only the decision's obstruction footprint. Terrain costs, origin
            // and MOV always come from the authoritative battle.
            var grid = MovementGrid is null ? BattleMovement.Grid(before, actorRef) :
                BattleTerrainRules.MovementGrid(before.Definition.Terrain, actor.Position!, actor.Definition.Mover,
                    actor.Move, Enumerable.Range(0, MovementGrid.MovableGrid.Count)
                        .Where(index => MovementGrid.CostAtOffset(index) is null)
                        .Select(index => new MapPosition(index % 48, index / 48)));
            Require(grid.CostAt(Destination) is { } destinationCost && destinationCost <= actor.Move * 2 &&
                Path.SequenceEqual(BattleMovement.Route(actor.Position!, BattleMovement.MoveString(grid, actor.Position!,
                    Destination, before.Definition.Width, before.Definition.Height))));
        }
        Require(burst || !before.Actors.Any(unit => unit.Actor != actorRef && unit.Hp > 0 && unit.Position == Destination));
        if (Target is { } target)
            Require(before.Actors.Any(unit => unit.Actor == target && unit.Hp > 0 && unit.Position is not null &&
                BattleOffense.Matches(actor, unit,
                    ChosenAction?.Kind == BattleActionKind.Healing || healingItem ? OffensiveTargetSide.OwnSide : Side)));
        uint seed = before.ThinkingSeed;
        uint main = before.MainSeed;
        bool hasPhysical = false, hasItem = false, hasSpell = false, mainCategory = false;
        ushort? thinkingCategory = null;
        BattleEffect? selfRoll = null;
        foreach (var effect in Effects)
        {
            Require(!string.IsNullOrWhiteSpace(effect.Kind) && effect.Actor == actorRef &&
                (effect.Target is null || before.Actors.Any(unit => unit.Actor == effect.Target)));
            if (effect.Kind is "ai-candidate" or "ai-item-candidate" or "ai-spell-candidate")
            {
                Require(selfRoll is null && !mainCategory && thinkingCategory is null);
                hasPhysical |= effect.Kind == "ai-candidate";
                hasItem |= effect.Kind == "ai-item-candidate";
                hasSpell |= effect.Kind == "ai-spell-candidate";
            }
            if (effect.Kind == "ai-attack-unselected")
            {
                // An ordered command can finish an ATTACK without a target and advance to
                // another one. Preserve the seeds and close only this attempt's category.
                Require(!actor.IsAlly && MuddleRules.Confused(actor.Status) && selfRoll is null &&
                    (hasPhysical || hasItem || hasSpell) && (hasItem && hasSpell) == thinkingCategory.HasValue &&
                    effect == new BattleEffect("ai-attack-unselected", actorRef));
                hasPhysical = hasItem = hasSpell = mainCategory = false;
                thinkingCategory = null;
                continue;
            }
            if (effect.Kind == "rng-muddle-self-guard")
            {
                Require(selfGuard && selfRoll is null && effect == BattleOffense.GuardRoll(actorRef, main));
                selfRoll = effect;
                main = checked((uint)effect.After!.Value);
                continue;
            }
            if (effect.Kind == "rng-ai-attack-category")
            {
                var category = BattleRandom.NextMain(main, 6);
                Require(selfRoll is null && hasItem != hasSpell && !mainCategory && thinkingCategory is null &&
                    effect.RandomRange == category.Range && effect.Target is null &&
                    effect.Before == main && effect.After == category.After && effect.RandomValue == category.Value);
                mainCategory = true;
                main = category.After; continue;
            }
            if (effect.RandomRange is null)
            { Require(effect.RandomValue is null && !effect.Kind.StartsWith("rng-", StringComparison.Ordinal)); continue; }
            if (effect.Kind == "thinking-ai-attack-category")
            {
                Require(selfRoll is null && temporary && hasItem && hasSpell && thinkingCategory is null &&
                    !mainCategory && effect.RandomRange == 2 && effect.Target is null && effect.RandomValue.HasValue);
                thinkingCategory = effect.RandomValue;
            }
            else Require(selfRoll is null && !mainCategory && thinkingCategory is null &&
                effect.Kind == "thinking-rng" && effect.RandomRange <= byte.MaxValue);
            var draw = BattleRandom.NextThinkingWord((ushort)(seed >> 16), (byte)effect.RandomRange!.Value);
            uint after = ((uint)draw.After << 16) | (seed & 65535);
            Require(effect.Before == seed && effect.After == after && effect.RandomValue == draw.Value);
            seed = after;
        }
        Require(selfGuard == (selfRoll is not null) && Guarded == (protectedCenter || selfRoll?.RandomValue == 1));
        Require((hasItem && hasSpell) == thinkingCategory.HasValue &&
            (thinkingCategory is null || Target is null ||
                (thinkingCategory == 1 ? itemAttack : ChosenAction is { Kind: BattleActionKind.AttackSpell })) &&
            Battle.ThinkingSeed == seed && Battle.MainSeed == main);
        if (QueueOnly) Require(ReferenceEquals(Battle, before) && Path.Count == 1 && Target is null);
    }
}
