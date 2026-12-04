using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Entry;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.Persistence;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    private (Guid Session, WaitToken Token)? _endingWrite;

    private void ProcessEndingCompletion()
    {
        if (_exploration is null || !_exploration.CanProcess() || _session?.Current is not
            { Story.Ending.Phase: EndingPhase.Completion, Story.Wait: EndingServiceWait wait } current ||
            _endingWrite == (current.SessionId, wait.Token)) return;
        _endingWrite = (current.SessionId, wait.Token);
        ResolveEndingCompletion(inspect: false);
    }

    internal static CompletionResult ResolveCompletionRecord(string? seed, string? output, StartupSelection selection, bool inspect)
    {
        if (seed is not null || output is not null || !selection.HasProfile) return CompletionResult.NoDestination;
        try
        {
            var store = new EndingCompletionStore(selection["SF2_SAVE_ROOT"], selection["SF2_SAVE_NAMESPACE"], selection.StorageBoundary);
            return inspect ? store.Read() : store.RecordCompletion();
        }
        catch (ArgumentException) { return CompletionResult.Unavailable; }
    }

    private void ResolveEndingCompletion(bool inspect)
    {
        if (_session?.Current is not { Story.Ending.Phase: EndingPhase.Completion, Story.Wait: EndingServiceWait wait } current ||
            _endingWrite != (current.SessionId, wait.Token)) return;
        var result = ResolveCompletionRecord(_seedFile, _outputFile, _startup, inspect);
        if (_exploration?.DeliverCompletion(current.SessionId, current.Revision, wait.Token, result) != true) return;
        if (result == CompletionResult.Confirmed)
        {
            if (_slots is not null) CloseSavePanel();
            return;
        }
        OpenSavePanel();
        bool retry = result is CompletionResult.Missing or CompletionResult.WriteFailed;
        _slots!.Cancel = () => { };
        _slots.ShowChoices("ending-completion", GameText.Get("completion." + result.ToString().ToLowerInvariant()),
            (GameText.Get(retry ? "entry.retry" : "entry.inspect"), () => ResolveEndingCompletion(!retry)),
            (GameText.Get("entry.quit"), QuitGame));
        DisarmInput();
    }
}
