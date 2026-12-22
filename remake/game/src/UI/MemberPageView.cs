using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Exploration;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.UI;

internal enum MemberPageMode { Browse, PickItem, Review }

// Shared browse surface modeled on SF2's multi-frame layout: Roster | Portrait/Sprite/Records/Gold | Main Sheet.
internal sealed partial class MemberPageView : Control
{
    private const int PageWidth = 1808, RosterWidth = 340, ProfileWidth = 212;
    internal PartyDetailsPanel Details { get; }
    private readonly Label _selector = Text("MemberSelector"), _hint = Text("PartyHint"), _close = Text("Close");
    private readonly Label _previous = Text("Previous"), _next = Text("Next");
    private readonly Label _portraitNote = Text("PortraitNote");
    private readonly Label _kills = Text("Kills"), _defeats = Text("Defeats"), _gold = Text("GoldLabel");
    private readonly Label _killsValue = Text("KillsValue"), _defeatsValue = Text("DefeatsValue"), _goldValue = Text("Gold");
    private readonly PanelContainer _portraitFrame = new() { Name = "PortraitFrame", MouseFilter = MouseFilterEnum.Ignore };
    private readonly PanelContainer _recordFrame = new() { Name = "RecordFrame", MouseFilter = MouseFilterEnum.Ignore };
    private readonly VBoxContainer _recordRows = new() { Name = "RecordRows", Visible = false, MouseFilter = MouseFilterEnum.Ignore };
    private readonly PanelContainer _goldFrame = new() { Name = "GoldFrame", MouseFilter = MouseFilterEnum.Ignore };
    private readonly PanelContainer _footer = new() { Name = "PartyFooter", MouseFilter = MouseFilterEnum.Ignore };
    private readonly TextureRect _portrait = new() { Name = "MemberPortrait", ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, TextureFilter = TextureFilterEnum.Nearest, MouseFilter = MouseFilterEnum.Ignore };
    private readonly TextureRect _walkSprite = new() { Name = "MemberWalkSprite", CustomMinimumSize = new(120, 120),
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        TextureFilter = TextureFilterEnum.Nearest, Visible = false, MouseFilter = MouseFilterEnum.Ignore };
    private MemberWalkSprite? _walkSpriteSource;
    private ImageTexture[] _walkFrames = [];
    private double _walkTimer;
    private int _walkFrameIndex;
    private bool _hasRecords;
    private readonly MemberRosterView _roster;
    private HBoxContainer _body = null!, _arrows = null!;
    private MemberPageMode _mode;
    private readonly MenuInteraction _interaction = new();
    private readonly Label _prepare = Text("Prepare");
    private readonly Label _footerNotice = new()
    {
        Name = "PartyFooterNotice",
        ThemeTypeVariation = StoryTheme.HintRole,
        AutowrapMode = TextServer.AutowrapMode.WordSmart,
        Visible = false,
        MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly HBoxContainer _footerItems = new()
    {
        Name = "PartyHintItems",
        SizeFlagsHorizontal = SizeFlags.ExpandFill,
        SizeFlagsVertical = SizeFlags.ShrinkCenter,
        MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly StyleBoxFlat _pillStyle = StoryTheme.KeycapPillStyle();
    private readonly StyleBoxFlat _primaryChipNormal = StoryTheme.ActionBarButtonStyle("1f51ad", "d4aa46", elevated: true, horizontal: 0, vertical: 0);
    private readonly StyleBoxFlat _primaryChipHover = StoryTheme.ActionBarButtonStyle("2a66d1", "ffe078", elevated: true, horizontal: 0, vertical: 0);
    private readonly StyleBoxFlat _secondaryChipNormal = StoryTheme.ActionBarButtonStyle("184296", "618ee0", elevated: true, horizontal: 0, vertical: 0);
    private readonly StyleBoxFlat _secondaryChipHover = StoryTheme.ActionBarButtonStyle("2459bd", "f0c95c", elevated: true, horizontal: 0, vertical: 0);
    private readonly List<(PanelContainer Chip, StyleBoxFlat Normal)> _chips = [];
    private PanelContainer _prepareChip = null!, _closeChip = null!;
    private PanelContainer _preparePill = null!, _closePill = null!;
    private Label _prepareBadge = null!, _closeBadge = null!;
    private (HBoxContainer Group, Label Badge, Label Verb) _browseHint, _paneHint, _switchHint;
    private string? _summaryHint = "";
    internal Action? Primary { get; set; }
    internal Action? Refresh { get; set; }
    internal Action? Back { get; set; }
    internal Action<GameAction>? RequestAction { get; set; }
    internal ActorRef? Actor => _roster.Actor;
    internal int Index => _roster.Index;
    internal int Count { get; private set; }
    internal string Hint => _summaryHint ?? VisibleHint();
    private int? _portraitId;
    private bool _requiresRelease;

    internal MemberPageView()
    {
        _portrait.CustomMinimumSize = new(192, 256);
        _portraitNote.ThemeTypeVariation = StoryTheme.HintRole;
        _portraitNote.CustomMinimumSize = new(192, 0);
        _portraitNote.HorizontalAlignment = HorizontalAlignment.Center;
        _portraitNote.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        Details = new()
        {
            Name = "MemberDetails",
            MemberLayout = true,
            ButtonFor = ButtonFor,
            CustomMinimumSize = new(760, 0),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        };
        _roster = new()
        {
            Name = "Roster", ButtonFor = ButtonFor,
            FocusMember = index => { Details.FocusPane = 0; Select(index); },
            BeforePortraitChange = () => _portrait.Texture = null,
        };
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); MouseFilter = MouseFilterEnum.Stop; MouseForcePassScrollEvents = false; Theme = StoryTheme.Create();
        Theme.SetConstant("separation", "HBoxContainer", 16);
        AddChild(UiPrimitives.Shade(StoryTheme.ShadeSheet));
        // Top-right persistent Menu button is retired; balance vertical breathing room cleanly.
        var page = new VBoxContainer
        {
            AnchorLeft = 0.5f, AnchorRight = 0.5f, AnchorTop = 0, AnchorBottom = 1,
            OffsetLeft = -PageWidth / 2, OffsetRight = PageWidth / 2,
            OffsetTop = 64, OffsetBottom = -StoryTheme.GameplayInset,
            CustomMinimumSize = new(PageWidth, 0),
        };
        page.AddThemeConstantOverride("separation", 14);
        AddChild(page);

        _body = BuildBody();
        page.AddChild(_body);
        page.AddChild(_footer);
        BuildFooter();

        _selector.FocusMode = FocusModeEnum.All;
        _selector.FocusEntered += () => Details.FocusPane = 0;
        Bind(_selector, () => FocusPane(0));
        Details.SetMemberSlotHeight(72);
        _interaction.Suspend();
        Resized += SuspendPointer;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeWalkFrames();
            _pillStyle.Dispose();
            _primaryChipNormal.Dispose();
            _primaryChipHover.Dispose();
            _secondaryChipNormal.Dispose();
            _secondaryChipHover.Dispose();
        }
        base.Dispose(disposing);
    }

