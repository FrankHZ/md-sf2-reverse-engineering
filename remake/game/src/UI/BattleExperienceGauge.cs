using Godot;
using Sf2.Remake.GodotAdapter.Battles;

namespace Sf2.Remake.GodotAdapter.UI;

// Compact inline EXP readout placed beside Level on the status card header,
// with a 6px framed gold micro-progress bar expressing 0-100 level-up progress without adding a card row.
internal sealed partial class BattleExperienceGauge : VBoxContainer
{
    private static readonly Color CaptionColor = new("c5d8f8");
    private static readonly Color NormalValueColor = new("f4f5fc");
    private readonly HBoxContainer _row = new() { MouseFilter = MouseFilterEnum.Ignore, Alignment = AlignmentMode.End };
    private readonly Label _caption = Reading("Label");
    private readonly Label _value = Reading("Value");
    private readonly Label _gain = Reading("Gain");
    private readonly BattleExperienceUnderline _bar = new() { Name = "Progress" };
    private int _exp;
    private int _gainAmount;
    private bool _capped;
    internal (bool Visible, int Exp, int Gain, bool Capped) StateKey => (Visible, _exp, _gainAmount, _capped);

    public override void _Ready()
    {
        Name = "EXP";
        MouseFilter = MouseFilterEnum.Ignore;
        SizeFlagsVertical = SizeFlags.ShrinkEnd;
        AddThemeConstantOverride("separation", 0);
        _row.AddThemeConstantOverride("separation", 5);

        _caption.Text = "EXP";
        _caption.AddThemeColorOverride("font_color", CaptionColor);
        _value.AddThemeColorOverride("font_color", NormalValueColor);
        _gain.AddThemeColorOverride("font_color", StoryTheme.Selected);
        _gain.Visible = false;

        _row.AddChild(_caption);
        _row.AddChild(_value);
        _row.AddChild(_gain);
        AddChild(_row);
        AddChild(_bar);
    }

    private static Label Reading(string name) => new()
    {
        Name = name,
        ThemeTypeVariation = StoryTheme.HintRole,
        MouseFilter = MouseFilterEnum.Ignore,
    };

    internal void Present(byte? classId, int? level, int? exp, int gain)
    {
        Visible = classId.HasValue && level.HasValue && exp.HasValue;
        // Match BattleGrowthRules.LevelUp. Credit and growth are separate published states.
        _capped = level >= (classId < 12 ? 40 : 99);
        _exp = exp.GetValueOrDefault();
        _gainAmount = Visible && gain > 0 ? gain : 0;

        bool highlighted = _capped || _gainAmount > 0 || _exp >= 100;
        _gain.Text = _gainAmount > 0 ? $"+{_gainAmount}" : "";
        _gain.Visible = _gainAmount > 0;
        _value.Text = !Visible ? "" : _capped ? "MAX" : _exp.ToString();
        _value.AddThemeColorOverride("font_color", highlighted ? StoryTheme.Selected : NormalValueColor);
        _caption.AddThemeColorOverride("font_color", highlighted ? StoryTheme.Selected : CaptionColor);

        float ratio = !Visible ? 0f : _capped ? 1f : Mathf.Clamp(_exp / 100f, 0f, 1f);
        _bar.Present(ratio, highlighted);
    }

    internal object Observe() => new
    {
        visible = IsVisibleInTree(),
        text = !Visible ? "" : _capped ? "MAX" : $"{_exp}/100",
        displayText = _value.Text,
        gain = _gain.Text,
        fraction = _bar.Ratio,
        rect = BattleMapViewport.Rectangle(GetGlobalRect()),
        bar = BattleMapViewport.Rectangle(_bar.GetGlobalRect()),
        valueRect = BattleMapViewport.Rectangle(_value.GetGlobalRect()),
        gainRect = BattleMapViewport.Rectangle(_gain.GetGlobalRect()),
    };
}

internal sealed partial class BattleExperienceUnderline : Control
{
    private static readonly Color RimNormal = new("567bc0");
    private static readonly Color RimActive = new("d4b259");
    private static readonly Color TrackBg = new("07153a");
    private static readonly Color FillMain = new("f0be3c");
    private static readonly Color FillActive = new("ffe68f");
    private float _ratio;
    private bool _highlighted;
    internal float Ratio => _ratio;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        CustomMinimumSize = new(0, 6);
    }

    internal void Present(float ratio, bool highlighted)
    {
        if (Mathf.IsEqualApprox(_ratio, ratio) && _highlighted == highlighted) return;
        _ratio = ratio;
        _highlighted = highlighted;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Size.X <= 4f || Size.Y < 4f) return;
        var outer = new Rect2(0, 0, Size.X, Size.Y);
        DrawRect(outer, _highlighted ? RimActive : RimNormal);
        var inside = outer.Grow(-1f);
        DrawRect(inside, TrackBg);
        if (_ratio <= 0f) return;
        float fillW = Mathf.Max(2f, Mathf.Round(inside.Size.X * Mathf.Clamp(_ratio, 0f, 1f)));
        DrawRect(new Rect2(inside.Position, new(Mathf.Min(fillW, inside.Size.X), inside.Size.Y)),
            _highlighted ? FillActive : FillMain);
    }
}
