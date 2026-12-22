using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Disposable selection and gesture state. Membership and all phases belong to Application.
internal sealed partial class CaravanServiceView : Control
{
    private readonly FieldChoicePanel _page = new();
    private readonly FieldPackPanel _pack = new();
    private readonly FieldServiceMenu _rootMenu = new("caravan-menu", ("Join", "caravan.join"), ("Depot", "caravan.depot"),
        ("Item", "caravan.item"), ("Purge", "caravan.purge")) { Name = "CaravanMenu", UseMenuArea = true };
    private readonly FieldServiceMenu _depotMenu = new("depot-menu", ("Look", "depot.look"), ("Deposit", "depot.deposit"),
        ("Derive", "depot.derive"), ("Drop", "depot.drop")) { Name = "DepotMenu", UseMenuArea = true, CenteredWorkspace = true, SingleColumnWorkspace = true };
    private readonly FieldServiceMenu _adventureDepotMenu = new("depot-menu", ("Look", "depot.look"), ("Deposit", "depot.deposit"),
        ("Derive", "depot.derive")) { Name = "AdventureDepotMenu", UseMenuArea = true, CenteredWorkspace = true, SingleColumnWorkspace = true };
    private readonly FieldServiceMenu _itemMenu = new("item-menu", ("Use", "prepare.use"), ("Give", "prepare.give"),
        ("Equip", "prepare.equip"), ("Drop", "prepare.drop")) { Name = "CaravanItemMenu", UseMenuArea = true, CenteredWorkspace = true, SingleColumnWorkspace = true };
    private readonly IdentityIcons _icons = new();
    private readonly MenuInteraction _interaction = new();
    private readonly Dictionary<CaravanPhase, int> _focus = [];
    private readonly List<(string Text, CaravanCommand Command, PartyMemberDetails? Member, bool Available)> _options = [];
    private GameSession _session = null!;
    private GameInput _input = null!;
    private Func<CaravanCommand, long, SessionResult> _submit = null!;
    private CaravanWait? _wait;
    private long _revision;
    private int _index;
    private ushort? _focusedDepotWord;
    private bool _release = true;
    private string _title = "";
    private string? _language, _error, _assetError;
    private object? _assetSource;
    private FieldServiceMenu? ActiveCommandMenu => _wait?.Phase switch
    {
        CaravanPhase.Menu => _rootMenu,
        CaravanPhase.DepotMenu => _wait.FromAdventure ? _adventureDepotMenu : _depotMenu,
        CaravanPhase.ItemMenu => _itemMenu,
        _ => null,
    };
    internal bool DescriptionCanScroll => Visible && _page.Visible && _page.DescriptionCanScroll;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Stop;
        AddChild(UiPrimitives.Shade(StoryTheme.ShadeGameplay));
        AddChild(_page);
        AddChild(_pack);
        AddChild(_rootMenu);
        AddChild(_depotMenu);
        AddChild(_adventureDepotMenu);
        AddChild(_itemMenu);
        _page.InvalidatePointer = _pack.InvalidatePointer = _rootMenu.InvalidatePointer =
            _depotMenu.InvalidatePointer = _adventureDepotMenu.InvalidatePointer = _itemMenu.InvalidatePointer = _interaction.Cancel;
        Hide();
    }

    internal void Present(GameSession session, GameInput input, Func<CaravanCommand, long, SessionResult> submit)
    {
        _session = session;
        _input = input;
        _submit = submit;
        if (session.Current.Story.Wait is not CaravanWait wait)
        {
            Hide();
            _wait = null;
            Suspend();
            return;
        }

        if (!ReferenceEquals(_assetSource, session.Definition))
        {
            _assetSource = session.Definition;
            _assetError = null;
            var visuals = session.Definition.Exploration?.Visuals;
            try
            {
                _rootMenu.Configure(visuals?.CaravanMenu, visuals?.HdCaravanMenu);
                _depotMenu.Configure(visuals?.DepotMenu, visuals?.HdDepotMenu);
                _adventureDepotMenu.Configure(visuals?.DepotMenu, visuals?.HdDepotMenu);
                _itemMenu.Configure(visuals?.ItemMenu, visuals?.HdItemMenu);
                _icons.Configure(visuals?.IdentityIcons, visuals?.HdIdentityIcons);
            }
            catch (InvalidOperationException error)
            {
                _assetError = error.Message;
            }
        }

        _icons.Preferences = input.Settings;
        Show();
        bool changed = _wait?.Token != wait.Token;
        if (changed)
        {
            if (_wait is null && wait.FromAdventure)
            {
                _focus.Clear();
                _focusedDepotWord = null;
            }
            _revision = session.Current.Revision;
            _index = _focus.GetValueOrDefault(wait.Phase);
            _release = true;
            _error = null;
            _interaction.Suspend();
        }
        if (changed || _language != GameText.Language)
        {
            _wait = wait;
            _language = GameText.Language;
            Build(wait);
            if (changed && wait.Phase == CaravanPhase.DepotIndex && _focusedDepotWord is { } word)
            {
                int row = _options.FindIndex(option =>
                    option.Command is SelectDepotItem item && item.Expected.Word == word);
                if (row >= 0) _index = row;
            }
        }

        _interaction.ReleaseIfNeutral();
        if (!input.GameplayHeld)
        {
            _release = false;
        }
        _index = Math.Clamp(_index, 0, Math.Max(0, _options.Count - 1));
        var activeMenu = ActiveCommandMenu;
        _rootMenu.Visible = ReferenceEquals(activeMenu, _rootMenu);
        _depotMenu.Visible = ReferenceEquals(activeMenu, _depotMenu);
        _adventureDepotMenu.Visible = ReferenceEquals(activeMenu, _adventureDepotMenu);
        _itemMenu.Visible = ReferenceEquals(activeMenu, _itemMenu);
        _page.Visible = activeMenu is null;
        if (activeMenu is not null)
        {
            string reason = _assetError is not null ? GameText.Get("caravan.failed") : _error ?? "";
            activeMenu.Present(input, _index, _title, reason,
                _options.Select(row => _assetError is null && row.Available).ToArray());
            _pack.Visible = false;
            return;
        }

        var focusedOption = _options.Count > 0 ? _options[_index] : default;
        var member = focusedOption.Member;
        bool leftListsInventory = wait.Phase is CaravanPhase.DepotSlot or CaravanPhase.DepotExchange
            or CaravanPhase.ItemSlot or CaravanPhase.ItemExchange;
        bool showPack = member is not null && !leftListsInventory;

        ushort? focusedWord = focusedOption.Command switch
        {
            SelectDepotItem depotItem => depotItem.Expected.Word,
            SelectDepotSlot depotSlot => depotSlot.ExpectedWord,
            SelectCaravanItemSlot itemSlot => itemSlot.ExpectedWord,
            _ when wait.Phase == CaravanPhase.DepotRecipient && wait.Stack is { } incoming => incoming.Word,
            _ => null,
        };
        bool inspectItem = wait.Phase is CaravanPhase.DepotIndex or CaravanPhase.DepotSlot or CaravanPhase.DepotExchange
            or CaravanPhase.ItemSlot or CaravanPhase.ItemExchange
            || (wait.Phase == CaravanPhase.DepotRecipient && wait.Stack.HasValue);

        string? description = null, detailHeading = null, detailIcon = null, detailBadge = null;
        if (inspectItem)
        {
            byte? itemId = focusedWord is { } w ? (byte)(w & 127) : null;
            bool broken = focusedWord is { } bw && (bw & 256) != 0;
            description = ItemDescriptions.Read(session, itemId, member, broken);
            if (!showPack && focusedWord is { } fw && itemId is { } id)
            {
                detailHeading = DisplayNames.Item(id, CaravanDepotQuery.Name(session.Definition, id));
                detailIcon = IdentityIcons.Item(fw);
                if (focusedOption.Command is SelectDepotItem stackCmd)
                    detailBadge = $"×{stackCmd.Expected.Quantity}" + (broken ? " · " + GameText.Get("party.broken") : "");
                else
                    detailBadge = string.Join(" · ", new[]
                    {
                        (fw & 128) != 0 ? GameText.Get("party.equipped") : null,
                        broken ? GameText.Get("party.broken") : null,
                    }.Where(s => !string.IsNullOrEmpty(s)));
            }
            else
            {
                detailHeading = GameText.Get("workspace.item-details");
            }
        }

        string headerTitle = _title;
        string? subtitle = null;
        int newline = _title.IndexOf('\n');
        if (newline >= 0)
        {
            headerTitle = _title[..newline];
            subtitle = _title[(newline + 1)..];
        }

        var choices = _options.Select(row => new WorkspaceChoiceItem(
            row.Text,
            row.Command switch
            {
                SelectCaravanMember when row.Member is { } memberRow => MemberIcon(memberRow),
                SelectDepotItem item => IdentityIcons.Item(item.Expected.Word),
                SelectDepotSlot slot => IdentityIcons.Item(slot.ExpectedWord),
                SelectCaravanItemSlot { ExpectedWord: { } word } => IdentityIcons.Item(word),
                _ => null,
            },
            row.Available)).ToArray();

        _page.PresentWorkspace(
            headerTitle,
            choices,
            _icons,
            _index,
            hasCompanionPack: showPack,
            subtitle: subtitle,
            errorNotice: _error,
            description: description,
            descriptionSubject: (wait.Token, _index, member?.Carried.Actor),
            detailHeading: detailHeading,
            detailIcon: detailIcon,
            detailBadge: detailBadge,
            reserveIcons: wait.Phase is CaravanPhase.DepotIndex or CaravanPhase.DepotSlot or CaravanPhase.DepotExchange
                or CaravanPhase.ItemSlot or CaravanPhase.ItemExchange);

        _pack.Visible = showPack;
        if (_pack.Visible)
        {
            var layout = ServiceWorkspaceLayout.Compute(this);
            var packRect = description is not null
                ? layout.RightTop
                : new Rect2(layout.RightFull.Position.X, _page.ListFrameRect.Position.Y, layout.RightFull.Size.X, _page.ListFrameRect.Size.Y);
            _pack.PresentWorkspace(member!, PartyStatusView.MemberName(member!, session), _icons, packRect);
        }
    }

    private void Build(CaravanWait wait)
    {
        _options.Clear();
        var lists = MapPartyMembership.Rebuild(_session.Current.Story.Flags, _session.Definition.Exploration!.PartyFlags!);
        _title = GameText.Get("caravan.title", lists.Active.Count, _session.Definition.Exploration.PartyFlags!.Capacity);
        void Add(string key, CaravanCommand command, bool available = true) => _options.Add((GameText.Get(key), command, null, available));
        if (wait.Action == CaravanAction.Depot)
        {
            BuildDepot(wait);
            return;
        }
        if (wait.Action == CaravanAction.Item)
        {
            BuildItems(wait);
            return;
        }
        switch (wait.Phase)
        {
            case CaravanPhase.Menu:
                Add("caravan.join", new ChooseCaravan(wait.Token, CaravanAction.Join));
                Add("caravan.depot", new ChooseCaravan(wait.Token, CaravanAction.Depot));
                Add("caravan.item", new ChooseCaravan(wait.Token, CaravanAction.Item));
                Add("caravan.purge", new ChooseCaravan(wait.Token, CaravanAction.Purge));
                break;
            case CaravanPhase.Member:
            case CaravanPhase.Relief:
                bool reserve = wait.Action == CaravanAction.Join && wait.Phase == CaravanPhase.Member;
                _title += "\n" + GameText.Get(wait.Phase == CaravanPhase.Relief ? "caravan.relief" : reserve ? "caravan.choose-join" : "caravan.choose-purge");
                var members = _session.QueryPartyDetails()!.Members;
                foreach (int index in reserve ? lists.Reserve : lists.Active)
                {
                    var member = members.SingleOrDefault(row => row.Deployment?.Initialization?.AllyPartyMember == index);
                    string name = member is null ? GameText.Get("caravan.missing", index) : PartyStatusView.MemberName(member, _session);
                    string vitals = member is null ? "" : $" · HP {member.Carried.Hp}/{member.MaxHp} · MP {member.Carried.Mp}/{member.MaxMp}";
                    _options.Add((name + vitals, new SelectCaravanMember(wait.Token, index), member, member is not null));
                }
                break;
            case CaravanPhase.ConfirmDead:
                var dead = _session.QueryPartyDetails()!.Members.Single(row => row.Deployment?.Initialization?.AllyPartyMember == wait.Member);
                _title += "\n" + GameText.Get("caravan.dead", PartyStatusView.MemberName(dead, _session));
                Add("shop.confirm", new AnswerCaravan(wait.Token, true));
                Add("shop.back", new AnswerCaravan(wait.Token, false));
                break;
            case CaravanPhase.Result:
                _title += "\n" + GameText.Get("caravan.result." + wait.Result!.Value.ToString().ToLowerInvariant());
                Add("shop.continue", new ContinueCaravan(wait.Token));
                break;
        }
    }

    internal void Suspend()
    {
        _release = true;
        _interaction.Suspend();
        _rootMenu.Suspend();
        _depotMenu.Suspend();
        _adventureDepotMenu.Suspend();
        _itemMenu.Suspend();
    }

    private CaravanCommand Back() => _wait!.Phase is CaravanPhase.Result or CaravanPhase.DepotResult or CaravanPhase.DepotLook or CaravanPhase.ItemResult ? new ContinueCaravan(_wait.Token) : new BackCaravan(_wait.Token);

    private void Choose(CaravanCommand command)
    {
        if (_assetError is not null && command is not (BackCaravan or ContinueCaravan))
        {
            _release = true;
            _interaction.Suspend();
            return;
        }
        _focus[_wait!.Phase] = _index;
        if (_wait.Phase == CaravanPhase.DepotIndex && _options[_index].Command is SelectDepotItem selected)
            _focusedDepotWord = selected.Expected.Word;
        _release = true;
        _interaction.Suspend();
        var result = _submit(command, _revision);
        Present(_session, _input, _submit);
        if (result.Failure is not null)
        {
            _error = GameText.Get(result.Failure.Code switch
            {
                "depot-sword-needed" => "depot.sword-needed",
                "depot-full" => "depot.result.full",
                "depot-overflow" => "depot.overflow",
                "depot-equipped-curse" or "caravan-equipped-curse" or "equipped-curse" => "depot.cursed",
                "caravan-item-not-usable" => "caravan.items.not-usable",
                "field-item-effect-unsupported" => "caravan.items.unsupported",
                "discard-unsellable" => "prepare.drop-refused",
                _ => "caravan.failed",
            });
            Present(_session, _input, _submit);
        }
    }

    internal void Handle(GameAction action)
    {
        _interaction.ResetForAction();
        if (_release || _wait is null)
        {
            return;
        }
        if (action == GameAction.Cancel)
        {
            Choose(Back());
        }
        else if (action is GameAction.Left or GameAction.Right)
        {
            int step = action == GameAction.Left ? -112 : 112;
            if (ActiveCommandMenu is { } activeMenu)
            {
                activeMenu.Wheel(step);
                return;
            }
            _page.Read(step);
            if (_pack.Visible && !(_page.Visible && _page.DescriptionCanScroll))
            {
                _pack.Wheel(step);
            }
            return;
        }
        else if (_options.Count > 0 && action is GameAction.Up or GameAction.Down)
        {
            _index = MenuInteraction.StepIndex(_index, _options.Count, action == GameAction.Up ? -1 : 1);
        }
        else if (_options.Count > 0 && action == GameAction.Confirm && !_page.RevealIfClipped())
        {
            Choose(_options[_index].Command);
        }
        Present(_session, _input, _submit);
    }

    internal void HandlePointer(InputEvent input)
    {
        if (_wait is null || input is not InputEventMouse mouse) return;
        var activeMenu = ActiveCommandMenu;
        int hit = activeMenu is not null ? activeMenu.Hit(mouse.Position) : _page.Hit(mouse.Position);
        _interaction.HandleListPointer(
            input,
            hit,
            hit >= 0 ? (activeMenu is not null ? activeMenu.RowRect(hit) : _page.RowRect(hit)) : default,
            GetGlobalRect(),
            _wait.Token,
            _release,
            onHover: index => { if (index != _index) { _index = index; Present(_session, _input, _submit); } },
            onActivate: index => { _index = index; Choose(_options[_index].Command); },
            onBack: () => Choose(Back()),
            onWheel: (pos, step) =>
            {
                if (activeMenu is not null) activeMenu.Wheel(step);
                else if (_pack.Visible && _pack.GetGlobalRect().HasPoint(pos)) _pack.Wheel(step);
                else _page.Wheel(pos, step);
            });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _icons.Dispose();
        }
        base.Dispose(disposing);
    }

    internal object Observe() => new
    {
        visible = IsVisibleInTree(),
        wait = _wait,
        index = _index,
        revision = _revision,
        title = _title,
        error = _error,
        assetError = _assetError,
        menu = ActiveCommandMenu?.Observe(),
        page = _page.Observe(),
        pack = _pack.Observe(),
        requiresRelease = _release
    };
}
