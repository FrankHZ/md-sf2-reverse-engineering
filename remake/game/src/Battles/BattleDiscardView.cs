using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.Battles;

// Authored result delivery; no original text/timing claim.
internal sealed partial class BattleDiscardView : BattleResultText
{
    internal void Present()
    {
        var state = Session.Current.BattleDiscard;
        PresentResult(state is null ? null : (state.Token, state.Revealed));
    }

    protected override string ResultText()
    {
        var state = Session.Current.BattleDiscard!;
        return GameText.Get("battle.discard-result",
            DisplayNames.Battle(Session.Current.Story, Session.Current.Battle.GetActor(state.Actor), Session.ActiveBattleScenes), DisplayNames.Item(state.ItemId, state.Item));
    }

    internal static bool Selecting(BattleSelectionStage? stage) => stage is BattleSelectionStage.DiscardItemChoice or
        BattleSelectionStage.DiscardCommitReady;

    internal static SessionCommand? Select(GameSession session, GameAction action)
    {
        if (action == GameAction.Confirm) return new Confirm();
        if (action == GameAction.Cancel) return new Cancel();
        if (session.Current.Selection is not { Stage: BattleSelectionStage.DiscardItemChoice } selection ||
            action is not (GameAction.Up or GameAction.Down or GameAction.Left or GameAction.Right or GameAction.Discard)) return null;
        var items = session.QueryBattleChoices().Discard.Items;
        if (items.Count == 0) return null;
        int index = items.ToList().FindIndex(item => item.Slot == selection.ItemSlot);
        int step = action is GameAction.Up or GameAction.Left ? -1 : 1;
        return new SelectDiscardItem(items[(index + step + items.Count) % items.Count].Slot);
    }

    internal static string Menu(GameSession session, BattleDiscardChoices choices)
    {
        var selection = session.Current.Selection;
        if (!Selecting(selection?.Stage) || session.Current.BattleDiscard is not null) return "";
        var items = choices.Items;
        if (selection!.Stage == BattleSelectionStage.DiscardCommitReady)
            return GameText.Get("battle.discard-confirm",
                items.FirstOrDefault(item => item.Slot == selection.ItemSlot) is { } selected ? DisplayNames.ItemWord(selected.Word, selected.Item.Name) : GameText.Get("battle.give-item"));
        int index = items.ToList().FindIndex(item => item.Slot == selection.ItemSlot);
        string title = GameText.Get("battle.discard-title") + "\n";
        if (index < 0) return title + GameText.Get("battle.transaction-empty");
        var item = items[index];
        return title + GameText.Get("battle.transaction-item", index + 1, items.Count, item.Slot + 1, DisplayNames.ItemWord(item.Word, item.Item.Name)) +
            ((item.Word & 128) != 0 ? GameText.Get("battle.discard-equipped") : "") +
            (item.Item.Unsellable ? GameText.Get("battle.discard-protected") : item.Item.Rare ? GameText.Get("battle.discard-rare") : "");
    }
}
