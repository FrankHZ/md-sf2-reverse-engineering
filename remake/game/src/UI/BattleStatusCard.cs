using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.Application.Runtime.Battles;

namespace Sf2.Remake.GodotAdapter.UI;

// Disposable projection of the live combatant, used for decisions and close-ups.
internal sealed partial class BattleStatusCard : PanelContainer
{
    internal const int BaseWidth = 560;
    private const int MaxNameWidth = 800, HorizontalPadding = 18, HeaderGap = 12, NameLines = 2;
    internal bool DecisionHeader { get; init; }
    internal Vector2 RequestedSize => new(_width, GetCombinedMinimumSize().Y);
    private readonly Label _name = Text("CharacterName"), _role = Text("ClassLevel");
    private readonly BattleVitalGauge _hp = new("HP"), _mp = new("MP");
    private readonly BattleExperienceGauge _exp = new();
    private readonly VBoxContainer _column = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly HBoxContainer _identity = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly HBoxContainer _meta = new() { Name = "HeaderMeta", MouseFilter = MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.End };
    private float _width = BaseWidth, _minimumWidth;
    private float _availableWidth = float.PositiveInfinity;
    private ActorRef? _actor;
    private int? _level;
    internal ActorRef? Actor => _actor;
    internal bool ShowsExperienceFor(ActorRef? actor) => Visible && _actor == actor && _exp.Visible;

    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(HorizontalPadding, 14));
        _column.AddThemeConstantOverride("separation", 6);
        _identity.AddThemeConstantOverride("separation", HeaderGap);
        _meta.AddThemeConstantOverride("separation", 14);
        AddChild(_column);
        _column.AddChild(_identity);
        _name.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _name.MaxLinesVisible = NameLines;
        _name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        _name.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _role.HorizontalAlignment = HorizontalAlignment.Right;
        _role.AddThemeColorOverride("font_color", StoryTheme.Selected);
        _identity.AddChild(_name);
        _meta.AddChild(_role);
        _meta.AddChild(_exp);
        _column.AddChild(_meta);
        _column.AddChild(_hp);
        _column.AddChild(_mp);
        if (!DecisionHeader) MinimumSizeChanged += () => Size = RequestedSize;
        _minimumWidth = MeasureMinimumWidth();
        Size = RequestedSize;
    }

    internal void Present(BattleActorState? actor, string name, bool privateStats, BattleSceneState? scene = null)
    {
        // Direct target/playback callers have live actors, unlike the already filtered queries.
        int? Vital(int? value) => privateStats && actor is { IsAlly: false } && value >= 100 ? null : value;
        bool credited = scene is { Phase: BattleScenePhase.Reward or BattleScenePhase.RewardMessage
            or BattleScenePhase.GrowthMessage } && scene.RewardActor == actor?.Actor;
        Present(actor?.Actor, name, actor?.IsAlly == true ? actor.Definition.Growth?.ClassId : null,
            actor?.IsAlly == true ? actor.Level : null, Vital(actor?.Hp), Vital(actor?.MaxHp),
            Vital(actor?.Mp), Vital(actor?.MaxMp), actor?.IsAlly == true ? actor.Exp : null,
            credited ? scene!.RewardAmount : 0);
    }

    internal void PresentActing(BattleActingStatus? status)
    {
        var unit = status?.Unit;
        Present(unit?.Actor, unit is null ? "" : DisplayNames.InspectionName(unit.Ally, unit.NameIndex, unit.Name, unit.CustomName),
            unit?.ClassId, unit?.Level, unit?.Hp, unit?.MaxHp, unit?.Mp, unit?.MaxMp, unit?.Exp);
    }

    internal void PresentInspected(BattleInspectionUnit? unit, string name) =>
        Present(unit?.Actor, name, unit?.ClassId, unit is { Ally: true } ? unit.Level : null,
            unit?.Hp, unit?.MaxHp, unit?.Mp, unit?.MaxMp, unit?.Exp);

    private static string ClassAndLevel(byte? classId, int? level)
    {
        if (level is not { } rank) return "";
        string levelText = GameText.Get("battle.card-level", rank);
        string? role = classId is null ? null : DisplayNames.Class(classId);
        return role is null || role == GameText.Get("party.class-unavailable") ? levelText : role + " · " + levelText;
    }

    private void Present(ActorRef? actor, string name, byte? classId, int? level, int? hp, int? maxHp, int? mp, int? maxMp,
        int? exp, int gain = 0)
    {
        _actor = actor;
        _level = level;
        Visible = actor is not null;
        string role = ClassAndLevel(classId, level);
        bool critical = hp > 0 && maxHp > 0 && hp * 4 <= maxHp;
        _role.Visible = role.Length > 0;
        _role.AddThemeColorOverride("font_color", critical ? new Color("ffb482") : StoryTheme.Selected);
        _hp.Present(hp, maxHp);
        _mp.Present(mp, maxMp);
        var oldExp = _exp.StateKey;
        _exp.Present(classId, level, exp, gain);
        _meta.Visible = _role.Visible || _exp.Visible;
        bool headerChanged = _name.Text != name || _role.Text != role || oldExp != _exp.StateKey;
        if (_name.Text != name) _name.Text = name;
        if (_role.Text != role) _role.Text = role;
        float minimumWidth = MeasureMinimumWidth();
        if (headerChanged || !Mathf.IsEqualApprox(_minimumWidth, minimumWidth))
        {
            _minimumWidth = minimumWidth;
            ArrangeIdentity();
        }
        Size = RequestedSize;
    }

    internal void Fit(float availableWidth)
    {
        if (_availableWidth == availableWidth) return;
        _availableWidth = availableWidth;
        ArrangeIdentity();
    }

    private float MeasureMinimumWidth()
    {
        _hp.AlignValueColumn(_mp);
        float vitalsWidth = Mathf.Max(_hp.GetCombinedMinimumSize().X, _mp.GetCombinedMinimumSize().X);
        float metaWidth = _meta.Visible ? _meta.GetCombinedMinimumSize().X : 0;
        return Mathf.Ceil(Mathf.Max(metaWidth, vitalsWidth)) + 2 * HorizontalPadding;
    }

    private void ArrangeIdentity()
    {
        var font = _name.GetThemeFont("font");
        float available = Mathf.Max(_minimumWidth, _availableWidth);
        float innerWidth = Mathf.Min(Mathf.Max(BaseWidth, _minimumWidth), available) - 2 * HorizontalPadding;
        using var shaped = new TextParagraph
        {
            Width = innerWidth,
            BreakFlags = TextServer.LineBreakFlag.Mandatory | TextServer.LineBreakFlag.WordBound | TextServer.LineBreakFlag.Adaptive,
        };
        shaped.AddString(_name.Text, font, _name.GetThemeFontSize("font_size"));
        float maxWidth = Mathf.Min(MaxNameWidth, available) - 2 * HorizontalPadding;
        while (shaped.GetLineCount() > NameLines && shaped.Width < maxWidth)
            shaped.Width = Mathf.Min(shaped.Width + 16, maxWidth);
        innerWidth = shaped.Width;
        float metaWidth = _meta.Visible ? _meta.GetCombinedMinimumSize().X : 0f;
        float inlineWidth = innerWidth - metaWidth - HeaderGap;
        bool inline = false;
        if (_meta.Visible && inlineWidth > 0)
        {
            shaped.Width = inlineWidth;
            inline = shaped.GetLineCount() == 1 && shaped.GetSize().X <= inlineWidth;
        }
        shaped.Width = inline ? inlineWidth : innerWidth;
        Container parent = inline ? _identity : _column;
        if (_meta.GetParent() != parent)
        {
            _meta.Reparent(parent, false);
            if (!inline) _column.MoveChild(_meta, 1);
        }
        // Reserve only the visible lines, even for exceptionally long imported metadata.
        shaped.MaxLinesVisible = NameLines;
        _name.CustomMinimumSize = new(0, Mathf.Ceil(shaped.GetSize().Y));
        _width = innerWidth + 2 * HorizontalPadding;
    }

    internal object Observe() => new
    {
        actor = _actor?.Value, visible = IsVisibleInTree(), name = _name.Text, role = _role.Text,
        level = _level, roleVisible = _role.IsVisibleInTree(), roleRect = BattleMapViewport.Rectangle(_role.GetGlobalRect()),
        metaRect = BattleMapViewport.Rectangle(_meta.GetGlobalRect()),
        roleFontSize = _role.GetThemeFontSize("font_size"),
        rect = BattleMapViewport.Rectangle(GetGlobalRect()),
        frame = GetThemeStylebox("panel") is StyleBoxTexture,
        nameRect = BattleMapViewport.Rectangle(_name.GetGlobalRect()),
        nameLines = _name.GetLineCount(), nameFontSize = _name.GetThemeFontSize("font_size"),
        nameVisibleLines = _name.GetVisibleLineCount(), decisionHeader = DecisionHeader,
        hp = _hp.Observe(), mp = _mp.Observe(), exp = _exp.Observe(),
    };

    private static Label Text(string name) => new() { Name = name, MouseFilter = MouseFilterEnum.Ignore };
}

