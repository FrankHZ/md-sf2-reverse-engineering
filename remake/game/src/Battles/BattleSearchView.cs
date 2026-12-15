using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.Battles;

// Battle Search owns its result wait; the host only delivers localized feedback.
internal sealed partial class BattleSearchView : BattleResultText
{
    private BattleSearchState? _state;

    internal void Present()
    {
        _state = Session.Current.BattleSearch;
        PresentResult(_state is null ? null : (_state.Token, _state.Revealed));
    }

    protected override string ResultText()
    {
        var state = _state!;
        string actor = DisplayNames.Battle(Session.Current.Story, Session.Current.Battle.GetActor(state.Actor), Session.ActiveBattleScenes);
        string item = DisplayNames.Item(state.Chest.ItemId, state.Chest.ItemName ?? "");
        return state.Kind switch
        {
            Sf2.Remake.Domain.Battles.BattleSearchKind.Item => GameText.Get("battle.search-item", actor, item),
            Sf2.Remake.Domain.Battles.BattleSearchKind.Gold => GameText.Get("battle.search-gold", actor, state.Chest.Gold!.Value),
            Sf2.Remake.Domain.Battles.BattleSearchKind.Trap => GameText.Get("battle.search-trap", actor,
                DisplayNames.Battle(Session.Current.Story, Session.Current.Battle.GetActor(state.Attacker!.Value), Session.ActiveBattleScenes)),
            Sf2.Remake.Domain.Battles.BattleSearchKind.Full => GameText.Get("battle.search-full", actor, item),
            Sf2.Remake.Domain.Battles.BattleSearchKind.Occupied => GameText.Get("battle.search-occupied",
                DisplayNames.Battle(Session.Current.Story, Session.Current.Battle.GetActor(state.Occupant!.Value), Session.ActiveBattleScenes)),
            _ => GameText.Get("battle.search-empty", actor),
        };
    }

    internal override object Observe() => new { active = _state is not null, token = _state?.Token.Value,
        kind = _state?.Kind.ToString(), flag = _state?.Chest.Flag, endsTurn = _state?.EndsTurn, revealed = _state?.Revealed,
        text = Panel.Body.Text, visible = IsVisibleInTree(), visibleCharacters = Panel.Body.VisibleCharacters,
        panel = Panel.Observe() };
}
