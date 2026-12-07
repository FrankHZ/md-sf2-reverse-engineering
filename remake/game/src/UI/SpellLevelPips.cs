using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

// SF2-style horizontal golden level pills for grouped spell rows (#2410 / #2790).
internal sealed partial class SpellLevelPips : Control
{
    private const float PipWidth = 38f, PipHeight = 14f, PipGap = 6f;
    private static readonly Color LearnedOutline = new("7a3a08");
    private static readonly Color LearnedFill = new("f7d84c");
    private static readonly Color LearnedHighlight = new("fff6bd");
    private static readonly Color LearnedShade = new("d6931e");
    private static readonly Color UnlearnedOutline = new("294a85");
    private static readonly Color UnlearnedFill = new("091b46");

    private int _slotCount;
    private int _learnedMask;

    internal SpellLevelPips()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SizeFlagsVertical = SizeFlags.ShrinkCenter;
        CustomMinimumSize = ComputeSize(1);
    }

    internal void Present(IReadOnlyList<byte> levels)
    {
        int maxLevel = 0;
        int mask = 0;
        for (int i = 0; i < levels.Count; i++)
        {
            int level = levels[i];
            if (level <= 0) continue;
            if (level > maxLevel) maxLevel = level;
            if (level <= 30) mask |= 1 << (level - 1);
        }

        // Render 1..maxLevel so contiguous SF2 spells show only learned golden pills
        // (no misleading empty slots on 1-level spells like Egress), while sparse
        // authored sets still reveal skipped lower tiers truthfully.
        int slots = Math.Clamp(maxLevel, 0, 8);
        if (_slotCount != slots)
        {
            _slotCount = slots;
            CustomMinimumSize = ComputeSize(Math.Max(1, slots));
        }

        _learnedMask = mask;
        Visible = slots > 0;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float y = Mathf.Floor((Size.Y - PipHeight) / 2f);
        for (int i = 0; i < _slotCount; i++)
        {
            float x = i * (PipWidth + PipGap);
            bool learned = (_learnedMask & (1 << i)) != 0;
            DrawChamferedPip(x, y, PipWidth, PipHeight, learned);
        }
    }

    private void DrawChamferedPip(float x, float y, float w, float h, bool learned)
    {
        var outline = learned ? LearnedOutline : UnlearnedOutline;
        var fill = learned ? LearnedFill : UnlearnedFill;
        // 2px chamfered pixel-art pill silhouette matching SF2's rounded gold bars.
        DrawRect(new Rect2(x + 2f, y, w - 4f, h), outline);
        DrawRect(new Rect2(x, y + 2f, w, h - 4f), outline);
        DrawRect(new Rect2(x + 1f, y + 1f, w - 2f, h - 2f), outline);
        DrawRect(new Rect2(x + 2f, y + 2f, w - 4f, h - 4f), fill);
        DrawRect(new Rect2(x + 3f, y + 1f, w - 6f, h - 2f), fill);
        if (!learned) return;
        DrawRect(new Rect2(x + 3f, y + 2f, w - 6f, 3f), LearnedHighlight);
        DrawRect(new Rect2(x + 3f, y + h - 4f, w - 6f, 2f), LearnedShade);
    }

    internal static string FormatLevels(IReadOnlyList<byte> levels)
    {
        if (levels.Count == 0) return "";
        if (levels.Count == 1) return $"Lv.{levels[0]}";
        bool contiguous = true;
        for (int i = 1; i < levels.Count; i++)
        {
            if (levels[i] != levels[i - 1] + 1) { contiguous = false; break; }
        }
        return contiguous
            ? $"Lv.{levels[0]}–{levels[^1]}"
            : "Lv." + string.Join(",", levels);
    }

    private static Vector2 ComputeSize(int slots) =>
        new(slots * PipWidth + Math.Max(0, slots - 1) * PipGap, 18f);
}
