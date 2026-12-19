using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Entry;
using Sf2.Remake.GodotAdapter.Localization;
using Environment = System.Environment;
using Sample = Sf2.Remake.GodotAdapter.Previews.DesignPreview.Sample;

namespace Sf2.Remake.GodotAdapter
{
    internal sealed partial class PreviewAssetPreloader
    {
        internal async Task<ScenarioReadResult> GetEndingSceneAsync(bool campaign)
        {
            if (campaign && _campaignBaseTask is not null && await _campaignBaseTask is ExplorationReadAccepted world &&
                world.Definition.Exploration is { Visuals.EndingWitch: not null } maps &&
                maps.Maps.TryGetValue(new("map-20"), out var map) &&
                maps.Maps.GetValueOrDefault(new("map-63"))?.Battle?.ResetAfterBonus is not null &&
                File.Exists(Environment.GetEnvironmentVariable("SF2_DISPLAY_CATALOG")) &&
                File.Exists(Environment.GetEnvironmentVariable("SF2_PRIVATE_ENTRY_CONTENT")) &&
                File.Exists(Environment.GetEnvironmentVariable("SF2_ENTRY_DISPLAY_CATALOG")))
            {
                // Black WitchEnd entry as in BonusBattleJourneyTests. Give the leader
                // first movement for the controlled Battle00 outcome.
                var party = world.Start.Party;
                var actors = party.Actors.Select(a => a.Actor.Value == "ally-0"
                    ? a with { Progress = a.Progress! with { Agility = 100 } } : a).ToArray();
                return new ExplorationReadAccepted(world.Definition,
                    new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32,
                        [0, 32, 80, 543, 982], new(party.Encounter, actors, party.MainSeed, party.ThinkingSeed,
                            party.Gold, party.NewBattle, [new("ally-0")], party.ItemCustody),
                        entryProgram: new("witchend", 0),
                        display: new(3, map.BasePalette!, new(0, 0), FullFadeVisibility.Black),
                        textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56")));
            }
            return new ScenarioReadRejected(new(SessionFailureKind.ContentError, "ending-preview-config",
                "selection.json", "Load registered campaign media for the ending previews."));
        }
    }

    public sealed partial class GameRoot
    {
        // StartupSelection snapshots process roles. Only drop ConfigurePreview's explicit
        // output after verifying both captured values belong to this new preview.
        private void UseEndingProfile()
        {
            const string rootKey = "SF2_SAVE_ROOT", spaceKey = "SF2_SAVE_NAMESPACE";
            string root = ProjectSettings.GlobalizePath("user://design-preview");
            string space = Guid.NewGuid().ToString("N");
            var oldRoot = Environment.GetEnvironmentVariable(rootKey);
            var oldSpace = Environment.GetEnvironmentVariable(spaceKey);
            try
            {
                Environment.SetEnvironmentVariable(rootKey, root);
                Environment.SetEnvironmentVariable(spaceKey, space);
                _startup = new StartupSelection();
            }
            finally
            {
                Environment.SetEnvironmentVariable(rootKey, oldRoot);
                Environment.SetEnvironmentVariable(spaceKey, oldSpace);
            }
            if (!_startup.HasProfile || Selected(rootKey) != root || Selected(spaceKey) != space)
                throw new InvalidOperationException("ending-preview-profile");
            _outputFile = null;
            _ = Store(_session!.Definition);
        }

