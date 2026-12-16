using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Disposable focus and gestures only; session queries and consumers own every action.
internal sealed partial class FieldMenuView : Control
{
    internal const int DepotIndex = 4;
    private readonly FieldServiceMenu _menu = new(
        ("field-menu", "Member", "field-menu.member"), ("field-menu", "Magic", "field-menu.magic"),
        ("field-menu", "Item", "field-menu.item"), ("field-menu", "Search", "field-menu.search"),
        ("adventure-depot", "Depot", "caravan.depot")) { UseMenuArea = true };
    private readonly ColorRect _shade = UiPrimitives.Shade(StoryTheme.ShadeGameplay);
    internal required Control Entry { get; init; }
    internal required Label EntryBinding { get; init; }
    internal required Label EntryTitle { get; init; }
    private readonly MenuInteraction _interaction = new();
    private GameInput _input = null!;
    private Action<int> _choose = null!;
    private Action _close = null!, _begin = null!;
    private ExplorationVisuals? _visuals;
    private bool _configured, _requiresRelease = true;
    private readonly bool[] _available = new bool[DepotIndex + 1];
    private int _index;
    private long _generation;
    internal void ProtectSubject(Rect2? subject) { _menu.ProtectedSubject = subject; }
    internal bool Open => _menu.Visible;
    internal Rect2? OccupiedRect => Open ? _menu.GetGlobalRect() : null;
    internal string? AssetError { get; private set; }
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.Create(); MouseFilter = MouseFilterEnum.Ignore;
        AddChild(_shade); AddChild(_menu);
        Resized += _interaction.Cancel;
        Entry.ItemRectChanged += _interaction.Cancel;
        _menu.InvalidatePointer = _interaction.Cancel; HideMenu(); Entry.Hide();
    }
    internal void Begin() { _generation++; _menu.Show(); _shade.Show(); Entry.Hide(); Suspend(); }
    internal void HideMenu() { _generation++; _menu.Hide(); _shade.Hide(); Suspend(); }
    internal void Present(GameInput input, ExplorationVisuals? visuals, bool entry, bool party, bool preparation, bool search, DepotEntry depot,
        Action begin, Action<int> choose, Action close)
    {
        _input = input; _begin = begin; _choose = choose; _close = close;
        if (!_configured || !ReferenceEquals(_visuals, visuals))
        {
            _configured = true; _visuals = visuals; AssetError = null;
            try { _menu.Configure("field-menu", visuals?.FieldMenu, visuals?.HdFieldMenu); }
            catch (Exception error) when (error is InvalidOperationException or ArgumentException) { AssetError = error.Message; }
        }
        Entry.Visible = entry && !Open && AssetError is null;
        EntryBinding.Text = input.GameplayCancelHint() + " ·";
        EntryTitle.Text = GameText.Get("field-menu.title");
        _interaction.ReleaseIfNeutral(); if (!input.GameplayHeld) _requiresRelease = false;
        if (!Open) return;
        _available[0] = party;
        _available[1] = _available[2] = preparation;
        _available[3] = search;
        _available[DepotIndex] = depot == DepotEntry.Available;
        string reason = GameText.Get(_index switch
        {
            DepotIndex => depot switch
            {
                DepotEntry.Available => "field-menu.depot-help",
                DepotEntry.Riding => "field-menu.depot-riding",
                DepotEntry.Unsettled => "field-menu.depot-settling",
                _ => "field-menu.depot-unavailable",
            },
            _ when !_available[_index] => "field-menu.unavailable",
            0 => "field-menu.member-help",
            1 => "field-menu.magic-help",
            2 => "field-menu.item-help",
            _ => "field-menu.search-help",
        });
        string hint = GameText.Get("prepare.hint", input.CompactHint(GameAction.Up), input.CompactHint(GameAction.Down), input.CompactHint(GameAction.Confirm), input.CompactHint(GameAction.Cancel));
        if (_menu.ReadingOverflow) hint += "\n" + GameText.Get("host.menu-reading", input.CompactHint(GameAction.Left), input.CompactHint(GameAction.Right));
        _menu.Present(input, _index, GameText.Get("field-menu.title"), reason, hint, _available);
    }
    internal void Suspend() { _requiresRelease = true; _interaction.Suspend(); _menu.Suspend(); }
    internal void Handle(GameAction action)
    {
        _interaction.ResetForAction(); if (_requiresRelease || !Open) return;
        if (action == GameAction.Cancel) { _close(); return; }
        if (action is GameAction.Left or GameAction.Right) { _menu.Wheel(action == GameAction.Left ? -192 : 192); return; }
        if (action is GameAction.Up or GameAction.Down) _index = MenuInteraction.StepIndex(_index, _available.Length, action == GameAction.Up ? -1 : 1);
        else if (action == GameAction.Confirm)
        { if (_available[_index]) { Suspend(); _choose(_index); } }
    }
    internal void HandlePointer(InputEvent input)
    {
        if (input is not InputEventMouse mouse) return;
        if (!Open)
        {
            if (input is InputEventMouseMotion motion) { _interaction.Pointer.Moved(motion); return; }
            if (input is not InputEventMouseButton entryButton) return;
            bool entry = Entry.IsVisibleInTree() && Entry.GetGlobalRect().HasPoint(mouse.Position);
            string? id = entry && entryButton.ButtonIndex == MouseButton.Left ? "entry" : null;
            string? clicked = _interaction.Pointer.Read(entryButton, id, id is not null ? Entry.GetGlobalRect() : default,
                (_generation, Open, Entry.Visible));
            if (!_requiresRelease && clicked == "entry")
                _begin();
            return;
        }
        int hit = _menu.Hit(mouse.Position);
        _interaction.HandleListPointer(
            input,
            hit,
            hit >= 0 ? _menu.RowRect(hit) : default,
            GetGlobalRect(),
            (_generation, Open, Entry.Visible),
            _requiresRelease,
            onHover: index => _index = index,
            onActivate: index => { _index = index; if (_available[_index]) { Suspend(); _choose(_index); } },
            onBack: _close,
            onWheel: (_, step) => _menu.Wheel(step));
    }
    internal object Observe() => new { visible = Open && IsVisibleInTree(), index = _index, requiresRelease = _requiresRelease,
        readingOverflow = _menu.ReadingOverflow,
        entryVisible = Entry.IsVisibleInTree(), entryRect = BattleMapViewport.Rectangle(Entry.GetGlobalRect()), menu = _menu.Observe() };
}
