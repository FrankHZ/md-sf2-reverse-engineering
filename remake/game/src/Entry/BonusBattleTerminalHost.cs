using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.GodotAdapter.Entry;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    private (Guid Session, Action Quit, Action Refresh)? _bonusTerminal;
    private bool _returnPending;

    private void ProcessBonusTerminal()
    {
        if (_session?.Current is not { StopReason: SessionStopReason.BattleEnded, BattleResult: not null,
            Story.EnteringBattle.ResetAfterBonus: not null } current || _slots is not null) return;
        OpenSavePanel();
        var panel = _slots!;
        var session = _session;
        bool quitting = false;
        bool Owns() => !quitting && GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion() && IsInsideTree() && _session == session && session.Current == current && _slots == panel;
        void Quit()
        {
            if (!Owns()) return;
            quitting = true;
            FinishConfirmedQuit();
        }
        string? failure = null;
        _bonusTerminal = (current.SessionId, Quit, Present);
        Present();

        void Present()
        {
            if (!Owns()) return;
            string title = GameText.Get("bonus.result");
            if (failure is not null)
            {
                panel.ShowTerminalChoices("bonus-terminal-error", title, GameText.Get("bonus.unavailable", failure),
                    (GameText.Get("entry.quit"), Quit));
                return;
            }
            if (_returnPending)
            {
                panel.ShowLoading(GameText.Get("bonus.preparing"), null, title);
                return;
            }
            string result = GameText.Get("bonus." + current.BattleResult.Value.ToString().ToLowerInvariant());
            if (_seedFile is not null || _outputFile is not null || !_startup.HasProfile)
            {
                panel.ShowTerminalChoices("bonus-terminal", title, GameText.Get("bonus.nodestination", result),
                    (GameText.Get("entry.quit"), Quit));
                return;
            }
            panel.ShowTerminalChoices("bonus-terminal", title, GameText.Get("bonus.finished", result),
                (GameText.Get("bonus.title"), () =>
                {
                    if (!Owns() || _returnPending) return;
                    _returnPending = true;
                    Callable.From(ReturnToTitle).CallDeferred();
                }), (GameText.Get("entry.quit"), Quit));
        }

        async void ReturnToTitle()
        {
            if (!Owns()) return;
            Present();
            var source = RestoreSource();
            EntryPresentationAssets? assets = null;
            try
            {
                var read = await Task.Run(source.Read);
                if (!Owns()) return;
                if (read is not ExplorationReadAccepted admitted || admitted.Definition.Package != session.Definition.Package)
                    throw new ArgumentException((read as ScenarioReadRejected)?.Failure.Code ?? "startup-world-mismatch");
                if (admitted.Definition.Exploration?.Maps.GetValueOrDefault(new("map-63"))?.Battle?.ResetAfterBonus is null)
                    throw new ArgumentException("startup-world-mismatch");
                var catalogPath = Selected("SF2_DISPLAY_CATALOG");
                if (new FileInfo(catalogPath).Length > 512 * 1024 ||
                    Sf2.Remake.Content.Localization.DisplayCatalogReader.Read(File.ReadAllBytes(catalogPath), admitted.Definition).Catalog is null)
                    throw new ArgumentException("startup-world-catalog");
                _ = Store(admitted.Definition);
                assets = new EntryPresentationAssets(_startup, requireCatalog: true);
                while (Owns() && (_windowRecovery is not null || _windowQuit is not null))
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                if (!Owns()) return;
                RemoveSavePanel();
                _savedSession = null; _savedRevision = -1; _endingWrite = null;
                _battleSaveCaller = false; _fieldEntryFailure = null;
                ReleaseSession(); GameText.ClearWorld();
                _openingPointerBarrier = true;
                ShowEntry(assets); assets = null;
                _bonusTerminal = null;
            }
            catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException or
                System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
            {
                failure = error.Message;
                Present();
            }
            finally { assets?.Dispose(); _returnPending = false; }
        }
    }
}
