using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.Domain.Battles;

internal enum BattleReactionKind { Damage, Dodge, Ineffective, Recovery, Resource, Status, CurseRecoil, InstantDeath, Growth }
internal sealed record BattleReaction(ActorRef Actor, ActorRef Target, string Action,
    BattleReactionKind Kind, ushort HpBefore, ushort HpAfter, byte MpBefore, byte MpAfter,
    bool Critical = false, int Amount = 0, ushort? StatusWrite = null, ushort? InflictedSleep = null,
    BattleItemReceipt? Receipt = null, ushort? InflictedSilence = null, ushort? InflictedPoison = null, ushort? InflictedStun = null,
    ushort ClearedStatus = 0, bool SpecialAnimation = false, int? CutoffDamage = null, bool DeferredRemoval = false,
    ushort? InflictedMuddle = null, ushort? InflictedSlow = null)
{
    internal bool HasPhysicalAilment => InflictedSleep.HasValue || InflictedSilence.HasValue ||
        InflictedPoison.HasValue || InflictedStun.HasValue || InflictedMuddle.HasValue || InflictedSlow.HasValue;
    internal ushort PlaybackHp => DeferredRemoval ? HpBefore : HpAfter;
}
internal sealed record BattleActionReward(ActorRef Actor, int Amount);
internal sealed record PhysicalInaction(ActorRef Target, bool DueToCurse);
// Construction and replay are separate source boundaries. Prepared state contains movement,
// construction RNG, gold and inventory; reactions and giveExp have not run yet.
internal sealed record BattleActionResolution(EngineBattleState Prepared, ActorRef Actor,
    MapPosition Destination, IReadOnlyList<BattleReaction> Reactions, BattleActionReward? Reward,
    IReadOnlyList<BattleEffect> ConstructionEffects, IReadOnlyList<BattleEffect> CompletionEffects,
    HealingItemDefinition? Item = null, HealingSpellDefinition? Spell = null, RetreatPayment? Retreat = null, PrismLaserShot? Laser = null, AttackSpellDefinition? AttackSpell = null, SupportSpellDefinition? SupportSpell = null, SilencedCast? Silenced = null, int? AttackItemSlot = null, ushort? CasterCostStatus = null,
    AttackItemDefinition? AttackItem = null, EquipmentItemUse? EquipmentUse = null)
{
    internal GrowthItemDefinition? GrowthItem { get; init; }
    internal IReadOnlyList<int> AppleGains { get; init; } = [];
    internal IReadOnlyList<BurstRockPass> Explosions { get; init; } = [];
    internal PhysicalInaction? Inaction { get; init; }
    internal int? MuddleMessage { get; init; }
    internal OffensiveTargetSide Side { get; init; }

    internal void Validate(EngineBattleState before, ActorRef actor, MapPosition destination,
        BattleActionRef action, ActorRef? target, BattleActionAdmission admission,
        OffensiveTargetSide side = OffensiveTargetSide.Opponents)
    {
        Require(MuddleMessage is null && Side == side);
        Require(GrowthItem == admission.GrowthItem && (GrowthItem is null || action.Kind == BattleActionKind.Item));
        Require(Inaction is null || action.Kind == BattleActionKind.Physical && Silenced is null);
        Require(CasterCostStatus == (action.Kind == BattleActionKind.SupportSpell && SupportSpell is not null
            ? before.GetActor(actor).Status : (ushort?)null));
        byte? wornItem = admission.AttackItem is { Breakable: true } gear ? gear.ItemId : admission.SupportItem?.ItemId ??
            (admission.Item?.EquipmentEffect is not null ? admission.Item.ItemId : (byte?)null);
        Require(EquipmentUse?.ItemId == wornItem && (EquipmentUse is null || action.Kind == BattleActionKind.Item));
        Require(AttackItem == admission.AttackItem && (AttackItem is null || action.Kind == BattleActionKind.Item));
        if (action.Kind != BattleActionKind.BurstRock && (Silenced is not null || Inaction is not null ||
            action.Kind != BattleActionKind.Physical && AttackSpell is null))
            Require(Explosions.Count == 0 && Reactions.All(hit => !hit.DeferredRemoval));
        if (Silenced is { } blocked)
        {
            Require(SilenceRules.Present(before.GetActor(actor).Status) && blocked.Action == action &&
                SilenceRules.Cost(action, admission) == blocked.MpCost && Reactions.Count == 0 && Reward is null &&
                Spell is null && AttackSpell is null && SupportSpell is null && Item is null && Retreat is null && Laser is null &&
                ConstructionEffects.Count == 0 && CompletionEffects.Count == 0 && Prepared.MainSeed == before.MainSeed);
            ValidateState(before, actor, destination); return;
        }
        Require((action.Kind == BattleActionKind.SupportSpell || admission.SupportItem is not null) == (SupportSpell is not null));
        Require((action.Kind == BattleActionKind.PrismLaser) == (Laser is not null));
        Require(action.Kind is BattleActionKind.Retreat or BattleActionKind.Item || Retreat is null);
        var conversion = action.Kind == BattleActionKind.Physical && target is { } physicalTarget
            ? Sf2PhysicalAction.MonsterBreathRoll(before, actor, physicalTarget) : null;
        if (conversion is not null) Require(ConstructionEffects.FirstOrDefault() == conversion);
        Require(ConstructionEffects.Count(e => e.Kind == "rng-kiwi-conversion") == (conversion is null ? 0 : 1));
        bool converts = conversion?.RandomValue == 0;
        Require(!converts || Inaction is null);
        bool usesDamageEffect = action.Kind == BattleActionKind.AttackSpell || AttackItem is not null || converts;
        Require(usesDamageEffect || action.Kind == BattleActionKind.Physical || Reactions.All(reaction => reaction.Receipt is null));
        Require(usesDamageEffect == (AttackSpell is not null));
        switch (action.Kind)
        {
            case BattleActionKind.BurstRock when action == new BattleActionRef(BattleActionKind.BurstRock) && target is null:
                Require(BurstRock.IsRock(before.GetActor(actor)) && destination == before.GetActor(actor).Position &&
                    Reactions.Count == 0 && Reward is null && Spell is null && Item is null && CompletionEffects.Count == 0);
                ValidateState(before, actor, destination);
                Require(BurstRockResolution.Validate(this, before, 0, active: true) == ConstructionEffects.Count);
                ValidateRandom(before, effect => effect.Kind == "rng-burst-variance");
                break;
            case BattleActionKind.PrismLaser when action == new BattleActionRef(BattleActionKind.PrismLaser):
                ValidateState(before, actor, destination);
                PrismLaser.Validate(this, before, actor, destination, target);
                break;
            case BattleActionKind.Retreat when action.Spell is { } retreatSpell && action.ItemSlot is null && target == actor:
                ValidateState(before, actor, destination);
                Require(admission.Retreat is { } retreat && Retreat == new SpellRetreatPayment(retreat.Spell, retreat.MpCost) && retreat.Spell == retreatSpell &&
                    before.Definition.RetreatSpells.TryGetValue(retreatSpell, out var known) && known == retreat &&
                    before.GetActor(actor).Mp >= retreat.MpCost && Spell is null && Item is null &&
                    Reactions.Count == 0 && Reward is null && ConstructionEffects.Count == 0 &&
                    CompletionEffects.Count == 0 && Prepared.MainSeed == before.MainSeed);
                break;
            case BattleActionKind.Healing when action.Spell is { } spell && target is { } patient &&
                admission.Spell is { } definition && spell == definition.Spell && action.ItemSlot is null:
                ValidateHealing(before, actor, destination, definition, patient);
                break;
            case BattleActionKind.AttackSpell when action.Spell is { } attackKey && target is { } center &&
                admission.AttackSpell is { } attack && attackKey == attack.Spell && action.ItemSlot == AttackItemSlot &&
                (AttackItemSlot is null || TarosEffectiveness.IsSwordUse(before.GetActor(actor), action)):
                ValidateAttackSpell(before, actor, destination, attack, center);
                break;
            case BattleActionKind.SupportSpell when action.Spell is { } supportKey && target is { } supportCenter &&
                admission.SupportSpell is { } support && supportKey == support.Spell && action.ItemSlot is null:
                ValidateSupport(before, actor, destination, support, supportCenter);
                break;
            case BattleActionKind.Physical when action.Spell is null && action.ItemSlot is null && target is { } victim:
                if (converts)
                {
                    var key = Sf2PhysicalAction.MonsterBreathSpell(before.GetActor(actor).Level);
                    Require(before.Definition.AttackSpells.TryGetValue(key, out var breath) &&
                        AttackSpell == breath && AttackItemSlot is null);
                    ValidateAttackSpell(before, actor, destination, breath!, victim, firstDraw: 1);
                }
                else ValidatePhysical(before, actor, destination, victim, conversion is null ? 0 : 1);
                break;
            case BattleActionKind.Item when action.Spell is null && action.ItemSlot is { } attackSlot &&
                target is { } attackTarget && AttackItem is { } attackItem:
                var words = before.GetActor(actor).SourceLoadout!.Items;
                Require(attackSlot == AttackItemSlot && (!attackItem.Breakable || EquipmentUse?.Slot == attackSlot) &&
                    attackSlot >= 0 && attackSlot < words.Count &&
                    (words[attackSlot] & 127) == attackItem.ItemId &&
                    before.Definition.AttackItems.TryGetValue(attackItem.ItemId, out var knownItem) && knownItem == attackItem);
                ValidateAttackSpell(before, actor, destination, attackItem.Effect, attackTarget);
                break;
            case BattleActionKind.Item when action.Spell is null && action.ItemSlot is { } supportSlot &&
                target is { } itemCenter && admission.SupportItem is { } supportItem:
                Require(EquipmentUse?.Slot == supportSlot &&
                    before.Definition.SupportItems.GetValueOrDefault(supportItem.ItemId) == supportItem);
                ValidateSupport(before, actor, destination, supportItem.Effect, itemCenter);
                break;
            case BattleActionKind.Item when action.Spell is null && action.ItemSlot is { } retreatSlot &&
                target == actor && admission.RetreatItem is { } wing:
                ValidateRetreatItem(before, actor, destination, retreatSlot, wing);
                break;
            case BattleActionKind.Item when action.Spell is null && action.ItemSlot is { } growthSlot &&
                target == actor && GrowthItem is { } growth:
                ValidateGrowthItem(before, actor, destination, growthSlot, growth);
                break;
            case BattleActionKind.Item when action.Spell is null && action.ItemSlot is { } slot &&
                target is { } recipient && admission.Item is { } item:
                ValidateItem(before, actor, destination, slot, item, recipient);
                break;
            case BattleActionKind.Stay when action == new BattleActionRef(BattleActionKind.Stay) && target is null:
                ValidateState(before, actor, destination);
                Require(Spell is null && Item is null && Reactions.Count == 0 && Reward is null &&
                    ConstructionEffects.Count == 0 && CompletionEffects.Count == 0 && Prepared.MainSeed == before.MainSeed);
                break;
            default: throw new InvalidOperationException("Invalid action reference or admission.");
        }
    }

    private static void Require(bool valid)
    { if (!valid) throw new InvalidOperationException("Invalid prepared action transition."); }

    private void ValidateGrowthItem(EngineBattleState before, ActorRef actor, MapPosition destination,
        int slot, GrowthItemDefinition item)
    {
        var holder = before.GetActor(actor);
        Require(holder.SourceLoadout!.Items[slot] == item.ItemId && before.Definition.GrowthItems.GetValueOrDefault(item.ItemId) == item &&
            Spell is null && Item is null && Retreat is null && CompletionEffects.Count == 0);
        uint seed = before.MainSeed;
        List<BattleEffect> expected = [];
        var (paid, reaction, gains) = BattleGrowthItems.Resolve(holder, item, slot, ref seed, expected);
        Require(Reactions.SequenceEqual([reaction]) && AppleGains.SequenceEqual(gains) &&
            ConstructionEffects.Take(expected.Count).SequenceEqual(expected) &&
            ConstructionEffects.Skip(expected.Count).Select(e => e.Kind).SequenceEqual(["rng-exp-plus", "rng-exp-minus"]) &&
            Reward == new BattleActionReward(actor, 1));
        ValidateRandom(before, _ => true);
        ValidateState(before, actor, destination, growth: paid);
    }

    private void ValidateRetreatItem(EngineBattleState before, ActorRef actorRef, MapPosition destination,
        int slot, RetreatItemDefinition item)
    {
        var actor = before.GetActor(actorRef);
        var loadout = actor.SourceLoadout!;
        Require(slot >= 0 && slot < loadout.Items.Count && (loadout.Items[slot] & 127) == item.ItemId &&
            before.Definition.RetreatItems.TryGetValue(item.ItemId, out var known) && known == item &&
            Retreat == new ItemRetreatPayment(item.ItemId, item.Name, slot, loadout.Items[slot]) &&
            Spell is null && Item is null && Reactions.Count == 0 && Reward is null &&
            CompletionEffects.Count == 0 && Prepared.MainSeed == before.MainSeed &&
            ConstructionEffects.SequenceEqual([new BattleEffect("item-consumed", actorRef, loadout.Items[slot], slot)]));
        var items = loadout.Items.ToList(); items.RemoveAt(slot); items.Add(127);
        ValidateState(before, actorRef, destination, new(items, loadout.Spells));
    }

    private void ValidateState(EngineBattleState before, ActorRef actor, MapPosition destination,
        BattleSourceLoadout? consumedLoadout = null, bool allowGold = false, EngineBattleState? inventory = null, IReadOnlyDictionary<ActorRef, ushort>? statusWrites = null,
        BattleActorState? growth = null)
    {
        // A stationary laser has no movement-range/occupancy-grid operation. Its
        // own ray admission also permits departed/off-crop targets.
        if (Laser is null && !(Reactions.Count == 0 && Explosions.Count > 0)) BattleMovement.RequireStop(before, actor, destination);
        else Require(destination == before.GetActor(actor).Position);
        Require(Actor == actor && Destination == destination &&
            Equals(Prepared.DeathCredit, before.DeathCredit) && ReferenceEquals(Prepared.Definition, before.Definition) && Prepared.ThinkingSeed == before.ThinkingSeed &&
            Prepared.Round == before.Round && Prepared.Cursor == before.Cursor &&
            (allowGold || Prepared.Gold == before.Gold) && ReferenceEquals(Prepared.StartPolicy, before.StartPolicy) &&
            ReferenceEquals(Prepared.Regions, before.Regions) && ReferenceEquals(Prepared.Visuals, before.Visuals) && Prepared.Queue.SequenceEqual(before.Queue) &&
            Prepared.Actors.Count == before.Actors.Count);
        var expectedCustody = (inventory ?? before).ItemCustody;
        Require(ReferenceEquals(Prepared.ItemCustody, expectedCustody) || Prepared.ItemCustody is { } actual &&
            expectedCustody is { } expected && actual.MithrilOrders.SequenceEqual(expected.MithrilOrders) &&
            actual.Depot.SequenceEqual(expected.Depot) && actual.OnceFlags.SequenceEqual(expected.OnceFlags) &&
            actual.Deals.OrderBy(pair => pair.Key).SequenceEqual(expected.Deals.OrderBy(pair => pair.Key)));
        for (int index = 0; index < before.Actors.Count; index++)
        {
            var old = before.Actors[index]; var candidate = Prepared.Actors[index];
            var afterDrops = inventory?.GetActor(old.Actor) ?? old;
            if (statusWrites is not null && statusWrites.TryGetValue(old.Actor, out ushort word)) afterDrops = afterDrops.With(status: word);
            if (old.Actor == actor && consumedLoadout is not null)
                afterDrops = afterDrops.With(sourceLoadout: consumedLoadout, refreshStats: true);
            if (growth is not null && old.Actor == actor)
            {
                // LevelUp builds a fresh read-only book. Compare its entries before record equality.
                Require(candidate.Spells.SequenceEqual(growth.Spells));
                afterDrops = growth.With(progress: growth.Progress! with { Spells = candidate.Spells });
            }
            var expectedLoadout = afterDrops.SourceLoadout;
            bool changedLoadout = !ReferenceEquals(expectedLoadout, old.SourceLoadout);
            Require(ReferenceEquals(candidate.Deployment, old.Deployment) && candidate.Hp == old.Hp &&
                candidate.Initialized == old.Initialized && candidate.SuperBase == old.SuperBase &&
                candidate.Mp == old.Mp && candidate.Exp == (old.Actor == actor && growth is not null ? growth.Exp : old.Exp) && candidate.Kills == old.Kills && candidate.Defeats == old.Defeats &&
                candidate.LastTarget == old.LastTarget && candidate.Attack == afterDrops.Attack && candidate.Status == afterDrops.Status &&
                candidate.UsesInitialStats == afterDrops.UsesInitialStats &&
                candidate.LastRefreshBits == afterDrops.LastRefreshBits && candidate.Facing == old.Facing &&
                candidate.ActivationWord == old.ActivationWord && candidate.AiMemory == old.AiMemory &&
                Equals(changedLoadout && candidate.Progress is { } progress
                    ? progress with { SourceLoadout = afterDrops.Progress?.SourceLoadout } : candidate.Progress,
                    afterDrops.Progress) &&
                candidate.Position == (old.Actor == actor ? destination : old.Position));
            if (changedLoadout)
                Require(candidate.SourceLoadout is { } loadout && loadout.Items.SequenceEqual(expectedLoadout!.Items) &&
                    loadout.Spells.SequenceEqual(expectedLoadout.Spells) &&
                    (candidate.Progress is null || ReferenceEquals(candidate.Progress.SourceLoadout, loadout)));
            else Require(ReferenceEquals(candidate.SourceLoadout, old.SourceLoadout));
        }
    }

    private void ValidateRandom(EngineBattleState before, Func<BattleEffect, bool> allowed)
    {
        uint seed = before.MainSeed;
        foreach (var effect in ConstructionEffects)
        {
            Require(allowed(effect));
            if (!effect.Kind.StartsWith("rng-", StringComparison.Ordinal)) continue;
            Require(effect.Kind.Length > 4 && effect.RandomRange is not null);
            var draw = BattleRandom.NextMain(seed, effect.RandomRange!.Value);
            Require(effect.Before == seed && effect.After == draw.After && effect.RandomValue == draw.Value);
            seed = draw.After;
        }
        Require(Prepared.MainSeed == seed);
    }

    private void ValidateReward(EngineBattleState before, ActorRef? eligible)
    {
        Require(Reward is null || eligible is { } actor && Reward.Actor == actor && Reward.Amount > 0);
        if (Reward is not { } reward) return;
        var recipient = before.GetActor(reward.Actor);
        if (recipient.Exp is null) throw new BattleRuleException("unspecified-exp", "actor.exp", true);
    }

    private void ValidatePhysical(EngineBattleState before, ActorRef actorRef, MapPosition destination, ActorRef targetRef,
        int cursor)
    {
        var actor = before.GetActor(actorRef); var target = before.GetActor(targetRef);
        bool self = actorRef == targetRef;
        Require(BattleOffense.Matches(actor, target, Side) && actor.Hp > 0 && target.Hp > 0 &&
            target.Position is not null && Spell is null && Item is null && CompletionEffects.Count == 0);
        int openingStart = cursor;
        bool curseStops = CurseRules.Present(actor.Status) && OpeningDraw("rng-curse-inaction", CurseRules.InactionRange) == 0;
        bool stunStops = CurseRules.Present(actor.Status) && (actor.Status & PoisonCureRules.Stun) != 0 &&
            OpeningDraw("rng-stun-inaction", 4) == 0;
        Require(ConstructionEffects.Count(effect => effect.Kind is "rng-curse-inaction" or "rng-stun-inaction") == cursor - openingStart);
        if (curseStops || stunStops)
        {
            Require(Inaction == new PhysicalInaction(targetRef, DueToCurse: curseStops) && Reactions.Count == 0 &&
                Reward is null && ConstructionEffects.Count == cursor);
            ValidateState(before, actorRef, destination);
            ValidateRandom(before, _ => true);
            return;
        }

        int maximumReactions = 6 + (BattleEquipment.Physical(actor)?.Critical.DrainsMp == true ? 4 : 0) +
            (BattleEquipment.Physical(target)?.Critical.DrainsMp == true ? 2 : 0);
        Require(Inaction is null && Reactions.Count > 0 && Reactions.Count <= maximumReactions);
        ushort actorHp = actor.Hp, targetHp = target.Hp;
        byte actorMp = actor.Mp, targetMp = target.Mp;
        bool ineffective = before.Definition.TarosEffectiveness?.PrepareInitial(actor, target) ?? false;
        bool counter = false;
        int strikes = 0, dropDraws = 0, recoilDraws = 0, drainDraws = 0;
        List<BattleEffect> facts = [];
        var inventory = before;
        for (int index = 0; index < Reactions.Count; index++)
        {
            var reaction = Reactions[index];
            bool reversed = reaction.Action == "physical-counter";
            Require(!counter && (reversed
                ? Side == OffensiveTargetSide.Opponents && strikes > 0 && reaction.Actor == targetRef && reaction.Target == actorRef
                : strikes < (Side == OffensiveTargetSide.OwnSide ? 1 : 2) &&
                    reaction.Actor == actorRef && reaction.Target == targetRef));
            counter = reversed;
            var attacker = (reversed ? target : actor).With(hp: reversed ? targetHp : actorHp, mp: reversed ? targetMp : actorMp);
            var defender = (reversed ? actor : target).With(hp: reversed ? actorHp : targetHp, mp: reversed ? actorMp : targetMp);
            var profile = BattleEquipment.Physical(attacker) ?? throw new BattleRuleException("physical-definition", "actor.physical", true);
            bool inRange = reversed ? BattleRange.Contains(target.Position!, destination, profile.MinimumRange, profile.MaximumRange) :
                Sf2PhysicalAction.InRange(actor, target, destination, profile);
            ushort hp = reversed ? actorHp : targetHp;
            ushort status = defender.Status;
            Require(actorHp > 0 && targetHp > 0 && inRange &&
                reaction.Action == (reversed ? "physical-counter" : strikes == 0 ? "physical-first" : "physical-second") &&
                reaction.Kind is BattleReactionKind.Damage or BattleReactionKind.Dodge or BattleReactionKind.Ineffective && reaction.HpBefore == hp &&
                reaction.Amount >= 0 && reaction.HpAfter == Math.Max(0, hp - reaction.Amount) &&
                reaction.MpBefore == defender.Mp && reaction.MpAfter == defender.Mp &&
                (reaction.Kind == BattleReactionKind.Damage || reaction.Amount == 0 && !reaction.Critical));
            Require(reaction.CutoffDamage is null || reaction.Kind == BattleReactionKind.Damage &&
                !reaction.Critical && reaction.Amount == 0x8000 && reaction.HpAfter == 0 &&
                reaction.CutoffDamage > 0 && BattleEquipment.EquippedWeaponItem(attacker) == 109 &&
                (defender.Definition.Resistance >> 14 & 3) != 3);
            Require(reaction.Kind != BattleReactionKind.Ineffective || !reversed && ineffective);
            Require(reversed || !ineffective || reaction.Kind != BattleReactionKind.Damage);
            Require(!reversed || !BurstRock.IsRock(target) && (target.Status & 0xC1) == 0 &&
                !(before.Definition.TarosEffectiveness?.IsTaros(actor) ?? false));
            Require(reaction.StatusWrite is null || reaction.Kind == BattleReactionKind.Damage && reaction.StatusWrite == status);
            Require(reaction.InflictedSleep is null || profile.Critical.InflictsSleep && reaction.Kind is BattleReactionKind.Damage or BattleReactionKind.Ineffective &&
                reaction.HpAfter > 0 && !reaction.Critical &&
                (reaction.Kind == BattleReactionKind.Ineffective ? reaction.StatusWrite is null : reaction.StatusWrite == status) &&
                reaction.InflictedSleep == (ushort)(status | 0xC0));
            Require(reaction.InflictedMuddle is null || profile.Critical.InflictsMuddle &&
                reaction.Kind is BattleReactionKind.Damage or BattleReactionKind.Ineffective && reaction.HpAfter > 0 &&
                !reaction.Critical && reaction.InflictedMuddle == (ushort)(status | MuddleRules.Mask));
            Require(reaction.InflictedStun is null || profile.Critical.InflictsStun &&
                reaction.Kind is BattleReactionKind.Damage or BattleReactionKind.Ineffective && reaction.HpAfter > 0 &&
                !reaction.Critical && reaction.InflictedStun == (ushort)(status | 1));
            Require(reaction.InflictedPoison is null || before.Definition.Poison && profile.Critical.InflictsPoison &&
                reaction.Kind is BattleReactionKind.Damage or BattleReactionKind.Ineffective && reaction.HpAfter > 0 &&
                !reaction.Critical && reaction.InflictedPoison == (ushort)(status | 2));
            Require(reaction.InflictedSilence is null || profile.Critical.InflictsSilence &&
                reaction.Kind is BattleReactionKind.Damage or BattleReactionKind.Ineffective && reaction.HpAfter > 0 &&
                !reaction.Critical && SilenceRules.HasSpells(defender) && reaction.InflictedSilence == (ushort)(status | SilenceRules.Mask));
            strikes++;
            ushort attackerHp = self ? reaction.HpAfter : reversed ? targetHp : actorHp;
            facts.Add(new(reaction.Action, reaction.Actor, Target: reaction.Target));
            if (reaction.Kind == BattleReactionKind.Dodge)
                facts.Add(new("dodge", reaction.Target, reaction.HpBefore, reaction.HpAfter));
            else if (reaction.Kind == BattleReactionKind.Ineffective)
                facts.Add(new("ineffective", reaction.Target, reaction.HpBefore, reaction.HpAfter));
            else
            {
                if (reaction.CutoffDamage is not null) facts.Add(new("cutoff", reaction.Actor, Target: reaction.Target));
                if (reaction.Critical) facts.Add(new("critical", reaction.Actor, Target: reaction.Target));
                facts.Add(new("hp", reaction.Target, reaction.HpBefore, reaction.HpAfter));
            }
            int impactStart = cursor;
            while (cursor < ConstructionEffects.Count && ConstructionEffects[cursor] != facts[^1]) cursor++;
            Require(cursor < ConstructionEffects.Count);
            var impact = ConstructionEffects.Skip(impactStart).Take(cursor++ - impactStart).ToArray();
            if (BurstRock.IsRock(defender))
                Require(!impact.Any(e => e.Kind is "rng-spread-1" or "rng-spread-2"));
            if (reaction.CutoffDamage is not null)
            {
                var critical = impact.SingleOrDefault(effect => effect.Kind == "rng-critical");
                Require(critical is not null && critical.RandomValue == 0 &&
                    critical.RandomRange == profile.Critical.ChanceDenominator && profile.Critical.DamageBonusShift > 0);
            }
            var specialRolls = impact.Where(effect => effect.Kind == "rng-monk-special").ToArray();
            bool monk = attacker.Definition.ClassRule == BattleClassRule.MasterMonk;
            Require(specialRolls.Length == (monk ? 1 : 0) &&
                reaction.SpecialAnimation == (monk && specialRolls[0].RandomValue == 0));
            if (monk)
            {
                var special = specialRolls[0];
                Require(impact[0] == special && special.RandomRange == 16 &&
                    special.Actor == attacker.Actor && special.Target == defender.Actor);
                var critical = impact.SingleOrDefault(effect => effect.Kind == "rng-critical");
                Require(reaction.Kind == BattleReactionKind.Dodge ? critical is null :
                    critical is not null && critical.RandomRange == (reaction.SpecialAnimation ? 1 : profile.Critical.ChanceDenominator));
            }
            bool slows = profile.Critical.InflictsSlow && reaction.Kind != BattleReactionKind.Dodge &&
                reaction.HpAfter > 0 && impact.Any(e => e.Kind == "rng-critical" && e.RandomValue == 0);
            Require(reaction.InflictedSlow == (slows ? (ushort)(status | BattleStatCounters.Slow) : null) &&
                (!slows || !reaction.Critical));
            var recoilRolls = impact.Where(effect => effect.Kind == "rng-curse-recoil").ToArray();
            byte attackerMp = attacker.Mp, defenderMp = defender.Mp;
            var drainRolls = impact.Where(effect => effect.Kind == "rng-mp-absorb").ToArray();
            bool drains = profile.Critical.DrainsMp && reaction.Kind != BattleReactionKind.Dodge &&
                reaction.HpAfter > 0 && defenderMp > 0 &&
                impact.Single(effect => effect.Kind == "rng-critical").RandomValue == 0;
            Require(drainRolls.Length == (drains ? 1 : 0));
            if (drains)
            {
                drainDraws++;
                var roll = drainRolls[0];
                Require(!reaction.Critical && roll.Actor == attacker.Actor && roll.Target == defender.Actor &&
                    roll.RandomRange == 3 && roll.RandomValue is not null &&
                    !impact.TakeWhile(effect => effect != roll).Any(effect => IsFollowUpDraw(effect) || effect.Kind == "rng-curse-recoil"));
                var transfer = SupportSpellDefinition.MpTransfer(attacker.With(hp: attackerHp),
                    defender.With(hp: reaction.HpAfter), roll.RandomValue!.Value, "physical-mp-drain");
                Require(index + 2 < Reactions.Count && Reactions[index + 1] == transfer[0] && Reactions[index + 2] == transfer[1]);
                index += 2;
                defenderMp = transfer[0].MpAfter;
                attackerMp = transfer[1].MpAfter;
            }
            bool canRecoil = CurseRules.CanRecoil(attacker, reaction.Kind == BattleReactionKind.Dodge, reaction.HpAfter);
            Require(recoilRolls.Length == (canRecoil ? 1 : 0));
            if (canRecoil)
            {
                var roll = recoilRolls[0];
                recoilDraws++;
                Require(roll.Actor == attacker.Actor && roll.Target == defender.Actor &&
                    roll.RandomRange == CurseRules.RecoilRange &&
                    !impact.TakeWhile(effect => effect != roll).Any(IsFollowUpDraw));
                if (roll.RandomValue != 0)
                {
                    Require(++index < Reactions.Count);
                    var recoil = Reactions[index];
                    Require(recoil.Amount > 0 && (reaction.Kind != BattleReactionKind.Damage ||
                        recoil.Amount == CurseRules.RecoilDamage(reaction.Amount)));
                    ushort after = (ushort)Math.Max(0, attackerHp - recoil.Amount);
                    Require(recoil == new BattleReaction(attacker.Actor, attacker.Actor, "curse-recoil",
                        BattleReactionKind.CurseRecoil, attackerHp, after, attackerMp, attackerMp, Amount: recoil.Amount));
                    Require(after > 0 || !impact.Any(IsFollowUpDraw));
                    attackerHp = after;
                    var recoilFact = new BattleEffect(recoil.Action, recoil.Actor, recoil.HpBefore, recoil.HpAfter, Target: recoil.Target);
                    Require(cursor < ConstructionEffects.Count && ConstructionEffects[cursor++] == recoilFact);
                    facts.Add(recoilFact);
                }
            }
            (actorHp, targetHp) = self ? (attackerHp, attackerHp) :
                reversed ? (reaction.HpAfter, attackerHp) : (attackerHp, reaction.HpAfter);
            (actorMp, targetMp) = self ? (attackerMp, attackerMp) :
                reversed ? (defenderMp, attackerMp) : (attackerMp, defenderMp);

            // Loot belongs to the opposing strike, after recoil and before the next strike.
            var lastDraw = ConstructionEffects.Take(cursor).LastOrDefault(effect =>
                effect.Kind.StartsWith("rng-", StringComparison.Ordinal));
            uint seed = checked((uint)(lastDraw?.After ?? before.MainSeed));
            var dropped = EnemyItemDropRules.Prepare(inventory.With(mainSeed: seed), reaction.Actor,
                reaction.Target, reaction.HpAfter == 0);
            Require(reaction.Receipt == dropped.Receipt && ConstructionEffects.Skip(cursor).Take(dropped.Effects.Count).SequenceEqual(dropped.Effects));
            cursor += dropped.Effects.Count;
            inventory = dropped.Battle;
            facts.AddRange(dropped.Effects.Where(effect => !effect.Kind.StartsWith("rng-", StringComparison.Ordinal)));
            dropDraws += dropped.Effects.Count(effect => effect.Kind == "rng-item-drop");
        }
        Require(ConstructionEffects.Count(effect => effect.Kind == "rng-item-drop") == dropDraws &&
            ConstructionEffects.Count(effect => effect.Kind == "rng-curse-recoil") == recoilDraws &&
            ConstructionEffects.Count(effect => effect.Kind == "rng-mp-absorb") == drainDraws);
        foreach (var reaction in Reactions) BattleOffense.RequireDeathAccounting(before, reaction);
        BurstRockResolution.Validate(this, before, cursor);
        var recipient = actor.IsAlly ? actor : target.IsAlly && counter ? target : null;
        bool survives = recipient is not null && BurstRockResolution.Survives(recipient, Reactions, Explosions);
        var goldKill = Reactions.SingleOrDefault(r => BattleOffense.PaysGold(before, r) && (Explosions.Count == 0 || survives));
        if (goldKill is not null && before.Gold is null)
            throw new BattleRuleException("unspecified-gold", "battle.gold", true);
        Require(goldKill is not null ? Prepared.Gold is not null : Prepared.Gold == before.Gold);
        ValidateReward(before, survives ? recipient!.Actor : null);
        ValidateState(before, actorRef, destination, allowGold: goldKill is not null, inventory: inventory);
        if (goldKill is not null) facts.Add(new("gold", goldKill.Actor, before.Gold, Prepared.Gold));
        Require(ConstructionEffects.Where(effect => !effect.Kind.StartsWith("rng-", StringComparison.Ordinal)).SequenceEqual(facts));
        ValidateRandom(before, effect => effect.Kind == "rng-burst-variance" || !effect.Kind.StartsWith("rng-", StringComparison.Ordinal) ||
            (effect.Actor == actorRef || effect.Actor == targetRef) &&
            (effect.Target is null || (self || effect.Target != effect.Actor) &&
                (effect.Target == actorRef || effect.Target == targetRef)));

        ushort OpeningDraw(string kind, ushort range)
        {
            Require(cursor < ConstructionEffects.Count);
            var draw = ConstructionEffects[cursor++];
            Require(draw.Kind == kind && draw.RandomRange == range && draw.Actor == actorRef && draw.Target == targetRef);
            return draw.RandomValue ?? throw new InvalidOperationException("Missing opening draw value.");
        }

        static bool IsFollowUpDraw(BattleEffect effect) => effect.Kind is "rng-double" or "rng-counter";
    }

    private void ValidateItem(EngineBattleState before, ActorRef actorRef, MapPosition destination,
        int slot, HealingItemDefinition item, ActorRef targetRef)
    {
        var actor = before.GetActor(actorRef);
        var loadout = actor.SourceLoadout ?? throw new BattleRuleException("item-slot", "item.slot");
        Require(slot >= 0 && slot < loadout.Items.Count && (loadout.Items[slot] & 127) != 127 &&
            before.Definition.HealingItems.TryGetValue((byte)(loadout.Items[slot] & 127), out var admitted) && item == admitted &&
            Item == item && Spell is null && Retreat is null && CompletionEffects.Count == 0);
        var targets = HealingTargetRules.ResolveItem(before, actorRef, destination, item, targetRef);
        Require(Reactions.SequenceEqual(targets.Select(target => Sf2ItemAction.Reaction(actor, item, target))));
        List<BattleEffect> cureEffects = [];
        var checkedBattle = item.CuresPoison ? PoisonCureRules.PrepareIneffective(before, actorRef, Reactions, cureEffects) : before;
        Require(ConstructionEffects.Take(cureEffects.Count).SequenceEqual(cureEffects));
        int cursor = cureEffects.Count;
        if (item.EquipmentEffect is not null)
        {
            Require(EquipmentUse?.Slot == slot);
            var inventory = ValidateWear(before, actor, checkedBattle.MainSeed, ref cursor);
            ValidateState(before, actorRef, destination, inventory: inventory);
        }
        else
        {
            var items = loadout.Items.ToList(); items.RemoveAt(slot); items.Add(127);
            ValidateState(before, actorRef, destination, new(items, loadout.Spells));
            Require(cursor < ConstructionEffects.Count && ConstructionEffects[cursor++] ==
                new BattleEffect("item-consumed", actorRef, loadout.Items[slot], slot));
        }
        Require(ConstructionEffects.Skip(cursor).All(effect => effect.Actor == actorRef && effect.Target is null &&
            effect.Kind is "rng-exp-plus" or "rng-exp-minus"));
        ValidateReward(before, actorRef);
        ValidateRandom(before, _ => true);
    }

    // The finite healing authority boundary: construction may move only the selected
    // actor and advance main RNG. HP, MP and progress are later scene publications.
    internal void ValidateHealing(EngineBattleState before, ActorRef actorRef, MapPosition destination,
        HealingSpellDefinition spell, ActorRef targetRef)
    {
        void Require(bool valid) { if (!valid) throw new InvalidOperationException("Invalid prepared HEAL transition."); }
        BattleMovement.RequireStop(before, actorRef, destination);
        var actor = before.GetActor(actorRef);
        var targets = HealingTargetRules.Resolve(before, actorRef, destination, spell, targetRef);
        Require(Actor == actorRef && Destination == destination && Spell == spell && Item is null);
        Require(actor.IsAlly || Reward is null);
        ValidateState(before, actorRef, destination);
        Require(Reactions.Count == targets.Count && Reactions.Count > 0 && CompletionEffects.Count == 0);
        for (int i = 0; i < targets.Count; i++)
        {
            var target = targets[i]; var reaction = Reactions[i];
            Require(spell.CuresPoison ? reaction == PoisonCureRules.Reaction(actorRef, target, "heal", PoisonCureRules.SpellMask(spell.Spell.Level)) :
                reaction.Actor == actorRef && reaction.Target == target.Actor && reaction.Action == "heal" &&
                reaction.Kind == BattleReactionKind.Recovery && !reaction.Critical && reaction.HpBefore == target.Hp &&
                reaction.HpAfter >= target.Hp && reaction.HpAfter <= target.MaxHp &&
                reaction.Amount == reaction.HpAfter - target.Hp && reaction.MpBefore == target.Mp && reaction.MpAfter == target.Mp &&
                reaction.StatusWrite is null && reaction.ClearedStatus == 0 && !reaction.HasPhysicalAilment);
        }
        // The source enemy HEAL level lookup can approve a cheaper packed key.
        // Its scripted MP reaction then clamps the actual selected cost at zero.
        Require(Sf2HealingRule.CanPay(actor, spell));
        Require(Reward is null || Reward.Actor == actorRef && Reward.Amount > 0);
        uint seed = before.MainSeed;
        // The rule owns draw count, purpose and range. This boundary checks that
        // construction carries only ordered contribution facts and the actual random chain.
        int contributionIndex = 0, accumulated = 0;
        int contributionCap = spell.CuresPoison ? 49 : 25;
        foreach (var effect in ConstructionEffects)
        {
            if (effect.Kind == "healing-exp-contribution")
            {
                Require(contributionIndex < Reactions.Count && effect.Actor == actorRef &&
                    effect.Target == Reactions[contributionIndex].Target && effect.Before == accumulated &&
                    effect.After >= accumulated && effect.After <= contributionCap && effect.RandomRange is null && effect.RandomValue is null);
                accumulated = checked((int)effect.After!.Value); contributionIndex++; continue;
            }
            Require(effect.Kind.StartsWith("rng-", StringComparison.Ordinal) && effect.Kind.Length > 4 &&
                effect.Actor == actorRef && effect.Target is null && effect.RandomRange is not null);
            var draw = BattleRandom.NextMain(seed, effect.RandomRange!.Value);
            Require(effect.Before == seed && effect.After == draw.After &&
                effect.RandomValue == draw.Value);
            seed = draw.After;
        }
        Require(contributionIndex == 0 || contributionIndex == Reactions.Count);
        Require(Prepared.MainSeed == seed);
    }

    private void ValidateAttackSpell(EngineBattleState before, ActorRef actor, MapPosition destination,
        AttackSpellDefinition spell, ActorRef center, int firstDraw = 0)
    {
        var targets = Sf2AttackSpellAction.ResolveTargets(before, actor, destination, spell, center, Side);
        var caster = before.GetActor(actor);
        bool earnsExp = caster.IsAlly && BurstRockResolution.Survives(caster, Reactions, Explosions);
        Require(Spell is null && Item is null && AttackSpell == spell && CompletionEffects.Count == 0 &&
            Reactions.Count == targets.Count && Reactions.Count > 0 &&
            (earnsExp ? Reward is { Actor: var recipient } && recipient == actor : Reward is null));
        var inventory = before;
        int cursor = firstDraw;
        var taros = before.Definition.TarosEffectiveness;
        bool ineffective = !spell.IsInstantDeath && taros?.IsTaros(targets[0]) == true;
        for (int i = 0; i < targets.Count; i++)
        {
            var target = targets[i]; var reaction = Reactions[i];
            Require(reaction.Actor == actor && reaction.Target == target.Actor &&
                reaction.Action == (AttackItem is null ? "attack-spell" : "attack-item") &&
                reaction.HpBefore == target.Hp && reaction.MpBefore == target.Mp && reaction.MpAfter == target.Mp &&
                reaction.StatusWrite == target.Status && !reaction.HasPhysicalAilment);
            bool blocked = ineffective && taros!.IsTaros(target);
            int criticalDraws = spell.CriticalRange == 0 ? 0 : 1;
            int varianceDraws = blocked || BurstRock.IsRock(target) ? 0 : 2;
            int drawCount = spell.IsInstantDeath ? 1 : criticalDraws + varianceDraws;
            var draws = ConstructionEffects.Skip(cursor).Take(drawCount).ToArray();
            Require(draws.Length == drawCount && draws.All(e => e.Actor == actor && e.Target == target.Actor));
            if (spell.IsInstantDeath)
            {
                var draw = draws[0];
                Require(draw.Kind == "rng-desoul" && draw.RandomRange == 8 && draw.RandomValue.HasValue);
                bool hit = AttackSpellDefinition.InstantDeathSucceeds(target, draw.RandomValue!.Value);
                Require(reaction.Kind == (hit ? BattleReactionKind.InstantDeath : BattleReactionKind.Ineffective) &&
                    reaction.HpAfter == (hit ? 0 : target.Hp) && reaction.Amount == 0 && !reaction.Critical);
            }
            else
            {
                Require(reaction.Kind == (blocked ? BattleReactionKind.Ineffective : BattleReactionKind.Damage) &&
                    (blocked ? reaction.Amount == 0 && !reaction.Critical : reaction.Amount >= 1) &&
                    reaction.HpAfter == Math.Max(0, target.Hp - reaction.Amount) &&
                    (criticalDraws == 0 || draws[0].Kind == "rng-spell-critical" && draws[0].RandomRange == spell.CriticalRange) &&
                    reaction.Critical == (!blocked && criticalDraws != 0 && draws[0].RandomValue == 0) &&
                    draws.Skip(criticalDraws).All(e => e.Kind == "rng-spell-variance"));
            }
            BattleOffense.RequireDeathAccounting(before, reaction);
            cursor += drawCount;
            uint seed = draws.Length == 0 ? inventory.MainSeed : checked((uint)draws[^1].After!.Value);
            var dropped = EnemyItemDropRules.Prepare(inventory.With(mainSeed: seed),
                actor, target.Actor, reaction.HpAfter == 0);
            Require(reaction.Receipt == dropped.Receipt && ConstructionEffects.Skip(cursor).Take(dropped.Effects.Count).SequenceEqual(dropped.Effects));
            cursor += dropped.Effects.Count; inventory = dropped.Battle;
        }
        if (EquipmentUse is not null)
        {
            inventory = ValidateWear(inventory, inventory.GetActor(actor), inventory.MainSeed, ref cursor);
        }
        else if (AttackItem is not null)
        {
            int slot = AttackItemSlot!.Value;
            var holder = inventory.GetActor(actor);
            Require(cursor < ConstructionEffects.Count &&
                ConstructionEffects[cursor] == new BattleEffect("item-consumed", actor, holder.SourceLoadout!.Items[slot], slot));
            cursor++;
            var paid = BattleEquipment.RemoveItem(holder, slot);
            inventory = inventory.With(actors: inventory.Actors.Select(unit => unit.Actor == actor ? paid : unit));
        }
        cursor = BurstRockResolution.Validate(this, before, cursor);
        Require(ConstructionEffects.Skip(cursor).All(e => e.Actor == actor &&
            (e.Kind is "rng-exp-plus" or "rng-exp-minus" or "spell-exp-contribution" or "gold")));
        bool paysGold = (Explosions.Count == 0 || earnsExp) && Reactions.Any(r => BattleOffense.PaysGold(before, r));
        Require(paysGold || Prepared.Gold == before.Gold);
        ValidateState(before, actor, destination, allowGold: paysGold, inventory: inventory);
        ValidateReward(before, earnsExp ? actor : null);
        ValidateRandom(before, _ => true);
    }

    private void ValidateSupport(EngineBattleState before, ActorRef actor, MapPosition destination,
        SupportSpellDefinition spell, ActorRef center)
    {
        var targets = Sf2SupportSpellAction.Targets(before, actor, destination, spell, center);
        Require(SupportSpell == spell && Spell is null && AttackSpell is null && Item is null &&
            CompletionEffects.Count == 0 && Reactions.Count == (spell.AbsorbsMp ? 2 : targets.Count) && Reactions.Count > 0 &&
            (before.GetActor(actor).IsAlly ? Reward is { Actor: var recipient } && recipient == actor : Reward is null));
        int cursor = 0;
        Dictionary<ActorRef, ushort> writes = [];
        if (spell.AbsorbsMp)
        {
            Require(EquipmentUse is not null && targets.Count == 1);
            var target = targets[0];
            int roll = TakeRoll(target.Actor, "rng-mp-absorb", 3);
            Require(Reactions.SequenceEqual(SupportSpellDefinition.MpTransfer(before.GetActor(actor), target, roll)));
        }
        else for (int i = 0; i < targets.Count; i++)
        {
            var target = targets[i]; var reaction = Reactions[i];
            var (reactionWord, constructionWord) = spell.Resolve(target, kind => TakeRoll(target.Actor, kind, 8));
            if (constructionWord.HasValue) writes.Add(target.Actor, constructionWord.Value);
            Require(reaction.Actor == actor && reaction.Target == target.Actor && reaction.Action == (EquipmentUse is null ? "support-spell" : "item-use") &&
                reaction.Kind == (reactionWord.HasValue ? BattleReactionKind.Status : BattleReactionKind.Ineffective) &&
                reaction.HpBefore == target.Hp && reaction.HpAfter == target.Hp && reaction.MpBefore == target.Mp &&
                reaction.MpAfter == target.Mp && !reaction.Critical && reaction.Amount == 0 &&
                reaction.StatusWrite == reactionWord &&
                !reaction.HasPhysicalAilment);
        }
        EngineBattleState? inventory = null;
        if (EquipmentUse is not null)
        {
            var owner = before.GetActor(actor);
            if (writes.TryGetValue(actor, out ushort word)) owner = owner.With(status: word);
            uint seed = cursor == 0 ? before.MainSeed : (uint)ConstructionEffects[cursor - 1].After!.Value;
            inventory = ValidateWear(before, owner, seed, ref cursor);
        }
        Require(ConstructionEffects.Skip(cursor).All(e => e.Actor == actor && e.Target is null &&
            e.Kind is "rng-exp-plus" or "rng-exp-minus"));
        ValidateState(before, actor, destination, inventory: inventory, statusWrites: writes);
        ValidateReward(before, actor);
        ValidateRandom(before, _ => true);

        int TakeRoll(ActorRef target, string kind, int range)
        {
            Require(cursor < ConstructionEffects.Count);
            var draw = ConstructionEffects[cursor++];
            Require(draw.Kind == kind && draw.Actor == actor && draw.Target == target &&
                draw.RandomRange == range && draw.RandomValue.HasValue);
            return draw.RandomValue!.Value;
        }
    }

    private EngineBattleState ValidateWear(EngineBattleState inventory, BattleActorState owner, uint seed, ref int cursor)
    {
        var use = EquipmentUse!;
        Require(use.Slot >= 0 && use.Slot < owner.SourceLoadout!.Items.Count && owner.SourceLoadout.Items[use.Slot] == use.Word);
        List<BattleEffect> expected = [];
        var wear = EquipmentItemUse.Apply(use.Slot, owner, seed, expected);
        Require(wear.Use == use && ConstructionEffects.Skip(cursor).Take(expected.Count).SequenceEqual(expected));
        cursor += expected.Count;
        return inventory.With(actors: inventory.Actors.Select(actor => actor.Actor == owner.Actor ? wear.Owner : actor));
    }

    internal EngineBattleState ApplyReaction(EngineBattleState current, BattleReaction reaction)
    {
        if (reaction.Kind is BattleReactionKind.Dodge or BattleReactionKind.Ineffective) return current;
        var target = current.GetActor(reaction.Target);
        var changed = reaction.Kind == BattleReactionKind.Resource ? target.With(mp: reaction.MpAfter) : ApplyTargetReaction(target, reaction);
        return current.With(actors: current.Actors.Select(actor => actor.Actor == reaction.Target ? changed : actor));
    }

    private BattleActorState ApplyTargetReaction(BattleActorState target, BattleReaction reaction)
    {
        if (reaction.Action == "burst-rock") return target.With(hp: reaction.PlaybackHp);
        var pack = Spell?.CuresPoison == true && CurseRules.Present(reaction.ClearedStatus) && target.SourceLoadout is { } worn
            ? BattleEquipment.RemoveCurse(target.Definition, worn) : null;
        byte? attack = pack is null ? null : BattleEquipment.Attack(target.Definition, target.Progress,
            pack, reaction.StatusWrite ?? target.Status);
        // The caster cost was already applied, including for a self-targeted cure.
        byte mp = Spell is null && AttackSpell is null && SupportSpell is null ? reaction.MpAfter : target.Mp;
        return target.With(hp: reaction.PlaybackHp, mp: mp, attack: attack,
            status: reaction.StatusWrite, sourceLoadout: pack, refreshStats: true);
    }

    internal EngineBattleState ApplySleep(EngineBattleState current, BattleReaction reaction) =>
        reaction.InflictedSleep is not { } status ? current : current.With(actors: current.Actors.Select(actor =>
            actor.Actor == reaction.Target ? actor.With(status: status, refreshStats: true) : actor));

    internal EngineBattleState ApplySlow(EngineBattleState current, BattleReaction reaction) =>
        reaction.InflictedSlow is not { } status ? current : current.With(actors: current.Actors.Select(actor =>
            actor.Actor == reaction.Target ? actor.With(status: status, refreshStats: true) : actor));

    internal EngineBattleState ApplyMuddle(EngineBattleState current, BattleReaction reaction) =>
        reaction.InflictedMuddle is not { } status ? current : current.With(actors: current.Actors.Select(actor =>
            actor.Actor == reaction.Target ? actor.With(status: status, refreshStats: true) : actor));

    internal EngineBattleState ApplyStun(EngineBattleState current, BattleReaction reaction) =>
        reaction.InflictedStun is not { } status ? current : current.With(actors: current.Actors.Select(actor =>
            actor.Actor == reaction.Target ? actor.With(status: status, refreshStats: true) : actor));

    internal EngineBattleState ApplyPoison(EngineBattleState current, BattleReaction reaction) =>
        reaction.InflictedPoison is not { } status ? current : current.With(actors: current.Actors.Select(actor =>
            actor.Actor == reaction.Target ? actor.With(status: status, refreshStats: true) : actor));

    internal EngineBattleState ApplySilence(EngineBattleState current, BattleReaction reaction) =>
        reaction.InflictedSilence is not { } status ? current : current.With(actors: current.Actors.Select(actor =>
            actor.Actor == reaction.Target ? actor.With(status: status, refreshStats: true) : actor));

    internal EngineBattleState ApplySpellCost(EngineBattleState current) =>
        AttackItemSlot.HasValue || EquipmentUse is not null ? current : current.With(actors: current.Actors.Select(actor => actor.Actor == Actor
            ? actor.With(mp: (byte)Math.Max(0, actor.Mp - (Silenced?.MpCost ?? Spell?.MpCost ?? AttackSpell?.MpCost ?? SupportSpell!.MpCost)), status: CasterCostStatus, refreshStats: true) : actor));

    internal (EngineBattleState Battle, IReadOnlyList<BattleEffect> Effects) ApplyReward(EngineBattleState current, IBattleProgressionRule rule)
    {
        var credit = CreditReward(current, rule);
        var growth = ApplyGrowth(credit.Battle, rule);
        return (growth.Battle, Array.AsReadOnly<BattleEffect>([.. credit.Effects, .. growth.Effects]));
    }

    internal (EngineBattleState Battle, IReadOnlyList<BattleEffect> Effects) CreditReward(EngineBattleState current, IBattleProgressionRule rule)
    {
        if (Reward is not { } reward) return (current, Array.Empty<BattleEffect>());
        var result = BattleProgressionRules.Credit(rule, current.GetActor(reward.Actor), reward.Amount);
        return (current.With(actors: current.Actors.Select(row => row.Actor == reward.Actor ? result.Actor : row)), result.Effects);
    }

    internal (EngineBattleState Battle, IReadOnlyList<BattleEffect> Effects) ApplyGrowth(EngineBattleState current, IBattleProgressionRule rule)
    {
        if (Reward is not { } reward) return (current, Array.Empty<BattleEffect>());
        var result = BattleProgressionRules.Grow(rule, current.GetActor(reward.Actor), current.MainSeed, current.Definition.Poison);
        return (current.With(mainSeed: result.Seed, actors: current.Actors.Select(row => row.Actor == reward.Actor ? result.Actor : row)), result.Effects);
    }

    internal ActorRef? FirstAlly => Reactions.Count == 0 ? (Prepared.GetActor(Actor).IsAlly ? Actor : null) : Prepared.GetActor(Reactions[0].Actor).IsAlly
        ? Reactions[0].Actor : Prepared.GetActor(Reactions[0].Target).IsAlly ? Reactions[0].Target : null;
}
