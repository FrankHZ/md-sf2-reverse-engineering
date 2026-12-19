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
        _column.AddThemeConstantOverride("separation", 4);
        _identity.AddThemeConstantOverride("separation", HeaderGap);
        AddChild(_column);
        _column.AddChild(_identity);
        _name.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _name.MaxLinesVisible = NameLines;
        _name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        _name.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _role.HorizontalAlignment = HorizontalAlignment.Right;
        _role.AddThemeColorOverride("font_color", StoryTheme.Selected);
        _identity.AddChild(_name); _column.AddChild(_role);
        _column.AddChild(_hp); _column.AddChild(_mp); _column.AddChild(_exp);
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
        _role.Visible = role.Length > 0;
        _role.Modulate = hp > 0 && maxHp > 0 && hp * 4 <= maxHp ? StoryTheme.Selected : Colors.White;
        _hp.Present(hp, maxHp); _mp.Present(mp, maxMp);
        _exp.Present(classId, level, exp, gain);
        bool headerChanged = _name.Text != name || _role.Text != role;
        if (headerChanged)
        {
            _name.Text = name;
            _role.Text = role;
        }
        float minimumWidth = MeasureMinimumWidth();
        if (headerChanged || _minimumWidth != minimumWidth)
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
        float roleWidth = _role.Visible ? _role.GetMinimumSize().X : 0;
        return Mathf.Ceil(Mathf.Max(roleWidth, vitalsWidth)) + 2 * HorizontalPadding;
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
        float inlineWidth = innerWidth - _role.GetMinimumSize().X - HeaderGap;
        bool inline = false;
        if (_role.Visible && inlineWidth > 0)
        {
            shaped.Width = inlineWidth;
            inline = shaped.GetLineCount() == 1 && shaped.GetSize().X <= inlineWidth;
        }
        shaped.Width = inline ? inlineWidth : innerWidth;
        Container parent = inline ? _identity : _column;
        if (_role.GetParent() != parent)
        {
            _role.Reparent(parent, false);
            if (!inline) _column.MoveChild(_role, 1);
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
    private readonly Label _label, _value;
    private readonly BattleGaugeImage _image;
    private int? _current, _maximum;
    internal BattleVitalGauge(string label)
    {
        Name = label; MouseFilter = MouseFilterEnum.Ignore;
        AddThemeConstantOverride("separation", 10);
        _label = new Label { Name = "Label", Text = label, CustomMinimumSize = new(44, 30) };
        _value = new Label { Name = "Value", CustomMinimumSize = new(132, 30), HorizontalAlignment = HorizontalAlignment.Right };
        _image = new BattleGaugeImage(label) { Name = "Image", SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter, CustomMinimumSize = new(220, 28) };
    }
    public override void _Ready() { AddChild(_label); AddChild(_image); AddChild(_value); }
    internal void Present(int? current, int? maximum)
    {
        _current = current; _maximum = maximum;
        _value.Text = Value(current, maximum);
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
    internal object Observe() => new { label = _label.Text, current = _current, maximum = _maximum,
        text = _value.Text, fontSize = _value.GetThemeFontSize("font_size"),
        labelFontSize = _label.GetThemeFontSize("font_size"), labelRect = BattleMapViewport.Rectangle(_label.GetGlobalRect()),
        valueMinimumWidth = _value.GetMinimumSize().X, valueRect = BattleMapViewport.Rectangle(_value.GetGlobalRect()),
        image = ObserveImage() };
}

// Four small public-authored PNG segments, loaded through Godot's ordinary resource system.
internal sealed partial class BattleGaugeImage : Control
{
    private const string Root = "res://assets/ui/battle-status/";
    private readonly string _fillName;
    private Texture2D _frame = null!, _track = null!, _fill = null!;
    private const int Layer = 100;
    private readonly bool _hp;
    private int? _current, _maximum;
    private Rect2 _drawnFill, _upperFill, _lowerTrack, _upperTrack;
    private float _drawnFraction;
    private int _drawCount;
    private float Fraction => _current is { } value && _maximum is > 0
        ? Mathf.Clamp((float)value / _maximum.Value, 0, 1) : 0;

    internal BattleGaugeImage(string vital)
    {
        _hp = vital == "HP";
        _fillName = _hp ? "hp-fill.png" : "mp-fill.png";
    }

    internal void Present(int? current, int? maximum)
    {
        if ((_current, _maximum) == (current, maximum)) return;
        _current = current;
        _maximum = maximum;
        CustomMinimumSize = new(220, _hp && maximum > Layer && current.HasValue ? 44 : 28);
        QueueRedraw();
    }
    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore; TextureFilter = TextureFilterEnum.Nearest;
        _frame = GD.Load<Texture2D>(Root + "frame.png");
        _track = GD.Load<Texture2D>(Root + "track.png");
        _fill = GD.Load<Texture2D>(Root + _fillName);
    }
    public override void _Draw()
    {
        _drawnFraction = Fraction;
        _drawCount++;
        _upperTrack = _upperFill = default;
        if (_hp && _maximum is > Layer && _current is { } hp)
        {
            // Bound the stack even for word-sized authored HP. Fill the foundation first.
            int capacity = ((_maximum.Value + 2 * Layer - 1) / (2 * Layer)) * Layer;
            int upper = _maximum.Value - capacity;
            (_lowerTrack, _drawnFill) = DrawBar(new(0, 23, Size.X, 21), (float)hp / capacity);
            (_upperTrack, _upperFill) = DrawBar(new(0, 0, 12 + (Size.X - 12) * upper / capacity, 21),
                (float)(hp - capacity) / upper);
            return;
        }
        // Keep short bars legible while reserving the same value column as MP.
        float length = _hp && _maximum is > 0 and < Layer && _current.HasValue
            ? Mathf.Lerp(72, Size.X, (float)_maximum.Value / Layer) : Size.X;
        (_lowerTrack, _drawnFill) = DrawBar(new(0, 0, length, Size.Y), Fraction);
    }

    private (Rect2 Track, Rect2 Fill) DrawBar(Rect2 bounds, float fraction)
    {
        DrawTextureRect(_frame, bounds, false);
        float inset = bounds.Size.Y < Size.Y ? 4 : 6;
        var inside = new Rect2(bounds.Position + new Vector2(6, inset), bounds.Size - new Vector2(12, 2 * inset));
        DrawTextureRect(_track, inside, false);
        fraction = Mathf.Clamp(fraction, 0, 1);
        var fill = new Rect2(inside.Position, new(inside.Size.X * fraction, inside.Size.Y));
        if (fraction > 0)
            DrawTextureRectRegion(_fill, fill, new Rect2(0, 0, _fill.GetWidth() * fraction, _fill.GetHeight()));
        return (inside, fill);
    }
    internal object Observe() => new { frame = Root + "frame.png", track = Root + "track.png", fill = Root + _fillName,
        fraction = Fraction, drawnFraction = _drawnFraction, drawCount = _drawCount,
        mounted = _frame is not null && _track is not null && _fill is not null,
        rect = BattleMapViewport.Rectangle(GetGlobalRect()), drawnFill = BattleMapViewport.Rectangle(_drawnFill),
        lowerTrack = BattleMapViewport.Rectangle(_lowerTrack), upperTrack = BattleMapViewport.Rectangle(_upperTrack),
        upperFill = BattleMapViewport.Rectangle(_upperFill), filter = TextureFilter.ToString() };
}