internal sealed partial class BattleVitalGauge : HBoxContainer
{
    private static readonly Color NormalText = new("f4f5fc");
    private static readonly Color CriticalHpText = new("ffb482");
    private static readonly Color EmptyText = new("8ca0c4");
    private readonly Label _label, _value;
    private readonly MarginContainer _imageWrap;
    private readonly BattleGaugeImage _image;
    private readonly bool _hp;
    private int? _current, _maximum;

    internal BattleVitalGauge(string label)
    {
        Name = label;
        _hp = label == "HP";
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeConstantOverride("separation", 10);
        _label = new Label { Name = "Label", Text = label, CustomMinimumSize = new(54, 30), MouseFilter = MouseFilterEnum.Ignore };
        _value = new Label { Name = "Value", CustomMinimumSize = new(132, 30), HorizontalAlignment = HorizontalAlignment.Right, MouseFilter = MouseFilterEnum.Ignore };
        _image = new BattleGaugeImage(label)
        {
            Name = "Image",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            CustomMinimumSize = new(220, BattleGaugeImage.BarHeight),
        };
        // Noto Sans CJK 36px reserves extra top leading above uppercase Latin/digits (HP/MP/0-9),
        // placing ink ~3px below the Label box center; a 6px top margin optically centers the bar.
        _imageWrap = new MarginContainer
        {
            Name = "ImageWrap",
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
        };
        _imageWrap.AddThemeConstantOverride("margin_left", 0);
        _imageWrap.AddThemeConstantOverride("margin_right", 0);
        _imageWrap.AddThemeConstantOverride("margin_top", 6);
        _imageWrap.AddThemeConstantOverride("margin_bottom", 0);
        _imageWrap.AddChild(_image);
    }

