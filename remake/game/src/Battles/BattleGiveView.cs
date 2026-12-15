using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.Battles;

// Authored result text; source Give has no battle scene or result-message timing claim.
internal sealed partial class BattleGiveView : BattleResultText
{
    internal void Present()
    {
        var state = Session.Current.BattleGive;
        PresentResult(state is null ? null : (state.Token, state.Revealed));
    }

    protected override string ResultText()
    {
        var state = Session.Current.BattleGive!;
        string Name(Sf2.Remake.Domain.Battles.ActorRef id) => DisplayNames.Battle(Session.Current.Story,
            Session.Current.Battle.GetActor(id), Session.ActiveBattleScenes);
        return state.Returned is null
            ? GameText.Get("battle.give-result", Name(state.Giver), DisplayNames.Item(state.GivenItemId, state.Item), Name(state.Recipient))
            : GameText.Get("battle.exchange-result", Name(state.Giver), DisplayNames.Item(state.GivenItemId, state.Item), Name(state.Recipient), DisplayNames.Item(state.ReturnedItemId, state.Returned));
    }

    internal static bool Selecting(BattleSelectionStage? stage) => stage is BattleSelectionStage.GiveItemChoice or
        BattleSelectionStage.GiveTargetChoice or BattleSelectionStage.GiveExchangeChoice or BattleSelectionStage.GiveCommitReady;

    internal static SessionCommand? Select(GameSession session, GameAction action)
    {
        if (action == GameAction.Confirm) return new Confirm();
        if (action == GameAction.Cancel) return new Cancel();
        if (action is not (GameAction.Up or GameAction.Down or GameAction.Left or GameAction.Right or GameAction.Target or GameAction.Give)) return null;
        var selection = session.Current.Selection!;
        var choices = session.QueryBattleChoices().Give;
        int step = action is GameAction.Up or GameAction.Left ? -1 : 1;
        if (selection.Stage == BattleSelectionStage.GiveTargetChoice)
        {
            if (choices.Targets.Count == 0) return null;
            int index = choices.Targets.ToList().IndexOf(selection.Target ?? default);
            return new SelectTarget(choices.Targets[(index + step + choices.Targets.Count) % choices.Targets.Count]);
        }
        bool exchange = selection.Stage == BattleSelectionStage.GiveExchangeChoice;
        if (!exchange && selection.Stage != BattleSelectionStage.GiveItemChoice) return null;
        var items = exchange ? choices.Returns : choices.Items;
        if (items.Count == 0) return null;
        int selected = items.ToList().FindIndex(item => item.Slot == (exchange ? selection.ReturnSlot : selection.ItemSlot));
        int slot = items[(selected + step + items.Count) % items.Count].Slot;
        return exchange ? new SelectGiveReturn(slot) : new SelectGiveItem(slot);
    }

    internal static string Menu(GameSession session, BattleGiveChoices choices)
    {
        string Name(Sf2.Remake.Domain.Battles.ActorRef? id) => id is { } actor
            ? DisplayNames.Battle(session.Current.Story, session.Current.Battle.GetActor(actor), session.ActiveBattleScenes) : "";
        var selection = session.Current.Selection;
        if (!Selecting(selection?.Stage)) return "";
        var givenItem = choices.Items.FirstOrDefault(item => item.Slot == selection!.ItemSlot);
        string given = givenItem is null ? GameText.Get("battle.give-item") : DisplayNames.ItemWord(givenItem.Word, givenItem.Name);
        if (selection!.Stage == BattleSelectionStage.GiveTargetChoice)
            return GameText.Get("battle.give-target", given,
                choices.Targets.ToList().IndexOf(selection.Target ?? default) + 1, choices.Targets.Count, Name(selection.Target));
        if (selection.Stage == BattleSelectionStage.GiveCommitReady)
            return selection.ReturnSlot is null ? GameText.Get("battle.give-confirm", given, Name(selection.Target)) :
                GameText.Get("battle.exchange-confirm", given, Name(selection.Target),
                    choices.Returns.FirstOrDefault(item => item.Slot == selection.ReturnSlot) is { } returned ? DisplayNames.ItemWord(returned.Word, returned.Name) : GameText.Get("battle.give-item"));
        bool exchange = selection.Stage == BattleSelectionStage.GiveExchangeChoice;
        var items = exchange ? choices.Returns : choices.Items;
        int index = items.ToList().FindIndex(item => item.Slot == (exchange ? selection.ReturnSlot : selection.ItemSlot));
        return (exchange ? GameText.Get("battle.exchange-title", Name(selection.Target)) : GameText.Get("battle.give-title")) + "\n" +
            (index < 0 ? GameText.Get("battle.transaction-empty") :
                GameText.Get("battle.transaction-item", index + 1, items.Count, items[index].Slot + 1, DisplayNames.ItemWord(items[index].Word, items[index].Name)));
    }
}
