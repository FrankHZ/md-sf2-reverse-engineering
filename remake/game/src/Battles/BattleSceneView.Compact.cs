using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Battles;

internal sealed partial class BattleSceneView
{
    private bool _compactAction;
    private bool Compact => _compactAction && _state is { IsFieldDeath: false, IsAfterTurnNotice: false };
    internal bool KeepsBoardVisible => Compact || _state is not { IsFieldDeath: false, IsAfterTurnNotice: false };

    private readonly BattleMapFeedback _feedback = new() { Name = "MapFeedback" };

    // Keep compact playback on the participant instead of drifting back to map center
    // between reactions. The setting is sampled at the start of the action only.
    private bool UseCompact(BattleSceneState state) =>
        _state is null || state.Phase == BattleScenePhase.Initialize ? !_settings.BattleAnimations : _compactAction;

    internal MapPosition? CompactFocus(BattleSceneState? state)
    {
        if (state is not { IsFieldDeath: false, IsAfterTurnNotice: false, Target: { } target } || !UseCompact(state))
            return null;
        return _feedback.Cell ?? _session.Current.Battle.GetActor(target).Position;
    }

    private static bool HasHpNumber(BattleSceneState state) => state.ReactionKind switch
    {
        "Damage" => !state.IsCutoff,
        "CurseRecoil" => true,
        "Recovery" => state.Item?.Effect != HealingItemEffect.RestoreMp,
        _ => false,
    };

    private bool AutomaticResult(BattleSceneState state) => Compact &&
        state.Phase == BattleScenePhase.ResultMessage && HasHpNumber(state) &&
        !state.Critical && !state.IsCurseRecoil;

    // Null leaves ownership with the reader. Zero retires a redundant line as
    // soon as its token permits. Only named battle notices can run on the clock.
    private double? CompactDuration(BattleSceneState state)
    {
        if (!Compact) return null;
        if (Suppressed(state) || AutomaticResult(state)) return 0;
        if (IsTimedActionNotice(state)) return 1.2;
        return state.Phase switch
        {
            BattleScenePhase.ActionMessage when state.IsHealingMessage => null,
            BattleScenePhase.ActionMessage when state.ActionKind == "physical-first" ||
                state.Item is { CuresPoison: false, Effect: not HealingItemEffect.RestoreMp } => 0,
            BattleScenePhase.ActionMessage => 0.85,
            BattleScenePhase.ResultMessage or BattleScenePhase.SilencedCastMessage or
                BattleScenePhase.PhysicalInactionMessage or BattleScenePhase.CureStunMessage or
                BattleScenePhase.CureCurseMessage or BattleScenePhase.SlowAgilityMessage or
                BattleScenePhase.SupportDefenseMessage => 1.2,
            BattleScenePhase.DeathMessage => state.IsInstantDeath ? 1.2 : 0,
            BattleScenePhase.ItemDroppedMessage => 0, // The receipt follows on its own token.
            BattleScenePhase.RewardMessage => 1.1,
            BattleScenePhase.GrowthMessage => state.GrowthNotice?.Kind switch
            {
                BattleGrowthNoticeKind.Level => 1.6,
                BattleGrowthNoticeKind.Spell => 2,
                _ => 1,
            },
            BattleScenePhase.GoldMessage => 1,
            _ => null,
        };
    }

    private bool AutomaticMessage(BattleSceneState state) => Compact ? CompactDuration(state).HasValue : Suppressed(state);

    private readonly Label _notice = new()
    {
        Name = "CompactNotice", Visible = false, MouseFilter = MouseFilterEnum.Ignore,
        Size = new(StoryTheme.ActionBarMaxWidth, 0),
        AutoTranslateMode = AutoTranslateModeEnum.Disabled, HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Bottom, AutowrapMode = TextServer.AutowrapMode.WordSmart,
    };

