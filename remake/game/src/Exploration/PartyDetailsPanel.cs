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

// Card-based character details sheet with SF2 grouped 4-spell full view (#2790 / #2410).
internal sealed partial class PartyDetailsPanel : Panel
{
    private sealed record SpellGroup(string Text, string? Identity, byte[] Levels, bool Placeholder);
    private sealed record SpellRow(PanelContainer Card, HBoxContainer Row, Control IconCell, IdentityIcon Icon, Label Text, SpellLevelPips Pips, Label LevelText);
    private sealed record ItemRow(PanelContainer Card, HBoxContainer Row, Label Text, Label Status, IdentityIcon Icon, Label? Marker);
    private static readonly Color EquippedTagColor = new("ffa84c");
    private static readonly Color BrokenTagColor = new("ff7b6b");
    private static readonly Color EquippedBrokenTagColor = new("ff9257");

    private readonly Label _name = Text("MemberName"), _class = Text("Class");
    private readonly string[] _titles = ["LEVEL", "ATTACK", "DEFENSE", "AGILITY", "EXP", "MOVE"];
    private readonly List<(Label Title, Label Value)> _stats = [];
    private readonly BattleVitalGauge _hp = new("HP"), _mp = new("MP");
    private readonly Label _unknownHp = Text("UnknownHP"), _unknownMp = Text("UnknownMP");
    private readonly Label _magicTitle = Text("MagicTitle"), _itemsTitle = Text("ItemsTitle");
    private readonly ScrollContainer _magic = Scroll("Magic"), _items = Scroll("Items");
    private readonly VBoxContainer _spells = new(), _inventory = new();
    private readonly List<SpellRow> _spellRows = [];
    private readonly List<ItemRow> _itemRows = [];
    private ItemDescriptionView? _description;
    private readonly StyleBoxFlat _slotIdleStyle = StoryTheme.SlotSurfaceStyle(selected: false, horizontal: 10, vertical: 4);
    private readonly StyleBoxFlat _slotHoverStyle = new()
    {
        BgColor = new(StoryTheme.ActionHover), BorderColor = new("5482cc"),
        BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
        ContentMarginLeft = 10, ContentMarginRight = 10, ContentMarginTop = 4, ContentMarginBottom = 4,
    };
    private readonly StyleBoxFlat _slotSelectedStyle = StoryTheme.SlotSurfaceStyle(selected: true, horizontal: 10, vertical: 4);
    private readonly StyleBoxFlat _slotEmptyStyle = new()
    {
        BgColor = new("081b47b8"), BorderColor = new("24417a"),
        BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
        ContentMarginLeft = 10, ContentMarginRight = 10, ContentMarginTop = 4, ContentMarginBottom = 4,
    };
    private readonly StyleBoxFlat _placeholderSpellStyle = new()
    {
        BgColor = Colors.Transparent, BorderColor = Colors.Transparent,
        ContentMarginLeft = 6, ContentMarginRight = 6, ContentMarginTop = 8, ContentMarginBottom = 8,
    };
    private readonly StyleBoxFlat _cardIdleStyle = StoryTheme.SubCardStyle(14, 10);
    private readonly StyleBoxFlat _cardActiveStyle = new()
    {
        BgColor = new("0a2154e0"), BorderColor = new("e8be4e"),
        BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
        ContentMarginLeft = 14, ContentMarginRight = 14, ContentMarginTop = 10, ContentMarginBottom = 10,
    };
    private readonly StyleBoxFlat _portraitMatStyle = new()
    {
        BgColor = new("061334"), BorderColor = new("b58d34"),
        BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
        ContentMarginLeft = 6, ContentMarginRight = 6, ContentMarginTop = 6, ContentMarginBottom = 6,
    };
    private readonly StyleBoxFlat _descriptionActiveStyle = StoryTheme.SubCardStyle(16, 10);
    private readonly StyleBoxFlat _descriptionEmptyStyle = new()
    {
        BgColor = new("06153878"), BorderColor = new("1d3a7078"),
        BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
        ContentMarginLeft = 16, ContentMarginRight = 16, ContentMarginTop = 10, ContentMarginBottom = 10,
    };

    private PanelContainer? _magicCard, _itemsCard, _descriptionCard;
    private byte[][] _spellLevels = [];
    private string[] _itemObserveTexts = [];
    private bool[] _itemEmpty = [];
    private int _hoveredSlot = -1;
    internal int ItemSlot { get; private set; }
    private IdentityIcons _icons = null!;
    private ScenarioDefinition _definition = null!;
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
    // uses the same detail projection with its own mapped reading pane.
    internal int FocusPane { get; set; }
    internal Func<ScrollContainer?, Action, MemberPageButton>? ButtonFor { get; init; }
    internal CenterContainer? PortraitSlot { get; init; }
    internal Control? WalkSpriteSlot { get; init; }
    internal Control? RecordSlot { get; init; }
    private bool MemberLayout => PortraitSlot is not null;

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

