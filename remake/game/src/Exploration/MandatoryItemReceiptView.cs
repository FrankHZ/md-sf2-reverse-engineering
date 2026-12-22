using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Reuse the native member/pack page. Only focus and release gestures live here;
// selected member, item, confirmation, custody and receipt are the session's wait.
internal sealed partial class MandatoryItemReceiptView : Control
{
    private readonly MemberPageView _page = new() { Name = "MandatoryMemberPage" };
    private readonly IdentityIcons _icons = new();
    private GameSession _session = null!;
    private GameInput _input = null!;
    private Func<SessionCommand, long, SessionResult> _submit = null!;
    private MandatoryItemWait? _wait;
    private bool _emptyPack, _emptySlot;
    private bool CanGoBack => _wait?.Phase is MandatoryItemPhase.Slot or MandatoryItemPhase.Confirm;
    private long _revision;
    private object? _source;
    private (int Slot, string Key)? _error;
    private string? Error => _error is { } error ? GameText.Get(error.Key) : null;
    internal string? AssetError { get; private set; }
    internal MemberPageView? NativeMembers => IsVisibleInTree() ? _page : null;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_page);
        _page.Primary = Select;
        _page.Back = Back;
        _page.RequestAction = Handle;
        _page.Refresh = () => Present(_session, _input, _submit);
        Hide();
    }

    public override void _ExitTree() => _icons.Dispose();

    internal void Present(GameSession session, GameInput input, Func<SessionCommand, long, SessionResult> submit)
    {
        _session = session; _input = input; _submit = submit;
        if (session.Current.Story.Wait is not MandatoryItemWait wait)
        {
            Hide(); _wait = null; Suspend(); return;
        }
        if (!ReferenceEquals(_source, session.Definition))
        {
            _source = session.Definition;
            var visuals = session.Definition.Exploration?.Visuals;
            try { _icons.Configure(visuals?.IdentityIcons, visuals?.HdIdentityIcons); AssetError = null; }
            catch (InvalidOperationException error) { AssetError = error.Message; }
            _page.Details.ConfigureIcons(_icons, session.Definition);
        }
        _icons.Preferences = input.Settings;
        if (_wait?.Token != wait.Token)
        {
            _error = null;
            switch (wait.Phase)
            {
                case MandatoryItemPhase.Member: _page.Reset(); break;
                case MandatoryItemPhase.Slot: _page.Reset(2, MemberPageMode.PickItem); break;
                case MandatoryItemPhase.Confirm: _page.Reset(2, MemberPageMode.Review, wait.Slot!.Value); break;
                case MandatoryItemPhase.Result: _page.Reset(mode: MemberPageMode.Review); break;
            }
        }
        else if (_revision != session.Current.Revision) _page.Suspend();
        _revision = session.Current.Revision;
        _wait = wait;
        Show();
        var members = session.QueryPartyDetails()!.Members
            .Where(member => wait.Phase == MandatoryItemPhase.Member || member.Carried.Actor == wait.Member)
            .OrderBy(member => member.Deployment?.Initialization?.AllyPartyMember ?? int.MaxValue).ToArray();
        string title = wait.Phase switch
        {
            MandatoryItemPhase.Member => GameText.Get("prepare.drop") + "\n" + GameText.Get("caravan.items.choose-pack"),
            MandatoryItemPhase.Slot => GameText.Get("prepare.drop-item"),
            MandatoryItemPhase.Confirm => GameText.Get("mandatory.confirm-discard", wait.Slot!.Value + 1,
                ItemName((byte)(wait.Word!.Value & 127))),
            _ when wait.Received => GameText.Get("battle.scene.received", PartyStatusView.MemberName(members.Single(), session), ItemName(wait.Item)),
            _ => GameText.Get("battle.scene.dropped", PartyStatusView.MemberName(members.Single(), session), ItemName((byte)(wait.Word!.Value & 127)))
                + GameText.Get("battle.discard-rare"),
        };
        var entries = members.Select(member => new MemberRosterEntry(member.Carried.Actor,
            PartyStatusView.MemberName(member, session), member.Carried.Hp == 0 ? GameText.Get("party.defeated") : "",
            member.Deployment is not null && member.Carried.Initialized != false, null)).ToArray();
        _page.PresentRoster(entries, title, input);
        var selected = members.FirstOrDefault(member => member.Carried.Actor == _page.Actor);
        _page.Details.Present(selected, selected is null ? GameText.Get("party.unavailable") : PartyStatusView.MemberName(selected, session), session);
        string unavailable = GameText.Get("party.value-unavailable");
        _page.PresentRecords(selected?.Carried.Kills?.ToString() ?? unavailable,
            selected?.Carried.Defeats?.ToString() ?? unavailable, session.Current.Exploration!.Party.Gold?.ToString() ?? unavailable);
        _emptyPack = wait.Phase == MandatoryItemPhase.Slot && selected?.Inventory.All(slot => slot.Empty == true) == true;
        _emptySlot = wait.Phase == MandatoryItemPhase.Slot && selected?.Inventory[_page.Details.ItemSlot].Empty == true;
        if (_error is { } rejection && rejection.Slot != _page.Details.ItemSlot) _error = null;
        PresentFooter(wait, input);
    }

    internal void RefreshInputHints()
    {
        if (IsVisibleInTree() && _wait is { } wait && _input is not null) PresentFooter(wait, _input);
    }

    private void PresentFooter(MandatoryItemWait wait, GameInput input)
    {
        string? primary = wait.Phase switch
        {
            MandatoryItemPhase.Member => GameText.Get("mandatory.choose-pack"),
            MandatoryItemPhase.Slot => _emptySlot ? null : GameText.Get("mandatory.choose-item"),
            MandatoryItemPhase.Confirm => GameText.Get("actionbar.discard-confirm"),
            _ => GameText.Get("actionbar.continue"),
        };
        string back = CanGoBack ? GameText.Get("actionbar.back") : "";
        string? notice = _emptyPack ? GameText.Get("caravan.items.result.empty-pack") : Error;
        _page.PresentFooter(null, input, back, primary, notice);
    }

    private string ItemName(byte item) => DisplayNames.Item(item, CaravanDepotQuery.Name(_session.Definition, item));

    private void Select()
    {
        if (_wait is not { } wait) return;
        SessionCommand? command = wait.Phase switch
        {
            MandatoryItemPhase.Member when _page.Actor is { } actor => new SelectMandatoryItemMember(wait.Token, actor),
            MandatoryItemPhase.Confirm => new AnswerMandatoryItem(wait.Token, true),
            MandatoryItemPhase.Result => new Acknowledge(wait.Token),
            _ => null,
        };
        if (wait.Phase == MandatoryItemPhase.Slot)
        {
            var choices = MandatoryItemQuery.Query(_session.Definition, _session.Current, wait.Member!.Value);
            var item = choices.Items.FirstOrDefault(row => row.Slot == _page.Details.ItemSlot);
            if (item is not null) command = new SelectMandatoryItemSlot(wait.Token, item.Slot, item.Word);
        }
        if (command is not null) Send(command);
    }

    private void Back()
    {
        if (CanGoBack && _wait is { } wait) Send(new BackMandatoryItem(wait.Token));
    }

    private void Send(SessionCommand command)
    {
        var result = _submit(command, _revision);
        if (result.Failure is { } failure)
        {
            _error = (_page.Details.ItemSlot, failure.Code switch
            {
                "discard-unsellable" => "mandatory.protected",
                "equipped-curse" => "depot.cursed",
                _ => "caravan.failed",
            });
        }
        Present(_session, _input, _submit);
    }

    internal void Handle(GameAction action)
    {
        _page.Handle(action == GameAction.Equipment ? GameAction.Cancel : action);
        Present(_session, _input, _submit);
    }
    internal void HandlePointer(InputEvent input) => _page.RoutePointer(input);
    internal void Suspend() => _page.Suspend();
    internal object Observe() => _page.Observe(IsVisibleInTree(), new { wait = _wait, revision = _revision, error = Error, AssetError });
}
