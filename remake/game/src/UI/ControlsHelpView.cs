using Godot;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.UI;

// Reading-only child of Settings: no candidate settings or session commands.
internal sealed partial class ControlsHelpView : Control
{
    internal required GameInput Input { get; init; }
    internal required MenuPointer Gesture { get; init; }
    internal required Action Back { get; init; }
    private sealed record Row(GameAction Action, string Meaning);
    private sealed record Page(string Group, string Note, Row[] Rows);
    private static readonly Page[] Pages =
    [
        new("host.help-text-0", "host.help-text-1",
            [new(GameAction.Up, "host.help-text-2"), new(GameAction.Right, "host.help-text-3")]),
        new("host.help-text-0", "host.help-text-4",
            [new(GameAction.Down, "host.help-text-5"), new(GameAction.Left, "host.help-text-6")]),
        new("host.help-text-7", "controls.acceleration.note",
            [new(GameAction.Accelerate, "controls.acceleration.hold")]),
        new("host.help-text-0", "host.help-text-8",
            [new(GameAction.Confirm, "host.help-text-9"), new(GameAction.Wait, "host.help-text-10"), new(GameAction.Equipment, "host.help-text-11")]),
        new("host.help-text-0", "host.help-text-12",
            [new(GameAction.Menu, "host.help-text-13"), new(GameAction.Cancel, "host.help-text-14"), new(GameAction.Stay, "host.help-text-15")]),
        new("host.help-text-16", "host.help-text-17",
            [new(GameAction.Confirm, "host.help-text-18"), new(GameAction.Cancel, "host.help-text-19"), new(GameAction.Left, "host.help-text-20")]),
        new("host.help-text-16", "host.help-text-21",
            [new(GameAction.Right, "host.help-text-22"), new(GameAction.Wait, "host.help-text-23")]),
        new("host.help-text-24", "host.help-text-25",
            [new(GameAction.Attack, "host.help-text-26"), new(GameAction.Spell, "host.help-text-27"), new(GameAction.Item, "host.help-text-28")]),
        new("host.help-text-24", "host.help-text-29",
            [new(GameAction.Target, "host.help-text-30"), new(GameAction.Stay, "host.help-text-31"), new(GameAction.Confirm, "host.help-text-32")]),
        new("host.help-text-24", "host.help-text-33",
            [new(GameAction.Equipment, "host.help-text-34"), new(GameAction.Give, "host.help-text-35"), new(GameAction.Discard, "host.help-text-36")]),
        new("host.help-text-37", "host.help-text-38",
            [new(GameAction.Confirm, "host.help-text-39"), new(GameAction.Cancel, "host.help-text-40"), new(GameAction.Target, "host.help-text-41")]),
        new("host.help-text-37", "host.help-text-42",
            [new(GameAction.Equipment, "host.help-text-43")]),
        new("host.help-text-44", "host.help-text-45", [])
    ];
    private int _page;
    private ModalWindowShell _shell;
    private ScrollContainer _scroll = null!;
    private Label _title = null!, _body = null!;
    private readonly List<SettingsChoice> _buttons = [];
    private readonly List<(Label Meaning, Label Binding)> _rows = [];
    private string _bodyText = "";

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.CreateEntry(journey: true);
        _shell = UiPrimitives.CreateModalShell(this, "HelpWindow", separation: 12);
        var column = _shell.Body;
        _title = UiPrimitives.WrappingLabel("HelpTitle"); column.AddChild(_title);
        _scroll = UiPrimitives.ReadingScroll("HelpScroll"); column.AddChild(_scroll);
        var reading = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _scroll.AddChild(reading);
        _body = UiPrimitives.WrappingLabel("HelpBody");
        reading.AddChild(_body);
        for (int i = 0; i < Pages.Max(page => page.Rows.Length); i++)
        {
            var row = new VBoxContainer();
            var meaning = UiPrimitives.WrappingLabel($"HelpMeaning{i}");
            var binding = UiPrimitives.WrappingLabel($"HelpBinding{i}", hint: true);
            row.AddChild(meaning); row.AddChild(binding); reading.AddChild(row);
            _rows.Add((meaning, binding));
        }
        var actions = new HBoxContainer(); column.AddChild(actions);
        foreach (string text in new[] { "Previous", "Next" })
        {
            var button = new SettingsChoice { Id = text, Gesture = Gesture, Activate = _ => Turn(text == "Previous" ? -1 : 1),
                Name = "Help" + text, SizeFlagsHorizontal = SizeFlags.ExpandFill, CustomMinimumSize = new(0, 64),
                AutowrapMode = TextServer.AutowrapMode.WordSmart };
            actions.AddChild(button); _buttons.Add(button);
        }
        Resized += Arrange; Arrange(); Refresh();
        _buttons[1].GrabFocus();
    }
    private void Arrange()
    {
        Gesture.Suspend();
        _shell.FitCentered(Size, maxWidth: 1040f, maxHeight: 860f);
    }

    internal ActionHintSpec ReadActionHintSpec()
    {
        if (!IsVisibleInTree()) return new(false, []);
        List<ActionHintItem> items =
        [
            new(Input.HorizontalMoveBadge(), GameText.Get("actionbar.page")),
            new(Input.VerticalMoveBadge(), GameText.Get("actionbar.scroll")),
        ];
        var back = new ActionBarButtonSpec(Input.CancelBadge(), GameText.Get("actionbar.back"),
            Visible: true, Enabled: true, OnPressed: Back);
        return new(true, items, SecondaryAction: back);
    }
    internal void RefreshInputHints()
    {
        int scroll = _scroll.ScrollVertical;
        Refresh(); _scroll.ScrollVertical = scroll;
    }
    private void Refresh()
    {
        var page = Pages[_page];
        _title.Text = GameText.Get("host.help-title", Text(page.Group), _page + 1, Pages.Length);
        string note = page.Note == "controls.acceleration.note"
            ? GameText.Get(page.Note, Input.Settings.AccelerationMultiplier) : Text(page.Note);
        _bodyText = note + string.Concat(page.Rows.Select(row => $"\n\n{Text(row.Meaning)}\n{Binding(row)}"));
        _body.Text = note;
        _body.ThemeTypeVariation = page.Note == "host.help-text-45" ? StoryTheme.HintRole : "";
        for (int i = 0; i < _rows.Count; i++)
        {
            var (meaning, binding) = _rows[i];
            var row = meaning.GetParent<Control>();
            row.Visible = i < page.Rows.Length;
            if (!row.Visible) continue;
            meaning.Text = Text(page.Rows[i].Meaning);
            binding.Text = Binding(page.Rows[i]);
        }
        string[] keys = ["host.help-previous", "host.help-next"];
        for (int i = 0; i < _buttons.Count; i++) _buttons[i].Text = GameText.Get(keys[i]);
        _scroll.ScrollVertical = 0;
    }
    private static string Text(string value) => (value.StartsWith("controls.", StringComparison.Ordinal) || value.StartsWith("host.", StringComparison.Ordinal)) ? GameText.Get(value) : value;
    private string Binding(Row row) => row.Meaning == "host.help-text-14" ? Input.GameplayCancelBindingsHint() : Input.Hint(row.Action);
    internal void Hover(Vector2 position)
    {
        int hit = MenuInteraction.HitButton(_buttons, position, canSelect: button => button.FocusMode != FocusModeEnum.None);
        if (hit >= 0) _buttons[hit].GrabFocus();
    }
    internal void Handle(GameAction action)
    {
        if (action == GameAction.Cancel) Back();
        else if (action is GameAction.Left or GameAction.Right or GameAction.Confirm) Turn(action == GameAction.Left ? -1 : 1);
        else if (action is GameAction.Up or GameAction.Down) _scroll.ScrollVertical += action == GameAction.Up ? -112 : 112;
    }
    private void Turn(int step)
    {
        Gesture.Suspend();
        _buttons[step < 0 ? 0 : 1].GrabFocus();
        _page = (_page + step + Pages.Length) % Pages.Length;
        Refresh();
    }

    public string ReadControlsHelpObservationJson() => System.Text.Json.JsonSerializer.Serialize(new
    { page = _page, count = Pages.Length, group = Pages[_page].Group, title = _title.Text, body = _bodyText,
        scroll = _scroll.ScrollVertical,
        rows = Pages[_page].Rows.Select(row => new { action = row.Action.ToString(), binding = Binding(row) }) });
}