    private void PresentNotice(BattleSceneState state)
    {
        _notice.Text = CompactDuration(state) > 0 ? state.Phase switch
        {
            BattleScenePhase.ActionMessage when !state.IsFlameBreath && !state.UsesAttackItem &&
                state.EquipmentItem is null && (state.Spell?.Spell ?? state.SupportSpell?.Spell ??
                    state.AttackSpell?.Spell ?? state.SilencedSpell) is { } spell =>
                $"{DisplayNames.Spell(spell)} {spell.Level}",
            BattleScenePhase.RewardMessage when _actorCard.ShowsExperienceFor(state.RewardActor) ||
                _targetCard.ShowsExperienceFor(state.RewardActor) => "",
            BattleScenePhase.RewardMessage => $"{ActorName(state.RewardActor!.Value)}   EXP +{state.RewardAmount}",
            _ => Message(state),
        } : "";
        _notice.Visible = _notice.Text.Length > 0;
        _notice.Modulate = state.Phase is BattleScenePhase.RewardMessage or BattleScenePhase.GrowthMessage
            or BattleScenePhase.GoldMessage ? StoryTheme.Selected : Colors.White;
    }

    private static bool IsTimedActionNotice(BattleSceneState state) => state.Phase is
        BattleScenePhase.SleepMessage or BattleScenePhase.SilenceMessage or
        BattleScenePhase.PoisonMessage or BattleScenePhase.StunMessage or BattleScenePhase.MuddleMessage;

    private void PresentCompact(BattleSceneState state)
    {
        if (_session.Definition.PrivateDefinitions is not null && Content is null)
            throw new InvalidOperationException("battle-scene-content-required");
        if (Content is not null && state.Spell?.IsAura == true && state.Healing is null)
            throw new InvalidOperationException("aura-private-presentation-unsupported");

        _sceneBlack.Hide();
        if (state.Phase == BattleScenePhase.Reaction && HasHpNumber(state))
        {
            var cell = _session.Current.Battle.GetActor(state.Target!.Value).Position
                ?? throw new InvalidOperationException("battle-reaction-position");
            bool Occupied(int y) => _session.Current.Battle.Actors.Any(a =>
                a.Position?.X == cell.X && a.Position.Y == y && BattleVisibility.OnBoard(_session.Current, a));
            _feedback.Begin(cell, state.Amount, state.ReactionKind == "Recovery", Occupied(cell.Y - 1), Occupied(cell.Y + 1));
        }
        PresentMessage(state);
        _message.VisibleCharacters = _settings.TextMode == "instant" || !state.RequiresAcknowledgement ||
            state.Phase == BattleScenePhase.ItemReceivedMessage ? -1 : 0;
        PlayResultSound(state);
    }

    private SessionCommand? ConsumeCompact(BattleSceneState state)
    {
        // Preserve source work, including recovery text, before acknowledging a
        // numeric result. Cast and other readers still own their timed input.
        if (state.Healing is { LogicalComplete: false, AtTimedInput: false })
            return new AdvanceSimulation(state.Token);
        var duration = CompactDuration(state);
        if (_elapsed < duration) return null;
        if (state.RequiresAcknowledgement && duration.HasValue)
        {
            _completed = true;
            return new Acknowledge(state.Token);
        }
        if (_feedback.Cell is not null && _elapsed < BattleMapFeedback.Duration) return null;
        if (state.RequiresAcknowledgement)
            return null;

        // This phase has no close-up to await. Its token and cue still belong
        // to the action continuation, including load and sound-fade boundaries.
        _completed = true;
        return new CompletePresentation(state.Token, state.CompletionKind);
    }

    private void PlayResultSound(BattleSceneState state)
    {
        if (state.Phase == BattleScenePhase.Reaction)
        {
            if (state.ReactionKind == "Damage" || state.IsCurseRecoil)
                _audio?.PlayBattleEffect(_session.Current.Battle.GetActor(state.Target!.Value).IsAlly ? 81 : 83);
            if (state.ReactionKind == "Recovery" || _detox.Active && state.ReactionKind == "Status")
                _audio?.PlayBattleEffect(113);
        }
        if (state.GrowthNotice is { Kind: BattleGrowthNoticeKind.Level }) _audio?.PlayBattleEffect(102);
    }