        internal void StartEndingPreview(Sample sample)
        {
            if (_preview is null) return;
            if (_session is null || _exploration is null) { EndingPreviewUnavailable(); return; }
            try
            {
                if (sample != Sample.NoDestination) UseEndingProfile();
                if (sample == Sample.Farewell) return;

                // Only the controlled lead-in is compressed. Deliver a single synthetic
                // failure at white, then leave inspect/retry to EndingCompletionHost.
                for (int step = 0; step < 500; step++)
                {
                    var state = _session.Current;
                    if (state.Story is { Ending.Phase: EndingPhase.Completion, Wait: EndingServiceWait wait } &&
                        sample is Sample.WriteFailed or Sample.Check)
                    {
                        var result = sample == Sample.Check ? CompletionResult.Uncertain : CompletionResult.WriteFailed;
                        _exploration.ShowPreviewWhite();
                        _endingWrite = (state.SessionId, wait.Token);
                        if (!_exploration.DeliverCompletion(state.SessionId, state.Revision, wait.Token, result))
                            throw new InvalidOperationException("ending-preview-delivery");
                        ShowCompletionChoices(result);
                        return;
                    }
                    if (state is { StopReason: SessionStopReason.BattleEnded, BattleResult: not null,
                        Story.EnteringBattle.ResetAfterBonus: not null })
                    {
                        _exploration.Hide();
                        ProcessBonusTerminal();
                        return;
                    }
                    var command = new CommandEnvelope(state.SessionId, state.Revision, state.Selection?.Actor, EndingStep(state));
                    if (_session.Submit(command).Failure is { } error) throw new InvalidOperationException(error.Code);
                }
                throw new InvalidOperationException("ending-preview-timeout");
            }
            catch (Exception error) when (error is InvalidOperationException or ArgumentException)
            {
                GD.PushWarning($"Ending preview unavailable: {error.Message}");
                ReleaseSession();
                EndingPreviewUnavailable();
            }
        }

        private static SessionCommand EndingStep(SessionSnapshot state) => state.Story.Wait switch
        {
            EndingServiceWait draw when state.Story.Ending!.AwaitDraw =>
                new SubmitEndingDraw(draw.Token, state.Story.Ending.Phase),
            EndingServiceWait store when state.Story.Ending!.Phase == EndingPhase.Completion =>
                new DeliverEndingCompletion(store.Token, CompletionResult.Confirmed),
            FieldTextWait { Revealed: false } text => new CompleteTextReveal(text.Token),
            FieldTextWait text when state.CanWaitForText => new Acknowledge(text.Token),
            PresentationWait cue => new CompletePresentation(cue.Token, cue.Cue.Kind),
            null when state.BattleRound is { } round => new CompletePresentation(round.Token, round.CompletionKind),
            null when state.CanDebugWinBattle => new DebugWinBattle(),
            var wait => new AdvanceSimulation(wait?.Token, wait is null ? 1 : 600),
        };

        private void EndingPreviewUnavailable()
        {
            OpenSavePanel();
            _slots!.Cancel = QuitGame;
            _slots.ShowChoices("ending-preview-unavailable", GameText.Language == "en"
                ? "Load the registered campaign media and use --run-dir outside the checkout. F1 returns to Title."
                : "请加载已登记的战役素材，并用 --run-dir 指定仓库外的临时目录。按 F1 返回标题。",
                (GameText.Get("bonus.title"), QuitGame));
        }

        internal void TranslateEndingPreview()
        {
            // Rebuilding a SaveSlotView normally focuses its first action. Keep Quit
            // selected across a language change to avoid changing what Enter will do.
            int selected = _slots?.PreviewSelection ?? 0;
            if (_slots?.State == "ending-preview-unavailable") EndingPreviewUnavailable();
            else if (_slots?.State == "ending-completion" && _session?.Current.Story.Ending is { } ending)
                ShowCompletionChoices(ending.Completion);
            else if (_slots?.State == "bonus-terminal" && !_returnPending)
            {
                RemoveSavePanel();
                ProcessBonusTerminal();
            }
            else
            {
                if (_session?.Current.Story.Ending is not null) _exploration?.RefreshEndingPreview();
                return;
            }
            if (selected != 0) _slots?.Select(selected);
        }
    }
}

namespace Sf2.Remake.GodotAdapter.Exploration
{
    public sealed partial class ExplorationSessionView
    {
        internal void ShowPreviewWhite() => UpdateEnding();
        internal void RefreshEndingPreview() => Present(layoutOnly: true);
    }
}

namespace Sf2.Remake.GodotAdapter.Entry
{
    internal sealed partial class SaveSlotView
    {
        internal int PreviewSelection => _selected;
    }
}
