using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.UI;
using Sf2.Remake.GodotAdapter.Battles;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Only focus/gesture state lives here. Offers and transaction progression belong to the session.
internal sealed partial class ChurchServiceView : Control
{
    private static readonly StyleBoxEmpty ChurchRowIdle = new()
    {
        ContentMarginLeft = 10, ContentMarginRight = 12, ContentMarginTop = 6, ContentMarginBottom = 6,
    };
    private static readonly StyleBoxFlat ChurchRowSelected = new()
    {
        BgColor = new(StoryTheme.ActionSelected),
        BorderColor = new("e8be4e"),
        BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
        ContentMarginLeft = 10, ContentMarginRight = 12, ContentMarginTop = 6, ContentMarginBottom = 6,
    };

    private readonly PanelContainer _panel = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly VBoxContainer _column = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly MarginContainer _titleDivider = UiPrimitives.Divider(top: 2, bottom: 8, name: "TitleDivider");
    private readonly VBoxContainer _rowList = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _title = FieldServiceMenu.ReadingLabel("Title");
    private readonly Label _note = FieldServiceMenu.ReadingLabel("ServiceNote");
    private readonly DiamondCommandButton[] _commands = [new("Raise", "church.raise", "church-menu"),
        new("Cure", "church.cure", "church-menu"), new("Promote", "church.icon-promote", "church-menu"), new("Save", "church.icon-save", "church-menu")];
    private CompactCommandList _commandsList = null!;
    private bool IsMenu => _wait?.Phase == ChurchPhase.Menu;
    private readonly List<(PanelContainer Surface, Label Text)> _rows = [];
    private readonly List<(string Label, ChurchCommand? Command)> _options = [];
    private readonly MenuInteraction _interaction = new();
    private GameSession _session = null!;
    private GameInput _input = null!;
    private Func<ChurchCommand, long, SessionResult> _submit = null!;
    private ChurchWait? _wait;
    private long _revision;
    private string? _language;
    private int _index;
    private bool _requiresRelease = true;
    private bool _lastMenuStyled = true;
    private string? _error;
    internal string? AssetError { get; private set; }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.Create(); MouseFilter = MouseFilterEnum.Stop;
        AddChild(UiPrimitives.Shade(StoryTheme.ShadeGameplay));
        _panel.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(16, 16));
        AddChild(_panel);
        _column.AddThemeConstantOverride("separation", 12);
        _rowList.AddThemeConstantOverride("separation", 12);
        _panel.AddChild(_column);
        _commandsList = new(_commands) { Name = "ServiceCommands", InvalidatePointer = _interaction.Cancel };
        _column.AddChild(UiPrimitives.Inset(_title, left: 0, top: 0, right: 0, bottom: 4));
        _titleDivider.Visible = false;
        _column.AddChild(_titleDivider);
        _column.AddChild(_commandsList);
        _column.AddChild(_rowList);
        _panel.ItemRectChanged += _interaction.Cancel;
        _column.AddChild(_note);
        Hide();
    }

    internal void Present(GameSession session, GameInput input, Func<ChurchCommand, long, SessionResult> submit)
    {
        if (!ReferenceEquals(_session, session))
        {
            AssetError = null;
            var visuals = session.Definition.Exploration?.Visuals;
            try { ConfigureAssets(visuals?.ChurchMenu, visuals?.HdChurchMenu); }
            catch (Exception error) when (error is InvalidOperationException or ArgumentException)
            { AssetError = error.Message; }
        }
        _session = session; _input = input; _submit = submit;
        if (AssetError is not null) { Hide(); Suspend(); return; }
        if (session.Current.Story.Wait is not ChurchWait wait) { Hide(); _wait = null; Suspend(); return; }
        Show();
        if (_wait?.Token != wait.Token)
        {
            _revision = session.Current.Revision; _index = wait.Phase == ChurchPhase.Menu ? _serviceIndex : 0; _requiresRelease = true; _error = null;
            _interaction.Suspend();
        }
        if (_wait?.Token != wait.Token || _language != GameText.Language)
        {
            var declined = _wait is { Result: null } ? _wait.Candidate : null;
            _wait = wait; _language = GameText.Language; _options.Clear();
            var members = session.QueryPartyDetails()!.Members;
            string Member(PromotionOffer offer) => PartyStatusView.MemberName(members.Single(m => m.Carried.Actor == offer.Member), session);
            string Destination(byte? classId)
            {
                var name = session.Definition.PrivateDefinitions?.Classes.GetValueOrDefault(classId!.Value)?.NameExpression.Trim('"');
                return DisplayNames.Name("name.class", classId, name ?? GameText.Get("party.class-unavailable"));
            }
            string Special(string key, PromotionOffer offer)
            {
                var item = offer.SpecialItem!;
                var holder = members.Single(m => m.Carried.Actor == item.Holder);
                var name = session.Definition.PrivateDefinitions?.Items.GetValueOrDefault((byte)(item.Word & 127))?.DisplayName;
                string holderName = PartyStatusView.MemberName(holder, session);
                string itemName = DisplayNames.ItemWord(item.Word, name ?? GameText.Get("party.item-unavailable"));
                if (key == "church.special-offer" && offer.SpecialDestination is { } destination)
                    return GameText.Get("church.special-confirm", holderName, itemName, Member(offer), Destination(destination));
                return GameText.Get(key, holderName, itemName);
            }
            if (wait.Phase == ChurchPhase.AnotherService)
            {
                _title.Text = GameText.Get("church.another");
                _options.Add((GameText.Get("story.yes"), new ContinueChurch(wait.Token)));
                _options.Add((GameText.Get("story.no"), new LeaveChurch(wait.Token)));
            }
            else if (wait.Phase == ChurchPhase.Members)
            {
                _title.Text = GameText.Get("church.members");
                foreach (var row in wait.Candidates!)
                {
                    if (row.Member == declined?.Member) _index = _options.Count;
                    _options.Add(($"{Member(row)}  Lv {row.Level}", new SelectPromotion(wait.Token, row)));
                }
            }
            else if (wait.Phase is ChurchPhase.Consent or ChurchPhase.Special or ChurchPhase.Regular or ChurchPhase.ReplaceBook)
            {
                var row = wait.Candidate!;
                _title.Text = wait.Phase switch
                {
                    ChurchPhase.ReplaceBook => GameText.Get("church.replace-book", Member(row)),
                    ChurchPhase.Special => Special("church.special-offer", row),
                    ChurchPhase.Regular => GameText.Get("church.regular", Member(row), Destination(row.Destination)),
                    _ => GameText.Get("church.consent", Member(row)),
                };
                _options.Add((GameText.Get("story.yes"), new AnswerPromotion(wait.Token, row, true)));
                _options.Add((GameText.Get("story.no"), new AnswerPromotion(wait.Token, row, false)));
            }
            else if (wait.Phase == ChurchPhase.Result)
            {
                _title.Text = wait.Result!.Kind switch
                {
                    ChurchResultKind.NoApplicableMember => GameText.Get("church.none"),
                    ChurchResultKind.NoPromotion => GameText.Get("church.no-promotion", Member(wait.Candidate!)),
                    ChurchResultKind.LowLevel => GameText.Get("church.low-level", Member(wait.Candidate!)),
                    ChurchResultKind.SpecialUnavailable => Special("church.special-unavailable", wait.Candidate!),
                    ChurchResultKind.Unavailable => GameText.Get("church.promotion"),
                    ChurchResultKind.Promoted => GameText.Get("church.promoted", Member(wait.Candidate!), Destination(wait.Result.PromotedClass)),
                    ChurchResultKind.Declined => GameText.Get("church.declined"),
                    ChurchResultKind.InsufficientGold => GameText.Get("church.insufficient"),
                    _ => GameText.Get("church.paid." + EffectKey(wait.Result.Treatment!.Effect), wait.Result.Treatment.Cost),
                };
                if (wait.CurseUnavailable) _title.Text += "\n" + GameText.Get("church.curse");
                _options.Add((GameText.Get("church.continue"), new ContinueChurch(wait.Token)));
            }
            else if (wait.Offer is { } offer)
            {
                var member = session.QueryPartyDetails()!.Members.Single(row => row.Carried.Actor == offer.Member);
                _title.Text = GameText.Get("church.offer", Treatment(offer.Effect), PartyStatusView.MemberName(member, session), offer.Cost, session.Current.Exploration!.Party.Gold?.ToString() ?? "?");
                _options.Add((GameText.Get("church.confirm"), new AnswerChurch(wait.Token, offer, true)));
                _options.Add((GameText.Get("church.decline"), new AnswerChurch(wait.Token, offer, false)));
            }
            else
            {
                _title.Text = GameText.Get("church.menu", session.Current.Exploration!.Party.Gold?.ToString() ?? "?");
                _options.AddRange([(GameText.Get("church.raise"), new ChooseChurch(wait.Token, ChurchAction.Raise)),
                    (GameText.Get("church.cure"), new ChooseChurch(wait.Token, ChurchAction.Cure)), (GameText.Get("church.promote"),
                        session.Definition.Encounters.Values.Any(e => e.Deployments.Any(d => d.PromotionVariants.Count > 0))
                            ? new ChooseChurch(wait.Token, ChurchAction.Promote) : null),
                    (GameText.Get("church.save"), new LeaveChurch(wait.Token, true))]);
            }
            while (_rows.Count < Math.Max(1, _options.Count))
            {
                var surface = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
                surface.AddThemeStyleboxOverride("panel", ChurchRowIdle);
                var row = FieldServiceMenu.ReadingLabel("Choice" + _rows.Count);
                row.VerticalAlignment = VerticalAlignment.Center;
                row.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                row.CustomMinimumSize = new(0, 56);
                surface.AddChild(row);
                _rows.Add((surface, row));
                _rowList.AddChild(surface);
            }
            for (int i = 0; i < _rows.Count; i++)
            { _rows[i].Surface.Visible = !IsMenu && i < _options.Count; }
        }
        _interaction.ReleaseIfNeutral(); if (!_input.GameplayHeld) _requiresRelease = false;
        _commandsList.Visible = IsMenu;
        _rowList.Visible = !IsMenu;
        _titleDivider.Visible = !IsMenu;
        if (_lastMenuStyled != IsMenu)
        {
            _lastMenuStyled = IsMenu;
            _panel.AddThemeStyleboxOverride("panel", IsMenu ? StoryTheme.PanelFrame(16, 16) : StoryTheme.PanelFrame(24, 24));
        }
        if (IsMenu)
        {
            for (int i = 0; i < _commands.Length; i++)
            {
                _commands[i].RefreshCaption(); _commands[i].Available = _options[i].Command is not null;
                _commands[i].SetSelection(i == _index, input.Settings);
            }
            _commandsList.Present(_options.Select(option => option.Label).ToArray());
        }
        else for (int i = 0; i < _options.Count; i++)
        {
            bool selected = i == _index;
            _rows[i].Surface.Visible = i / 4 == _index / 4;
            _rows[i].Surface.AddThemeStyleboxOverride("panel", selected ? ChurchRowSelected : ChurchRowIdle);
            _rows[i].Text.Text = (selected ? "› " : "   ") + _options[i].Label;
            _rows[i].Text.AddThemeColorOverride("font_color", selected ? StoryTheme.Selected : new Color("f4f5fc"));
        }
        bool save = IsMenu && _options[_index].Command is LeaveChurch { Save: true };
        _note.Text = string.Join("\n", new[] { _error, save ? GameText.Get("church.save-hint") : null,
            GameText.Language == "zh-CN" ? GameText.Fallback("church.") : null }.Where(text => !string.IsNullOrEmpty(text)));
        _note.Visible = _note.Text.Length > 0;
        Arrange();
    }

    private int _serviceIndex;
    private void Arrange()
    {
        static void PrimeWrap(Label label, float wrapWidth, float minHeight = 0f)
        {
            var min = new Vector2(wrapWidth, minHeight);
            var max = new Vector2(wrapWidth, -1);
            if (!label.CustomMinimumSize.IsEqualApprox(min)) label.CustomMinimumSize = min;
            if (!label.CustomMaximumSize.IsEqualApprox(max)) label.CustomMaximumSize = max;
            if (!Mathf.IsEqualApprox(label.Size.X, wrapWidth)) label.Size = new(wrapWidth, 0);
        }

        float insetX = IsMenu ? 16f : 24f;
        var area = PresentationCanvas.MenuArea(PresentationCanvas.UiRect(this));
        float margin = StoryTheme.GameplayInset;
        float width = IsMenu
            ? Math.Min(560, area.Size.X - margin * 2)
            : Math.Min(ServiceWorkspaceLayout.MaxSingleWidth, area.Size.X - margin * 2);
        float inner = Math.Max(1f, width - insetX * 2f);
        PrimeWrap(_title, inner);
        if (_note.Visible) PrimeWrap(_note, inner);
        else if (!_note.CustomMinimumSize.IsEqualApprox(Vector2.Zero)) _note.CustomMinimumSize = Vector2.Zero;
        if (IsMenu)
        {
            _commandsList.Arrange(inner);
            _commandsList.CustomMinimumSize = new(inner, _commandsList.RequestedHeight);
        }
        else
        {
            for (int i = 0; i < _options.Count; i++)
                if (_rows[i].Surface.Visible) PrimeWrap(_rows[i].Text, Math.Max(1f, inner - 24f), 56f);
        }
        var minimum = new Vector2(width, 0);
        var maximum = new Vector2(width, -1);
        if (!_panel.CustomMinimumSize.IsEqualApprox(minimum)) _panel.CustomMinimumSize = minimum;
        if (!_panel.CustomMaximumSize.IsEqualApprox(maximum)) _panel.CustomMaximumSize = maximum;
        var targetSize = new Vector2(width, _panel.GetCombinedMinimumSize().Y);
        if (!_panel.Size.IsEqualApprox(targetSize)) _panel.Size = targetSize;
        Vector2 dock;
        if (IsMenu)
        {
            // Keep Church root as a lightweight corner entry menu; focus/refusal grows downward cleanly.
            dock = DockPlacement.DockRight(area, width, margin, StoryTheme.BelowMenu);
        }
        else
        {
            // Center Church subpages (treatment quotes, promotion candidates/confirmations, results) above ActionHintBar.
            var centered = ServiceWorkspaceLayout.Compute(this).SingleCentered(targetSize.Y);
            dock = new(centered.Position.X, centered.Position.Y);
        }
        if (!_panel.Position.IsEqualApprox(dock)) _panel.Position = dock;
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        Arrange();
        foreach (var command in _commands) command.AdvanceFocus(delta);
    }
    internal void Suspend()
    {
        _requiresRelease = true; _interaction.Suspend();
        foreach (var command in _commands) command.StopFocusEmphasis();
    }
    private void ConfigureAssets(IReadOnlyDictionary<string, ExplorationRaster>? rasters,
        IReadOnlyDictionary<string, ExplorationRaster>? hd) =>
        MenuRasterTextures.Configure(_commands, rasters, "", "church-menu", hd);
    private void Choose(ChurchCommand? command)
    {
        if (IsMenu) _serviceIndex = _index;
        _requiresRelease = true; _interaction.Suspend();
        if (command is null) { _error = GameText.Get("church.promotion"); Present(_session, _input, _submit); return; }
        _requiresRelease = true;
        var result = _submit(command, _revision);
        if (result.Failure is { } failure) _error = GameText.Get("church.failure", failure.Code, failure.Field, failure.Message);
        Present(_session, _input, _submit);
    }
    internal void Handle(GameAction action)
    {
        _interaction.ResetForAction(); if (_requiresRelease || _wait is null) return;
        if (action == GameAction.Cancel)
        {
            Choose(_wait.Phase == ChurchPhase.Members ? new CancelPromotion(_wait.Token) :
                _wait.Phase is ChurchPhase.Consent or ChurchPhase.Special or ChurchPhase.Regular or ChurchPhase.ReplaceBook ? new AnswerPromotion(_wait.Token, _wait.Candidate!, false) :
                _wait.Phase == ChurchPhase.Result ? new ContinueChurch(_wait.Token) : _wait.Offer is { } offer
                ? new AnswerChurch(_wait.Token, offer, false) : new LeaveChurch(_wait.Token)); return;
        }
        if (action is GameAction.Up or GameAction.Down) Focus(MenuInteraction.StepIndex(_index, _options.Count, action == GameAction.Up ? -1 : 1));
        else if (action == GameAction.Confirm) Choose(_options[_index].Command);
        Present(_session, _input, _submit);
    }
    internal void HandlePointer(InputEvent input)
    {
        if (_wait is null || input is not InputEventMouse mouse) return;
        Vector2 position = mouse.Position;
        var commandHit = IsMenu ? _commandsList.Hit(position) : (-1, default);
        int hit = IsMenu ? commandHit.Index :
            _rows.FindIndex(row => row.Surface.Visible && row.Surface.GetGlobalRect().HasPoint(position));
        Rect2 rowRect = hit < 0 ? default : IsMenu ? commandHit.Rect : _rows[hit].Surface.GetGlobalRect();
        _interaction.HandleListPointer(
            input,
            hit,
            rowRect,
            GetGlobalRect(),
            (_wait.Token, _revision, IsMenu),
            _requiresRelease,
            onHover: index => { if (index != _index) { Focus(index); Present(_session, _input, _submit); } },
            onActivate: index => { Focus(index); Choose(_options[_index].Command); },
            onBack: () => Handle(GameAction.Cancel),
            onWheel: (_, step) => { if (_wait.Phase == ChurchPhase.Members) Handle(step > 0 ? GameAction.Down : GameAction.Up); });
    }
    private void Focus(int index)
    {
        if (_index != index) _error = null;
        _index = index;
    }
    private static string EffectKey(ChurchEffect effect) => effect switch
    { ChurchEffect.Poison => "poison", ChurchEffect.Stun => "stun", ChurchEffect.Curse => "uncurse", _ => "raise" };
    private static string Treatment(ChurchEffect effect) => GameText.Get("church." + EffectKey(effect));
    internal object Observe() => new { visible = IsVisibleInTree(), wait = _wait, index = _index, revision = _revision,
        title = _title.Text,
        note = _note.Text, noteRect = _note.IsVisibleInTree() ? BattleMapViewport.Rectangle(_note.GetGlobalRect()) : (object?)null,
        noteMinimumHeight = _note.IsVisibleInTree() ? _note.GetMinimumSize().Y : 0f,
        error = _error, page = IsMenu ? "services" : _wait?.Phase.ToString().ToLowerInvariant(),
        commandList = _commandsList.Observe(),
        commands = _commands.Select(button => new { id = button.Identity, label = button.Caption, selected = button.Selected, enabled = button.Available,
            rect = BattleMapViewport.Rectangle(button.GetGlobalRect()), art = button.ObserveArt() }),
        panelRect = BattleMapViewport.Rectangle(_panel.GetGlobalRect()), titleRect = BattleMapViewport.Rectangle(_title.GetGlobalRect()), titleMinimumHeight = _title.GetMinimumSize().Y,
        requiresRelease = _requiresRelease,
        centered = !IsMenu,
        rows = _rows.Where(row => row.Surface.Visible).Select(row => new { text = row.Text.Text, rect = BattleMapViewport.Rectangle(row.Surface.GetGlobalRect()) }) };
}