    public override void _Ready() { AddChild(_label); AddChild(_imageWrap); AddChild(_value); }

    internal void Present(int? current, int? maximum)
    {
        _current = current;
        _maximum = maximum;
        _value.Text = Value(current, maximum);
        var color = maximum == 0 || current == 0
            ? EmptyText
            : _hp && current > 0 && maximum > 0 && current * 4 <= maximum
                ? CriticalHpText
                : NormalText;
        _value.AddThemeColorOverride("font_color", color);
        _image.Present(current, maximum);
    }

    internal static string Value(int? current, int? maximum) => maximum == 0 ? "—" :
        $"{current?.ToString() ?? GameText.Get("party.value-unavailable")}/{maximum?.ToString() ?? GameText.Get("party.value-unavailable")}";
    internal string Reading => _value.Text;

    internal void AlignValueColumn(BattleVitalGauge other)
    {
        float width = Mathf.Max(132, Mathf.Ceil(Mathf.Max(_value.GetMinimumSize().X, other._value.GetMinimumSize().X)));
        _value.CustomMinimumSize = other._value.CustomMinimumSize = new(width, 30);
    }

    internal object ObserveImage() => _image.Observe();
    internal object Observe() => new
    {
        label = _label.Text, current = _current, maximum = _maximum,
        text = _value.Text, fontSize = _value.GetThemeFontSize("font_size"),
        labelFontSize = _label.GetThemeFontSize("font_size"), labelRect = BattleMapViewport.Rectangle(_label.GetGlobalRect()),
        valueMinimumWidth = _value.GetMinimumSize().X, valueRect = BattleMapViewport.Rectangle(_value.GetGlobalRect()),
        image = ObserveImage(),
    };
}

