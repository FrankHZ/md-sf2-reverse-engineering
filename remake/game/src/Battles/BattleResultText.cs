using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Battles;

// The session owns the result and its consequences. Only a new wait restarts reading.
internal abstract partial class BattleResultText : Control
{
    protected GameSession Session { get; private set; } = null!;
    protected StoryDialoguePanel Panel { get; } = new() { Name = "ResultPanel" };
    private InputSettings _settings = null!;
    private (WaitToken Token, bool Revealed)? _wait;
    private double _characters;
    private bool _delivered;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        var veil = new ColorRect { Color = new(0, 0, 0, 0.85f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(veil);
        veil.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(Panel);
        Panel.Choices.Hide();
        Hide();
    }

    internal void Configure(GameSession session, InputSettings settings)
    {
        Session = session;
        _settings = settings;
    }

    protected abstract string ResultText();

    internal string? ConfirmVerb => !IsVisibleInTree() || _wait is null ? null
        : !_wait.Value.Revealed ? "actionbar.reveal" : Panel.MoreBelow ? "actionbar.more" : "actionbar.continue";

    protected void PresentResult((WaitToken Token, bool Revealed)? wait)
    {
        var previous = _wait;
        _wait = wait;
        if (wait is null)
        {
            Hide();
            return;
        }
        if (previous?.Token != wait.Value.Token)
        {
            _characters = 0;
            _delivered = false;
            Panel.Present(false, false, false, default, lifetimeOpen: false);
            Panel.Body.Text = ResultText();
            Panel.Body.VisibleCharacters = _settings.TextMode == "instant" ? -1 : 0;
        }
        Show();
        Panel.Present(true, false, false, default);
    }

    internal SessionCommand? Consume(double delta)
    {
        if (_wait is not { Revealed: false } wait || _delivered || !IsVisibleInTree() || !CanProcess()) return null;
        var text = Panel.Body;
        if (text.VisibleCharacters != -1)
        {
            _characters += delta * _settings.CharactersPerSecond;
            text.VisibleCharacters = Math.Min(text.Text.Length, (int)_characters);
            if (text.VisibleCharacters < text.Text.Length) return null;
        }
        _delivered = true;
        return new CompleteTextReveal(wait.Token);
    }

    internal SessionCommand? Acknowledge(GameAction action)
    {
        if (_wait is not { } wait || action != GameAction.Confirm || !IsVisibleInTree() || !CanProcess()) return null;
        if (!wait.Revealed)
        {
            Panel.Body.VisibleCharacters = -1;
            return null;
        }
        if (Panel.ReadMore())
        {
            // Refresh MoreBelow from the clamped scroll before the host reads this frame's hint.
            Panel.Arrange();
            return null;
        }
        return new Acknowledge(wait.Token);
    }

    internal virtual object Observe() => new { active = _wait is not null, token = _wait?.Token.Value,
        revealed = _wait?.Revealed, text = Panel.Body.Text, visible = IsVisibleInTree(),
        visibleCharacters = Panel.Body.VisibleCharacters, panel = Panel.Observe() };
}