    private void PresentStatus(BattleSceneState state)
    {
        var battle = _session.Current.Battle;
        bool privateStats = _session.Definition.PrivateDefinitions is not null;
        var actor = battle.GetActor(state.Actor);
        var target = !state.IsAfterTurnNotice && state.Target is { } id ? battle.GetActor(id) : null;
        if (state.IsCurseRecoil) target = null;
        // Single-side scenes switch the one status card to Application's displayed combatant.
        if (state.IsBurstRock)
        {
            var displayed = state.DisplayedAlly ?? state.DisplayedEnemy;
            actor = displayed.HasValue ? battle.GetActor(displayed.Value) : null;
            _actorCard.Present(actor, actor is null ? "" : ActorName(actor.Actor), privateStats, state);
            _targetCard.Present(null, "", privateStats);
            ArrangeStatus(state);
            return;
        }
        // A counter or MP transfer can end on the opponent's own card.
        // Restore the credited participant only once the reward is published.
        if (Compact && state.Phase is BattleScenePhase.Reward or BattleScenePhase.RewardMessage or
            BattleScenePhase.GrowthMessage && state.RewardActor is { } recipient && recipient != actor.Actor)
            target = battle.GetActor(recipient);
        if (Compact && actor.Actor == target?.Actor) target = null;
        if (!Compact && (state.Spell is not null || state.Item is not null || state.FriendlySupport ||
            target?.Faction == actor.Faction))
        {
            actor = battle.GetActor(state.DisplayedAlly ?? state.DisplayedEnemy ?? state.Actor);
            target = null;
        }
        _actorCard.Present(actor, ActorName(actor.Actor), privateStats, state);
        _targetCard.Present(target, target is null ? "" : ActorName(target.Actor), privateStats, state);
        ArrangeStatus(state);
    }

    private void ArrangeStatus(BattleSceneState state)
    {
        var ui = PresentationCanvas.UiRect(this);
        var area = PresentationCanvas.MenuArea(ui);
        var reservation = PresentationCanvas.MenuReservation(ui);
        if (_notice.Visible)
        {
            var footer = PresentationCanvas.ActionBarReservation(ui);
            _notice.Size = new(footer.Size.X, 0);
            _notice.Position = new(footer.Position.X, footer.Position.Y - _notice.Size.Y - StoryTheme.GameplayInset);
        }
        Vector2 ClearMenu(Vector2 position, Vector2 size) =>
            new(position.X, PresentationCanvas.ClearMenuTop(new(position, size), reservation));

        Vector2 Place(ActorRef unit, Vector2 size)
        {
            bool recoveryTarget = (state.Spell is not null || state.Item is not null || state.FriendlySupport) && unit != state.Actor;
            bool ally = _session.Current.Battle.GetActor(unit).IsAlly;
            float bottom = _messagePanel.IsVisibleInTree() ? _messagePanel.Position.Y : ui.Size.Y - StoryTheme.GameplayInset;
            if (ally && !recoveryTarget)
                return ClearMenu(new(area.End.X - StoryTheme.GameplayInset - size.X, area.Position.Y + StoryTheme.BelowMenu), size);
            return new(area.Position.X + StoryTheme.GameplayInset, ally ? area.Position.Y + StoryTheme.GameplayInset : MathF.Max(StoryTheme.GameplayInset, bottom - size.Y - 16));
        }
        if (_actorCard.Actor is { } actor) _actorCard.Position = Compact
            ? ClearMenu(new(area.End.X - StoryTheme.GameplayInset - _actorCard.RequestedSize.X, area.Position.Y + StoryTheme.BelowMenu), _actorCard.RequestedSize)
            : Place(actor, _actorCard.RequestedSize);
        if (_targetCard.Actor is { } target) _targetCard.Position = Compact
            ? new(area.Position.X + StoryTheme.GameplayInset, area.Position.Y + StoryTheme.GameplayInset)
            : Place(target, _targetCard.RequestedSize);
        ProjectFeedback();
    }

    internal void ProjectFeedback()
    {
        if (_feedback.Cell is not { } cell) return;
        var ui = PresentationCanvas.UiRect(this);
        var rect = PresentationCanvas.WorldRectToUi(GetViewportRect(), Map.CellRect(cell));
        _feedback.Project(rect, ui, _elapsed, _settings.ReducedFlash);
        if (!_feedback.Visible) return;
        // Only a reaction owns the mark. Its reader has retired, leaving both lower corners free.
        Avoid(_actorCard);
        Avoid(_targetCard);

        void Avoid(BattleStatusCard card)
        {
            if (card.Visible && _feedback.Bounds.Intersects(card.GetRect()))
                card.Position = new(card.Position.X, ui.End.Y - StoryTheme.GameplayInset - card.RequestedSize.Y);
        }
    }
}
