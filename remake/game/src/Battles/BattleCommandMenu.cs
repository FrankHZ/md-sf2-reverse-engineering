using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Page = Sf2.Remake.GodotAdapter.Battles.BattleDecisionPage;

namespace Sf2.Remake.GodotAdapter.Battles;

// Renders the decision and reports hits against the actual control geometry.
internal sealed partial class BattleCommandMenu : Control
{
    private readonly BattleMenuLayout _layout = new() { Name = "Layout" };
    private readonly MenuPointer _pointer = new();
    private BattleSceneDefinition? _content;
    private ScenarioDefinition? _definition;
    internal bool Covers(Vector2 point) => _layout.Covers(point);
    internal bool DescriptionCanScroll => _layout.DescriptionCanScroll;
    internal void AvoidSubject(Rect2 rectangle) => _layout.AvoidSubject(rectangle);
    internal void ReadDescription(GameAction direction) => _layout.ReadDescription(direction == GameAction.Left ? -80 : 80);

    public override void _EnterTree() => GetWindow().MouseExited += ExitPointer;

    public override void _Ready()
    {
        _layout.InvalidatePointer = CancelPointer;
        MouseFilter = MouseFilterEnum.Ignore; AddChild(_layout);
    }
    internal void Arrange(Vector2 size)
    {
        if (Size != size) CancelPointer();
        Size = size;
        _layout.Arrange(size);
    }
    internal void ConfigureAssets(BattleSceneDefinition? content, ScenarioDefinition definition, InputSettings settings)
    {
        _content = content; _definition = definition;
        Icons.Preferences = settings;
        _layout.ConfigureAssets(content);
    }
    internal UI.IdentityIcons Icons => _layout.Icons;
    internal void SuspendPointer(bool keyboard = false)
    {
        if (keyboard) { _pointer.Cancel(); _pointer.ResetHover(); }
        else { _pointer.Suspend(); _layout.StopFocusEmphasis(); }
        _layout.ClearCommandPointer();
    }
    private void CancelPointer()
    {
        _pointer.Cancel();
        _layout.ClearCommandPointer();
    }
    private void ExitPointer()
    {
        CancelPointer();
        _pointer.ResetHover();
    }
    public override void _Process(double delta)
    {
        bool captured = _pointer.PressedId is not null;
        _pointer.ReleaseIfNeutral();
        if (captured && _pointer.PressedId is null) _layout.ClearCommandPointer();
    }
    public override void _Notification(int what)
    {
        if (what == NotificationPaused || what == NotificationUnpaused || what == NotificationVisibilityChanged && !IsVisibleInTree())
            SuspendPointer();
    }
    public override void _ExitTree()
    {
        GetWindow().MouseExited -= ExitPointer;
        _layout.StopFocusEmphasis();
    }

    internal (string Id, bool Activate)? ReadPointer(InputEventMouse input, BattleDecision decision)
    {
        if (!decision.Visible || decision.Moving) return null;
        if (input is InputEventMouseMotion motion)
        {
            bool moved = _pointer.Moved(motion);
            _layout.PresentCommandPointer(motion.Position, _pointer.PressedId);
            return moved && _layout.Hit(motion.Position).Id is { } id ? (id, false) : null;
        }
        if (input is not InputEventMouseButton button) return null;
        if (button.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            CancelPointer();
            if (button.Pressed) _layout.Wheel(button.Position, button.ButtonIndex == MouseButton.WheelUp ? -80 : 80);
            return null;
        }
        if (button.ButtonIndex is not (MouseButton.Left or MouseButton.Right))
        {
            CancelPointer();
            return null;
        }
        var hit = button.ButtonIndex == MouseButton.Right ? ("Back", GetGlobalRect()) : _layout.Hit(button.Position);
        var activated = _pointer.Read(button, hit.Item1, hit.Item2, decision.PointerBoundary);
        _layout.PresentCommandPointer(button.Position, _pointer.PressedId);
        return activated is not null ? (activated, true) : null;
    }

    internal void ShowRound(SessionSnapshot current)
    {
        string round = GameText.Get("battle.context", current.Battle.Round);
        _layout.Context.Text = current.Story.FairyWoods.Seconds is int time
            ? $"{round} · {GameText.TrialTime(time)}" : round;
    }