    private HBoxContainer BuildBody()
    {
        var body = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill, CustomMaximumSize = new(-1, 822) };
        body.AddThemeConstantOverride("separation", 20);

        // 1. Far-left gold frame: independent member roster selector.
        var rosterFrame = new PanelContainer { Name = "RosterFrame", CustomMinimumSize = new(RosterWidth, 0) };
        rosterFrame.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(22, 18));
        body.AddChild(rosterFrame);

        var rosterColumn = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        rosterColumn.AddThemeConstantOverride("separation", 10);
        rosterFrame.AddChild(rosterColumn);

        _selector.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _selector.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _selector.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        rosterColumn.AddChild(_selector);
        rosterColumn.AddChild(UiPrimitives.Divider(top: 2, bottom: 2));

        _roster.SizeFlagsVertical = SizeFlags.ExpandFill;
        rosterColumn.AddChild(_roster);

        // The full-pack page can measure this row at zero. Reserve the arrow glyph and both insets.
        _arrows = new HBoxContainer { CustomMinimumSize = new(0, 65), MouseFilter = MouseFilterEnum.Ignore };
        _arrows.AddThemeConstantOverride("separation", 10);
        rosterColumn.AddChild(_arrows);
        _previous.Text = "◀"; _next.Text = "▶";
        _arrows.AddChild(BuildActionChip(_previous, primary: false, minWidth: 88, minHeight: 48, expand: true, () => SwitchActor(-1)));
        _arrows.AddChild(BuildActionChip(_next, primary: false, minWidth: 88, minHeight: 48, expand: true, () => SwitchActor(1)));

        // 2. Right character sheet: SF2's tightly joined profile column + main details panel (0px seam).
        var characterSheet = new HBoxContainer { Name = "CharacterSheet", SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        characterSheet.AddThemeConstantOverride("separation", 0);
        body.AddChild(characterSheet);

        var profile = new VBoxContainer { Name = "ProfileColumn", CustomMinimumSize = new(ProfileWidth, 0), MouseFilter = MouseFilterEnum.Ignore };
        profile.AddThemeConstantOverride("separation", 0);
        characterSheet.AddChild(profile);

        BuildPortraitFrame();
        profile.AddChild(_portraitFrame);

        BuildRecordFrame();
        profile.AddChild(_recordFrame);

        BuildGoldFrame();
        profile.AddChild(_goldFrame);

        characterSheet.AddChild(Details);
        return body;
    }

    private void BuildPortraitFrame()
    {
        // Zero extra padding beyond the 10px 9-slice gold border, matching original SF2.
        _portraitFrame.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(StoryFrameArt.BorderThickness, StoryFrameArt.BorderThickness));
        var center = new CenterContainer { CustomMinimumSize = new(192, 256), MouseFilter = MouseFilterEnum.Ignore };
        center.AddChild(_portrait);
        center.AddChild(_portraitNote);
        _portraitFrame.AddChild(center);
    }

    private void BuildRecordFrame()
    {
        _recordFrame.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        _recordFrame.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(20, 16));
        var column = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 12);
        _recordFrame.AddChild(column);

        var walkCenter = new CenterContainer { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        walkCenter.AddChild(_walkSprite);
        column.AddChild(walkCenter);

        _recordRows.AddThemeConstantOverride("separation", 6);
        _recordRows.AddChild(RecordBlock(_kills, _killsValue));
        _recordRows.AddChild(RecordBlock(_defeats, _defeatsValue));
        column.AddChild(_recordRows);
        _recordFrame.Hide();
    }

    private static VBoxContainer RecordBlock(Label label, Label value)
    {
        var block = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        block.AddThemeConstantOverride("separation", 0);
        label.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        value.HorizontalAlignment = HorizontalAlignment.Right;
        value.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        block.AddChild(label);
        block.AddChild(value);
        return block;
    }

    private void BuildGoldFrame()
    {
        _goldFrame.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(20, 14));
        var column = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 0);
        _goldFrame.AddChild(column);
        _gold.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        _gold.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _goldValue.HorizontalAlignment = HorizontalAlignment.Right;
        _goldValue.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _goldValue.AddThemeColorOverride("font_color", StoryTheme.Selected);
        column.AddChild(_gold);
        column.AddChild(_goldValue);
        _goldFrame.Hide();
    }

    private void BuildFooter()
    {
        _footer.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(22, 14));
        var footerStack = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        footerStack.AddThemeConstantOverride("separation", 6);
        _footer.AddChild(footerStack);

        _footerNotice.AddThemeColorOverride("font_color", StoryTheme.Selected);
        footerStack.AddChild(_footerNotice);

        var footerRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        footerRow.AddThemeConstantOverride("separation", 18);
        footerStack.AddChild(footerRow);

        _footerItems.AddThemeConstantOverride("separation", 22);
        _browseHint = AddHintPillGroup(_footerItems, _hint);
        _paneHint = AddHintPillGroup(_footerItems, Text("PartyPaneVerb"));
        _switchHint = AddHintPillGroup(_footerItems, Text("PartySwitchVerb"));
        footerRow.AddChild(_footerItems);

        var actions = new HBoxContainer { SizeFlagsVertical = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Ignore };
        actions.AddThemeConstantOverride("separation", 12);
        footerRow.AddChild(actions);
        (_prepareChip, _preparePill, _prepareBadge) = BuildButtonChip(_prepare, "PrepareBadge", primary: true,
            minWidth: 164, minHeight: 58, () => RequestAction?.Invoke(GameAction.Confirm));
        (_closeChip, _closePill, _closeBadge) = BuildButtonChip(_close, "CloseBadge", primary: false,
            minWidth: 164, minHeight: 58, () => RequestAction?.Invoke(GameAction.Cancel));
        actions.AddChild(_prepareChip);
        actions.AddChild(_closeChip);
    }

    private (HBoxContainer Group, Label Badge, Label Verb) AddHintPillGroup(HBoxContainer parent, Label verb)
    {
        var group = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        group.AddThemeConstantOverride("separation", 8);
        var pill = new PanelContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        pill.AddThemeStyleboxOverride("panel", _pillStyle);
        var badge = new Label
        {
            ThemeTypeVariation = StoryTheme.HintRole,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        badge.AddThemeColorOverride("font_color", StoryTheme.Selected);
        pill.AddChild(badge);
        verb.ThemeTypeVariation = StoryTheme.HintRole;
        verb.VerticalAlignment = VerticalAlignment.Center;
        group.AddChild(pill);
        group.AddChild(verb);
        parent.AddChild(group);
        return (group, badge, verb);
    }

    private (PanelContainer Chip, PanelContainer Pill, Label Badge) BuildButtonChip(
        Label label, string badgeName, bool primary, float minWidth, float minHeight, Action activate)
    {
        var normal = primary ? _primaryChipNormal : _secondaryChipNormal;
        var hover = primary ? _primaryChipHover : _secondaryChipHover;
        var chip = new PanelContainer
        {
            Name = label.Name + "Chip",
            CustomMinimumSize = new(minWidth, minHeight),
            SizeFlagsHorizontal = SizeFlags.ShrinkEnd,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        chip.AddThemeStyleboxOverride("panel", normal);
        var row = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        row.AddThemeConstantOverride("separation", 8);
        var pill = new PanelContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        pill.AddThemeStyleboxOverride("panel", _pillStyle);
        var badge = new Label
        {
            Name = badgeName,
            ThemeTypeVariation = StoryTheme.HintRole,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        badge.AddThemeColorOverride("font_color", StoryTheme.Selected);
        pill.AddChild(badge);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        if (primary) label.AddThemeColorOverride("font_color", StoryTheme.Selected);
        row.AddChild(pill);
        row.AddChild(label);
        var stack = MemberPageButton.Stack(UiPrimitives.Inset(row, horizontal: 16, vertical: 6));
        var button = ButtonFor(null, activate);
        button.MouseEntered += () => chip.AddThemeStyleboxOverride("panel", hover);
        button.MouseExited += () => chip.AddThemeStyleboxOverride("panel", normal);
        stack.AddChild(button);
        chip.AddChild(stack);
        _chips.Add((chip, normal));
        return (chip, pill, badge);
    }

    private PanelContainer BuildActionChip(Label label, bool primary, float minWidth, float minHeight, bool expand, Action activate)
    {
        var normal = primary ? _primaryChipNormal : _secondaryChipNormal;
        var hover = primary ? _primaryChipHover : _secondaryChipHover;
        var chip = new PanelContainer
        {
            Name = label.Name + "Chip",
            CustomMinimumSize = new(minWidth, minHeight),
            SizeFlagsHorizontal = expand ? SizeFlags.ExpandFill : SizeFlags.ShrinkEnd,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        chip.AddThemeStyleboxOverride("panel", normal);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        label.SizeFlagsVertical = SizeFlags.ExpandFill;
        if (primary) label.AddThemeColorOverride("font_color", StoryTheme.Selected);
        // Place padding inside the button stack so the entire visible chip is hoverable and clickable.
        var stack = MemberPageButton.Stack(UiPrimitives.Inset(label, horizontal: 14, vertical: 6));
        var button = ButtonFor(null, activate);
        button.MouseEntered += () => chip.AddThemeStyleboxOverride("panel", hover);
        button.MouseExited += () => chip.AddThemeStyleboxOverride("panel", normal);
        stack.AddChild(button);
        chip.AddChild(stack);
        _chips.Add((chip, normal));
        return chip;
    }

    private MemberPageButton ButtonFor(ScrollContainer? clip, Action activate) =>
        new(_interaction.Pointer, clip, () => (Actor, Details.FocusPane, _roster.ScrollVertical, clip?.ScrollVertical), () =>
        {
            if (_requiresRelease || !IsVisibleInTree() || !CanProcess() || !GetWindow().HasFocus()) return;
            activate();
            Refresh?.Invoke();
        });

    private void Bind(Label target, Action activate)
    {
        var button = ButtonFor(null, activate);
        target.AddChild(button);
        button.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }

    public override void _EnterTree()
    {
        GetWindow().MouseExited += SuspendPointer;
        GetWindow().FocusExited += Suspend;
    }

    public override void _ExitTree()
    {
        GetWindow().MouseExited -= SuspendPointer;
        GetWindow().FocusExited -= Suspend;
        Suspend();
        _portrait.Texture = null;
        ClearWalkSprite();
    }

    private void SuspendPointer()
    {
        _interaction.Suspend();
        _roster.ClearHover();
        Details.ClearHover();
        foreach (var (chip, normal) in _chips) chip.AddThemeStyleboxOverride("panel", normal);
    }

    internal void Reset(int focusPane = 0, MemberPageMode mode = MemberPageMode.Browse, int itemSlot = 0)
    {
        Suspend();
        _roster.Reset();
        _mode = mode;
        bool browse = mode == MemberPageMode.Browse;
        _arrows.Visible = browse;
        _browseHint.Group.Visible = mode != MemberPageMode.Review;
        _paneHint.Group.Visible = _switchHint.Group.Visible = browse;
        // Keep native picking on the footer. Only the slot picker reopens the inventory below this body.
        _body.MouseBehaviorRecursive = browse ? MouseBehaviorRecursiveEnum.Inherited : MouseBehaviorRecursiveEnum.Disabled;
        Details.BeginMemberReading(focusPane, itemSlot, mode);
    }

    internal void PresentRoster(MemberRosterEntry[] entries, string title, GameInput input)
    {
        _interaction.ReleaseIfNeutral();
        if (!input.GameplayHeld) _requiresRelease = false;
        var previous = _roster.Actor;
        Count = entries.Length;
        _roster.Present(entries);
        if (previous != _roster.Actor) Details.ResetReading(keepItemSlot: Details.FocusPane == 2);
        string separator = title.Contains('\n') ? "\n" : "   ";
        _selector.Text = _mode == MemberPageMode.Browse
            ? title + separator + $"{(Count == 0 ? 0 : Index + 1)} / {Count}" : title;
        _portraitId = Count == 0 ? null : entries[Index].Portrait?.Id;
        _portrait.Texture = _roster.Portrait;
        _portrait.Visible = _portrait.Texture is not null;
        _portraitNote.Visible = !_portrait.Visible;
        _portraitNote.Text = GameText.Get("party.portrait-unavailable");
        PresentWalkSprite(Count == 0 ? null : entries[Index].WalkSprite);
    }

    private void PresentWalkSprite(MemberWalkSprite? sprite)
    {
        if (_walkSpriteSource == sprite)
        {
            UpdateRecordFrameVisibility();
            return;
        }
        ClearWalkSprite();
        _walkSpriteSource = sprite;
        if (sprite is null) { UpdateRecordFrameVisibility(); return; }
        try
        {
            using var sheet = ExplorationRasterImages.Open(sprite.Sheet);
            int size = sheet.GetHeight();
            if (size <= 0 || sheet.GetWidth() < size) { UpdateRecordFrameVisibility(); return; }
            int frames = sheet.GetWidth() >= size * 2 ? 2 : 1;
            var textures = new ImageTexture[frames];
            for (int f = 0; f < frames; f++)
            {
                using var crop = sheet.GetRegion(new Rect2I(f * size, 0, size, size));
                textures[f] = ImageTexture.CreateFromImage(crop);
            }
            _walkFrames = textures;
            _walkFrameIndex = 0;
            _walkTimer = 0;
            _walkSprite.Texture = _walkFrames[0];
            _walkSprite.Visible = true;
        }
        catch (InvalidOperationException)
        {
            ClearWalkSprite();
        }
        UpdateRecordFrameVisibility();
    }

    private void ClearWalkSprite()
    {
        if (IsInstanceValid(_walkSprite))
        {
            _walkSprite.Texture = null;
            _walkSprite.Visible = false;
        }
        DisposeWalkFrames();
    }

    private void DisposeWalkFrames()
    {
        foreach (var frame in _walkFrames) frame.Dispose();
        _walkFrames = [];
        _walkSpriteSource = null;
        _walkFrameIndex = 0;
        _walkTimer = 0;
    }

    private void UpdateRecordFrameVisibility()
    {
        if (!IsInstanceValid(_recordFrame)) return;
        _recordRows.Visible = _hasRecords;
        _recordFrame.SizeFlagsVertical = _hasRecords ? SizeFlags.ExpandFill : SizeFlags.ShrinkBegin;
        _recordFrame.Visible = _hasRecords || _walkFrames.Length > 0;
    }

    internal void PresentRecords(string kills, string defeats, string gold)
    {
        _hasRecords = true;
        UpdateRecordFrameVisibility();
        _goldFrame.Show();
        _kills.Text = GameText.Get("party.kills"); _defeats.Text = GameText.Get("party.defeats");
        _gold.Text = GameText.Get("party.gold-label");
        _killsValue.Text = kills; _defeatsValue.Text = defeats; _goldValue.Text = gold;
    }

    internal string FocusLabel => GameText.Get(Details.FocusPane switch
    { 1 => "party.magic", 2 => "party.items", _ => "party.member" });

    private string VisibleHint()
    {
        List<string> hints = [];
        foreach (var (group, badge, verb) in new[] { _browseHint, _paneHint, _switchHint })
            if (group.Visible) hints.Add((badge.Text + " " + verb.Text).Trim());
        if (_prepareChip.Visible) hints.Add((_prepareBadge.Text + " " + _prepare.Text).Trim());
        if (_closeChip.Visible) hints.Add((_closeBadge.Text + " " + _close.Text).Trim());
        return (_footerNotice.Visible ? _footerNotice.Text + "\n" : "") + string.Join(" · ", hints);
    }

    internal void PresentFooter(string? hint, GameInput input, string back, string? primary = null, string? notice = null)
    {
        _summaryHint = hint;
        string trimmedNotice = notice?.Trim() ?? "";
        _footerNotice.Text = trimmedNotice;
        _footerNotice.Visible = trimmedNotice.Length > 0;

        _browseHint.Badge.Text = input.VerticalMoveBadge();
        _hint.Text = GameText.Get("actionbar.member-browse", FocusLabel);
        _paneHint.Badge.Text = input.ActionBadge(GameAction.Target);
        _paneHint.Verb.Text = GameText.Get("actionbar.member-pane");
        _switchHint.Badge.Text = input.HorizontalMoveBadge();
        _switchHint.Verb.Text = GameText.Get("actionbar.member-switch");

        bool hasBack = back.Length > 0;
        _closeChip.Visible = hasBack;
        _close.Visible = hasBack;
        _close.Text = back;
        if (hasBack)
        {
            string cancelBadge = input.CancelBadge();
            _closeBadge.Text = cancelBadge;
            _closePill.Visible = !string.IsNullOrWhiteSpace(cancelBadge);
        }

        bool hasPrimary = primary is not null;
        _prepareChip.Visible = hasPrimary;
        _prepare.Visible = hasPrimary;
        _prepare.Text = primary ?? "";
        if (hasPrimary)
        {
            string confirmBadge = input.ConfirmBadge(allowMouse: false);
            _prepareBadge.Text = confirmBadge;
            _preparePill.Visible = !string.IsNullOrWhiteSpace(confirmBadge);
        }
    }

    // The host may reproject the sheet while propagating its process mode to descendants.
    // Restore focus on the first processing frame after that handoff.
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        if (GetWindow().HasFocus()) FocusPane(Details.FocusPane);
        if (_walkFrames.Length > 1)
        {
            _walkTimer += delta;
            if (_walkTimer >= 0.32)
            {
                _walkTimer %= 0.32;
                _walkFrameIndex = (_walkFrameIndex + 1) % _walkFrames.Length;
                _walkSprite.Texture = _walkFrames[_walkFrameIndex];
            }
        }
    }

    private void Select(int index)
    {
        if (Count == 0 || Index == index) return;
        _interaction.Cancel();
        _roster.Select(index);
        Details.ResetReading(keepItemSlot: Details.FocusPane == 2);
    }
    private void FocusPane(int pane)
    {
        var target = pane == 0 ? _roster.SelectedRow ?? _selector : Details.ReadingControl(pane);
        if (!target.HasFocus()) target.GrabFocus();
    }

    private void SwitchActor(int step)
    {
        if (Count == 0) return;
        Select((Index + step + Count) % Count);
        FocusPane(Details.FocusPane);
    }

    internal void Suspend()
    {
        _requiresRelease = true;
        SuspendPointer();
        if (IsInsideTree() && GetViewport().GuiGetFocusOwner() is { } focus && IsAncestorOf(focus)) focus.ReleaseFocus();
    }

    internal void Handle(GameAction action)
    {
        _interaction.Cancel();
        _roster.ClearHover();
        Details.ClearHover();
        if (_requiresRelease) return;
        switch (action)
        {
            case GameAction.Cancel: Back?.Invoke(); break;
            case GameAction.Confirm: Primary?.Invoke(); break;
            case GameAction.Target when _mode == MemberPageMode.Browse:
                FocusPane((Details.FocusPane + 1) % 3);
                break;
            case GameAction.Left or GameAction.Right when _mode == MemberPageMode.Browse:
                SwitchActor(action == GameAction.Left ? -1 : 1);
                break;
            case GameAction.Up or GameAction.Down when _mode != MemberPageMode.Review:
                int step = action == GameAction.Up ? -1 : 1;
                if (Details.FocusPane == 0) _roster.MoveFocus(step);
                else if (Details.FocusPane == 1) Details.MoveSpellFocus(step);
                else Details.MoveSlotFocus(step);
                break;
        }
    }

    // Root intercepts page-wide vetoes, hover updates and right-click Back. Godot picks all left and wheel targets.
    internal bool RoutePointer(InputEvent input)
    {
        if (_requiresRelease || !GetWindow().HasFocus() || !CanProcess()) { SuspendPointer(); return true; }
        if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel &&
            Details.WheelDescription(wheel.Position, wheel.ButtonIndex == MouseButton.WheelUp ? -72 : 72))
            return true;
        return _interaction.RouteBrowsePointer(
            input,
            GetGlobalRect(),
            this,
            position =>
            {
                if (_mode != MemberPageMode.Browse) return;
                _roster.UpdateHover(position);
                Details.UpdateHover(position);
            },
            () => { _roster.ClearHover(); Details.ClearHover(); },
            () => RequestAction?.Invoke(GameAction.Cancel));
    }

    internal object Observe(bool visible, object? preparation = null, object? projection = null, SessionFailure? failure = null) => new { visible, index = Index, count = Count, requiresRelease = _requiresRelease,
        header = _selector.Text, hint = Hint, hintRect = Rect(_hint), hintMinimumHeight = _hint.GetMinimumSize().Y, failure, memberLayerVisible = IsVisibleInTree(), selectorOpen = _roster.IsVisibleInTree(), focusPane = Details.FocusPane,
        preparation, prepareVisible = _prepare.IsVisibleInTree(), prepareRect = Rect(_prepare),
        card = Details.Card(), layout = Details.Observe(), portraitId = _portraitId, portraitVisible = _portrait.IsVisibleInTree(),
        portraitRect = Rect(_portrait), recordRect = Rect(_recordFrame), goldRect = Rect(_goldFrame), kills = _killsValue.Text, defeats = _defeatsValue.Text, gold = _goldValue.Text,
        recordValues = new[] { _killsValue, _defeatsValue }.Select(label => new { text = label.Text,
            rect = Rect(label), minimumWidth = label.GetMinimumSize().X, fontSize = label.GetThemeFontSize("font_size") }),
        selectorRect = Rect(_selector), previousRect = Rect(_previous), nextRect = Rect(_next), closeRect = Rect(_close),
        rosterRect = Rect(_roster), rosterScroll = _roster.ScrollVertical,
        projection, rows = _roster.ObserveRows() };
    private static object Rect(Control control) => BattleMapViewport.Rectangle(control.GetGlobalRect());
    private static Label Text(string name) => new() { Name = name, MouseFilter = MouseFilterEnum.Ignore };
}