        _spells.SizeFlagsHorizontal = _inventory.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _spells.AddThemeConstantOverride("separation", 8); _inventory.AddThemeConstantOverride("separation", 8);
        if (MemberLayout)
        {
            ConfigureMemberReaders();
            _items.Resized += FitMemberSlotGaps;
            _inventory.MinimumSizeChanged += FitMemberSlotGaps;
        }
        else _magic.AddChild(_spells);
        _items.AddChild(_inventory);
        if (PortraitSlot is { } portrait) BuildMemberSheet(portrait);
        else BuildInspectionSheet();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _slotIdleStyle.Dispose();
            _slotHoverStyle.Dispose();
            _slotSelectedStyle.Dispose();
            _slotEmptyStyle.Dispose();
            _placeholderSpellStyle.Dispose();
            _cardIdleStyle.Dispose();
            _cardActiveStyle.Dispose();
            _portraitMatStyle.Dispose();
            _descriptionActiveStyle.Dispose();
            _descriptionEmptyStyle.Dispose();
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
        _hp.Visible = member?.MaxHp is not null; _mp.Visible = member?.MaxMp is not null;
        _unknownHp.Visible = !_hp.Visible; _unknownMp.Visible = !_mp.Visible;
        _unknownHp.Text = $"HP   {member?.Carried.Hp.ToString() ?? GameText.Get("party.value-unavailable")} / {GameText.Get("party.value-unavailable")}";
        _unknownMp.Text = $"MP   {member?.Carried.Mp.ToString() ?? GameText.Get("party.value-unavailable")} / {GameText.Get("party.value-unavailable")}";
        _hp.Present(member?.Carried.Hp, member?.MaxHp);
        _mp.Present(member?.Carried.Mp, member?.MaxMp);
        _hp.AlignValueColumn(_mp);
        PresentSpells(member?.Spells);
        PresentInventory(member?.Inventory);
        PresentDescription(session, member?.Inventory, member?.Deployment?.Definition);
        RefreshDetailPresentation();
    }

    // Same detail widgets, projected from live public scalars rather than a carried-party snapshot.
    internal void PresentBattle(BattleInspectionUnit unit, string name, GameSession? memberSession = null, string condition = "")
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
        _hp.Show(); _mp.Show(); _unknownHp.Hide(); _unknownMp.Hide();
        _hp.Present(unit.Hp, unit.MaxHp); _mp.Present(unit.Mp, unit.MaxMp);
        _hp.AlignValueColumn(_mp);
        _magicTitle.Text = GameText.Get("party.magic"); _itemsTitle.Text = GameText.Get("party.items");
        PresentSpells(unit.Spells);
        PresentInventory(unit.Inventory);
        if (memberSession is not null)
            PresentDescription(memberSession, unit.Inventory, memberSession.Current.Battle.GetActor(unit.Actor).Definition);
        RefreshDetailPresentation();
    }

    // Group learned spells by spell family (SF2 4-spell full view, #2410) without mutating source data.
    private void PresentSpells(IReadOnlyList<PartySpell>? learned)
    {
        SpellGroup[] groups = GroupSpells(learned);
        _spellLevels = groups.Select(g => g.Levels).ToArray();
        while (_spellRows.Count < groups.Length)
        {
            int index = _spellRows.Count;
            var card = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            var row = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", 12);
            int iconScale = MemberLayout ? 3 : 3;
            var icon = new IdentityIcon(iconScale);
            var iconCell = new Control { CustomMinimumSize = new(16 * iconScale, 24 * iconScale), MouseFilter = MouseFilterEnum.Ignore, SizeFlagsVertical = SizeFlags.ShrinkCenter };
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
            card.AddChild(row);
            _spells.AddChild(card);
            _spellRows.Add(new(card, row, iconCell, icon, label, pips, levelText));
        }

        for (int i = 0; i < _spellRows.Count; i++)
        {
            var slot = _spellRows[i];
            bool visible = i < groups.Length;
            slot.Card.Visible = visible;
            slot.Row.Visible = visible;
            if (!visible) continue;
            var group = groups[i];
            bool showLevels = !group.Placeholder && group.Levels.Length > 0;
            slot.Card.AddThemeStyleboxOverride("panel", group.Placeholder ? _placeholderSpellStyle : _slotIdleStyle);
            slot.IconCell.Visible = !group.Placeholder;
            slot.Icon.Present(_icons, group.Identity, selected: false);
            slot.Text.Text = group.Text;
            slot.Text.Modulate = group.Placeholder ? StoryTheme.Unavailable : Colors.White;
            slot.Pips.Present(showLevels ? group.Levels : []);
            slot.LevelText.Visible = showLevels;
            slot.LevelText.Text = showLevels ? SpellLevelPips.FormatLevels(group.Levels) : "";
        }
    }

    private SpellGroup[] GroupSpells(IReadOnlyList<PartySpell>? learned)
    {
        if (learned is null)
            return [new(GameText.Get("party.value-unavailable"), null, [], Placeholder: true)];
        if (learned.Count == 0)
            return [new(GameText.Get("party.none-learned"), null, [], Placeholder: true)];

        var ordered = new List<(string Key, PartySpell First, List<byte> Levels)>();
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
            if (!ordered[idx].Levels.Contains(entry.Spell.Level))
                ordered[idx].Levels.Add(entry.Spell.Level);
        }

        var result = new SpellGroup[ordered.Count];
        for (int i = 0; i < ordered.Count; i++)
        {
            var (_, first, levels) = ordered[i];
            levels.Sort();
            byte[] sorted = levels.ToArray();
            string label = SpellBaseName(first, sorted.Length > 0 ? sorted[^1] : first.Spell.Level);
            result[i] = new(label, IdentityIcons.Spell(_definition, first.Spell), sorted, Placeholder: false);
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
        _itemEmpty = inventory?.Select(slot => slot.Empty == true).ToArray() ?? rows.Select(_ => true).ToArray();

        bool selectable = MemberLayout;
        while (_itemRows.Count < rows.Length)
        {
            int slot = _itemRows.Count;
            var card = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            var label = Text("Entry" + slot);
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            if (selectable) label.VerticalAlignment = VerticalAlignment.Center;
            label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            label.CustomMinimumSize = new(0, selectable ? _memberSlotHeight : 56);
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
                        _items.EnsureControlVisible(card);
                    }
                    PaintItemSlots();
                };
                row.FocusExited += PaintItemSlots;
                var frame = MemberPageButton.Stack(row);
                var button = ButtonFor!(_items, () => ReadingControl(2, slot).GrabFocus());
                button.MouseEntered += () => { _hoveredSlot = slot; PaintItemSlots(); };
                button.MouseExited += () => { if (_hoveredSlot == slot) { _hoveredSlot = -1; PaintItemSlots(); } };
                frame.AddChild(button);
                card.AddChild(frame);
            }
            else card.AddChild(row);
            _inventory.AddChild(card);
            _itemRows.Add(new(card, row, label, status, icon, marker));
        }

        for (int i = 0; i < _itemRows.Count; i++)
        {
            var slotRow = _itemRows[i];
            bool visible = i < rows.Length;
            slotRow.Card.Visible = visible;
            slotRow.Row.Visible = visible;
            bool focused = selectable && i < _slotCount && slotRow.Row.HasFocus();
            slotRow.Icon.Present(_icons, i < identities.Length ? identities[i] : null, focused);
            if (!visible) continue;
            slotRow.Text.Text = rows[i].Name;
            bool hasStatus = rows[i].Status.Length > 0;
            slotRow.Status.Visible = hasStatus;
            slotRow.Status.Text = rows[i].Status;
            if (hasStatus) slotRow.Status.AddThemeColorOverride("font_color", rows[i].StatusColor);
        }
        PaintItemSlots();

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

    private void PaintItemSlots()
    {
        for (int i = 0; i < _itemRows.Count; i++)
        {
            if (!_itemRows[i].Card.Visible) continue;
            bool empty = i < _itemEmpty.Length && _itemEmpty[i];
            bool focused = MemberLayout && i < _slotCount && _itemRows[i].Row.HasFocus();
            bool hovered = MemberLayout && i == _hoveredSlot;
            var style = focused ? _slotSelectedStyle : hovered ? _slotHoverStyle : empty ? _slotEmptyStyle : _slotIdleStyle;
            _itemRows[i].Card.AddThemeStyleboxOverride("panel", style);
            if (_itemRows[i].Marker is { } marker) marker.Text = focused ? "›" : "";
            _itemRows[i].Text.Modulate = focused ? StoryTheme.Selected : empty ? StoryTheme.Unavailable : Colors.White;
        }
    }

    private void PresentDescription(GameSession session, IReadOnlyList<PartyInventorySlot>? inventory,
        BattleActorDefinition? holder)
    {
        if (_description is null) return;
        var slot = inventory?.ElementAtOrDefault(ItemSlot);
        string text = FocusPane == 2
            ? ItemDescriptions.Read(session.Definition, session.Current, slot?.ItemId, holder, slot?.Broken == true) : "";
        _description.Present(text, (_actor, ItemSlot));
        _descriptionCard?.AddThemeStyleboxOverride("panel", text.Length > 0 ? _descriptionActiveStyle : _descriptionEmptyStyle);
    }

    private void RefreshDetailPresentation()
    {
        _magicTitle.Modulate = FocusPane == 1 ? StoryTheme.Selected : StoryTheme.SectionHeaderColor;
        _itemsTitle.Modulate = FocusPane == 2 ? StoryTheme.Selected : StoryTheme.SectionHeaderColor;
        _magicCard?.AddThemeStyleboxOverride("panel", FocusPane == 1 ? _cardActiveStyle : _cardIdleStyle);
        _itemsCard?.AddThemeStyleboxOverride("panel", FocusPane == 2 ? _cardActiveStyle : _cardIdleStyle);
        PaintItemSlots();
    }

    internal void ClearHover()
    {
        if (_hoveredSlot < 0) return;
        _hoveredSlot = -1;
        PaintItemSlots();
    }

    internal void ResetReading(bool keepItemSlot = false)
    {
        _magic.ScrollVertical = 0;
        _hoveredSlot = -1;
        if (keepItemSlot) return;
        ItemSlot = 0;
        _items.ScrollVertical = 0;
    }

    internal void ScrollFocused(int step) { if (FocusPane == 1) _magic.ScrollVertical += step; if (FocusPane == 2) _items.ScrollVertical += step; }
    internal void Wheel(Vector2 position, int step)
    {
        if (_magic.GetGlobalRect().HasPoint(position)) _magic.ScrollVertical += step;
        if (_items.GetGlobalRect().HasPoint(position)) _items.ScrollVertical += step;
    }
    internal object Card() => new { actor = _actor, name = _name.Text, visible = IsVisibleInTree(),
        rect = BattleMapViewport.Rectangle(GetGlobalRect()), hp = _hp.Observe(), mp = _mp.Observe() };
    internal object Observe() => new { rect = BattleMapViewport.Rectangle(GetGlobalRect()), name = _name.Text,
        nameRect = BattleMapViewport.Rectangle(_name.GetGlobalRect()), hpRect = BattleMapViewport.Rectangle(_hp.GetGlobalRect()),
        mpRect = BattleMapViewport.Rectangle(_mp.GetGlobalRect()), classText = _class.Text,
        stats = _stats.Select(pair => new { label = pair.Title.Text, value = pair.Value.Text,
            labelRect = BattleMapViewport.Rectangle(pair.Title.GetGlobalRect()), valueRect = BattleMapViewport.Rectangle(pair.Value.GetGlobalRect()) }),
        magic = ObserveSpells(), items = ObserveItems(),
        itemSlot = MemberLayout && FocusPane == 2 && _slotCount > 0 ? ItemSlot : (int?)null, description = _description?.Observe(),
        hpVisible = _hp.IsVisibleInTree(), mpVisible = _mp.IsVisibleInTree() };

    private object ObserveSpells() => new
    {
        rect = BattleMapViewport.Rectangle(_magic.GetGlobalRect()), scroll = _magic.ScrollVertical, height = _spells.Size.Y,
        entries = _spellRows.Select((row, i) => (row, i)).Where(pair => pair.row.Row.Visible).Select(pair => new
        {
            text = pair.row.Text.Text,
            levels = pair.i < _spellLevels.Length ? _spellLevels[pair.i] : [],
            levelText = pair.row.LevelText.Visible ? pair.row.LevelText.Text : "",
            minimumHeight = pair.row.Text.GetMinimumSize().Y,
            rect = BattleMapViewport.Rectangle(pair.row.Text.GetGlobalRect()),
            rowRect = BattleMapViewport.Rectangle(pair.row.Card.GetGlobalRect()),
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
            rowRect = BattleMapViewport.Rectangle(pair.row.Card.GetGlobalRect()),
            icon = pair.row.Icon.Observe(),
        }),
    };

    private static string Number(object? value) => value?.ToString() ?? GameText.Get("party.value-unavailable");
    private static Label Text(string name) => new() { Name = name, MouseFilter = MouseFilterEnum.Ignore };
    private static ScrollContainer Scroll(string name) => UiPrimitives.ReadingScroll(name);
}
