using Godot;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal readonly record struct ServiceWorkspaceRegions(
    Rect2 Bounds,
    Rect2 Left,
    Rect2 RightFull,
    Rect2 RightTop,
    Rect2 RightBottom,
    Rect2 Area,
    float TopMin,
    float BandHeight)
{
    internal Rect2 SingleCentered(float desiredHeight)
    {
        float singleW = MathF.Min(ServiceWorkspaceLayout.MaxSingleWidth, Area.Size.X - 2f * StoryTheme.GameplayInset);
        float maxH = MathF.Min(700f, BandHeight);
        float height = Math.Clamp(desiredHeight, 240f, MathF.Max(240f, maxH));
        float x = MathF.Floor(Area.GetCenter().X - singleW / 2f);
        float y = TopMin + MathF.Max(0f, MathF.Floor((BandHeight - height) / 2f));
        return new(x, y, singleW, height);
    }

    internal (Rect2 Left, Rect2 Right) TwoColumnFitted(float desiredHeight, float minHeight = ServiceWorkspaceLayout.PackHeight)
    {
        float height = Math.Clamp(desiredHeight, MathF.Min(minHeight, Left.Size.Y), Left.Size.Y);
        float y = TopMin + MathF.Max(0f, MathF.Floor((BandHeight - height) / 2f));
        return (new(Left.Position.X, y, Left.Size.X, height), new(RightFull.Position.X, y, RightFull.Size.X, height));
    }
}

// Single source of truth for #2551 centered content workspaces inside PresentationCanvas.MenuArea,
// keeping the bottom ActionHintBar (AboveActionBar) and outer world margins clear across 1600x900..4K/ultrawide.
internal static class ServiceWorkspaceLayout
{
    internal const float MaxTwoColumnWidth = 1440f;
    internal const float MaxSingleWidth = 840f;
    internal const float ColumnGap = 16f;
    internal const float RowGap = 16f;
    internal const float MaxWorkspaceHeight = 736f;
    internal const float PackHeight = 448f;
    internal const float BottomBreathingGap = 16f;

    internal static ServiceWorkspaceRegions Compute(CanvasItem owner)
    {
        var ui = PresentationCanvas.UiRect(owner);
        var area = PresentationCanvas.MenuArea(ui);
        float topMin = area.Position.Y + StoryTheme.GameplayInset;
        float bottomMax = area.End.Y - StoryTheme.AboveActionBar - BottomBreathingGap;
        float bandHeight = MathF.Max(320f, bottomMax - topMin);

        float totalW = MathF.Min(MaxTwoColumnWidth, MathF.Max(640f, area.Size.X - 2f * StoryTheme.GameplayInset));
        float leftW = MathF.Floor((totalW - ColumnGap) * 0.54f);
        float rightW = totalW - ColumnGap - leftW;
        float height = MathF.Min(MaxWorkspaceHeight, bandHeight);
        float top = topMin + MathF.Max(0f, MathF.Floor((bandHeight - height) / 2f));
        float leftX = MathF.Floor(area.GetCenter().X - totalW / 2f);
        float rightX = leftX + leftW + ColumnGap;

        float packH = MathF.Min(PackHeight, MathF.Floor(height * 0.59f));
        float detailH = MathF.Max(160f, height - packH - RowGap);

        var bounds = new Rect2(leftX, top, totalW, height);
        var left = new Rect2(leftX, top, leftW, height);
        var rightFull = new Rect2(rightX, top, rightW, height);
        var rightTop = new Rect2(rightX, top, rightW, packH);
        var rightBottom = new Rect2(rightX, top + packH + RowGap, rightW, detailH);
        return new(bounds, left, rightFull, rightTop, rightBottom, area, topMin, bandHeight);
    }
}
