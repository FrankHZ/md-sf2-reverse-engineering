using System.Text.RegularExpressions;
using Sf2.Remake.Content.Localization;
using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Maps;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Field text projection only; the controller retains reveal delivery, input and completion tokens.
internal sealed partial class ExplorationDialogueView : Control
{
    internal StoryDialoguePanel Panel { get; } = new() { Name = "DialoguePanel", JourneyChoices = true };
    internal HBoxContainer MenuEntry { get; } = new() { Name = "FieldMenuShortcut", Alignment = BoxContainer.AlignmentMode.End,
        CustomMinimumSize = new(320, 0), MouseFilter = MouseFilterEnum.Ignore };
    internal Label MenuBinding { get; } = FieldServiceMenu.HintLabel("FieldMenuEntry");
    internal Label MenuTitle { get; } = FieldServiceMenu.ReadingLabel("FieldMenuTitle");
    private readonly Label _operationHint = FieldServiceMenu.HintLabel("Help");
    private ContextHint _context = null!;
    internal void HideContextHint() => _context.Hide();
    internal Label ActiveHint => Panel.Visible ? Panel.Hint : _operationHint;
    private Label _dialogue => Panel.Body;
    private TextWindow? _textWindow;
    private bool _fieldTextProjection;
    private FieldTextWait? _displaySpan;
    private byte _portraitFlags;
    internal string EffectiveLocale { get; private set; } = "en";
    internal string? FallbackReason { get; private set; }
    internal double Revealed { get; set; }
    internal string ReturnNotice { get; set; } = "";
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); MouseFilter = MouseFilterEnum.Ignore;
        MenuEntry.AddThemeConstantOverride("separation", 12);
        MenuBinding.AutowrapMode = MenuTitle.AutowrapMode = TextServer.AutowrapMode.Off;
        MenuEntry.AddChild(MenuBinding); MenuEntry.AddChild(MenuTitle);
        _context = new ContextHint { Name = "ContextHint", Action = MenuEntry, OperationHint = _operationHint, UseMenuArea = true };
        _context.Text.Name = "ContextBody";
        AddChild(Panel); AddChild(_context);
        _dialogue.AutoTranslateMode = AutoTranslateModeEnum.Disabled;
    }
    internal void Present(GameSession session, GameInput input, WorldViewportLayout viewport, bool battleMounted, bool revealed, bool canAccelerate, bool automaticOpening, bool canSkipDialogue)
    {
        var current = session.Current;
        var namedWindow = current.Story.TextWindow as OpenTextWindow;
        Panel.SetSpeaker(namedWindow?.DisplayMemberName is { } namedMember
            ? DisplayNames.Member(session.Definition, current.Story, namedMember) : null,
            namedWindow?.DefeatedName == true);
        string previousText = _dialogue.Text;
        int previouslyVisible = _dialogue.VisibleCharacters < 0 ? _dialogue.GetTotalCharacterCount() : _dialogue.VisibleCharacters;
        _dialogue.Text = current.Story.Wait switch
        {
            DialogueWait text => session.Definition.Exploration!.Texts.GetValueOrDefault(text.Text) ?? "",
            ChoiceWait => current.Story.TextWindow is OpenTextWindow question ? session.Definition.Exploration!.Texts.GetValueOrDefault(question.Text) ?? "" : previousText,
            PresentationWait => current.Story.TextWindow is OpenTextWindow text ? session.Definition.Exploration!.Texts.GetValueOrDefault(text.Text) ?? "" : "",
            _ => current.Story.TextWindow is OpenTextWindow open ? session.Definition.Exploration!.Texts.GetValueOrDefault(open.Text) ?? "" : "",
        };
        var names = session.Definition.Exploration!.MemberNames;
        // The resolved field projection belongs to this open window through program waits and close animation.
        _fieldTextProjection = current.Story.Wait is FieldTextWait ||
            (_fieldTextProjection && current.Story.TextWindow is OpenTextWindow && ReferenceEquals(current.Story.TextWindow, _textWindow));
        bool retainedQuestionWindow = current.Story.Wait is ChoiceWait &&
            (current.Story.TextWindow is not OpenTextWindow || ReferenceEquals(current.Story.TextWindow, _textWindow));
        if (!_fieldTextProjection && !retainedQuestionWindow)
        {
            EffectiveLocale = "en";
            FallbackReason = current.Story.TextWindow is OpenTextWindow || current.Story.Wait is DialogueWait or W1TextWait or FieldSearchWait
                ? "unmigrated-consumer" : null;
        }
        // A choice attached to this window must not reconstruct the question from raw source
        // and undo its locale/reflow. The existing choice controller still owns confirmation.
        if (retainedQuestionWindow) _dialogue.Text = previousText;
        else if (current.Story.Wait is FieldSearchWait search)
        {
            var display = GameText.Search(search.Result, session);
            _dialogue.Text = display.Text; EffectiveLocale = display.EffectiveLocale; FallbackReason = display.Reason;
        }
        else if (current.Story.Wait is FieldTextWait fieldSpan)
        {
            var display = GameText.Field(fieldSpan, session.Definition.Exploration);
            _dialogue.Text = display.Text; EffectiveLocale = display.EffectiveLocale; FallbackReason = display.Reason;
        }
        else if (_fieldTextProjection) _dialogue.Text = previousText;
        else if (current.Story.Wait is DialogueWait dialogue)
        {
            var display = GameText.Dialogue(dialogue, session);
            _dialogue.Text = display.Text; EffectiveLocale = display.EffectiveLocale; FallbackReason = display.Reason;
        }
        else if (current.Story.Wait is W1TextWait span)
        {
            var display = GameText.LegacyDialogue(span, session);
            _dialogue.Text = display.Text; EffectiveLocale = display.EffectiveLocale; FallbackReason = display.Reason;
        }
        else if (namedWindow is not null)
        {
            // Compatibility display for consumers outside the admitted W1 contract.
            _dialogue.Text = SourceTextLayout.Raw(namedWindow.Text, _dialogue.Text, session.Definition.Exploration, token =>
            {
                if (token == "{CLEAR}") return "\n";
                if (Regex.IsMatch(token, @"^\{W[0-9]+\}$")) return "";
                var match = Regex.Match(token, @"^\{(?:LEADER|NAME|NAME;([0-9]+))\}$");
                if (!match.Success) return null;
                int member = match.Groups[1].Success ? int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : 0;
                return member < names.Count ? CharacterNames.Member(session.Definition, current.Story, member) : null;
            });
        }
        // The mounted pair predates scoring. Keep the authored waits and choice intact.
        if (current.Exploration?.Map.Value == "map-24" && namedWindow is { Text: 60000 or 60003 })
        {
            _dialogue.Text = GameText.FairyWoods(namedWindow.Text, current.Story.FairyWoods);
            EffectiveLocale = GameText.Language;
            FallbackReason = null;
        }
        // A sound wait can become an input wait on the same already-visible text window.
        // Restart reveal only for changed text or a newly opened window, not that wait handoff.
        bool retainedQuestion = current.Story.Wait is ChoiceWait { Work: null } && _dialogue.Text == previousText;
        bool newFieldSpan = current.Story.Wait is FieldTextWait newSpan && (_displaySpan?.Token != newSpan.Token ||
            _displaySpan.DisplayStart != newSpan.DisplayStart);
        bool fieldContinuity = current.Story.Wait is FieldTextWait continuous && _displaySpan is { } prior &&
            ReferenceEquals(current.Story.TextWindow, _textWindow) && continuous.Text == prior.Text &&
            continuous.DisplayStart == prior.DisplayStart && continuous.DisplayEnd >= prior.DisplayEnd;
        if (!retainedQuestion && (newFieldSpan || _dialogue.Text != previousText || !ReferenceEquals(current.Story.TextWindow, _textWindow)))
        {
            bool continuingSpan = fieldContinuity || current.Story.Wait is W1TextWait && ReferenceEquals(current.Story.TextWindow, _textWindow) &&
                _dialogue.Text.StartsWith(previousText, StringComparison.Ordinal);
            Revealed = continuingSpan ? previouslyVisible : 0;
            _dialogue.VisibleCharacters = current.Story.EntrySkip is not null || input.Settings.TextMode == "instant" ? -1 : (int)Revealed;
        }
        bool continuingProjection = fieldContinuity || ReferenceEquals(current.Story.TextWindow, _textWindow) &&
            current.Story.Wait is W1TextWait && _dialogue.Text.StartsWith(previousText, StringComparison.Ordinal);
        if (!ReferenceEquals(current.Story.TextWindow, _textWindow) && current.Story.TextWindow is OpenTextWindow ||
            _dialogue.Text != previousText && !continuingProjection)
            Panel.ResetReading();
        if (current.Story.Wait is FieldTextWait displayed) _displaySpan = displayed;
        else if (!_fieldTextProjection) _displaySpan = null;
        var visuals = session.Definition.Exploration.Visuals;
        var posePortrait = visuals is not null
            ? ExplorationDialoguePortrait.ForSpecialPose(visuals, current.Exploration, current.Story) : null;
        bool portrait = visuals is not null &&
            current.Story.PortraitWindow is OpenPortraitWindow or UnknownPortraitWindow { LegacySpeaker: not null };
        portrait |= posePortrait is not null;
        byte flags = current.Story.PortraitWindow switch
        { OpenPortraitWindow open => open.Flags, UnknownPortraitWindow unknown => unknown.LegacyFlags, _ => posePortrait?.Flags ?? 0 };
        if (portrait) _portraitFlags = flags;
        // Source portrait and text close waits are independent. Keep the last mounted portrait
        // with this text window until the composed panel exits; a new window must not inherit it.
        else if (current.Story.TextWindow is OpenTextWindow && ReferenceEquals(current.Story.TextWindow, _textWindow) &&
            Panel.Portrait.Texture is not null)
        { portrait = true; flags = _portraitFlags; }
        else Panel.Portrait.Texture = null;
        _textWindow = current.Story.TextWindow;
        bool sourceChoice = current.Story.Wait is ChoiceWait { Work: not null };
        var choice = (current.Story.Wait as ChoiceWait)?.Work;
        Panel.Choices.Present(current.Story.Wait is ChoiceWait && (choice is null || choice.Visible) &&
            current.Story.LogicalView?.HideWindows != true, choice?.Yes ?? true,
            revealed && !Panel.MoreBelow && (choice is null || current.CanWaitForChoice), sourceChoice);
        Rect2 subject = default;
        var world = current.Exploration;
        var speaker = (current.Story.TextWindow as OpenTextWindow)?.Speaker;
        ExplorationEntity? actor = speaker is { } id && world?.TryResolveEntity(id, out var speaking) == true ? speaking :
            current.Story.CameraEntitySlot is { } slot ? world?.AllEntities.FirstOrDefault(entity => entity.Slot == slot) : world?.PlayerEntity;
        if (actor is not null)
            subject = PresentationCanvas.WorldRectToUi(GetViewportRect(), new Rect2(
                (new Vector2(actor.Motion.X / 16f, actor.Motion.Y / 16f) - viewport.Origin) * WorldViewportLayout.PixelScale,
                Vector2.One * WorldViewportLayout.CellSize));
        bool openWindow = current.Story.TextWindow is OpenTextWindow || current.Story.PortraitWindow is OpenPortraitWindow ||
            current.Story.Wait is DialogueWait or ChoiceWait or FieldSearchWait;
        Panel.Present(openWindow && current.Story.LogicalView?.HideWindows != true, portrait, (flags & 0x80) != 0, subject, "", openWindow);
        RefreshHint(session, input, battleMounted, revealed, canAccelerate, automaticOpening, canSkipDialogue);
    }
    internal void RefreshHint(GameSession session, GameInput input, bool battleMounted, bool revealed, bool canAccelerate, bool automaticOpening, bool canSkipDialogue)
    {
        // Present may have just installed a new span after its caller sampled the old reader.
        revealed = _dialogue.VisibleCharacters < 0 || _dialogue.VisibleCharacters >= _dialogue.GetTotalCharacterCount();
        var current = session.Current;
        bool atInput = current.Story.Wait is DialogueWait or FieldSearchWait or W1TextWait { AtInput: true, Revealed: true } || current.CanWaitForText;
        string status = "";
        string hint = current.Story.Wait switch
        {
            _ when automaticOpening && Panel.Visible => GameText.Get("field.accelerate", input.CompactHint(GameAction.Accelerate)),
            FieldSearchWait when revealed => GameText.Get("search.continue", input.CompactHint(GameAction.Confirm), input.CompactHint(GameAction.Cancel)),
            ChoiceWait choice when revealed && (choice.Work is null || current.CanWaitForChoice) => GameText.Get("story.choice-help", input.CompactHint(GameAction.Confirm), input.CompactHint(GameAction.Cancel)),
            DialogueWait or FieldTextWait or W1TextWait when revealed && !Panel.MoreBelow => GameText.Get("story.continue", input.CompactHint(GameAction.Confirm)),
            _ when Panel.Visible && !revealed => GameText.Get(
                (current.Story.Wait is DialogueWait or FieldTextWait or W1TextWait) && !Panel.MoreBelow
                    ? "field.reveal-continue" : "field.reveal", input.CompactHint(GameAction.Confirm)),
            _ when Panel.Visible && atInput => GameText.Get("story.continue", input.CompactHint(GameAction.Confirm)),
            _ when current.CanWaitAtInput => session.QueryExplorationInteraction(out bool isCaravan) is not null
                ? GameText.Get(isCaravan ? "field.caravan" : "field.talk", input.CompactHint(GameAction.Confirm))
                : session.CanSearch ? GameText.Get("field.search", input.CompactHint(GameAction.Confirm)) : "",
            _ => "",
        };
        if (hint.Length == 0 && !current.CanWaitAtInput) status = GameText.Get("story.in-progress");
        if (Panel.Visible && Panel.MoreBelow && revealed)
        { hint = GameText.Get("field.more", input.CompactHint(GameAction.Confirm)); status = ""; }
        if (current.Story.Wait is ChoiceWait { Work: null } && !revealed)
        { hint = GameText.Get("field.reveal", input.CompactHint(GameAction.Confirm)); status = ""; }
        if (BattleEntrySkip.Eligible(current))
        {
            if (current.Story.EntrySkip is null) hint += "    " + GameText.Get("story.skip", input.CompactHint(GameAction.Cancel));
            else status = status.Length == 0 ? GameText.Get("story.skipping") : status + "    " + GameText.Get("story.skipping");
        }
        if (canSkipDialogue && Panel.Visible)
            hint += "    " + GameText.Get("story.skip-segment", input.CompactHint(GameAction.Cancel));
        if (current.Story.SegmentSkip is not null) { status = GameText.Get("story.skipping-segment"); hint = ""; }
        if (!Panel.Visible && current.CanWaitAtInput && canAccelerate)
        {
            string speed = GameText.Get("field.accelerate", input.CompactHint(GameAction.Accelerate));
            hint = hint.Length == 0 ? speed : hint.TrimEnd() + "    " + speed;
        }
        if (!Panel.Visible && ReturnNotice.Length > 0) status = JoinNotices(ReturnNotice, status);
        if (input.Settings.ShowDebugDiagnostics && (Panel.Visible || current.Story.Wait is FieldSearchWait) && GameText.Language == "zh-CN" && FallbackReason is { } bodyReason)
            status = JoinNotices(status, GameText.Get("localization.fallback", bodyReason));
        _context.Text.Text = status;
        _operationHint.Text = hint;
        _context.Arrange(PresentationCanvas.UiRect(this).Size);
        if (Panel.Visible || battleMounted && !BattleEntrySkip.Eligible(current)) _context.Hide();
        Panel.SetFooter(hint, status);
    }

    private static string JoinNotices(string first, string second) =>
        first.Length == 0 ? second : second.Length == 0 ? first : first + "\n" + second;
}
