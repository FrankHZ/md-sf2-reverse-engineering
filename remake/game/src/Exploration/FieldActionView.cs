using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Provisional menu state only. The captured revision owns the eventual single command.
internal sealed partial class FieldActionView : Control
{
    private readonly FieldChoicePanel _page = new();
    private readonly FieldPackPanel _pack = new();
    private readonly ColorRect _shade = new() { Color = new(0, 0, 0, 0.35f), MouseFilter = MouseFilterEnum.Ignore };
    private IdentityIcons _iconOwner = null!;
    private readonly FieldServiceMenu _operations = new("item-menu", ("Use", "prepare.use"),
        ("Give", "prepare.give"), ("Equip", "prepare.equip"), ("Drop", "prepare.drop")) { Name = "ItemOperations", UseMenuArea = true };
    private readonly FieldServiceMenu _prepare = new(("item-menu", "Equip", "prepare.equip"),
        ("item-menu", "Give", "prepare.give"), ("item-menu", "Use", "prepare.use"),
        ("field-menu", "Magic", "prepare.magic"), ("item-menu", "Drop", "prepare.drop")) { Name = "PrepareCommands", UseMenuArea = true };
    private FieldInventoryChoice?[] _slotItems = [];
    private ActorRef[] _targets = [];
    private ActorRef? _packActor;
    private string? _givingItem;
    private object? _itemIconSource, _prepareIconSource;
    private readonly List<(Func<string> Label, Action Choose, bool Available)> _options = [];
    private readonly MenuPointer _pointer = new();
    private GameSession _session = null!;
    private GameInput _input = null!;
    private Func<FieldCommand, long, SessionResult> _submit = null!;
    private ActorRef _member;
    private FieldActionChoices _choices = null!;
    private string _stage = "actions", _name = "";
    private Func<string> _titleText = () => "";
    private int _index;
    private long _generation;
    private readonly Stack<Action> _parents = [];
    private Action? _restore;
    private bool _requiresRelease;
    internal bool Open => Visible;
    private FieldServiceMenu? CommandMenu => _stage switch
    {
        "actions" => _prepare,
        "item-actions" => _operations,
        _ => null,
    };

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.Create(); MouseFilter = MouseFilterEnum.Stop;
        _shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); AddChild(_shade); AddChild(_page); AddChild(_pack);
        AddChild(_operations); AddChild(_prepare);
        _pack.InvalidatePointer = _page.InvalidatePointer = _operations.InvalidatePointer = _prepare.InvalidatePointer = _pointer.Cancel;
        Hide();
    }

    private string _entry = "actions";
    internal void Begin(GameSession session, GameInput input, ActorRef member, string name, Func<FieldCommand, long, SessionResult> submit, IdentityIcons icons, string entry = "actions")
    {
        _entry = entry;
        _session = session; _input = input; _member = member; _name = name; _submit = submit; _iconOwner = icons;
        _parents.Clear(); _restore = null; _packActor = null; Show();
        _assetFailure = _entry switch
        {
            "actions" => ConfigureCommands(session, _prepare, ref _prepareIconSource),
            "item" => ConfigureCommands(session, _operations, ref _itemIconSource),
            _ => null,
        };
        if (_assetFailure is { } failure)
        {
            Menu("result", () => GameText.Get("prepare.failure", Recovery("field-preparation-unsupported"),
                failure.Code, failure.Field, failure.Message), [(() => GameText.Get("prepare.back"), Hide, true)]);
            return;
        }
        Actions();
    }
    private SessionFailure? ConfigureCommands(GameSession session, FieldServiceMenu menu, ref object? source)
    {
        if (ReferenceEquals(source, session.Definition)) return null;
        source = null;
        var visuals = session.Definition.Exploration?.Visuals;
        string field = "presentation.itemMenu";
        try
        {
            menu.Configure("item-menu", visuals?.ItemMenu, visuals?.HdItemMenu);
            if (menu == _prepare)
            {
                field = "presentation.fieldMenu";
                menu.Configure("field-menu", visuals?.FieldMenu, visuals?.HdFieldMenu);
            }
        }
        catch (InvalidOperationException error)
        {
            return new(SessionFailureKind.AdapterError, error.Message, field, "Command icon decoding failed.");
        }
        source = session.Definition;
        return null;
    }
    private SessionFailure? _assetFailure;

    private void Menu(string stage, Func<string> title, IEnumerable<(Func<string> Label, Action Choose, bool Available)> options)
    {
        if (_restore is { } restore && stage is not ("actions" or "item-actions"))
        {
            int index = _index;
            _parents.Push(() => { restore(); _index = index; Present(); });
        }
        if (stage is "actions" or "item-actions") _parents.Clear();
        var saved = options.ToArray();
        _restore = () => { _restore = null; Menu(stage, title, saved); };
        if (stage is not ("confirm" or "exchange")) _packActor = null;
        if (stage is "actions" or "item-actions" or "give-item" or "use-item" or "drop-item" or "equipment" or "magic") _givingItem = null;
        _stage = stage; _titleText = title; _index = 0; _generation++; Suspend();
        _options.Clear(); _options.AddRange(saved);
        if (_options.Count == 0) _options.Add((() => GameText.Get("prepare.empty"), Back, true));
        Present();
    }

    private void Back()
    {
        if (_parents.TryPop(out var parent)) parent(); else Hide();
    }

    private void Actions()
    {
        _parents.Clear(); _restore = null;
        _choices = _session.QueryFieldActions(_member);
        if (_choices.Error is { } error) { Message(() => GameText.Get("prepare.unavailable", Recovery(error), error)); return; }
        if (_entry == "magic") { Magic(); return; }
        if (_entry == "item")
        {
            Menu("item-actions", () => GameText.Get("prepare.title", _name), [
                (() => GameText.Get("prepare.use"), Use, true), (() => GameText.Get("prepare.give"), Give, true),
                (() => GameText.Get("prepare.equip"), Equip, true), (() => GameText.Get("prepare.drop"), Drop, true)]);
            return;
        }
        Menu("actions", () => GameText.Get("prepare.title", _name), [
            (() => GameText.Get("prepare.equip"), Equip, true), (() => GameText.Get("prepare.give"), Give, true),
            (() => GameText.Get("prepare.use"), Use, true), (() => GameText.Get("prepare.magic"), Magic, true),
            (() => GameText.Get("prepare.drop"), Drop, true)]);
    }

    private void Equip()
    {
        _slotItems = Enumerable.Range(0, 4).Select(slot => _choices.Items.FirstOrDefault(item => item.Slot == slot)).ToArray();
        var options = Enumerable.Range(0, 4).Select(slot =>
        {
            var item = _slotItems[slot]; var choice = _choices.Equipment.FirstOrDefault(row => row.Slot == slot);
            return ((Func<string>)(() => $"{slot + 1}. " + (item is null ? GameText.Get("party.empty") : choice is null ?
                DisplayNames.ItemWord(item.Word, item.Name) + " · " + GameText.Get("field-menu.unavailable") :
                DisplayNames.EquipmentRow(choice))),
                (Action)(() => { if (choice is null) Message(() => GameText.Get("field-menu.unavailable")); else ConfirmChoice(choice); }),
                choice is not null);
        }).ToList();
        foreach (var choice in _choices.Equipment.Where(row => row.Slot >= BattleEquipment.UnarmedChoice))
            options.Add((() => DisplayNames.EquipmentRow(choice), () => ConfirmChoice(choice), true));
        Menu("equipment", () => GameText.Get("prepare.equipment", _name), options);

        void ConfirmChoice(BattleEquipmentChoice choice) =>
            Confirm(new FieldEquip(_member, choice.Slot, choice.ExpectedWord, choice.SourceSlot), () =>
                choice.Category == BattleEquipmentCategory.Ring
                    ? GameText.Get("prepare.confirm-ring", DisplayNames.Equipment(choice), DisplayNames.RingStats(choice))
                    : GameText.Get("prepare.confirm-equip", DisplayNames.Equipment(choice), choice.Attack));
    }
    private void Items(string stage, Func<string> title, Func<FieldInventoryChoice, string> label, Action<FieldInventoryChoice> choose, Func<FieldInventoryChoice, bool>? available = null)
    {
        _slotItems = Enumerable.Range(0, 4).Select(slot => _choices.Items.FirstOrDefault(item => item.Slot == slot)).ToArray();
        Menu(stage, title, _slotItems.Select((item, slot) => ((Func<string>)(() => $"{slot + 1}. " + (item is null ? GameText.Get("party.empty") : label(item))),
            (Action)(() => { if (item is null) Message(() => GameText.Get("party.empty")); else choose(item); }), item is not null && (available?.Invoke(item) ?? true))));
    }

    private IReadOnlyList<FieldInventoryChoice> _exchangeItems = [];
    private void Give() => Items("give-item", () => GameText.Get("prepare.give-item"), item => DisplayNames.ItemWord(item.Word, item.Name), item =>
    {
        _givingItem = _name + " · " + DisplayNames.ItemWord(item.Word, item.Name);
        Targets("give-target", () => GameText.Get("prepare.give-target"), true, target =>
        {
            var other = _session.QueryFieldActions(target);
            if (other.Error is { } error) { Message(() => GameText.Get("prepare.unavailable", Recovery(error), error)); return; }
            if (other.Items.Count == 4)
            {
                _exchangeItems = other.Items; _packActor = target;
                Menu("exchange", () => GameText.Get("prepare.exchange"), other.Items.Select(returned =>
                    ((Func<string>)(() => $"{returned.Slot + 1}. {DisplayNames.ItemWord(returned.Word, returned.Name)}"), (Action)(() => Confirm(
                        new FieldGive(_member, item.Slot, item.Word, target, returned.Slot, returned.Word),
                        () => GameText.Get("prepare.confirm-exchange", DisplayNames.ItemWord(item.Word, item.Name), DisplayNames.ItemWord(returned.Word, returned.Name)))), true)));
            }
            else { _packActor = target; Confirm(new FieldGive(_member, item.Slot, item.Word, target), () => GameText.Get("prepare.confirm-give", DisplayNames.ItemWord(item.Word, item.Name))); }
        });
    });

    private void Use() => Items("use-item", () => GameText.Get("prepare.use-item"), item => DisplayNames.ItemWord(item.Word, item.Name) +
        (item.Use is null ? " · " + GameText.Get("party.value-unavailable") : ""), item =>
        {
            if (item.Use is null) { Message(() => GameText.Get("prepare.use-unsupported")); return; }
            if (item.Use == FieldRecoveryEffect.NoEffect)
                Confirm(new FieldUseItem(_member, item.Slot, item.Word), () => GameText.Get("prepare.confirm-no-effect-item", DisplayNames.ItemWord(item.Word, item.Name)));
            else if (item.Use == FieldRecoveryEffect.MapEvent)
                Confirm(new FieldUseItem(_member, item.Slot, item.Word), () => GameText.Get("prepare.use") + " · " + DisplayNames.ItemWord(item.Word, item.Name));
            else Targets("use-target", () => GameText.Get("prepare.use-target"), true, target => Confirm(new FieldUseItem(_member, item.Slot, item.Word, target),
                () => GameText.Get("prepare.confirm-use", DisplayNames.ItemWord(item.Word, item.Name))));
        }, item => item.Use is not null);

    private static string SpellLabel(FieldSpellChoice spell) =>
        GameText.Get("prepare.spell-row", DisplayNames.Spell(spell.Spell, spell.Name), spell.Spell.Level);

    private void Magic() => Menu("magic", () => GameText.Get("prepare.choose-magic"), _choices.Spells.Select(spell =>
        ((Func<string>)(() => SpellLabel(spell) + $" · {spell.MpCost} MP"), (Action)(() =>
        {
            if (spell.Description?.Reason is { } reason)
                Message(() => SpellDescriptions.Refusal(reason));
            else if (spell.Effect == FieldRecoveryEffect.NoEffect)
                Confirm(new FieldCast(_member, spell.Spell), () => GameText.Get("prepare.confirm-no-effect-spell", SpellLabel(spell)));
            else if (spell.Effect == FieldRecoveryEffect.Egress)
                Confirm(new FieldCast(_member, spell.Spell), () => GameText.Get("prepare.confirm-egress", SpellLabel(spell), spell.MpCost));
            else Targets("magic-target", () => GameText.Get("prepare.magic-target") + "\n" + SpellLabel(spell), true,
                target => Confirm(new FieldCast(_member, spell.Spell, target),
                    () => GameText.Get("prepare.confirm-cast", SpellLabel(spell), spell.MpCost)));
        }), spell.Description?.Reason is null)));

    private void Drop() => Items("drop-item", () => GameText.Get("prepare.drop-item"), item => DisplayNames.ItemWord(item.Word, item.Name) +
        (!item.CanDrop ? " · " + GameText.Get("prepare.cannot-drop") : ""), item =>
        {
            if (!item.CanDrop) { Message(() => GameText.Get("prepare.drop-refused")); return; }
            Confirm(new FieldDrop(_member, item.Slot, item.Word), () => GameText.Get("prepare.confirm-drop", DisplayNames.ItemWord(item.Word, item.Name)));
        }, item => item.CanDrop);

    private void Targets(string stage, Func<string> title, bool self, Action<ActorRef> select)
    {
        var members = _session.QueryPartyDetails()!.Members.Where(member => self || member.Carried.Actor != _member).ToArray();
        _targets = members.Select(member => member.Carried.Actor).ToArray();
        Menu(stage, title, members.Select(member => ((Func<string>)(() => PartyStatusView.MemberName(member, _session)), (Action)(() => { _packActor = member.Carried.Actor; select(member.Carried.Actor); }), true)));
    }

    private void Confirm(FieldCommand command, Func<string> title) => Menu("confirm", title,
        [(() => GameText.Get("prepare.confirm"), () =>
        {
            var result = _submit(command, _choices.Revision);
            if (result.Failure is null && !result.Snapshot.CanWaitAtInput) { Hide(); return; }
            var growth = result.Observations.Select(row => row.FieldGrowth).FirstOrDefault(growth => growth is not null);
            Message(result.Failure is { } failure ? () => GameText.Get("prepare.failure", Recovery(failure.Code), failure.Code, failure.Field, failure.Message) :
                growth is not null ? () => GrowthMessage(growth) :
                command is FieldCast { Spell.Value: "detox", Target: not null } cast ? () => CureMessage(cast, result.Observations.Single().FieldCuredStatus) :
                result.Observations.Any(row => row.Kind == "field-no-effect") ? () => GameText.Get("prepare.no-effect") : () => GameText.Get("prepare.done"), result.Failure is null);
        }, true), (() => GameText.Get("prepare.cancel"), Back, true)]);

    private string CureMessage(FieldCast cast, ushort cleared)
    {
        var members = _session.QueryPartyDetails()!.Members;
        string Name(ActorRef actor) => PartyStatusView.MemberName(members.Single(member => member.Carried.Actor == actor), _session);
        string target = Name(cast.Target!.Value);
        List<string> lines = [GameText.Get("battle.heal.action", Name(cast.Member), DisplayNames.Spell(cast.Spell), cast.Spell.Level)];
        if ((cleared & 4) != 0) lines.Add(GameText.Get("battle.scene.curse-cleared", target));
        if ((cleared & 1) != 0) lines.Add(GameText.Get("battle.scene.stun-cleared", target));
        if ((cleared & 2) != 0) lines.Add(GameText.Get("battle.scene.poison-cured", target));
        if (cleared == 0) lines.Add(GameText.Get("prepare.no-effect"));
        return string.Join("\n", lines);
    }

    internal static string GrowthMessage(FieldGrowthResult result)
    {
        if (result.NoEffect) return GameText.Get("prepare.growth.no-effect");
        List<string> lines = [];
        if (result.Level is { } level) lines.Add(GameText.Get("prepare.growth.level", level));
        foreach (var gain in result.Gains)
            lines.Add(GameText.Get("prepare.growth." + gain.Stat.ToString().ToLowerInvariant(), gain.Amount));
        if (result.Learned is { } spell)
            lines.Add(GameText.Get(spell.Level == 1 ? "prepare.growth.learned" : "prepare.growth.upgraded",
                DisplayNames.Spell(spell, level: true)));
        return string.Join("\n", lines);
    }

    private static string Recovery(string code) => GameText.Get(code switch
    {
        "discard-custody-unavailable" => "prepare.recovery.custody",
        "field-preparation-unavailable" => "prepare.recovery.settle",
        "field-member-unavailable" => "prepare.recovery.member",
        "field-preparation-unsupported" or "field-loadout-unavailable" or "field-item-unsupported" or
        "field-equipped-item-unsupported" or "equipment-unavailable" or "field-item-effect-unsupported" or
        "field-spell-unsupported" or "field-egress-context" or "egress-map" => "prepare.recovery.unsupported",
        "field-give-exchange-required" => "prepare.recovery.exchange",
        "equipped-curse" => "depot.cursed",
        "discard-unsellable" => "prepare.drop-refused",
        _ => "prepare.recovery.retry",
    });

    private void Message(Func<string> message, bool committed = false)
    {
        Menu("result", message, [(() => GameText.Get("prepare.back"), committed ? Actions : Back, true)]);
        if (committed) { _parents.Clear(); _restore = null; }
    }
    internal void Present()
    {
        if (!Open) return;
        _pointer.ReleaseIfNeutral(); if (!_input.GameplayHeld) _requiresRelease = false;
        var commands = CommandMenu;
        _operations.Visible = commands == _operations;
        _prepare.Visible = commands == _prepare;
        _page.Visible = commands is null;
        string hint = GameText.Get("prepare.hint", _input.CompactHint(GameAction.Up), _input.CompactHint(GameAction.Down), _input.CompactHint(GameAction.Confirm), _input.CompactHint(GameAction.Cancel));
        string fallback = GameText.Fallback("prepare.", true); if (fallback.Length > 0) hint += "\n" + fallback;
        var party = _session.QueryPartyDetails();
        if (commands is not null) commands.Present(_input, _index, _titleText(), "", hint);
        else
        {
            string? Icon(int i) => _stage switch
            {
                "magic" when i < _choices.Spells.Count => IdentityIcons.Spell(_session.Definition, _choices.Spells[i].Spell),
                "use-item" or "give-item" or "drop-item" or "equipment" when i < _slotItems.Length => _slotItems[i] is { } item ? IdentityIcons.Item(item.Word) : null,
                "exchange" when i < _exchangeItems.Count => IdentityIcons.Item(_exchangeItems[i].Word),
                "equipment" => _choices.Equipment.Where(option => option.Slot >= BattleEquipment.UnarmedChoice)
                    .ElementAt(i - _slotItems.Length).ExpectedWord is { } word ? IdentityIcons.Item(word) : IdentityIcons.Unarmed,
                _ => null,
            };
            string title = _titleText() + (_givingItem is not null && _stage is "give-target" or "exchange" or "confirm" ? "\n" + _givingItem : "");
            ActorRef owner = _stage == "exchange" && _packActor is { } receiver ? receiver : _member;
            ushort? word = _stage switch
            {
                "use-item" or "give-item" or "drop-item" or "equipment" => _slotItems.ElementAtOrDefault(_index)?.Word,
                "exchange" => _exchangeItems.ElementAtOrDefault(_index)?.Word,
                _ => null,
            };
            bool inspectItem = _stage is "use-item" or "give-item" or "drop-item" or "equipment" or "exchange";
            string? description = inspectItem ? ItemDescriptions.Read(_session, word is null ? null : (byte)(word & 127),
                party?.Members.FirstOrDefault(row => row.Carried.Actor == owner), broken: (word.GetValueOrDefault() & 256) != 0) : null;
            if (_stage == "magic" && _choices.Spells.ElementAtOrDefault(_index)?.Description is { } spell)
                description = SpellDescriptions.Read(spell);
            _page.Present(title, hint,
                _options.Select((option, i) => (option.Label(), Icon(i), option.Available)).ToArray(), _iconOwner, _index,
                description: description, descriptionSubject: (_generation, _index, owner), input: _input);
        }
        ActorRef actor = _stage.EndsWith("-target", StringComparison.Ordinal) && _index < _targets.Length ? _targets[_index] :
            _stage is "exchange" or "confirm" && _packActor is { } recipient ? recipient : _member;
        var member = party?.Members.FirstOrDefault(row => row.Carried.Actor == actor);
        _pack.Visible = member is not null && _stage != "result";
        if (_pack.Visible) _pack.Present(member!, PartyStatusView.MemberName(member!, _session), _iconOwner, commands?.Position ?? _page.Position);
    }
    internal void Suspend() { _requiresRelease = true; _pointer.Suspend(); _operations.Suspend(); _prepare.Suspend(); }
    internal void Handle(GameAction action)
    {
        _pointer.Cancel(); _pointer.ResetHover(); if (_requiresRelease) return;
        if (action is GameAction.Cancel or GameAction.Equipment) { Back(); return; }
        if (action is GameAction.Left or GameAction.Right)
        {
            int step = action == GameAction.Left ? -112 : 112;
            if (CommandMenu is { } commands) commands.Wheel(step);
            else _page.Read(step);
            return;
        }
        if (action is GameAction.Up or GameAction.Down) _index = (_index + (action == GameAction.Up ? -1 : 1) + _options.Count) % _options.Count;
        else if (action == GameAction.Confirm) _options[_index].Choose();
        Present();
    }
    internal void HandlePointer(InputEvent input)
    {
        if (!GetWindow().HasFocus() || !CanProcess()) { Suspend(); return; }
        if (input is not InputEventMouse mouse) return;
        var commands = CommandMenu;
        int hit = commands?.Hit(mouse.Position) ?? _page.Hit(mouse.Position);
        if (input is InputEventMouseMotion motion)
        { if (_pointer.Moved(motion) && hit >= 0 && !_requiresRelease) { _index = hit; Present(); } return; }
        if (input is not InputEventMouseButton button) return;
        if (button.Pressed && button.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            _pointer.Cancel();
            int step = button.ButtonIndex == MouseButton.WheelUp ? -112 : 112;
            if (_pack.Visible && _pack.GetGlobalRect().HasPoint(mouse.Position)) _pack.Wheel(step);
            else if (commands is null) _page.Wheel(mouse.Position, step);
            else if (commands.GetGlobalRect().HasPoint(mouse.Position)) commands.Wheel(step);
            return;
        }
        bool back = button.ButtonIndex == MouseButton.Right;
        string? clicked = _pointer.Read(button, back ? "back" : hit < 0 ? null : hit.ToString(),
            back ? GetGlobalRect() : hit < 0 ? default : commands?.RowRect(hit) ?? _page.RowRect(hit), _generation);
        if (!_requiresRelease && clicked is not null)
        { if (clicked == "back") Back(); else { _index = int.Parse(clicked); _options[_index].Choose(); } }
        Present();
    }
    internal object Observe() => new { visible = IsVisibleInTree(), stage = _stage, index = _index, title = _titleText(),
        revision = _choices?.Revision, requiresRelease = _requiresRelease, failure = _assetFailure,
        commands = _prepare.Observe(), operations = _operations.Observe(), page = _page.Observe(), pack = _pack.Observe() };
}