// Unified SF2-style vital gauge shared by both HP and MP:
// - Fixed 28px single-bar height (26px gold rim matching 36px HP/MP cap height), clean solid fills.
// - 1..100: bar track grows proportionally with max capacity (from a readable 56px floor to full width).
// - >100: stays full single-bar width; each +100 layer paints cleanly left-to-right in a distinct
//   solid color directly over the previous layer (matching SF2 DrawColoredStatBar clarity).
internal sealed partial class BattleGaugeImage : Control
{
    internal const int BarHeight = 28;
    private const int BaseLayer = 100;
    private const float ZeroTrackWidth = 44f;
    private const float MinTrackWidth = 56f;

    private static readonly Color FrameOuter = new("050d24");
    private static readonly Color FrameRim = new("d4b259");
    private static readonly Color FrameMuted = new("506d9e");
    private static readonly Color HpEmpty = new("521b26");
    private static readonly Color MpEmpty = new("0e224f");
    private static readonly Color NeutralEmpty = new("0d1f47");

    private static readonly Color HpCritical = new("e84f3f");
    private static readonly Color[] HpTiers =
    [
        new("3ec262"), // Layer 1: Emerald (1-100)
        new("f0be3c"), // Layer 2: Gold (101-200)
        new("34cbe0"), // Layer 3: Cyan (201-300)
        new("a768ed"), // Layer 4: Amethyst (301-400)
        new("e4eefc"), // Layer 5+: Pearl (401+)
    ];

    private static readonly Color[] MpTiers =
    [
        new("4290f5"), // Layer 1: Azure (1-100)
        new("32d6c8"), // Layer 2: Ice-Teal (101-200)
        new("9668f0"), // Layer 3: Violet (201-300)
        new("f0be3c"), // Layer 4: Gold (301-400)
        new("e4eefc"), // Layer 5+: Pearl (401+)
    ];

    private readonly bool _hp;
    private int? _current, _maximum;
    private Rect2 _lowerTrack, _drawnFill, _upperTrack, _upperFill;
    private float _drawnFraction;
    private int _drawCount, _activeTier, _totalTiers, _layerStep = BaseLayer;
    private float Fraction => _current is { } value && _maximum is > 0
        ? Mathf.Clamp((float)value / _maximum.Value, 0, 1) : 0;

    internal BattleGaugeImage(string vital) => _hp = vital == "HP";

