using Godot;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class PartyDetailsPanel
{
    private void FitMemberSlotGaps()
    {
        int gap = 8;
        if (_slotCount > 1 && _items.Size.Y > 0)
        {
            // Keep clean card separation unless wrapped item names need that space.
            float rowHeight = _itemRows.Take(_slotCount).Sum(slot => slot.Card.GetCombinedMinimumSize().Y);
            gap = Mathf.Clamp(Mathf.FloorToInt((_items.Size.Y - rowHeight) / (_slotCount - 1)), 0, gap);
        }
        if (_inventory.GetThemeConstant("separation") != gap)
            _inventory.AddThemeConstantOverride("separation", gap);
    }

    private void ConfigureMemberReaders()
    {
        var noFocusBox = new StyleBoxEmpty();
        _magicTitle.FocusMode = _itemsTitle.FocusMode = FocusModeEnum.All;
        _magicTitle.AddThemeStyleboxOverride("focus", noFocusBox);
        _itemsTitle.AddThemeStyleboxOverride("focus", noFocusBox);
        _magicTitle.FocusEntered += () => { FocusPane = 1; RefreshDetailPresentation(); };
        _itemsTitle.FocusEntered += () => { FocusPane = 2; RefreshDetailPresentation(); };
        foreach (var (title, pane) in new[] { (_magicTitle, 1), (_itemsTitle, 2) })
        {
            var button = ButtonFor!(null, () => ReadingControl(pane).GrabFocus());
            title.AddChild(button);
            button.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        }
        var reader = MemberPageButton.Stack(_spells);
        reader.SizeFlagsVertical = SizeFlags.ExpandFill;
        reader.AddChild(ButtonFor!(_magic, () => _magicTitle.GrabFocus()));
        _magic.AddChild(reader);
        _description = new() { ReadingHeight = 112, Visible = true };
        _description.EnableGuiScroll();
    }

    internal Control ReadingControl(int pane, int? slot = null) => pane == 1 ? _magicTitle :
        _slotCount > 0 ? _itemRows[slot ?? ItemSlot].Row : _itemsTitle;

    internal void MoveSlotFocus(int step)
    {
        if (_slotCount > 0)
            ReadingControl(2).FindValidFocusNeighbor(step < 0 ? Side.Top : Side.Bottom)?.GrabFocus();
    }

    private void BuildInspectionSheet()
    {
        var root = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        root.AddThemeConstantOverride("separation", 12);
        var inset = UiPrimitives.Inset(root, left: 24, top: 20, right: 24, bottom: 22);
        AddChild(inset);
        inset.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        root.AddChild(BuildIdentityBanner(vitalWidth: 420));

        var statsBody = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        statsBody.AddThemeConstantOverride("separation", 24);
        var left = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        var right = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        left.AddThemeConstantOverride("separation", 6);
        right.AddThemeConstantOverride("separation", 6);
        statsBody.AddChild(left);
        statsBody.AddChild(right);
        left.AddChild(StatRow(_stats[0]));
        left.AddChild(StatRow(_stats[4]));
        left.AddChild(StatRow(_stats[5]));
        right.AddChild(StatRow(_stats[1]));
        right.AddChild(StatRow(_stats[2]));
        right.AddChild(StatRow(_stats[3]));
        root.AddChild(UiPrimitives.SubCard("StatsCard", statsBody, horizontal: 16, vertical: 10));

        var lists = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        lists.AddThemeConstantOverride("separation", 14);
        root.AddChild(lists);
        _magicCard = ReadingCard(lists, "MagicCard", _magicTitle, _magic, 0.5f);
        _itemsCard = ReadingCard(lists, "ItemsCard", _itemsTitle, _items, 0.5f);
    }

    private void BuildMemberSheet(CenterContainer portrait)
    {
        var columns = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        columns.AddThemeConstantOverride("separation", 18);
        var inset = UiPrimitives.Inset(columns, 22);
        AddChild(inset);
        inset.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        // Left profile column: framed portrait + live walk sprite + grouped growth/combat stats + embedded record card.
        var profile = new VBoxContainer { CustomMinimumSize = new(372, 0), MouseFilter = MouseFilterEnum.Ignore };
        profile.AddThemeConstantOverride("separation", 12);
        columns.AddChild(profile);

        portrait.CustomMinimumSize = new(144, 192);
        portrait.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        var portraitFrame = new PanelContainer { Name = "PortraitFrame", SizeFlagsHorizontal = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Ignore };
        portraitFrame.AddThemeStyleboxOverride("panel", _portraitMatStyle);
        portraitFrame.AddChild(portrait);
        var portraitShowcase = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        portraitShowcase.AddThemeConstantOverride("separation", 18);
        portraitShowcase.AddChild(portraitFrame);
        if (WalkSpriteSlot is not null) portraitShowcase.AddChild(WalkSpriteSlot);
        profile.AddChild(UiPrimitives.SubCard("PortraitCard", portraitShowcase, horizontal: 12, vertical: 12));

        var statsColumn = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        statsColumn.AddThemeConstantOverride("separation", 4);
        statsColumn.AddChild(StatRow(_stats[0])); // LEVEL
        statsColumn.AddChild(StatRow(_stats[4])); // EXP
        statsColumn.AddChild(UiPrimitives.Divider(top: 4, bottom: 4));
        statsColumn.AddChild(StatRow(_stats[1])); // ATTACK
        statsColumn.AddChild(StatRow(_stats[2])); // DEFENSE
        statsColumn.AddChild(StatRow(_stats[3])); // AGILITY
        statsColumn.AddChild(StatRow(_stats[5])); // MOVE
        var statsCard = UiPrimitives.SubCard("StatsCard", statsColumn, horizontal: 16, vertical: 12);
        statsCard.SizeFlagsVertical = SizeFlags.ExpandFill;
        profile.AddChild(statsCard);

        if (RecordSlot is not null) profile.AddChild(RecordSlot);

        // Right workspace: identity & vitals banner + side-by-side Magic/Items cards + bottom description card.
        var workspace = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        workspace.AddThemeConstantOverride("separation", 12);
        columns.AddChild(workspace);

        workspace.AddChild(BuildIdentityBanner(vitalWidth: 472));

        var lists = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        lists.AddThemeConstantOverride("separation", 14);
        workspace.AddChild(lists);
        _magicCard = ReadingCard(lists, "MagicCard", _magicTitle, _magic, 0.44f);
        _itemsCard = ReadingCard(lists, "ItemsCard", _itemsTitle, _items, 0.56f);

        _descriptionCard = UiPrimitives.SubCard("DescriptionCard", _description!, horizontal: 16, vertical: 10);
        _descriptionCard.AddThemeStyleboxOverride("panel", _descriptionEmptyStyle);
        _descriptionCard.CustomMinimumSize = new(0, 136);
        workspace.AddChild(_descriptionCard);
    }

    private PanelContainer BuildIdentityBanner(float vitalWidth)
    {
        var header = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 20);
        var identity = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        identity.AddThemeConstantOverride("separation", 6);
        identity.AddChild(_name);
        identity.AddChild(_class);
        header.AddChild(identity);

        var vitals = new VBoxContainer { CustomMinimumSize = new(vitalWidth, 0), Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        vitals.AddThemeConstantOverride("separation", 10);
        foreach (var control in new Control[] { _hp, _unknownHp, _mp, _unknownMp })
        {
            control.CustomMinimumSize = new(0, 46);
            vitals.AddChild(control);
        }
        header.AddChild(vitals);
        return UiPrimitives.SubCard("IdentityBanner", header, horizontal: 18, vertical: 12);
    }

    private static HBoxContainer StatRow((Label Title, Label Value) stat)
    {
        var row = new HBoxContainer { CustomMinimumSize = new(0, 44), MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 8);
        stat.Title.CustomMinimumSize = new(132, 44);
        stat.Title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        stat.Value.CustomMinimumSize = new(0, 44);
        row.AddChild(stat.Title);
        row.AddChild(stat.Value);
        return row;
    }

    private PanelContainer ReadingCard(HBoxContainer parent, string name, Label title, ScrollContainer scroll, float share)
    {
        var column = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 6);
        column.AddChild(title);
        column.AddChild(UiPrimitives.Divider(top: 1, bottom: 3));
        scroll.SizeFlagsVertical = SizeFlags.ExpandFill;
        column.AddChild(scroll);
        var card = UiPrimitives.SubCard(name, column, horizontal: 14, vertical: 10);
        card.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        card.SizeFlagsVertical = SizeFlags.ExpandFill;
        card.SizeFlagsStretchRatio = share;
        card.AddThemeStyleboxOverride("panel", _cardIdleStyle);
        parent.AddChild(card);
        return card;
    }
}
