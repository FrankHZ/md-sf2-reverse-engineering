using Godot;
using Sf2.Remake.GodotAdapter.Battles;

namespace Sf2.Remake.GodotAdapter.UI;

internal sealed partial class BattleExperienceGauge : HBoxContainer
{
    private readonly Label _gain = Reading("Gain"), _value = Reading("Value");
    private readonly ProgressBar _bar = new()
    {
        Name = "Progress", ShowPercentage = false, MaxValue = 100, CustomMinimumSize = new(100, 10),
        SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkCenter,
        MouseFilter = MouseFilterEnum.Ignore,
    };

    public override void _Ready()
    {
        Name = "EXP";
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeConstantOverride("separation", 10);
        var label = Reading("Label");
        label.Text = "EXP";
        // Keep the scale stable when the signed gain appears or retires.
        _gain.CustomMinimumSize = new(60, 0);
        _gain.HorizontalAlignment = HorizontalAlignment.Right;
        _gain.AddThemeColorOverride("font_color", StoryTheme.Selected);
        _bar.AddThemeStyleboxOverride("background", new StyleBoxFlat { BgColor = StoryTheme.ShadeOpaque });
        _bar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = StoryTheme.Selected });
        _value.HorizontalAlignment = HorizontalAlignment.Right;
        _value.CustomMinimumSize = new(132, 0);
        AddChild(label);
        AddChild(_bar);
        AddChild(_gain);
        AddChild(_value);
    }

    private static Label Reading(string name) => new()
    {
        Name = name, ThemeTypeVariation = StoryTheme.HintRole, MouseFilter = MouseFilterEnum.Ignore,
    };

    internal void Present(byte? classId, int? level, int? exp, int gain)
    {
        Visible = classId.HasValue && level.HasValue && exp.HasValue;
        // Match BattleGrowthRules.LevelUp. Credit and growth are separate published states.
        bool capped = level >= (classId < 12 ? 40 : 99);
        _gain.Text = Visible && gain > 0 ? $"+{gain}" : "";
        _bar.Value = !Visible ? 0 : capped ? _bar.MaxValue : exp.GetValueOrDefault();
        _value.Text = !Visible ? "" : capped ? "MAX" : $"{exp}/100";
    }

    internal object Observe() => new
    {
        visible = IsVisibleInTree(), text = _value.Text, gain = _gain.Text, fraction = _bar.Ratio,
        rect = BattleMapViewport.Rectangle(GetGlobalRect()), bar = BattleMapViewport.Rectangle(_bar.GetGlobalRect()),
        valueRect = BattleMapViewport.Rectangle(_value.GetGlobalRect()), gainRect = BattleMapViewport.Rectangle(_gain.GetGlobalRect()),
    };
}
