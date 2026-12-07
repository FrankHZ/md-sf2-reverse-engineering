using Godot;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class PartyDetailsPanel
{
    private void FitMemberSlotGaps()
    {
        int gap = 4;
        if (_slotCount > 1 && _items.Size.Y > 0)
        {
            // Keep clean row breathing room unless wrapped long item names need that space.
            float rowHeight = _itemRows.Take(_slotCount).Sum(slot => slot.Surface.GetCombinedMinimumSize().Y);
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
    }

    internal Control ReadingControl(int pane, int? slot = null) => pane == 1 ? _magicTitle :
        _slotCount > 0 ? _itemRows[slot ?? ItemSlot].Row : _itemsTitle;

    internal void MoveSlotFocus(int step)
    {
        if (_slotCount > 0)
            ReadingControl(2).FindValidFocusNeighbor(step < 0 ? Side.Top : Side.Bottom)?.GrabFocus();
    }

    // Flat SF2 main sheet shared by Member pages and Battle Direct Full inspection:
    // Identity+Vitals | Divider | 2x3 Stats | Divider | Magic & Items | Hover Tooltip band.
    private void BuildFlatSheet()
    {
        var root = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        root.AddThemeConstantOverride("separation", 6);
        int sideInset = MemberLayout ? 28 : 24;
        var inset = UiPrimitives.Inset(root, left: sideInset, top: 18, right: sideInset, bottom: 18);
        AddChild(inset);
        inset.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        // 1. Identity & Vitals directly on the main panel surface.
        var header = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 20);
        var identity = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        identity.AddThemeConstantOverride("separation", 2);
        identity.AddChild(_name);
        identity.AddChild(_class);
        header.AddChild(identity);

        var vitals = new VBoxContainer { CustomMinimumSize = new(MemberLayout ? 460 : 410, 0), Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        vitals.AddThemeConstantOverride("separation", 6);
        foreach (var control in new Control[] { _hp, _unknownHp, _mp, _unknownMp })
        {
            control.CustomMinimumSize = new(0, 44);
            vitals.AddChild(control);
        }
        header.AddChild(vitals);
        root.AddChild(header);

        root.AddChild(UiPrimitives.Divider(top: 2, bottom: 2));

        // 2. Two-column x three-row attributes directly on the main panel surface.
        var statsBody = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        statsBody.AddThemeConstantOverride("separation", MemberLayout ? 56 : 32);
        var leftStats = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        var rightStats = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        leftStats.AddThemeConstantOverride("separation", 2);
        rightStats.AddThemeConstantOverride("separation", 2);
        statsBody.AddChild(leftStats);
        statsBody.AddChild(rightStats);
        leftStats.AddChild(StatRow(_stats[0]));  // LEVEL
        leftStats.AddChild(StatRow(_stats[4]));  // EXP
        leftStats.AddChild(StatRow(_stats[5]));  // MOVE
        rightStats.AddChild(StatRow(_stats[1])); // ATTACK
        rightStats.AddChild(StatRow(_stats[2])); // DEFENSE
        rightStats.AddChild(StatRow(_stats[3])); // AGILITY
        root.AddChild(statsBody);

        root.AddChild(UiPrimitives.Divider(top: 2, bottom: 2));

        // 3. Side-by-side Magic and Items at primary level (no sub-cards, no idle slot borders).
        var lists = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        lists.AddThemeConstantOverride("separation", MemberLayout ? 28 : 20);
        root.AddChild(lists);
        BuildReadingColumn(lists, _magicTitle, _magic, MemberLayout ? 0.46f : 0.48f);
        BuildReadingColumn(lists, _itemsTitle, _items, MemberLayout ? 0.54f : 0.52f);

        // 4. Floating hover/focus tooltip overlay (does not steal list height; transparent at rest).
        _descriptionCard = new PanelContainer
        {
            Name = "DescriptionTooltip",
            ZIndex = 5,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _descriptionCard.AddThemeStyleboxOverride("panel", _descriptionEmptyStyle);
        _descriptionCard.AddChild(_description);
        AddChild(_descriptionCard);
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

    private static void BuildReadingColumn(HBoxContainer parent, Label title, ScrollContainer scroll, float share)
    {
        var column = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = share,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        column.AddThemeConstantOverride("separation", 4);
        column.AddChild(title);
        scroll.SizeFlagsVertical = SizeFlags.ExpandFill;
        column.AddChild(scroll);
        parent.AddChild(column);
    }
}
