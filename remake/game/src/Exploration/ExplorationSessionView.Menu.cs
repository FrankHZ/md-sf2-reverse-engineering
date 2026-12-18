using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter.Exploration;

public sealed partial class ExplorationSessionView
{
    // Prepare the selected texture set before preference publication; toggles retain borrowed handles.
    internal void PrepareGraphics(string mode)
    {
        if (_session is null) return;
        _partyStatus.PrepareGraphics(_session);
        if (_session.Current.Exploration is { } field) _presentation?.PrepareGraphicsRasters(field.Map, mode);
    }
    internal void PublishGraphics()
    {
        if (_session is null) return;
        _partyStatus.Present(_session, _input);
        QueueRedraw();
    }

    private FieldMenuView _fieldMenu = null!;
    private FieldGuidanceView _guidance = null!;
    private bool _fieldMenuActive;
    internal bool SystemMenuBase => _session?.Current.HasOrdinaryFieldTime == true && !PartyMenuOpen && !_battleMounted;
    internal bool MenuBack => PartyMenuOpen || ServiceActive;
    private bool CanOpenFieldMenu => _session?.Current.CanWaitAtInput == true && !_battleMounted && !_partyStatus.Open &&
        !_handedOff && !_battleHandoffPending && !MenuEntryPending && PresentationFailure is null;
    private void BeginFieldMenu()
    {
        if (!CanOpenFieldMenu) return;
        _fieldMenuActive = true; _worldPointer.Suspend(); SuspendPacing(); _movementHold.Clear(_input); CancelFieldWait(); _returnFeedback.Dismiss();
        _tickTime = 0; _resumeAutomatic = true; _fieldMenu.Begin(); Present();
    }

    internal bool OpenPreviewFieldMenu(bool party)
    {
        if (_partyStatus.Open)
        {
            if (party) return true;
            HandleAction(GameAction.Cancel);
            return false;
        }
        if (!_fieldMenu.Open)
        {
            if (!CanOpenFieldMenu) return false;
            BeginFieldMenu();
        }
        if (party) ChooseFieldMenu(0);
        return true;
    }
    private void CloseFieldMenu()
    {
        _fieldMenuActive = false; _worldPointer.Suspend(); _fieldMenu.HideMenu(); _partyStatus.Hide();
        _tickTime = 0; _resumeAutomatic = true; _skipRequiresRelease = true;
        _movementHold.Clear(_input); CancelFieldWait(); Present();
    }
    private void ChooseFieldMenu(int index)
    {
        if (_session?.Current.CanWaitAtInput != true) { CloseFieldMenu(); return; }
        if (index == FieldMenuView.DepotIndex)
        {
            Send(new OpenAdventureDepot(), recoverable: true);
            return;
        }
        if (index == 3)
        {
            if (!_session.CanSearch) return;
            CloseFieldMenu(); Send(new Search()); return;
        }
        if (_session.QueryPartyDetails() is not { } party || index != 0 && !party.Members.Any(member => _session.QueryFieldActions(member.Carried.Actor).Error is null)) return;
        _fieldMenu.HideMenu();
        _partyStatus.Begin(_session, _input, index == 1 ? "magic" : index == 2 ? "item" : "actions");
        Present();
    }
    private void PresentFieldMenu()
    {
        var guidance = _input.Settings.ModernGuidance ? _session!.QueryFieldGuidance() : null;
        var player = _session!.Current.Exploration?.PlayerEntity;
        _fieldMenu.ProtectSubject(player is null ? null : UI.PresentationCanvas.WorldRectToUi(GetViewportRect(), new Godot.Rect2(
            (new Godot.Vector2(player.Motion.X, player.Motion.Y) / 16 - WorldViewport.Origin) * 4, new(96, 96)).Grow(24)));
        bool inDepot = _session.Current.Story.Wait is CaravanWait { FromAdventure: true };
        if (inDepot && _fieldMenu.Open) _fieldMenu.HideMenu();
        if (_fieldMenuActive && (!inDepot && !_session.Current.CanWaitAtInput || PresentationFailure is not null))
        { _fieldMenuActive = false; _fieldMenu.HideMenu(); _partyStatus.Hide(); _resumeAutomatic = true; }
        if (_fieldMenuActive && !inDepot && !_partyStatus.Open && !_fieldMenu.Open) _fieldMenu.Begin();
        var party = _session!.QueryPartyDetails();
        bool preparation = party?.Members.Any(member => _session.QueryFieldActions(member.Carried.Actor).Error is null) == true;
        _fieldMenu.Present(_input, _session.Definition.Exploration?.Visuals, CanOpenFieldMenu && !_fieldMenuActive,
            party is not null, preparation, _session.CanSearch,
            _fieldMenu.Open ? _session.AdventureDepot : DepotEntry.Unavailable, ChooseFieldMenu, CloseFieldMenu);
        _guidance.Present(_session, guidance, WorldViewport, _session.Current.Exploration,
            !_partyStatus.Open && !_battleMounted && !MenuEntryPending &&
            !_handedOff && !_battleHandoffPending && PresentationFailure is null && CanProcess(),
            _fieldMenu.OccupiedRect);
    }

