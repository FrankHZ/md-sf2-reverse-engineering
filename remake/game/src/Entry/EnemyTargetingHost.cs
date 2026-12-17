using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    private void ShowTargetingPicker(EnemyTargeting selected, Action back, Action<EnemyTargeting> choose)
    {
        EnemyTargeting[] rows = [EnemyTargeting.UsaNormal, EnemyTargeting.Hard, EnemyTargeting.Super, EnemyTargeting.Ouch];
        string Row(EnemyTargeting value) => value == selected
            ? GameText.Get("system.strategy-selected", GameText.Strategy(value)) : GameText.Strategy(value);

        _slots!.Show();
        _slots.Cancel = back;
        _slots.ShowChoices("enemy-targeting", "",
            rows.Select(value => (Row(value), (Action)(() => choose(value)))).ToArray());
        // A restored legacy value has no selected row. Start focus at Normal.
        _slots.DescribeChoices(Math.Max(0, Array.IndexOf(rows, selected)), i => GameText.StrategyHelp(rows[i]));
        DisarmInput();
    }

    private void EditEnemyTargeting(EnemyTargetingSelection offer)
    {
        if (!offer.Allowed || offer.NextBattle is not { } current) return;
        OpenSavePanel();
        Pick(current);

        void Pick(EnemyTargeting selected) => ShowTargetingPicker(selected, CloseSavePanel, Confirm);

        void Confirm(EnemyTargeting choice)
        {
            void Back() => Pick(choice);
            _slots!.Cancel = Back;
            _slots.ShowChoices("confirm-enemy-targeting",
                GameText.StrategySummary(offer.ThisBattle, choice) + "\n" + GameText.Get("system.strategy-save"),
                (GameText.Get("entry.back"), Back), (GameText.Get("ui.settings.apply"), () => Apply(choice)));
            DisarmInput();
        }

        void Apply(EnemyTargeting choice)
        {
            var result = _session!.Submit(new CommandEnvelope(offer.SessionId, offer.Revision, offer.Actor,
                new SetEnemyTargeting(choice)));
            if (result.Failure is null) { CloseSavePanel(); return; }
            _slots!.Cancel = CloseSavePanel;
            _slots.ShowChoices("error", GameText.StrategyError(result.Failure.Code),
                (GameText.Get("entry.back"), CloseSavePanel));
            DisarmInput();
        }
    }
}
