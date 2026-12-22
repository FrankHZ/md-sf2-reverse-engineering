using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.Maps;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Passive disposable field projection. No hit targets, commands, story or navigation state.
internal sealed partial class FieldGuidanceView : Control
{
    private readonly Panel _panel = new() { Name = "ObjectivePanel", MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _label = FieldServiceMenu.ReadingLabel("Destination");
    private FieldGuidance? _guidance;
    private Rect2 _playerRect;
    private Rect2? _commands;
    internal static string Objective(GameSession session, FieldGuidance guidance)
    {
        string objective = guidance.Companion is { } companion
            ? GameText.Get(guidance.ObjectiveKey, DisplayNames.Member(session.Definition, session.Current.Story, companion))
            : GameText.Get(guidance.ObjectiveKey);
        return guidance.RouteKey is { } detail ? objective + "\n" + GameText.Get(detail) : objective;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); MouseFilter = MouseFilterEnum.Ignore; Theme = StoryTheme.Create();
        AddChild(_panel); _panel.AddChild(_label); Hide();
    }

    internal void Present(GameSession session, FieldGuidance? guidance, WorldViewportLayout viewport,
        ExplorationState? field, bool show, Rect2? commands)
    {
        _guidance = guidance;
        var raw = GetViewportRect();
        var ui = PresentationCanvas.UiRect(raw);
        Visible = show && guidance is not null && field is not null && raw.Size.X >= 1920 && raw.Size.Y >= 1080;
        if (!Visible) return;
        _label.Text = Objective(session, guidance!);
        var player = field!.PlayerEntity;
        _playerRect = PresentationCanvas.WorldRectToUi(raw, new Rect2(
            (new Vector2(player.Motion.X, player.Motion.Y) / 16 - viewport.Origin) * 4, new(96, 96)));
        _commands = commands;
        Arrange(ui);
    }

    private void Arrange(Rect2 ui)
    {
        var font = _label.GetThemeFont("font");
        int fontSize = _label.GetThemeFontSize("font_size");
        float width = Math.Min(448, _label.Text.Split('\n').Max(line =>
            font.GetStringSize(line, fontSize: fontSize).X));
        _label.CustomMinimumSize = new(width, 0); _label.CustomMaximumSize = new(width, -1);
        _label.Position = new(16, 12); _label.Size = new(width, 0);
        _panel.Size = new(width + 32, _label.GetMinimumSize().Y + 24);
        // Keep the same preferred edge across root-menu toggles; avoid its actual arranged bounds.
        var area = PresentationCanvas.MenuArea(ui);
        float margin = StoryTheme.GameplayInset, top = StoryTheme.BelowMenu;
        float bottom = area.End.Y - StoryTheme.AboveActionBar - _panel.Size.Y;
        var corners = new[] { new Vector2(area.Position.X + margin, area.Position.Y + top),
            new Vector2(area.Position.X + margin, bottom),
            new Vector2(area.End.X - _panel.Size.X - margin, area.Position.Y + top),
            new Vector2(area.End.X - _panel.Size.X - margin, bottom) };
        foreach (var corner in corners)
        {
            var rect = new Rect2(corner, _panel.Size);
            if (rect.Intersects(_playerRect.Grow(24)) || _commands is { } menu && rect.Intersects(menu.Grow(24))) continue;
            _panel.Position = corner; break;
        }
    }

    internal object Observe() => new { visible = IsVisibleInTree(), sessionId = _guidance?.SessionId,
        objectiveKey = _guidance?.ObjectiveKey, destinationKey = _guidance?.DestinationKey, routeKey = _guidance?.RouteKey,
        revision = _guidance?.Revision, map = _guidance?.Map.Value, text = _label.Text,
        rect = FieldServiceMenu.Rect(_panel), panelId = _panel.GetInstanceId(), textRect = FieldServiceMenu.Rect(_label),
        fontSize = _label.GetThemeFontSize("font_size"), lines = _label.GetLineCount(), mouseFilter = MouseFilter.ToString() };
}
