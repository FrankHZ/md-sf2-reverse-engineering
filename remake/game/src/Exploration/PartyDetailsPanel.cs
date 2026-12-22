using Godot;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.UI;
using Sf2.Remake.Application.Content.Scenarios;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Flat SF2 character details sheet with grouped 4-spell view and hover-driven spell/item tooltips (#2790 / #2410).
internal sealed partial class PartyDetailsPanel : Panel
{
    private sealed record SpellGroup(string Text, string? Identity, SpellRef[] SpellRefs, byte[] Levels, bool Placeholder);
    private sealed record SpellRow(PanelContainer Surface, HBoxContainer Row, Control IconCell, IdentityIcon Icon, Label Text, SpellLevelPips Pips, Label LevelText);
    private sealed record ItemRow(PanelContainer Surface, HBoxContainer Row, Label Text, Label Status, IdentityIcon Icon, Label? Marker);
    private static readonly Color EquippedTagColor = new("ffa84c");
    private static readonly Color BrokenTagColor = new("ff7b6b");
    private static readonly Color EquippedBrokenTagColor = new("ff9257");

    private readonly Label _name = Text("MemberName"), _class = Text("Class");
    private readonly string[] _titles = ["LEVEL", "ATTACK", "DEFENSE", "AGILITY", "EXP", "MOVE"];
    private readonly List<(Label Title, Label Value)> _stats = [];
    private readonly Label _hpTitle = Text("HP"), _hpValue = Text("HPValue");
    private readonly Label _mpTitle = Text("MP"), _mpValue = Text("MPValue");
    private HBoxContainer _hpRow = null!, _mpRow = null!;
    private int? _hpCurrent, _hpMaximum, _mpCurrent, _mpMaximum;
    private readonly Label _magicTitle = Text("MagicTitle"), _itemsTitle = Text("ItemsTitle");
    private readonly ScrollContainer _magic = Scroll("Magic"), _items = Scroll("Items");
    private readonly VBoxContainer _spells = new(), _inventory = new();
    private readonly List<SpellRow> _spellRows = [];
    private readonly List<ItemRow> _itemRows = [];
    private readonly ItemDescriptionView _description = new() { ReadingHeight = 112, Visible = true };
    private readonly StyleBoxFlat _rowIdleStyle = RowStyle(Colors.Transparent, Colors.Transparent);
    private readonly StyleBoxFlat _rowHoverStyle = RowStyle(new("183f8ad8"), new("6496e6"));
    private readonly StyleBoxFlat _rowFocusedStyle = RowStyle(new("1a428ef0"), new("e8be4e"));
    private readonly StyleBoxFlat _descriptionEmptyStyle = new()
    {
        BgColor = Colors.Transparent, BorderColor = Colors.Transparent,
        BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
        ContentMarginLeft = 16, ContentMarginRight = 16, ContentMarginTop = 10, ContentMarginBottom = 10,
    };
    private readonly StyleBoxFlat _descriptionHoverStyle = new()
    {
        BgColor = new("071a4af5"), BorderColor = new("6c9ce8"),
        BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
        ContentMarginLeft = 16, ContentMarginRight = 16, ContentMarginTop = 10, ContentMarginBottom = 10,
        ShadowColor = new("000000a8"), ShadowSize = 10, ShadowOffset = new(0, 4),
    };
    private readonly StyleBoxFlat _descriptionFocusStyle = new()
    {
        BgColor = new("071a4af5"), BorderColor = new("e8be4e"),
        BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
        ContentMarginLeft = 16, ContentMarginRight = 16, ContentMarginTop = 10, ContentMarginBottom = 10,
        ShadowColor = new("000000a8"), ShadowSize = 10, ShadowOffset = new(0, 4),
    };

    private PanelContainer? _descriptionCard;
    private bool _descriptionForSpell;
    private SpellGroup[] _spellGroups = [];
    private string[] _itemObserveTexts = [];
    private bool[] _itemEmpty = [];
    private int _hoveredSpell = -1;
    private int _hoveredSlot = -1;
    internal int SpellSlot { get; private set; }
    internal int ItemSlot { get; private set; }
    private IdentityIcons _icons = null!;
    private ScenarioDefinition _definition = null!;
    private GameSession? _lastSession;
    private IReadOnlyList<PartyInventorySlot>? _lastInventory;
    private BattleDeploymentDefinition? _lastDeployment;
    private BattleActorDefinition? _lastHolder;
    internal void ConfigureIcons(IdentityIcons icons, ScenarioDefinition definition) { _icons = icons; _definition = definition; }
    private string? _actor;
    private int _slotCount;
    private int _memberSlotHeight = 72;

    internal void SetMemberSlotHeight(int height)
    {
        _memberSlotHeight = height;
        foreach (var slot in _itemRows) slot.Text.CustomMinimumSize = new(0, height);
        FitMemberSlotGaps();
    }

    // Member focus-entered signals retain the reading pane across a cover. Direct Full
    // uses the same flat sheet and hover tooltips with its own mapped reading pane.
    internal int FocusPane { get; set; }
    internal bool MemberLayout { get; init; }
    internal Func<ScrollContainer?, Action, MemberPageButton>? ButtonFor { get; init; }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        foreach (string title in _titles)
        {
            var label = Text(title); label.Text = title;
            label.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
            var value = Text(title + "Value"); value.HorizontalAlignment = HorizontalAlignment.Right;
            _stats.Add((label, value));
        }
        _name.AutowrapMode = _class.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _class.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        _hpTitle.Text = "HP"; _hpTitle.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        _hpValue.HorizontalAlignment = HorizontalAlignment.Right;
        _mpTitle.Text = "MP"; _mpTitle.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        _mpValue.HorizontalAlignment = HorizontalAlignment.Right;

        _spells.SizeFlagsHorizontal = _inventory.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _spells.AddThemeConstantOverride("separation", 4); _inventory.AddThemeConstantOverride("separation", 4);
        _magic.GetVScrollBar().ValueChanged += _ => ClearHover();
        _items.GetVScrollBar().ValueChanged += _ => ClearHover();
        if (MemberLayout)
        {
            ConfigureMemberReaders();
            _items.Resized += FitMemberSlotGaps;
            _inventory.MinimumSizeChanged += FitMemberSlotGaps;
        }
        else _magic.AddChild(_spells);
        _items.AddChild(_inventory);
        BuildFlatSheet();
        Resized += PositionDescriptionTooltip;
        _magic.Resized += PositionDescriptionTooltip;
        _items.Resized += PositionDescriptionTooltip;
        _description.Body.MinimumSizeChanged += PositionDescriptionTooltip;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _rowIdleStyle.Dispose();
            _rowHoverStyle.Dispose();
            _rowFocusedStyle.Dispose();
            _descriptionEmptyStyle.Dispose();
            _descriptionHoverStyle.Dispose();
            _descriptionFocusStyle.Dispose();
        }
        base.Dispose(disposing);
    }

    internal void Present(PartyMemberDetails? member, string name, GameSession session)
    {
        _actor = member?.Carried.Actor.Value; _name.Text = name;
        _class.Text = DisplayNames.Class(member) + (member?.Carried.Absent == true ? " · " + GameText.Get("party.absent") : member?.Carried.Hp == 0 ? " · " + GameText.Get("party.defeated") : "");
        string[] values = [Number(member?.Level), Number(member?.Attack), Number(member?.Defense), Number(member?.Agility),
            Number(member?.Carried.Exp), Number(member?.Move)];
        for (int i = 0; i < values.Length; i++)
        { _stats[i].Title.Text = GameText.Get("party.stat." + _titles[i].ToLowerInvariant()); _stats[i].Value.Text = values[i]; }
        _magicTitle.Text = GameText.Get("party.magic"); _itemsTitle.Text = GameText.Get("party.items");
        PresentVitals(member?.Carried.Hp, member?.MaxHp, member?.Carried.Mp, member?.MaxMp);
        _lastSession = session;
        _lastInventory = member?.Inventory;
        _lastDeployment = member?.Deployment;
        _lastHolder = member?.Deployment?.Definition;
        PresentSpells(member?.Spells);
        PresentInventory(member?.Inventory);
        RefreshDetailPresentation();
    }

    // Same flat widgets, projected from live public scalars rather than a carried-party snapshot.
    internal void PresentBattle(BattleInspectionUnit unit, string name, GameSession? session = null, string condition = "")
    {
        _actor = unit.Actor.Value; _name.Text = name;
        _class.Text = (unit.Ally ? DisplayNames.Name("name.class", unit.ClassId,
            unit.ClassName ?? GameText.Get("party.class-unavailable")) : GameText.Get("battle.inspect.not-applicable")) +
            " · " + DisplayNames.InspectionStatus(unit.Status);
        if (condition.Length > 0) _class.Text += " · " + condition;
        string[] values = [Number(unit.Level), Number(unit.Attack), Number(unit.Defense), Number(unit.Agility),
            unit.Ally ? Number(unit.Exp) : GameText.Get("battle.inspect.not-applicable"), Number(unit.Move)];
        if (!unit.Ally) values[0] = GameText.Get("battle.inspect.not-applicable");
        for (int i = 0; i < values.Length; i++)
        { _stats[i].Title.Text = GameText.Get("party.stat." + _titles[i].ToLowerInvariant()); _stats[i].Value.Text = values[i]; }
        PresentVitals(unit.Hp, unit.MaxHp, unit.Mp, unit.MaxMp);
        _magicTitle.Text = GameText.Get("party.magic"); _itemsTitle.Text = GameText.Get("party.items");
        _lastSession = session;
        _lastInventory = unit.Inventory;
        if (session is not null && session.Current.Mode == SessionMode.Battle &&
            session.Current.Battle.Actors.FirstOrDefault(a => a.Actor == unit.Actor) is { } actor)
        {
            _lastDeployment = actor.Deployment;
            _lastHolder = actor.Definition;
        }
        else
        {
            _lastDeployment = null;
            _lastHolder = null;
        }
        PresentSpells(unit.Spells);
        PresentInventory(unit.Inventory);
        RefreshDetailPresentation();
    }

    private void PresentVitals(int? hp, int? maxHp, int? mp, int? maxMp)
    {
        _hpCurrent = hp; _hpMaximum = maxHp;
        _mpCurrent = mp; _mpMaximum = maxMp;
        _hpValue.Text = BattleVitalGauge.Value(hp, maxHp);
        _mpValue.Text = BattleVitalGauge.Value(mp, maxMp);
    }

    // Group learned spells by spell family (SF2 4-spell full view, #2410) without mutating source data.
    private void PresentSpells(IReadOnlyList<PartySpell>? learned)
    {
        _spellGroups = GroupSpells(learned);
        int realSpells = _spellGroups.Count(g => !g.Placeholder);
        SpellSlot = realSpells == 0 ? 0 : Math.Clamp(SpellSlot, 0, realSpells - 1);
        if (_hoveredSpell >= _spellGroups.Length || (_hoveredSpell >= 0 && _spellGroups[_hoveredSpell].Placeholder))
            _hoveredSpell = -1;

        while (_spellRows.Count < _spellGroups.Length)
        {
            int index = _spellRows.Count;
            var surface = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            var row = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", 12);
            var icon = new IdentityIcon(3);
            var iconCell = new Control { CustomMinimumSize = new(48, 72), MouseFilter = MouseFilterEnum.Ignore, SizeFlagsVertical = SizeFlags.ShrinkCenter };
            iconCell.AddChild(icon);
            var copy = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
            copy.AddThemeConstantOverride("separation", 2);
            var titleRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            titleRow.AddThemeConstantOverride("separation", 8);
            var label = Text("Entry" + index);
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            var levelText = Text("SpellLevel" + index);
            levelText.ThemeTypeVariation = StoryTheme.HintRole;
            levelText.VerticalAlignment = VerticalAlignment.Center;
            levelText.HorizontalAlignment = HorizontalAlignment.Right;
            levelText.AddThemeColorOverride("font_color", StoryTheme.Selected);
            titleRow.AddChild(label);
            titleRow.AddChild(levelText);
            var pips = new SpellLevelPips();
            copy.AddChild(titleRow);
            copy.AddChild(pips);
            row.AddChild(iconCell);
            row.AddChild(copy);
            surface.AddChild(row);
            _spells.AddChild(surface);
            _spellRows.Add(new(surface, row, iconCell, icon, label, pips, levelText));
        }

        for (int i = 0; i < _spellRows.Count; i++)
        {
            var slot = _spellRows[i];
            bool visible = i < _spellGroups.Length;
            slot.Surface.Visible = visible;
            slot.Row.Visible = visible;
            if (!visible) continue;
            var group = _spellGroups[i];
            bool showLevels = !group.Placeholder && group.Levels.Length > 0;
            slot.IconCell.Visible = !group.Placeholder;
            slot.Icon.Present(_icons, group.Identity, selected: false);
            slot.Text.Text = group.Text;
            slot.Pips.Present(showLevels ? group.Levels : []);
            slot.LevelText.Visible = showLevels;
            slot.LevelText.Text = showLevels ? SpellLevelPips.FormatLevels(group.Levels) : "";
        }
    }

    private SpellGroup[] GroupSpells(IReadOnlyList<PartySpell>? learned)
    {
        if (learned is null)
            return [new(GameText.Get("party.value-unavailable"), null, [], [], Placeholder: true)];
        if (learned.Count == 0)
            return [new(GameText.Get("party.none-learned"), null, [], [], Placeholder: true)];

        var ordered = new List<(string Key, PartySpell First, List<SpellRef> Refs)>();
        var byKey = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var entry in learned)
        {
            string key = entry.Spell.Value;
            if (!byKey.TryGetValue(key, out int idx))
            {
                idx = ordered.Count;
                byKey[key] = idx;
                ordered.Add((key, entry, []));
            }
            if (!ordered[idx].Refs.Any(r => r.Level == entry.Spell.Level))
                ordered[idx].Refs.Add(entry.Spell);
        }

        var result = new SpellGroup[ordered.Count];
        for (int i = 0; i < ordered.Count; i++)
        {
            var (_, first, refs) = ordered[i];
            refs.Sort((a, b) => a.Level.CompareTo(b.Level));
            SpellRef[] sortedRefs = refs.ToArray();
            byte[] sortedLevels = sortedRefs.Select(r => r.Level).ToArray();
            string label = SpellBaseName(first, sortedLevels.Length > 0 ? sortedLevels[^1] : first.Spell.Level);
            result[i] = new(label, IdentityIcons.Spell(_definition, first.Spell), sortedRefs, sortedLevels, Placeholder: false);
        }
        return result;
    }

    private string SpellBaseName(PartySpell entry, byte maxLevel)
    {
        if (entry.Name is null) return GameText.Get("party.spell-unavailable", maxLevel);
        string resolved = DisplayNames.Spell(entry.Spell, entry.Name, level: false);
        string suffix = " " + entry.Spell.Level;
        if (resolved.EndsWith(suffix, StringComparison.Ordinal))
            resolved = resolved[..^suffix.Length];
        return resolved;
    }

    private void PresentInventory(IReadOnlyList<PartyInventorySlot>? inventory)
    {
        int previousCount = _slotCount;
        _slotCount = inventory?.Count ?? 0;
        ItemSlot = Math.Min(ItemSlot, Math.Max(0, _slotCount - 1));
        (string Name, string Status, Color StatusColor, string Observe)[] rows = inventory?.Select(slot =>
        {
            string baseName = $"{slot.Slot + 1}. " +
                (slot.Empty == true ? GameText.Get("party.empty") : slot.Empty is null ? GameText.Get("party.inventory-unavailable") : DisplayNames.Item(slot.ItemId, slot.Name ?? GameText.Get("party.item-unavailable")));
            string status = (slot.Equipped, slot.Broken) switch
            {
                (true, true) => GameText.Get("party.equipped") + " · " + GameText.Get("party.broken"),
                (true, false) => GameText.Get("party.equipped"),
                (false, true) => GameText.Get("party.broken"),
                _ => "",
            };
            Color statusColor = (slot.Equipped, slot.Broken) switch
            {
                (true, true) => EquippedBrokenTagColor,
                (true, false) => EquippedTagColor,
                (false, true) => BrokenTagColor,
                _ => Colors.White,
            };
            string observe = status.Length == 0 ? baseName : baseName + " · " + status;
            return (baseName, status, statusColor, observe);
        }).ToArray() ?? [(GameText.Get("party.inventory-unavailable"), "", Colors.White, GameText.Get("party.inventory-unavailable"))];
        _itemObserveTexts = rows.Select(r => r.Observe).ToArray();
        string?[] identities = inventory?.Select(slot => slot.ItemId is { } id ? IdentityIcons.Item(id) : null).ToArray() ?? [];
        _itemEmpty = inventory?.Select(slot => slot.Empty != false || slot.ItemId is null).ToArray() ?? rows.Select(_ => true).ToArray();
        if (_hoveredSlot >= _itemEmpty.Length || (_hoveredSlot >= 0 && _itemEmpty[_hoveredSlot]))
            _hoveredSlot = -1;

        bool selectable = MemberLayout;
        while (_itemRows.Count < rows.Length)
        {
            int slot = _itemRows.Count;
            var surface = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            var label = Text("Entry" + slot);
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            if (selectable) label.VerticalAlignment = VerticalAlignment.Center;
            label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            label.CustomMinimumSize = new(0, selectable ? _memberSlotHeight : 64);
            var status = Text("SlotStatus" + slot);
            status.ThemeTypeVariation = StoryTheme.HintRole;
            status.VerticalAlignment = VerticalAlignment.Center;
            status.HorizontalAlignment = HorizontalAlignment.Right;
            status.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            var row = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", 12);
            var icon = new IdentityIcon(3);
            var iconCell = new Control { CustomMinimumSize = new(48, 72), MouseFilter = MouseFilterEnum.Ignore, SizeFlagsVertical = SizeFlags.ShrinkCenter };
            Label? marker = null;
            if (selectable)
            {
                marker = Text("Focus");
                marker.VerticalAlignment = VerticalAlignment.Center;
                marker.CustomMinimumSize = new(18, 0);
                marker.AddThemeColorOverride("font_color", StoryTheme.Selected);
                row.AddChild(marker);
            }
            iconCell.AddChild(icon); row.AddChild(iconCell); row.AddChild(label); row.AddChild(status);
            if (selectable)
            {
                row.Name = "Slot" + (slot + 1);
                row.FocusMode = FocusModeEnum.All;
                row.FocusEntered += () =>
                {
                    FocusPane = 2;
                    if (ItemSlot != slot)
                    {
                        ItemSlot = slot;
                        _items.EnsureControlVisible(surface);
                    }
                    RefreshDetailPresentation();
                };
                row.FocusExited += RefreshDetailPresentation;
                var frame = MemberPageButton.Stack(row);
                frame.AddChild(ButtonFor!(_items, () => ReadingControl(2, slot).GrabFocus()));
                surface.AddChild(frame);
            }
            else surface.AddChild(row);
            _inventory.AddChild(surface);
            _itemRows.Add(new(surface, row, label, status, icon, marker));
        }

        for (int i = 0; i < _itemRows.Count; i++)
        {
            var slotRow = _itemRows[i];
            bool visible = i < rows.Length;
            slotRow.Surface.Visible = visible;
            slotRow.Row.Visible = visible;
            bool highlighted = (selectable && i < _slotCount && slotRow.Row.HasFocus()) || i == _hoveredSlot;
            slotRow.Icon.Present(_icons, i < identities.Length ? identities[i] : null, highlighted);
            if (!visible) continue;
            slotRow.Text.Text = rows[i].Name;
            bool hasStatus = rows[i].Status.Length > 0;
            slotRow.Status.Visible = hasStatus;
            slotRow.Status.Text = rows[i].Status;
            if (hasStatus) slotRow.Status.AddThemeColorOverride("font_color", rows[i].StatusColor);
        }

        if (MemberLayout && previousCount != _slotCount)
        {
            for (int i = 0; i < _slotCount; i++)
            {
                var row = _itemRows[i].Row;
                row.FocusNeighborTop = row.GetPathTo(_itemRows[(i + _slotCount - 1) % _slotCount].Row);
                row.FocusNeighborBottom = row.GetPathTo(_itemRows[(i + 1) % _slotCount].Row);
            }
        }
    }

    private void PaintInteractiveRows()
    {
        for (int i = 0; i < _spellRows.Count; i++)
        {
            var row = _spellRows[i];
            if (!row.Surface.Visible) continue;
            bool placeholder = i >= _spellGroups.Length || _spellGroups[i].Placeholder;
            bool hovered = !placeholder && i == _hoveredSpell;
            bool focused = !placeholder && MemberLayout && FocusPane == 1 && i == SpellSlot && _hoveredSpell < 0 && _hoveredSlot < 0;
            row.Surface.AddThemeStyleboxOverride("panel", focused ? _rowFocusedStyle : hovered ? _rowHoverStyle : _rowIdleStyle);
            row.Icon.Present(_icons, !placeholder ? _spellGroups[i].Identity : null, hovered || focused);
            row.Text.Modulate = placeholder ? StoryTheme.Unavailable : focused || hovered ? StoryTheme.Selected : Colors.White;
        }

        for (int i = 0; i < _itemRows.Count; i++)
        {
            var row = _itemRows[i];
            if (!row.Surface.Visible) continue;
            bool empty = i < _itemEmpty.Length && _itemEmpty[i];
            bool hovered = !empty && i == _hoveredSlot;
            bool focused = MemberLayout && i < _slotCount && row.Row.HasFocus();
            row.Surface.AddThemeStyleboxOverride("panel", focused ? _rowFocusedStyle : hovered ? _rowHoverStyle : _rowIdleStyle);
            if (row.Marker is { } marker) marker.Text = focused ? "›" : "";
            row.Text.Modulate = focused || hovered ? StoryTheme.Selected : empty ? StoryTheme.Unavailable : Colors.White;
            if (i < _slotCount)
                row.Icon.Present(_icons, _lastInventory?[i].ItemId is { } id ? IdentityIcons.Item(id) : null, hovered || focused);
        }
    }

    private void RefreshDescription()
    {
        string text = "";
        object? subject = _actor;
        bool fromHover = false;
        bool forSpell = false;
        if (_lastSession is not null)
        {
            if (_hoveredSpell >= 0 && _hoveredSpell < _spellGroups.Length && !_spellGroups[_hoveredSpell].Placeholder)
            {
                var group = _spellGroups[_hoveredSpell];
                text = SpellDescriptions.ReadGroup(_lastSession.Definition, _lastSession.Current, group.SpellRefs, _lastDeployment);
                subject = (_actor, "spell-hover", _hoveredSpell);
                fromHover = true;
                forSpell = true;
            }
            else if (_hoveredSlot >= 0 && _hoveredSlot < _slotCount && !_itemEmpty[_hoveredSlot])
            {
                var slot = _lastInventory?.ElementAtOrDefault(_hoveredSlot);
                text = ItemDescriptions.Read(_lastSession.Definition, _lastSession.Current, slot?.ItemId, _lastHolder, slot?.Broken == true);
                subject = (_actor, "item-hover", _hoveredSlot);
                fromHover = true;
            }
            else if (MemberLayout && FocusPane == 1 && _spellGroups.Length > 0 && SpellSlot < _spellGroups.Length && !_spellGroups[SpellSlot].Placeholder)
            {
                var group = _spellGroups[SpellSlot];
                text = SpellDescriptions.ReadGroup(_lastSession.Definition, _lastSession.Current, group.SpellRefs, _lastDeployment);
                subject = (_actor, "spell-focus", SpellSlot);
                forSpell = true;
            }
            else if (MemberLayout && FocusPane == 2 && _slotCount > 0)
            {
                var slot = _lastInventory?.ElementAtOrDefault(ItemSlot);
                text = ItemDescriptions.Read(_lastSession.Definition, _lastSession.Current, slot?.ItemId, _lastHolder, slot?.Broken == true);
                subject = (_actor, "item-focus", ItemSlot);
            }
        }
        _descriptionForSpell = forSpell && !string.IsNullOrWhiteSpace(text);
        _description.Present(text, subject);
        var style = string.IsNullOrWhiteSpace(text) ? _descriptionEmptyStyle
            : fromHover ? _descriptionHoverStyle : _descriptionFocusStyle;
        _descriptionCard?.AddThemeStyleboxOverride("panel", style);
        PositionDescriptionTooltip();
    }

    private void PositionDescriptionTooltip()
    {
        if (_descriptionCard is null || Size.X <= 0 || Size.Y <= 0) return;
        float sideInset = MemberLayout ? 28f : 24f;
        float bottomY = Size.Y - 22f;
        float maxHeight = Math.Max(168f, Size.Y - 44f);
        float measured = _description.Body.Visible ? _description.Body.GetMinimumSize().Y + 32f : 0f;
        float x, width, height;
        if (_descriptionForSpell)
        {
            x = _items.Size.X > 0 ? (_items.GlobalPosition.X - GlobalPosition.X) : sideInset + (Size.X - sideInset * 2f) * 0.5f;
            width = _items.Size.X > 0 ? _items.Size.X : (Size.X - sideInset * 2f) * 0.5f;
            height = Mathf.Clamp(Mathf.Max(148f, measured), 148f, maxHeight);
        }
        else
        {
            x = _magic.Size.X > 0 ? (_magic.GlobalPosition.X - GlobalPosition.X) : sideInset;
            width = _magic.Size.X > 0 ? _magic.Size.X : (Size.X - sideInset * 2f) * 0.5f;
            // Keep baseline 168px invariant across 1-3 line items and empty slots, while expanding for longer descriptions.
            height = Mathf.Clamp(Mathf.Max(168f, measured), 168f, maxHeight);
        }
        var targetPos = new Vector2(x, Math.Max(22f, bottomY - height));
        var targetSize = new Vector2(Math.Max(220f, width), height);
        if (!_descriptionCard.Position.IsEqualApprox(targetPos)) _descriptionCard.Position = targetPos;
        if (!_descriptionCard.Size.IsEqualApprox(targetSize)) _descriptionCard.Size = targetSize;
    }

    internal bool WheelDescription(Vector2 position, int step) =>
        _description.Body.Visible && _description.Wheel(position, step);

    private void RefreshDetailPresentation()
    {
        _magicTitle.Modulate = FocusPane == 1 || _hoveredSpell >= 0 ? StoryTheme.Selected : StoryTheme.SectionHeaderColor;
        _itemsTitle.Modulate = FocusPane == 2 || _hoveredSlot >= 0 ? StoryTheme.Selected : StoryTheme.SectionHeaderColor;
        PaintInteractiveRows();
        RefreshDescription();
    }

    internal void UpdateHover(Vector2 position)
    {
        int nextSpell = -1, nextSlot = -1;
        if (IsVisibleInTree())
        {
            var magicClip = _magic.GetGlobalRect();
            if (magicClip.HasPoint(position))
            {
                for (int i = 0; i < _spellGroups.Length && i < _spellRows.Count; i++)
                {
                    if (_spellGroups[i].Placeholder || !_spellRows[i].Surface.IsVisibleInTree()) continue;
                    if (magicClip.Intersection(_spellRows[i].Surface.GetGlobalRect()).HasPoint(position))
                    { nextSpell = i; break; }
                }
            }
            if (nextSpell < 0)
            {
                var itemsClip = _items.GetGlobalRect();
                if (itemsClip.HasPoint(position))
                {
                    for (int i = 0; i < _slotCount && i < _itemRows.Count; i++)
                    {
                        if (_itemEmpty[i] || !_itemRows[i].Surface.IsVisibleInTree()) continue;
                        if (itemsClip.Intersection(_itemRows[i].Surface.GetGlobalRect()).HasPoint(position))
                        { nextSlot = i; break; }
                    }
                }
            }
        }
        if (nextSpell == _hoveredSpell && nextSlot == _hoveredSlot) return;
        _hoveredSpell = nextSpell;
        _hoveredSlot = nextSlot;
        RefreshDetailPresentation();
    }

    internal void ClearHover()
    {
        if (_hoveredSpell < 0 && _hoveredSlot < 0) return;
        _hoveredSpell = -1;
        _hoveredSlot = -1;
        RefreshDetailPresentation();
    }

    internal void BeginMemberReading(int pane, int itemSlot, MemberPageMode mode)
    {
        ResetReading();
        FocusPane = pane;
        ItemSlot = itemSlot;
        _items.FollowFocus = mode != MemberPageMode.Browse;
        _items.MouseBehaviorRecursive = mode == MemberPageMode.PickItem
            ? MouseBehaviorRecursiveEnum.Enabled : MouseBehaviorRecursiveEnum.Inherited;
    }

    internal void ResetReading(bool keepItemSlot = false)
    {
        _magic.ScrollVertical = 0;
        SpellSlot = 0;
        _hoveredSpell = -1;
        _hoveredSlot = -1;
        if (keepItemSlot) return;
        ItemSlot = 0;
        _items.ScrollVertical = 0;
    }

    internal void MoveSpellFocus(int step)
    {
        int count = _spellGroups.Count(g => !g.Placeholder);
        if (count > 0)
        {
            SpellSlot = (SpellSlot + step + count) % count;
            if (SpellSlot < _spellRows.Count) _magic.EnsureControlVisible(_spellRows[SpellSlot].Surface);
            RefreshDetailPresentation();
        }
        else ScrollFocused(step * 112);
    }

    internal void ScrollFocused(int step) { if (FocusPane == 1) _magic.ScrollVertical += step; if (FocusPane == 2) _items.ScrollVertical += step; }
    internal void Wheel(Vector2 position, int step)
    {
        if (_magic.GetGlobalRect().HasPoint(position)) _magic.ScrollVertical += step;
        if (_items.GetGlobalRect().HasPoint(position)) _items.ScrollVertical += step;
        _description.Wheel(position, step);
    }
    internal object Card() => new { actor = _actor, name = _name.Text, visible = IsVisibleInTree(),
        rect = BattleMapViewport.Rectangle(GetGlobalRect()),
        hp = ObserveVital(_hpTitle, _hpValue, _hpCurrent, _hpMaximum),
        mp = ObserveVital(_mpTitle, _mpValue, _mpCurrent, _mpMaximum) };
    internal object Observe() => new { rect = BattleMapViewport.Rectangle(GetGlobalRect()), name = _name.Text,
        nameRect = BattleMapViewport.Rectangle(_name.GetGlobalRect()), hpRect = BattleMapViewport.Rectangle(_hpRow.GetGlobalRect()),
        mpRect = BattleMapViewport.Rectangle(_mpRow.GetGlobalRect()), classText = _class.Text,
        stats = _stats.Select(pair => new { label = pair.Title.Text, value = pair.Value.Text,
            labelRect = BattleMapViewport.Rectangle(pair.Title.GetGlobalRect()), valueRect = BattleMapViewport.Rectangle(pair.Value.GetGlobalRect()) }),
        magic = ObserveSpells(), items = ObserveItems(),
        itemSlot = MemberLayout && FocusPane == 2 && _slotCount > 0 ? ItemSlot : (int?)null, description = _description.Observe(),
        hpVisible = _hpRow.IsVisibleInTree(), mpVisible = _mpRow.IsVisibleInTree() };

    private static object ObserveVital(Label label, Label value, int? current, int? maximum) => new
    {
        label = label.Text, current, maximum, text = value.Text,
        fontSize = value.GetThemeFontSize("font_size"),
        labelFontSize = label.GetThemeFontSize("font_size"),
        labelRect = BattleMapViewport.Rectangle(label.GetGlobalRect()),
        valueMinimumWidth = value.GetMinimumSize().X,
        valueRect = BattleMapViewport.Rectangle(value.GetGlobalRect()),
    };

    private object ObserveSpells() => new
    {
        rect = BattleMapViewport.Rectangle(_magic.GetGlobalRect()), scroll = _magic.ScrollVertical, height = _spells.Size.Y,
        entries = _spellRows.Select((row, i) => (row, i)).Where(pair => pair.row.Row.Visible).Select(pair => new
        {
            text = pair.row.Text.Text,
            levels = pair.i < _spellGroups.Length ? _spellGroups[pair.i].Levels : [],
            levelText = pair.row.LevelText.Visible ? pair.row.LevelText.Text : "",
            minimumHeight = pair.row.Text.GetMinimumSize().Y,
            rect = BattleMapViewport.Rectangle(pair.row.Text.GetGlobalRect()),
            rowRect = BattleMapViewport.Rectangle(pair.row.Surface.GetGlobalRect()),
            icon = pair.row.Icon.Observe(),
        }),
    };

    private object ObserveItems() => new
    {
        rect = BattleMapViewport.Rectangle(_items.GetGlobalRect()), scroll = _items.ScrollVertical, height = _inventory.Size.Y,
        entries = _itemRows.Select((row, i) => (row, i)).Where(pair => pair.row.Row.Visible).Select(pair => new
        {
            text = pair.i < _itemObserveTexts.Length ? _itemObserveTexts[pair.i] : pair.row.Text.Text,
            status = pair.row.Status.Visible ? pair.row.Status.Text : "",
            minimumHeight = pair.row.Text.GetMinimumSize().Y,
            rect = BattleMapViewport.Rectangle(pair.row.Text.GetGlobalRect()),
            rowRect = BattleMapViewport.Rectangle(pair.row.Surface.GetGlobalRect()),
            icon = pair.row.Icon.Observe(),
        }),
    };

    private static StyleBoxFlat RowStyle(Color fill, Color border) => new()
    {
        BgColor = fill, BorderColor = border,
        BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
        ContentMarginLeft = 8, ContentMarginRight = 8, ContentMarginTop = 2, ContentMarginBottom = 2,
    };

    private static string Number(object? value) => value?.ToString() ?? GameText.Get("party.value-unavailable");
    private static Label Text(string name) => new() { Name = name, MouseFilter = MouseFilterEnum.Ignore };
    private static ScrollContainer Scroll(string name) => UiPrimitives.ReadingScroll(name);
}