    internal void Present(int? current, int? maximum)
    {
        if ((_current, _maximum) == (current, maximum)) return;
        _current = current;
        _maximum = maximum;
        CustomMinimumSize = new(220, BarHeight);
        QueueRedraw();
    }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        CustomMinimumSize = new(220, BarHeight);
    }

    public override void _Draw()
    {
        _drawnFraction = Fraction;
        _drawCount++;
        _lowerTrack = _drawnFill = _upperTrack = _upperFill = default;
        _activeTier = 0;
        _totalTiers = 0;
        _layerStep = BaseLayer;

        float fullW = Size.X;
        float h = Size.Y;
        if (fullW <= 10f || h <= 8f) return;

        // Unknown / hidden enemy stat (?/?): neutral solid bar without leaking capacity or tier hints.
        if (!_current.HasValue || !_maximum.HasValue)
        {
            _lowerTrack = DrawBarFrame(new Rect2(0, 0, fullW, h), NeutralEmpty, muted: true);
            return;
        }

        int cur = Math.Max(0, _current.Value);
        int max = Math.Max(0, _maximum.Value);

        // Zero maximum (—): compact muted empty slot clearly narrower than Lv1 growing bars.
        if (max == 0)
        {
            _lowerTrack = DrawBarFrame(new Rect2(0, 0, Mathf.Min(ZeroTrackWidth, fullW), h), NeutralEmpty, muted: true);
            return;
        }

        int effectiveMax = Math.Max(cur, max);
        // Keep exact 100-point SF2 layers up to 500; above 500 scale cleanly in 100-point steps (<= 5 tiers).
        _layerStep = effectiveMax <= 5 * BaseLayer
            ? BaseLayer
            : ((effectiveMax + 5 * BaseLayer - 1) / (5 * BaseLayer)) * BaseLayer;
        _totalTiers = (effectiveMax + _layerStep - 1) / _layerStep;
        bool layered = _totalTiers > 1;

        float barW = layered
            ? fullW
            : Mathf.Min(fullW, Mathf.Floor(Mathf.Lerp(Mathf.Min(MinTrackWidth, fullW), fullW, effectiveMax / (float)BaseLayer) + 0.5f));
        _lowerTrack = DrawBarFrame(new Rect2(0, 0, barW, h), _hp ? HpEmpty : MpEmpty, muted: false);
        var inside = _lowerTrack;
        if (layered) _upperTrack = inside;

        if (cur <= 0) return;

        var tiers = _hp ? HpTiers : MpTiers;
        int tierIdx = (cur - 1) / _layerStep;
        _activeTier = tierIdx + 1;
        int leadingUnits = cur - tierIdx * _layerStep;
        float leadingCap = layered ? _layerStep : effectiveMax;
        float leadingFrac = Mathf.Clamp(leadingUnits / leadingCap, 0f, 1f);

        if (tierIdx > 0)
        {
            // Previous completed layer fills 100% of the track; current layer overlays left-to-right.
            DrawRect(inside, tiers[Math.Min(tierIdx - 1, tiers.Length - 1)]);
            _drawnFill = inside;

            float overW = Mathf.Max(3f, Mathf.Floor(inside.Size.X * leadingFrac + 0.5f));
            _upperFill = new Rect2(inside.Position, new(Mathf.Min(overW, inside.Size.X), inside.Size.Y));
            DrawRect(_upperFill, tiers[Math.Min(tierIdx, tiers.Length - 1)]);
        }
        else
        {
            var fillColor = _hp && cur * 4 <= effectiveMax ? HpCritical : tiers[0];
            float fillW = Mathf.Max(3f, Mathf.Floor(inside.Size.X * leadingFrac + 0.5f));
            _drawnFill = new Rect2(inside.Position, new(Mathf.Min(fillW, inside.Size.X), inside.Size.Y));
            DrawRect(_drawnFill, fillColor);
        }
    }

    private Rect2 DrawBarFrame(Rect2 outer, Color emptyColor, bool muted)
    {
        DrawRect(outer, FrameOuter);
        DrawRect(outer.Grow(-1f), muted ? FrameMuted : FrameRim);
        DrawRect(outer.Grow(-3f), FrameOuter);
        var inside = outer.Grow(-4f);
        DrawRect(inside, emptyColor);
        return inside;
    }

    internal object Observe() => new
    {
        fraction = Fraction,
        drawnFraction = _drawnFraction,
        drawCount = _drawCount,
        mounted = true,
        layered = _totalTiers > 1,
        activeTier = _activeTier,
        totalTiers = _totalTiers,
        layerStep = _layerStep,
        rect = BattleMapViewport.Rectangle(GetGlobalRect()),
        drawnFill = BattleMapViewport.Rectangle(_drawnFill),
        lowerTrack = BattleMapViewport.Rectangle(_lowerTrack),
        upperTrack = BattleMapViewport.Rectangle(_upperTrack),
        upperFill = BattleMapViewport.Rectangle(_upperFill),
        filter = TextureFilter.ToString(),
    };
}
