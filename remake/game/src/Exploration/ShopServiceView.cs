using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Disposable focus/scroll state only; the session owns every offer and resource mutation.
internal sealed partial class ShopServiceView : Control
{
    private readonly FieldChoicePanel _page = new();
    private readonly FieldPackPanel _pack = new();
    private readonly ColorRect _shade = UiPrimitives.Shade(StoryTheme.ShadeGameplay);
    private readonly FieldServiceMenu _services = new("shop-menu", ("Buy", "shop.buy"), ("Sell", "shop.sell"),
        ("Repair", "shop.repair"), ("Deals", "shop.deals")) { UseMenuArea = true };
    private readonly IdentityIcons _icons = new();
    private object? _assetSource;
    private string? _assetError;
    private readonly List<string?> _identities = [];
    private readonly List<string?> _trailings = [];
    private bool IsMenu => _wait?.Phase == ShopPhase.Menu;
    internal bool DescriptionCanScroll => Visible && _page.Visible && _page.DescriptionCanScroll;
    internal bool EmptyStock => _wait?.Phase == ShopPhase.Stock && _options.Count == 0;
    private string _title = "";
    private string _workspaceTitle = "";
    private string _workspaceMeta = "";
    private string _workspaceSubtitle = "";
    private string _workspaceWarning = "";
    private readonly Dictionary<ShopPhase, int> _focuses = [];
    private readonly List<(string Text, ShopCommand? Command)> _options = [];
    private readonly MenuInteraction _interaction = new();
    private GameSession _session = null!;
    private GameInput _input = null!;
    private Func<ShopCommand, long, SessionResult> _submit = null!;
    private ShopWait? _wait;
    private long _revision;
    private string? _language, _error;
    private int _index;
    private bool _release = true;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.Create(); MouseFilter = MouseFilterEnum.Stop;
        AddChild(_shade); AddChild(_page); AddChild(_services); AddChild(_pack);
        _pack.InvalidatePointer = _page.InvalidatePointer = _services.InvalidatePointer = _interaction.Cancel;
        Hide();
    }

    internal void Present(GameSession session, GameInput input, Func<ShopCommand, long, SessionResult> submit)
    {
        _session = session; _input = input; _submit = submit;
        if (session.Current.Story.Wait is not ShopWait wait) { Hide(); _wait = null; return; }
        Show();
        _icons.Preferences = input.Settings;
        if (!ReferenceEquals(_assetSource, session.Definition))
        {
            _assetSource = session.Definition; _assetError = null;
            try
            {
                var visuals = session.Definition.Exploration?.Visuals;
                _services.Configure(visuals?.ShopMenu, visuals?.HdShopMenu);
                _icons.Configure(visuals?.IdentityIcons, visuals?.HdIdentityIcons);
            }
            catch (InvalidOperationException error) { _assetError = error.Message; }
        }
        bool changed = _wait?.Token != wait.Token;
        if (changed) { _revision = session.Current.Revision; _index = _focuses.GetValueOrDefault(wait.Phase); _release = true; _error = null; _interaction.Suspend(); }
        if (changed || _language != GameText.Language)
        {
            _wait = wait; _language = GameText.Language; Build(wait);
        }
        _interaction.ReleaseIfNeutral(); if (!input.GameplayHeld) _release = false;
        _index = Math.Clamp(_index, 0, Math.Max(0, _options.Count - 1));
        _page.Visible = !IsMenu; _services.Visible = IsMenu;
        string reason = _assetError is not null ? GameText.Get("shop.closed") :
            _error ?? "";
        var members = session.QueryPartyDetails()!.Members;
        ActorRef? actor = wait.Offer?.Member ?? wait.Member;
        var focused = _options.ElementAtOrDefault(_index).Command;
        if (focused is SelectShopMember memberChoice) actor = memberChoice.Member;
        var member = members.FirstOrDefault(row => row.Carried.Actor == actor);
        bool showPack = member is not null && wait.Phase is ShopPhase.Member or ShopPhase.Confirm;
        if (IsMenu) _services.Present(input, _index, _title, reason,
            _options.Select(option => _assetError is null && option.Command is not null).ToArray());
        else
        {
            byte? item = focused is SelectShopItem stock ? stock.Item :
                wait.Phase == ShopPhase.Slot ? member?.Inventory.ElementAtOrDefault(_index)?.ItemId :
                wait.Phase == ShopPhase.Member ? wait.Item : null;
            bool broken = focused is SelectShopSlot slot && (slot.Word & 256) != 0;
            bool inspectItem = (wait.Phase == ShopPhase.Stock && _options.Count > 0) ||
                wait.Phase == ShopPhase.Slot ||
                wait.Phase == ShopPhase.Member && wait.Item.HasValue;
            string? detailHeading = null, detailIcon = null, detailBadge = null;
            if (inspectItem)
            {
                if (wait.Phase == ShopPhase.Stock && focused is SelectShopItem focusedStock)
                {
                    var def = wait.Definition.Items[focusedStock.Item];
                    detailHeading = DisplayNames.Item(focusedStock.Item, def.Name);
                    detailIcon = IdentityIcons.Item(focusedStock.Item);
                    detailBadge = GameText.Get("workspace.price", def.Price);
                }
                else if (wait.Phase == ShopPhase.Slot && focused is SelectShopSlot focusedSlot)
                {
                    byte slotItemId = (byte)(focusedSlot.Word & 127);
                    string slotItemName = wait.Definition.Items.TryGetValue(slotItemId, out var slotDef)
                        ? DisplayNames.Item(slotItemId, slotDef.Name)
                        : GameText.Get("shop.unknown", slotItemId);
                    detailHeading = slotItemName;
                    detailIcon = IdentityIcons.Item(focusedSlot.Word);
                    detailBadge = string.Join(" · ", new[]
                    {
                        (focusedSlot.Word & 128) != 0 ? GameText.Get("party.equipped") : null,
                        (focusedSlot.Word & 256) != 0 ? GameText.Get("party.broken") : null,
                    }.Where(s => !string.IsNullOrEmpty(s)));
                }
                else
                {
                    detailHeading = GameText.Get("workspace.item-details");
                }
            }
            var choices = _options.Select((option, i) => new WorkspaceChoiceItem(
                option.Text, _identities[i], option.Command is not null, _trailings[i])).ToArray();
            string combinedError = string.Join("\n", new[] { _workspaceWarning, reason }.Where(s => !string.IsNullOrWhiteSpace(s)));
            _page.PresentWorkspace(
                _workspaceTitle,
                choices,
                _icons,
                _index,
                hasCompanionPack: showPack,
                headerMeta: _workspaceMeta,
                subtitle: _workspaceSubtitle,
                errorNotice: combinedError,
                description: inspectItem ? ItemDescriptions.Read(session, item, member, broken) : null,
                detailHeading: detailHeading,
                detailIcon: detailIcon,
                detailBadge: detailBadge,
                reserveIcons: wait.Phase is ShopPhase.Stock or ShopPhase.Slot);
        }
        _pack.Visible = showPack;
        if (_pack.Visible)
        {
            var layout = ServiceWorkspaceLayout.Compute(this);
            bool hasDetail = _page.Visible && wait.Phase == ShopPhase.Member && wait.Item.HasValue;
            var packRect = hasDetail
                ? layout.RightTop
                : new Rect2(layout.RightFull.Position.X, _page.ListFrameRect.Position.Y, layout.RightFull.Size.X, _page.ListFrameRect.Size.Y);
            _pack.PresentWorkspace(member!, PartyStatusView.MemberName(member!, session), _icons, packRect);
        }
    }

    private void Build(ShopWait wait)
    {
        _options.Clear(); _identities.Clear(); _trailings.Clear();
        string goldText = _session.Current.Exploration!.Party.Gold?.ToString() ?? "?";
        _title = GameText.Get("shop.title", goldText);
        _workspaceMeta = GameText.Get("workspace.gold", goldText);
        _workspaceSubtitle = "";
        _workspaceWarning = "";
        string actionTitle = wait.Action switch
        {
            ShopAction.Sell => GameText.Get("shop.sell"),
            ShopAction.Repair => GameText.Get("shop.repair"),
            ShopAction.Deals => GameText.Get("shop.deals"),
            _ => GameText.Get("shop.buy"),
        };
        _workspaceTitle = actionTitle;
        void Add(string key, ShopCommand? command, string? trailing = null)
        {
            _options.Add((GameText.Get(key), command));
            _trailings.Add(trailing);
        }
        void AddText(string text, ShopCommand? command, string? trailing = null)
        {
            _options.Add((text, command));
            _trailings.Add(trailing);
        }
        switch (wait.Phase)
        {
            case ShopPhase.Menu:
                Add("shop.buy", new ChooseShop(wait.Token, ShopAction.Buy)); Add("shop.sell", new ChooseShop(wait.Token, ShopAction.Sell));
                Add("shop.repair", new ChooseShop(wait.Token, ShopAction.Repair));
                Add("shop.deals", _session.Current.Exploration!.Party.ItemCustody is null
                    ? null : new ChooseShop(wait.Token, ShopAction.Deals));
                break;
            case ShopPhase.Stock:
                if (wait.Action == ShopAction.Deals) _title += "\n" + GameText.Get("shop.deals");
                foreach (byte id in wait.AvailableStock(_session.Current.Exploration!.Party.ItemCustody))
                {
                    var item = wait.Definition.Items[id];
                    AddText(DisplayNames.Item(id, item.Name), new SelectShopItem(wait.Token, id), GameText.Get("workspace.price", item.Price));
                }
                if (_options.Count == 0)
                {
                    _title += "\n" + GameText.Get("shop.deals.empty");
                    _workspaceSubtitle = GameText.Get("shop.deals.empty");
                }
                break;
            case ShopPhase.Member:
                string prompt = GameText.Get(wait.Action switch
                {
                    ShopAction.Sell => "shop.seller",
                    ShopAction.Repair => "shop.repair-owner",
                    _ => "shop.recipient",
                });
                _title += "\n" + prompt;
                _workspaceTitle = prompt;
                if (wait.Item is { } itemId)
                {
                    string selectedStock = GameText.Get("shop.stock", DisplayNames.Item(itemId, wait.Definition.Items[itemId].Name), wait.Definition.Items[itemId].Price);
                    _title += "\n" + selectedStock;
                    _workspaceSubtitle = selectedStock;
                }
                foreach (var member in _session.QueryPartyDetails()!.Members)
                    AddText(PartyStatusView.MemberName(member, _session), new SelectShopMember(wait.Token, member.Carried.Actor));
                break;
            case ShopPhase.Slot:
                var owner = _session.QueryPartyDetails()!.Members.Single(row => row.Carried.Actor == wait.Member);
                _workspaceTitle = $"{actionTitle} · {PartyStatusView.MemberName(owner, _session)}";
                var loadout = owner.Carried.SourceLoadout ?? owner.Carried.Progress?.SourceLoadout ?? owner.Deployment!.Definition.SourceLoadout!;
                for (int slot = 0; slot < loadout.Items.Count; slot++)
                {
                    ushort word = loadout.Items[slot]; byte id = (byte)(word & 127);
                    if (id == 127) { AddText($"{slot + 1}. " + GameText.Get("party.empty"), null); continue; }
                    string name = wait.Definition.Items.TryGetValue(id, out var item) ? DisplayNames.Item(id, item.Name) : GameText.Get("shop.unknown", id);
                    if ((word & 256) != 0) name += " · " + GameText.Get("party.broken");
                    AddText(GameText.Get("shop.slot", slot + 1, name, (word & 128) != 0 ? GameText.Get("shop.equipped") : ""),
                        new SelectShopSlot(wait.Token, slot, word));
                }
                break;
            case ShopPhase.Confirm:
                var offer = wait.Offer!;
                var selected = _session.QueryPartyDetails()!.Members.Single(row => row.Carried.Actor == offer.Member);
                bool selling = offer.Action == ShopAction.Sell;
                bool repairing = offer.Action == ShopAction.Repair;
                string confirmLine = GameText.Get(selling ? "shop.confirm-sell" : repairing ? "shop.confirm-repair" : "shop.confirm-buy",
                    DisplayNames.Item(offer.Item, wait.Definition.Items[offer.Item].Name), PartyStatusView.MemberName(selected, _session), offer.Price);
                uint balance = _session.Current.Exploration!.Party.Gold ?? 0;
                long after = selling ? Math.Min(9_999_999L, (long)balance + offer.Price) : (long)balance - offer.Price;
                bool full = selected.Inventory.All(slot => slot.Empty == false);
                string? refusal = selling ? null : !repairing && full ? "full" : balance < offer.Price ? "insufficientgold" :
                    repairing && (offer.Word.GetValueOrDefault() & 128) != 0 && wait.Definition.Items[offer.Item].Cursed ? "equippedcurse" : null;
                string balanceLine = GameText.Get("workspace.gold", balance.ToString()) + " → " + (refusal is null ? after : balance);
                _title += "\n" + confirmLine + "\n" + balanceLine;
                _workspaceSubtitle = confirmLine + "\n" + balanceLine;
                if (refusal is not null)
                {
                    string refusalLine = GameText.Get("shop.result." + refusal);
                    _title += "\n" + refusalLine;
                    _workspaceWarning = refusalLine;
                }
                Add("shop.confirm", new AnswerShop(wait.Token, offer, true)); Add("shop.back", new AnswerShop(wait.Token, offer, false)); break;
            case ShopPhase.Result:
                string resultLine = GameText.Get(wait.Action == ShopAction.Sell && wait.Result == ShopResult.EquippedCurse
                    ? "depot.cursed" : "shop.result." + wait.Result!.Value.ToString().ToLowerInvariant());
                _title += "\n" + resultLine;
                _workspaceSubtitle = resultLine;
                Add("shop.continue", new ContinueShop(wait.Token)); break;
        }
        foreach (var option in _options)
            _identities.Add(option.Command switch
            {
                SelectShopItem item => IdentityIcons.Item(item.Item),
                SelectShopSlot slot => IdentityIcons.Item(slot.Word),
                _ => null,
            });
    }

    protected override void Dispose(bool disposing) { if (disposing) _icons.Dispose(); base.Dispose(disposing); }
    internal void Suspend() { _release = true; _interaction.Suspend(); _services.Suspend(); }
    private void Choose(ShopCommand? command)
    {
        if (_assetError is not null && command is not (BackShop or ContinueShop)) { _release = true; _interaction.Suspend(); return; }
        if (command is null)
        {
            Suspend();
            _error = GameText.Get(_wait!.Phase == ShopPhase.Slot ? "battle.recovery.empty" : "shop.unavailable");
            Present(_session, _input, _submit);
            return;
        }
        _focuses[_wait!.Phase] = _index; _release = true; _interaction.Suspend();
        var result = _submit(command, _revision);
        if (result.Failure is not null) _error = GameText.Get("shop.failed");
        Present(_session, _input, _submit);
    }
    internal void Handle(GameAction action)
    {
        _interaction.ResetForAction(); if (_release || _wait is null) return;
        if (action == GameAction.Cancel) Choose(_wait.Phase == ShopPhase.Result ? new ContinueShop(_wait.Token) : new BackShop(_wait.Token));
        else if (action is GameAction.Left or GameAction.Right) { int step = action == GameAction.Left ? -112 : 112; if (IsMenu) _services.Wheel(step); else _page.Read(step); if (_pack.Visible && !(_page.Visible && _page.DescriptionCanScroll)) _pack.Wheel(step); return; }
        else if (_options.Count == 0) return;
        else if (action is GameAction.Up or GameAction.Down) { _index = MenuInteraction.StepIndex(_index, _options.Count, action == GameAction.Up ? -1 : 1); _error = null; }
        else if (action == GameAction.Confirm && !_page.RevealIfClipped()) Choose(_options[_index].Command);
        Present(_session, _input, _submit);
    }
    internal void HandlePointer(InputEvent input)
    {
        if (_wait is null || input is not InputEventMouse mouse) return;
        int hit = IsMenu ? _services.Hit(mouse.Position) : _page.Hit(mouse.Position);
        _interaction.HandleListPointer(
            input,
            hit,
            hit < 0 ? default : IsMenu ? _services.RowRect(hit) : _page.RowRect(hit),
            GetGlobalRect(),
            _wait.Token,
            _release,
            onHover: index => { if (index != _index || _error is not null) { _index = index; _error = null; Present(_session, _input, _submit); } },
            onActivate: index => { _index = index; Choose(_options[_index].Command); },
            onBack: () => Choose(_wait.Phase == ShopPhase.Result ? new ContinueShop(_wait.Token) : new BackShop(_wait.Token)),
            onWheel: (pos, step) =>
            {
                if (_pack.Visible && _pack.GetGlobalRect().HasPoint(pos)) _pack.Wheel(step);
                else if (IsMenu) _services.Wheel(step);
                else _page.Wheel(pos, step);
            });
    }
    internal object Observe() => new { visible = IsVisibleInTree(), wait = _wait, index = _index, revision = _revision,
        title = _title, error = _assetError ?? _error, services = _services.Observe(), page = _page.Observe(), pack = _pack.Observe(), requiresRelease = _release };
}
