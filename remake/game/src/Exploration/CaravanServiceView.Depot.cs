using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class CaravanServiceView
{
    private void BuildDepot(CaravanWait wait)
    {
        var depot = _session.Current.Exploration!.Party.ItemCustody?.Depot;
        _title = GameText.Get("depot.title", depot?.Count.ToString() ?? "?");
        var members = _session.QueryPartyDetails()!.Members;
        void Add(string key, CaravanCommand command) => _options.Add((GameText.Get(key), command, null, true));
        string Stock(DepotStack row, bool one = false)
        {
            byte id = (byte)(row.Word & 127);
            string name = DisplayNames.Item(id, CaravanDepotQuery.Name(_session.Definition, id));
            if ((row.Word & 256) != 0) name += " · " + GameText.Get("party.broken");
            return GameText.Get("depot.stack", name, one ? 1 : row.Quantity);
        }

        switch (wait.Phase)
        {
            case CaravanPhase.DepotMenu:
                foreach (var action in Enum.GetValues<DepotAction>().Where(wait.Allows))
                    Add("depot." + action.ToString().ToLowerInvariant(), new ChooseDepot(wait.Token, action));
                break;
            case CaravanPhase.DepotMember:
            case CaravanPhase.DepotRecipient:
                _title += "\n" + GameText.Get(wait.Phase == CaravanPhase.DepotMember ? "depot.donor" : "depot.recipient");
                if (wait.Stack is { } incoming) _title += " " + Stock(incoming, one: true);
                foreach (var member in members)
                {
                    if (member.Deployment?.Initialization?.AllyPartyMember is not { } index)
                        continue;
                    _options.Add((PartyStatusView.MemberName(member, _session),
                        new SelectCaravanMember(wait.Token, index), member, member.Carried.Initialized != false));
                }
                break;
            case CaravanPhase.DepotSlot:
            case CaravanPhase.DepotExchange:
                _title += "\n" + GameText.Get(wait.Phase == CaravanPhase.DepotExchange ? "depot.exchange" : "depot.deposit");
                if (wait.Stack is { } selected) _title += " " + Stock(selected, one: true);
                _title += "\n" + GameText.Get("depot.storage");
                var owner = members.Single(row => row.Deployment?.Initialization?.AllyPartyMember == wait.Member);
                var loadout = owner.Carried.SourceLoadout ?? owner.Carried.Progress?.SourceLoadout ?? owner.Deployment!.Definition.SourceLoadout!;
                for (int slot = 0; slot < loadout.Items.Count; slot++)
                {
                    ushort word = loadout.Items[slot];
                    byte item = (byte)(word & 127);
                    if (item == 127)
                        continue;
                    _options.Add((GameText.Get("shop.slot", slot + 1, Stock(new(word, 1)),
                        (word & 128) != 0 ? GameText.Get("shop.equipped") : ""),
                        new SelectDepotSlot(wait.Token, slot, word), owner, true));
                }
                break;
            case CaravanPhase.DepotIndex:
                _title += "\n" + GameText.Get("depot." + wait.DepotAction!.Value.ToString().ToLowerInvariant());
                for (int index = 0; index < depot!.Count; index++)
                    _options.Add(($"{index + 1}. {Stock(depot[index])}",
                        new SelectDepotItem(wait.Token, index, depot[index]), null, true));
                break;
            case CaravanPhase.DepotConfirm:
                _title += "\n" + GameText.Get("depot.confirm-drop", Stock(wait.Stack!.Value, one: true));
                Add("shop.confirm", new AnswerCaravan(wait.Token, true));
                Add("shop.back", new AnswerCaravan(wait.Token, false));
                break;
            case CaravanPhase.DepotLook:
                var stack = wait.Stack!.Value;
                var appraisal = CaravanDepotQuery.Look(_session.Definition, _session.Current, (byte)(stack.Word & 127));
                _title += "\n" + Stock(stack) + " · " + GameText.Get("depot.kind." + appraisal.Kind);
                if (appraisal.DescriptionKey is { } description)
                    _title += "\n" + GameText.Get(description);
                _title += "\n" + GameText.Get("depot.value", appraisal.SaleValue?.ToString() ?? "?");
                if (appraisal.Eligible is { } eligible)
                    _title += "\n" + GameText.Get("depot.eligible", eligible.Count == 0 ? GameText.Get("depot.none") :
                        string.Join(", ", members.Where(row => eligible.Contains(row.Carried.Actor)).Select(row => PartyStatusView.MemberName(row, _session))));
                if (appraisal.WiderAppraisalUnavailable)
                    _title += "\n" + GameText.Get("depot.appraisal-unavailable");
                Add("shop.continue", new ContinueCaravan(wait.Token));
                break;
            case CaravanPhase.DepotResult:
                _title += "\n" + GameText.Get("depot.result." + wait.DepotResult);
                if (wait.Stack is { } receipt) _title += " " + Stock(receipt, one: true);
                if (wait.ItemWord is { } returned)
                    _title += "\n" + GameText.Get("depot.result.deposited") + " " + Stock(new(returned, 1));
                Add("shop.continue", new ContinueCaravan(wait.Token));
                break;
        }
    }
}
