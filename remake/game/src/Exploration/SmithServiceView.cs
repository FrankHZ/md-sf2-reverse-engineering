using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// A wait can contain multiple messages. Only its final page owns a session command.
internal sealed partial class SmithServiceView : Control
{
    private readonly FieldChoicePanel _page = new();
    private readonly FieldPackPanel _pack = new();
    private readonly IdentityIcons _icons = new();
    private readonly MenuInteraction _interaction = new();
    private readonly List<(string Text, string? Icon, bool Available)> _rows = [];
    private readonly List<SmithCommand?> _commands = [];
    private readonly Dictionary<SmithPhase, int> _focus = [];
    private GameInput _input = null!;
    private GameSession _session = null!;
    private Func<CommandEnvelope, SessionResult> _submit = null!;
    private SmithWait? _wait;
    private Guid _sessionId;
    private long _revision;
    private PartyDetails _party = null!;
    private string _title = "", _language = "";
    private int _message, _index;
    private bool _release, _failed, _reveal;
    internal string? AssetError { get; private set; }
    internal bool DescriptionCanScroll => Visible && _page.Visible && _page.DescriptionCanScroll;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        AddChild(UiPrimitives.Shade(StoryTheme.ShadeGameplay));
        AddChild(_page);
        AddChild(_pack);
        _page.InvalidatePointer = _pack.InvalidatePointer = _interaction.Cancel;
        Hide();
    }

    internal void Present(GameSession session, GameInput input, Func<CommandEnvelope, SessionResult> submit)
    {
        if (session.Current.Story.Wait is not SmithWait wait) { Close(); return; }
        _input = input;
        _submit = submit;
        _icons.Preferences = input.Settings;
        if (_sessionId != session.Current.SessionId)
        {
            Close();
            _session = session;
            _sessionId = session.Current.SessionId;
            var visuals = session.Definition.Exploration!.Visuals;
            try { _icons.Configure(visuals?.IdentityIcons, visuals?.HdIdentityIcons); }
            catch (InvalidOperationException error) { AssetError = error.Message; return; }
        }
        if (_wait?.Token != wait.Token || _revision != session.Current.Revision)
        {
            _revision = session.Current.Revision;
            _wait = wait;
            _party = session.QueryPartyDetails()!;
            _message = 0;
            _failed = false;
            Build();
        }
        else if (_language != GameText.Language) Build(pageFocus: _index);
        if (AssetError is not null) return;
        Show();
        Render();
    }

    private PartyMemberDetails Member(ActorRef actor) => _party.Members.Single(m => m.Carried.Actor == actor);
    private string NameOf(ActorRef actor) => PartyStatusView.MemberName(Member(actor), _session);

    private void Build(int? pageFocus = null)
    {
        Suspend();
        _language = GameText.Language;
        var wait = _wait!;
        var offer = wait.Offer;
        var line = GameText.Smith(wait.Messages[_message], _session.Definition.Exploration!);
        if (line.Reason == "display-operands") { AssetError = line.Reason; return; }
        _title = GameText.Get("smith.title", _party.Gold?.ToString() ?? "?") + "\n" + line.Text;
        _commands.Clear();
        _rows.Clear();
        void Add(string text, SmithCommand? command, string? icon = null)
        {
            _rows.Add((text, icon, true));
            _commands.Add(command);
        }

        if (offer.Weapon is { } weapon)
        {
            string name = DisplayNames.Item(weapon, _session.Definition.PrivateDefinitions!.Items[weapon].DisplayName);
            if (offer.ItemSlot is { } slot) _title += "\n" + GameText.Get("shop.slot", slot + 1, name, "");
            else if (wait.Phase == SmithPhase.Recipient && _message == wait.Messages.Count - 1) _title += "\n" + name;
        }

        if (_message < wait.Messages.Count - 1)
            Add(GameText.Get("shop.continue"), null);
        else switch (wait.Phase)
        {
            case SmithPhase.Holder or SmithPhase.Customer or SmithPhase.Recipient:
                foreach (var actor in wait.Members)
                {
                    var member = Member(actor);
                    string text = NameOf(actor) + " · " + DisplayNames.Class(member);
                    if (member.Carried.Hp == 0) text += " · " + GameText.Get("party.defeated");
                    Add(text, new SelectSmithMember(wait.Token, offer, actor));
                }
                break;
            case SmithPhase.Material:
                var holder = Member(offer.Holder!.Value);
                for (int slot = 0; slot < wait.MaterialPack.Count; slot++)
                {
                    ushort word = wait.MaterialPack[slot];
                    var item = holder.Inventory.Single(i => i.Slot == slot);
                    if (item.Empty == true) continue;
                    string name = DisplayNames.ItemWord(word, item.Name ?? GameText.Get("party.item-unavailable"));
                    if (item.Broken) name += " · " + GameText.Get("party.broken");
                    Add(GameText.Get("shop.slot", slot + 1, name, item.Equipped ? GameText.Get("shop.equipped") : ""),
                        new SelectSmithMaterial(wait.Token, slot, word), IdentityIcons.Item(word));
                }
                break;
            case SmithPhase.Confirm or SmithPhase.Another or SmithPhase.Full or SmithPhase.Carry or SmithPhase.Equip:
                string yes = GameText.Get("story.yes");
                if (wait.Phase == SmithPhase.Confirm) yes = GameText.Get("shop.stock", yes, offer.Price);
                Add(yes, new AnswerSmith(wait.Token, offer, true));
                Add(GameText.Get("story.no"), new AnswerSmith(wait.Token, offer, false));
                break;
            default:
                Add(GameText.Get("shop.continue"), new ContinueSmith(wait.Token));
                break;
        }
        if (_rows.Count == 0)
        {
            _title += "\n" + GameText.Get("smith.empty");
            Add(GameText.Get("shop.back"), new BackSmith(wait.Token));
        }
        _index = Math.Min(pageFocus ?? _focus.GetValueOrDefault(wait.Phase), _rows.Count - 1);
    }

    private void Render()
    {
        var offer = _wait!.Offer;
        ActorRef? actor = _commands[_index] switch
        {
            SelectSmithMember choice => choice.Member,
            _ when offer.Phase is SmithPhase.Confirm or SmithPhase.Paid => offer.Holder,
            _ => offer.Member ?? offer.Holder,
        };
        bool isMaterialList = _wait.Phase == SmithPhase.Material && _message == _wait.Messages.Count - 1;
        bool showPack = actor.HasValue && !isMaterialList;

        string? description = null, detailHeading = null, detailIcon = null, detailBadge = null;
        if (isMaterialList && _commands[_index] is SelectSmithMaterial matCmd)
        {
            byte itemId = (byte)(matCmd.Word & 127);
            bool broken = (matCmd.Word & 256) != 0;
            var holder = Member(offer.Holder!.Value);
            description = ItemDescriptions.Read(_session, itemId, holder, broken);
            var slotItem = holder.Inventory.FirstOrDefault(i => i.Slot == matCmd.Slot);
            detailHeading = DisplayNames.ItemWord(matCmd.Word, slotItem?.Name ?? GameText.Get("party.item-unavailable"));
            detailIcon = IdentityIcons.Item(matCmd.Word);
            detailBadge = string.Join(" · ", new[]
            {
                (matCmd.Word & 128) != 0 ? GameText.Get("party.equipped") : null,
                broken ? GameText.Get("party.broken") : null,
            }.Where(s => !string.IsNullOrEmpty(s)));
        }

        string headerTitle = _title;
        string? subtitle = null;
        int newline = _title.IndexOf('\n');
        if (newline >= 0)
        {
            headerTitle = _title[..newline];
            subtitle = _title[(newline + 1)..];
        }

        var choices = _rows.Select(r => new WorkspaceChoiceItem(r.Text, r.Icon, r.Available)).ToArray();
        _page.PresentWorkspace(
            headerTitle,
            choices,
            _icons,
            _index,
            hasCompanionPack: showPack,
            subtitle: subtitle,
            errorNotice: _failed ? GameText.Get("shop.failed") : null,
            description: description,
            descriptionSubject: (_wait.Token, _message, _index),
            detailHeading: detailHeading,
            detailIcon: detailIcon,
            detailBadge: detailBadge,
            reserveIcons: isMaterialList);

        if (_reveal)
        {
            // Restoring a long roster after a short message needs the new scroll range.
            _reveal = false;
            Callable.From(_page.RevealSelection).CallDeferred();
        }
        _pack.Visible = showPack;
        if (showPack && actor is { } owner)
        {
            var layout = ServiceWorkspaceLayout.Compute(this);
            var packRect = new Rect2(layout.RightFull.Position.X, _page.ListFrameRect.Position.Y, layout.RightFull.Size.X, _page.ListFrameRect.Size.Y);
            string packTitle = NameOf(owner);
            int highlightedSlot = -1;
            if (offer.Phase == SmithPhase.Confirm)
            {
                packTitle = GameText.Get("smith.mithril-holder", packTitle);
                highlightedSlot = offer.MaterialSlot!.Value;
            }
            _pack.PresentWorkspace(Member(owner), packTitle, _icons, packRect, highlightedSlot);
        }
    }

    private void Choose(bool back)
    {
        Suspend();
        if (_commands[_index] is not { } command)
        {
            _message++;
            Build();
            if (AssetError is null) Render();
            return;
        }
        if (command is SelectSmithMember or SelectSmithMaterial) _focus[_wait!.Phase] = _index;
        if (back && command is not ContinueSmith) command = new BackSmith(_wait!.Token);
        var result = _submit(new(_sessionId, _revision, null, command));
        if (result.Failure is not null && _wait is not null) _failed = true;
    }

    internal void Handle(GameAction action)
    {
        _interaction.ResetForAction();
        if (_release || _wait is null) return;
        if (action == GameAction.Confirm && _page.RevealIfClipped()) return;
        if (action is GameAction.Confirm or GameAction.Cancel) Choose(action == GameAction.Cancel);
        else if (action is GameAction.Up or GameAction.Down)
        {
            _index = MenuInteraction.StepIndex(_index, _rows.Count, action == GameAction.Up ? -1 : 1);
            Render();
        }
        else if (action is GameAction.Left or GameAction.Right)
        {
            int step = action == GameAction.Left ? -112 : 112;
            _page.Read(step);
            if (_pack.Visible && !(_page.Visible && _page.DescriptionCanScroll)) _pack.Wheel(step);
        }
    }

    internal void HandlePointer(InputEvent input)
    {
        if (_wait is null || input is not InputEventMouse mouse) return;
        if (_release || _input.GameplayHeld) { _interaction.Suspend(); return; }
        int hit = _page.Hit(mouse.Position);
        _interaction.HandleListPointer(input, hit, hit < 0 ? default : _page.RowRect(hit),
            GetGlobalRect(), _wait.Token, false,
            onHover: index => { if (_index != index) { _index = index; Render(); } },
            onActivate: index => { _index = index; Choose(false); },
            onBack: () => Choose(true),
            onWheel: (pos, step) =>
            {
                if (_pack.Visible && _pack.GetGlobalRect().HasPoint(pos)) _pack.Wheel(step);
                else _page.Wheel(pos, step);
            });
    }

    public override void _Process(double delta)
    {
        if (_wait is null || !IsVisibleInTree() || !GetWindow().HasFocus()) return;
        _interaction.ReleaseIfNeutral();
        if (!_input.GameplayHeld && !Godot.Input.IsMouseButtonPressed(MouseButton.Left) &&
            !Godot.Input.IsMouseButtonPressed(MouseButton.Right)) _release = false;
    }

    internal void Suspend()
    {
        _release = _reveal = true;
        _interaction.Suspend();
    }
    internal void Close()
    {
        if (_wait is null) return;
        Hide();
        Suspend();
        _wait = null;
        _focus.Clear();
    }

    protected override void Dispose(bool disposing) { if (disposing) _icons.Dispose(); base.Dispose(disposing); }

    internal object Observe() => new { visible = IsVisibleInTree(), phase = _wait?.Phase.ToString(),
        message = _message, index = _index, revision = _revision, requiresRelease = _release,
        page = _page.Observe(), pack = _pack.Observe(), error = AssetError, failed = _failed };
}
