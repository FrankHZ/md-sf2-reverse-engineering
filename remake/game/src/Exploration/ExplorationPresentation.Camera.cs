using Godot;
using Sf2.Remake.GodotAdapter.Maps;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class ExplorationPresentation
{
    private bool UsesLogicalCamera(MapId map, LogicalView? view) => view is not null &&
        (view.TargetSlot is null || _visuals?.Maps.GetValueOrDefault(map)?.ScenePalette is not null);

    private (MapId Map, LogicalView View)? _openingBlackFrame;

    private LogicalView? OpeningFadeView(ExplorationState world, StoryState story)
    {
        var view = story.LogicalView;
        if (_owner is not ExplorationSessionView { IsOpeningSequence: true }) return view;
        if (story.Display?.Visibility == FullFadeVisibility.Black && !world.Layout.BlankBlockZero &&
            view is { TargetSlot: null, Scrolling: false })
            _openingBlackFrame = (world.Map, view);
        else if (world.Layout.BlankBlockZero &&
            story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn, Color: FullFadeColor.Black } &&
            view is { TargetSlot: null, Scrolling: false } &&
            _openingBlackFrame is { } frame && frame.Map == world.Map && frame.View.Area == view.Area)
            // The blank-layout fade can reveal actors before the scripted reload. Keep
            // their staged composition through the fade while the logical view resets.
            return frame.View;
        else if (story.Display?.Visibility != FullFadeVisibility.Black || _openingBlackFrame?.Map != world.Map)
            _openingBlackFrame = null;
        return view;
    }

    internal void UpdateCamera(double delta, SessionSnapshot current, bool reframe = false)
    {
        if (Error is not null || current.Exploration is not { } world) return;
        try
        {
            // Once mounted, battle owns the shared camera while field still delivers entry services.
            if (!(BattleLoads > 0 && current.Active is ActiveBattle))
            {
                var view = current.Story.LogicalView;
                bool explicitCamera = UsesLogicalCamera(world.Map, view) ||
                    view?.TargetSlot is { } followed && followed != world.PlayerEntity.Slot ||
                    current.Story.CameraEntitySlot is not null;
                var tracked = (view?.TargetSlot ?? current.Story.CameraEntitySlot) is { } slot
                    ? world.AllEntities.First(entity => entity.Slot == slot) : world.PlayerEntity;
                Vector2 point = new(tracked.Motion.X / 16f + 12, tracked.Motion.Y / 16f + 12);
                if (view is not null && UsesLogicalCamera(world.Map, view))
                    point = WorldViewportLayout.LogicalPlane(view, view.Area.Layer != 0) + WorldViewportLayout.LogicalHalfFrame;
                else if (view is null && current.Story.CameraEntitySlot is null &&
                    current.Story.Cursor is not null && current.Story.CameraTarget is { } destination)
                { point = new(destination.X * 24 + 12, destination.Y * 24 + 12); explicitCamera = true; }
                if (view is not null && view.DisplayArea != view.Area) view = view with { Area = view.DisplayArea };
                _viewport.Focus(world.Map, WorldViewportLayout.FieldBounds(world, view), point,
                    _owner.GetViewportRect().Size, explicitCamera);
                // After same-map battle return, the shared camera can still frame the board's last target.
                // At field input, keep the actor and their only source of light in the visible area.
                bool lightOffscreen = current.CanWaitAtInput && view?.TargetSlot is not null &&
                    WorldViewportLayout.ApertureBounds(view) is not null &&
                    !_viewport.Screen.HasPoint((point - _viewport.Origin) * WorldViewportLayout.PixelScale);
                _viewport.Advance(delta, immediate: reframe || current.Story.EntrySkip is not null || lightOffscreen);
                _camera = _viewport.Origin;
            }
        }
        catch (Exception error) when (error is InvalidOperationException or ArgumentException or KeyNotFoundException)
        { Error = error.Message; }
    }
}
