using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;

namespace Sf2.Remake.GodotAdapter.Battles;

internal sealed partial class BattleSceneView
{
    private readonly Node2D _burstRock = new() { Name = "BurstRock", ZIndex = 4 };
    private readonly Polygon2D _burstSubject = new();
    private readonly Line2D _blastRing = new() { Width = 3, Closed = true };

    private void CreateBurstRockView()
    {
        _canvas.AddChild(_burstRock);
        _burstRock.AddChild(_burstSubject);
        _burstRock.AddChild(_blastRing);
        _blastRing.Points = Enumerable.Range(0, 16)
            .Select(i => Vector2.Right.Rotated(i * Mathf.Tau / 16)).ToArray();
        _blastRing.DefaultColor = new Color("ffcc72");
        _burstRock.Hide();
    }

    private void PresentBurstRock(BattleSceneState state)
    {
        foreach (var sprite in new[] { _background, _backgroundWrap, _ground, _ally, _enemy, _weapon }) sprite.Hide();
        foreach (var fairy in _fairyBodies.Concat(_fairyWings).Concat(_fairyDust)) fairy.Hide();
        _sceneBlack.Show();
        _burstRock.Show();
        var displayed = state.DisplayedAlly ?? state.DisplayedEnemy;
        bool ally = state.DisplayedAlly.HasValue;
        _burstRock.Position = ally ? new(176, 110) : new(76, 110);
        _burstSubject.Position = Vector2.Zero;
        _burstSubject.Visible = displayed.HasValue;
        // Project-authored silhouettes keep the exploder distinct from the affected combatant.
        _burstSubject.Polygon = displayed == state.Actor
            ? [new(-20, 12), new(-17, -6), new(-6, -18), new(10, -14), new(22, 4), new(16, 14)]
            : [new(-12, 12), new(0, -13), new(12, 12)];
        _burstSubject.Color = ally ? new Color("8fcbdc") : new Color("d78d70");
        _blastRing.Visible = state.Phase == BattleScenePhase.ActionAnimation;
        _blastRing.Scale = new(2, 2);
        PresentMessage(state);
        _message.VisibleCharacters = _settings.TextMode == "instant" || !state.RequiresAcknowledgement ? -1 : 0;
        PlayResultSound(state);
        if (state.Phase == BattleScenePhase.End) _audio?.BeginSceneEnd();
    }

    private SessionCommand? AdvanceBurstRock(BattleSceneState state)
    {
        double duration = 0.15;
        if (state.Phase == BattleScenePhase.ActionAnimation)
        {
            duration = 0.45;
            float progress = Math.Min(1, (float)(_elapsed / duration));
            _blastRing.Scale = Vector2.One * (2 + 44 * progress);
            _blastRing.Width = 2 / _blastRing.Scale.X;
        }
        if (state.Phase == BattleScenePhase.Reaction && state.Motion.Count > 0)
        {
            duration = state.Motion.Count / 60.0;
            int index = Math.Min(state.Motion.Count - 1, (int)(_elapsed * 60));
            var offset = state.Motion[index];
            _burstSubject.Position = new(offset.X, offset.Y);
        }
        if (_elapsed < duration) return null;
        _completed = true;
        return new CompletePresentation(state.Token, state.CompletionKind);
    }
}