    internal void AttachActionBarEntry(Func<(bool Visible, Godot.Rect2 Rect)> readEntry)
    {
        if (_fieldMenu is not null) _fieldMenu.ReadBarEntry = readEntry;
    }

    internal UI.ActionHintSpec ReadActionHintSpec(Action showSystemMenu, bool menuEnabled)
    {
        if (_session is null || _input is null || !IsVisibleInTree() || EndingOwnsView)
            return new(false, [], MenuAction: new("", "", false, false, null));
        if (PresentationFailure is not null)
            return new(true, [], MenuAction: new(_input.MenuBadge(), Localization.GameText.Get("system.entry"),
                Visible: true, Enabled: menuEnabled, OnPressed: showSystemMenu));
        if (NativeMembers is not null)
            return new(false, [], MenuAction: new(_input.MenuBadge(), Localization.GameText.Get("system.entry"), false, false, null));

        var current = _session.Current;
        var menu = new UI.ActionBarButtonSpec(_input.MenuBadge(), Localization.GameText.Get("system.entry"),
            Visible: true, Enabled: menuEnabled, OnPressed: showSystemMenu);
        List<UI.ActionHintItem> items = [];
        string? notice = null;
        UI.ActionBarButtonSpec? secondary = null;

        if (ServiceActive || _fieldMenu.Open || _partyStatus.Open)
        {
            items.Add(new(_input.VerticalMoveBadge(), Localization.GameText.Get("actionbar.select")));
            items.Add(new(_input.ConfirmBadge(), Localization.GameText.Get("actionbar.confirm")));
            if (_partyStatus.Open)
            {
                secondary = new UI.ActionBarButtonSpec(_input.CancelBadge(), Localization.GameText.Get("actionbar.back"),
                    Visible: true, Enabled: true, OnPressed: () => HandleAction(GameAction.Cancel));
                menu = new(_input.MenuBadge(), Localization.GameText.Get("system.entry"), Visible: false, Enabled: false, OnPressed: null);
            }
            else
            {
                items.Add(new(_input.CancelBadge(), Localization.GameText.Get("actionbar.back")));
            }
            if (_fieldMenu.ReadingOverflow)
                items.Add(new(_input.HorizontalMoveBadge(), Localization.GameText.Get("actionbar.scroll")));
            else if (ActiveServiceHasScrollableDescription())
                items.Add(new(_input.HorizontalMoveBadge(), Localization.GameText.Get("actionbar.scroll-details")));
        }
        else if (_dialogueView.Panel.IsVisibleInTree())
        {
            bool revealed = TextRevealed;
            if (AutomaticOpeningPlayback)
            {
                items.Add(new(_input.ActionBadge(GameAction.Accelerate), Localization.GameText.Get("actionbar.accelerate")));
            }
            else if (current.Story.Wait is ChoiceWait choice && revealed && !_dialogueView.Panel.MoreBelow &&
                (choice.Work is null || current.CanWaitForChoice))
            {
                items.Add(new(_input.HorizontalMoveBadge(), Localization.GameText.Get("actionbar.select")));
                items.Add(new(_input.ConfirmBadge(), Localization.GameText.Get("actionbar.confirm")));
                items.Add(new(_input.CancelBadge(), Localization.GameText.Get("actionbar.no")));
            }
            else
            {
                bool atInput = current.Story.Wait is DialogueWait or FieldSearchWait or FieldTextWait or W1TextWait || current.CanWaitForText;
                if (!revealed || _dialogueView.Panel.MoreBelow || atInput)
                {
                    string verb = !revealed ? "actionbar.reveal" : _dialogueView.Panel.MoreBelow ? "actionbar.more" : "actionbar.continue";
                    items.Add(new(_input.ConfirmBadge(), Localization.GameText.Get(verb)));
                    if (current.Story.Wait is FieldSearchWait && revealed)
                        items.Add(new(_input.CancelBadge(), Localization.GameText.Get("actionbar.back")));
                }
                else
                {
                    notice = Localization.GameText.Get("story.in-progress");
                }
            }
            if ((CanRequestDialogueSkip || BattleEntrySkip.Eligible(current)) && current.Story.SegmentSkip is null && current.Story.EntrySkip is null)
                items.Add(new(_input.CancelBadge(gameplayEntry: true), Localization.GameText.Get("actionbar.skip")));
            if (current.Story.SegmentSkip is not null) notice = Localization.GameText.Get("story.skipping-segment");
            else if (current.Story.EntrySkip is not null) notice = Localization.GameText.Get("story.skipping");
        }
        else if (current.CanWaitAtInput && !_battleMounted)
        {
            items.Add(new(_input.MoveBadge(), Localization.GameText.Get("actionbar.move")));
            if (_session.QueryExplorationInteraction(out bool isCaravan) is not null)
                items.Add(new(_input.ConfirmBadge(), Localization.GameText.Get(isCaravan ? "actionbar.caravan" : "actionbar.talk")));
            else if (_session.CanSearch)
                items.Add(new(_input.ConfirmBadge(), Localization.GameText.Get("actionbar.search")));
            if (CanAccelerate)
                items.Add(new(_input.ActionBadge(GameAction.Accelerate), Localization.GameText.Get("actionbar.accelerate")));
            if (!string.IsNullOrWhiteSpace(_dialogueView.ReturnNotice)) notice = _dialogueView.ReturnNotice;
            if (CanOpenFieldMenu && !_fieldMenuActive && _fieldMenu.AssetError is null)
                secondary = new UI.ActionBarButtonSpec(_input.CancelBadge(gameplayEntry: true),
                    Localization.GameText.Get("field-menu.title"), Visible: true, Enabled: true, OnPressed: BeginFieldMenu);
        }
        else if (!_battleMounted || BattleEntrySkip.Eligible(current))
        {
            notice = !string.IsNullOrWhiteSpace(_dialogueView.StatusNotice) ? _dialogueView.StatusNotice : null;
            if (BattleEntrySkip.Eligible(current) && current.Story.EntrySkip is null)
                items.Add(new(_input.CancelBadge(gameplayEntry: true), Localization.GameText.Get("actionbar.skip")));
            if (CanAccelerate)
                items.Add(new(_input.ActionBadge(GameAction.Accelerate), Localization.GameText.Get("actionbar.accelerate")));
        }

        return new(true, items, notice, secondary, menu);
    }

    private bool ActiveServiceHasScrollableDescription()
    {
        if (FindChild("FieldUi", false, false) is not { } ui) return false;
        foreach (var node in ui.FindChildren("*", "VBoxContainer", true, false))
            if (node is UI.ItemDescriptionView desc && desc.CanScroll)
                return true;
        return false;
    }
}