    internal void Present(BattleDecision decision, SessionFailure? failure, GameInput input, BattleActingStatus? acting)
    {
        Visible = decision.Visible;
        if (!Visible) return;
        var current = decision.Snapshot;
        var page = decision.Page;
        var command = decision.Command;
        bool moving = decision.Moving;
        bool targetPage = decision.Targeting;
        bool mainPage = !moving && page == Page.Main;
        bool list = decision.IsList;
        bool commit = page == Page.Commit;
        bool search = current.Selection?.Stage == BattleSelectionStage.SearchCommitReady;
        var offers = decision.Offers(command);
        int row = decision.Row;

        _layout.Actor.PresentActing(targetPage ? null : acting);
        var candidate = decision.Candidate is { } targetRef ? current.Battle.GetActor(targetRef) : null;
        _layout.Target.Present(candidate, candidate is null ? "" : BattleCharacterNames.Resolve(candidate, _content, current.Story),
            _definition?.PrivateDefinitions is not null);
        ShowRound(current);
        _layout.Terrain.Visible = !targetPage && acting is not null;
        if (_layout.Terrain.Visible) _layout.Terrain.Present(acting!.Land);
        for (int i = 0; i < _layout.Commands.Length; i++)
        {
            var button = _layout.Commands[i];
            var commandRow = (BattleCommandRow)i;
            button.CaptionOverride = commandRow == BattleCommandRow.Stay && decision.Search ? "battle.command.search" : null;
            button.RefreshCaption();
            button.SetSelection(mainPage && command == commandRow, input.Settings);
            button.Available = decision.CommandAvailable(commandRow);
        }
        var rows = list ? offers : [];
        _layout.ShowRows(rows.Select((option, i) => decision.OpensLevels(i)
                ? SpellGroupLabel(decision.SpellGroups[i]) : OptionLabel(option, current)).ToArray(),
            rows.Select((option, i) => page == Page.Spells ? decision.SpellGroups[i].Any(level => level.Enabled) : option.Enabled).ToArray(),
            row, list, rows.Select(option => OptionIcon(option, current)).ToArray());
        _layout.Heading.Text = moving ? GameText.Get("battle.position") : page switch
        {
            Page.Spells when offers.Length > 0 && decision.OpensLevels(row) => OptionLabel(offers[row], current),
            Page.Spells or Page.Magic => GameText.Get("battle.magic"),
            Page.Items => GameText.Get("battle.items"),
            Page.Target => GameText.Get("battle.choose-target"),
            Page.Commit => GameText.Get(search ? "battle.search-confirm" : "battle.stay-here"),
            _ => _layout.Commands[(int)command].Caption,
        };
        bool canCycle = decision.Targets.Length > 0;
        bool canConfirm = decision.Confirmation is not null;

        string description;
        if (moving) description = GameText.Get("battle.move-detail");
        else if (targetPage)
        {
            var selected = decision.SelectedAction;
            description = selected is null ? "" : selected.Action.Spell is not null
                ? DisplayNames.Action(selected, current) : OptionLabel(selected, current);
            if (!canCycle) description += "\n" + GameText.Get("battle.no-target");
            else if (!canConfirm) description += "\n" + GameText.Get("battle.target-invalid");
        }
        else if (commit) description = GameText.Get(search ? "battle.search-detail" : "battle.stay-detail");
        else if (command == BattleCommandRow.Stay) description = GameText.Get(decision.Search ? "battle.search-detail" : "battle.stay-detail");
        else if (list && offers.Length > 0) description = page == Page.Items
            ? DescribeItem(offers[row], current.Selection!.Actor, current)
            : SpellDescriptions.Read(offers[row].SpellDescription!);
        else if (offers.Length == 0) description = GameText.Get(command switch
        {
            BattleCommandRow.Magic => "battle.no-magic",
            BattleCommandRow.Item => "battle.no-items",
            _ => "battle.no-target",
        });
        else description = !offers.Any(offer => offer.Enabled) && offers[0].Reason is { } reason ? Unavailable(reason)
            : mainPage ? GameText.Get(command switch
            {
                BattleCommandRow.Magic => "battle.magic-detail",
                BattleCommandRow.Item => "battle.item-detail",
                _ => "battle.attack-detail",
            }) : "";
        if (!moving && decision.Choices.Failure is { } queryFailure) description = Unavailable(queryFailure);
        if (failure is not null && failure != decision.Choices.Failure) description += "\n" + Unavailable(failure);
        string fallback = GameText.Fallback("battle.", includeKey: true);
        _layout.PresentDetail(description + (targetPage || fallback.Length == 0 ? "" : "\n" + fallback),
            (current.SessionId, current.Selection?.Actor, moving, page, command, row));
        _layout.ShowNavigation(!moving, canCycle, targetPage || commit, canConfirm);
        _layout.ShowDecision(targetPage, mainPage, moving || mainPage || list || targetPage);
    }

    private string? OptionIcon(BattleActionChoice option, SessionSnapshot current) => _definition?.PrivateDefinitions is null ? null : option.Action.Spell is { } spell
        ? UI.IdentityIcons.Spell(_definition!, spell) : option.Action.ItemSlot is { } slot && current.Selection is { } selection
            ? UI.IdentityIcons.Item(current.Battle.GetActor(selection.Actor).SourceLoadout!.Items[slot]) : null;

    private static string SpellGroupLabel(BattleActionChoice[] levels)
    {
        var first = levels[0].Action.Spell!.Value;
        var last = levels[^1].Action.Spell!.Value;
        return $"{DisplayNames.Spell(first)}  Lv.{first.Level}–{last.Level}  ›";
    }

    private string OptionLabel(BattleActionChoice option, SessionSnapshot current)
    {
        string name = DisplayNames.Action(option, current);
        string label = option.Action.ItemSlot is { } slot ? $"{slot + 1}. {name}" : name;
        if (option.SpellDescription?.MpCost is { } mp) label += $" · {mp} MP";
        return label + (option.Enabled ? "" : GameText.Get("battle.unavailable-tag"));
    }
    private string DescribeItem(BattleActionChoice option, ActorRef actor, SessionSnapshot current)
    {
        var owner = current.Battle.GetActor(actor);
        ushort word = owner.SourceLoadout!.Items[option.Action.ItemSlot!.Value];
        var lines = new List<string>();
        string effects = ItemDescriptions.Read(_definition!, current, (byte)(word & 127), owner.Definition, (word & 256) != 0);
        if (effects.Length > 0) lines.Add(effects);
        if (option.MinimumRange is { } minimum) lines.Add(GameText.Get("battle.range", minimum, option.MaximumRange!));
        if (option.Reason is { } reason) lines.Add(GameText.BattleRecovery(reason));
        return string.Join("\n", lines);
    }

    private static string Unavailable(SessionFailure reason) => GameText.BattleFailure(reason);
    internal object Observe(BattleDecision? decision) => new
    {
        page = (decision?.Page ?? Page.Main).ToString(), command = (int)(decision?.Command ?? BattleCommandRow.Attack),
        row = decision?.Row ?? 0, candidate = decision?.Candidate?.Value, visible = Visible, layout = _layout.Observe(),
    };
}
