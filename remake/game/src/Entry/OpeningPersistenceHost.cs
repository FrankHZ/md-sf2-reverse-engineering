using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Audio;
using Sf2.Remake.GodotAdapter.Entry;
using Sf2.Remake.GodotAdapter.Persistence;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    private CampaignIdentity? CurrentCampaign => CampaignSelection?.Identity;
    private const string CompositionMismatch = "save-composition-mismatch";
    private SaveSlotView? _slots;
    private SaveProgress? _savedProgress;
    // Store() creates a new validator for each admission. The primary path survives it.
    private readonly Dictionary<string, int> _pendingInspections = new(
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
    private bool _battleSaveCaller;
    private int? _historySlot;
    private int _historyPage;
    private bool _historyCreate;
    private string? _seedFile, _outputFile;
    private bool SeedOnly => _seedFile is not null && _outputFile is null;
    private sealed record HostSaveOffer(Guid SessionId, long Revision, string Destination, string? Error);

    // Battle44 persists partial seconds without advancing the decision revision.
    private readonly record struct SaveProgress(Guid SessionId, long Revision, int? FairyWoodsSteps);
    private static SaveProgress ProgressOf(SessionSnapshot snapshot) =>
        new(snapshot.SessionId, snapshot.Revision, snapshot.Story.FairyWoods.Steps);
    private bool HasUnsavedProgress => _savedProgress != ProgressOf(_session!.Current);

    private void MarkSaved(GameSession session)
    {
        if (_session == session) _savedProgress = ProgressOf(session.Current);
    }

    private HostSaveOffer SaveOffer(bool previewMusic = false, bool church = false)
    {
        if (_session!.Current.Active is ActiveBattle)
        {
            var offer = _session.QueryBattleSave(previewMusic ? _audio?.ObserveBattleHistory() : null);
            return new(offer.SessionId, offer.Revision, offer.Location is { } location
                ? BattleDestination(_session.Definition, _session.Current.Story.Names, location.Encounter, location.Round, location.Actor) : "", offer.Error);
        }
        var field = FieldOffer(church);
        return new(field.SessionId, field.Revision, field.Landing is { } landing ? SaveLocationNames.Field(_session.Definition, landing) : "", field.Error);
    }

    private FieldSnapshotOffer FieldOffer(bool church)
    {
        var offer = _session!.QueryFieldSnapshot(church);
        return offer.Allowed && !SessionAudio.CanRestoreFieldMusic(_session.Current.Story.Music)
            ? offer with { Error = "restore-music-phase" } : offer;
    }

    private string? ObserveSaveMusic()
    {
        var before = _session!.Current;
        SessionCommand? music = before.Active is ActiveBattle ? _audio?.ObserveBattleHistory() : _audio?.ObserveFieldHistory();
        if (music is null) return null;
        return _session.Submit(new(before.SessionId, before.Revision, null, music)).Failure?.Code;
    }

    public string ReadPersistenceObservationJson()
    {
        var offer = _session is null ? null : SaveOffer();
        object? progress = offer is not { Error: null } ? null : _session!.Current.Active is ActiveBattle
            ? _session.CaptureBattleSave(offer.SessionId, offer.Revision).Data : _session.CaptureFieldSnapshot(offer.SessionId, offer.Revision).Data;
        var world = _session?.Current.Exploration;
        object? availability = _session is null ? null : _session.Current.Active is ActiveBattle
            ? _session.QueryBattleSave() : FieldOffer(church: false);
        return System.Text.Json.JsonSerializer.Serialize(new { sessionId = _session?.Current.SessionId,
            revision = _session?.Current.Revision, names = _session?.Current.Story.Names, availability, progress, panel = _slots?.State,
            entityWork = world?.AllEntities.Where(entity => entity.Visible && entity.Actions is not null && !entity.IsScriptIdle)
                .Select(entity => new { entity.Entity, entity.ActionCursor, entity.Motion.IsMoving, entity.WaitingForMotion,
                    actions = entity.Actions!.Actions.Select(action => action.GetType().Name),
                    ambient = world.Definition.Entities.Any(row => row.Actions is { } actions &&
                        actions.Actions.SequenceEqual(entity.Actions!.Actions)) }) });
    }

    private void ConfigureSaveFiles(Dictionary<string, string> options)
    {
        if (!options.ContainsKey("--load-save") && !options.ContainsKey("--save-output")) return;
        string? FileOption(string key)
        {
            if (!options.TryGetValue(key, out var raw)) return null;
            string path = System.IO.Path.GetFullPath(raw);
            if (!System.IO.Path.IsPathFullyQualified(raw) || System.IO.Path.GetFileName(path).Length == 0)
                throw new ArgumentException();
            // Windows device paths, streams and trailing dots/spaces can give one
            // directory entry a second spelling, bypassing the seed and player-path exclusions.
            if (OperatingSystem.IsWindows() && (path.StartsWith(@"\\?\") || path.StartsWith(@"\\.\") ||
                path[2..].Split('\\').Any(part => part.EndsWith('.') || part.EndsWith(' ') || part.Contains(':') ||
                    System.Text.RegularExpressions.Regex.IsMatch(part, @"^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(\.|$)",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase))))
                throw new ArgumentException();
            var root = Selected("SF2_SAVE_ROOT");
            var space = Selected("SF2_SAVE_NAMESPACE");
            if (System.IO.Path.IsPathFullyQualified(root))
            {
                var relative = System.IO.Path.GetRelativePath(root, path);
                var parts = relative.Split(System.IO.Path.DirectorySeparatorChar);
                if (!System.IO.Path.IsPathRooted(relative) && parts[0] != ".." &&
                    (parts[0].Equals(space, StringComparison.OrdinalIgnoreCase) || parts.Length >= 2 &&
                        (parts[1].Equals("sf2-opening", StringComparison.OrdinalIgnoreCase) ||
                         parts[1].Equals("sf2-completion", StringComparison.OrdinalIgnoreCase) ||
                         parts[1].Equals("sf2-preferences", StringComparison.OrdinalIgnoreCase))))
                    throw new ArgumentException();
            }
            return path;
        }
        _seedFile = FileOption("--load-save");
        _outputFile = FileOption("--save-output");
        if (_outputFile is null) return;
        string[] targets = [_outputFile, _outputFile + ".bak", _outputFile + ".lock"];
        if (targets.Contains(_seedFile, StringComparer.OrdinalIgnoreCase) ||
            options.TryGetValue("--input-settings", out var settings) &&
            targets.Contains(System.IO.Path.GetFullPath(settings), StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException();
    }

    private static string? ValidateRecord(ScenarioDefinition definition, SaveRecord record) =>
        SaveRecordRestore.Restore(definition, record, RuleCompositions.ForGame())
            is SessionStartFailed failed ? failed.Failure.Code : null;

    private LocalSaveStore Store(ScenarioDefinition definition) => Store(record => ValidateRecord(definition, record));

    private LocalSaveStore Store(Func<SaveRecord, string?> validate)
    {
        if (_previewSaveStore is { } previewStore)
            return new(previewStore.Root, previewStore.Namespace, _startup.StorageBoundary, validate);
        if (_outputFile is not null) return new(_outputFile, validate);
        if (SeedOnly) throw new ArgumentException("save-seed-read-only");
        return new(Selected("SF2_SAVE_ROOT"), Selected("SF2_SAVE_NAMESPACE"),
            _startup.StorageBoundary, validate);
    }

    private Task<bool> CheckContinueDefault()
    {
        try
        {
            var source = RestoreSource();
            // Empty and malformed records never trigger campaign admission for menu focus.
            var admission = new Lazy<ScenarioReadResult>(source.Read);
            var store = Store(record => admission.Value is ExplorationReadAccepted admitted
                ? ValidateRecord(admitted.Definition, record) : "save-content-required");
            bool waitForPreview = _previewSaveStore is not null;
            var pending = Task.Run(() =>
            {
                if (waitForPreview) _ = admission.Value;
                return store.HasContinuablePrimary();
            });
            _ = pending.ContinueWith(task => { _ = task.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
            return pending;
        }
        catch (ArgumentException) { return Task.FromResult(false); }
    }

    private Task<SlotWrite> PublishSlot(LocalSaveStore store, int slot, Func<SlotWrite> publish) =>
        LoadEntry(publish, publishing: true, publicationObserved: result =>
        {
            if (result.Error == "save-publication-uncertain")
                _pendingInspections[store.PrimaryPath(slot)] = slot;
        });

    private async Task ShowHistory(LocalSaveStore store, ScenarioDefinition definition, string state, string message,
        Action<int, SlotRead> choose, Action cancel, int? inspectSlot = null, int direction = 0, bool review = false)
    {
        bool continuing = state == "continue-slots";
        int requested = _historyPage + direction;
        var page = await LoadEntry(() => store.ReadPage(requested, inspectSlot));
        int? receipt = null;
        if (continuing && review)
        {
            foreach (var (slot, read) in page.Rows)
            {
                if (!NeedsInspection(slot) || (inspectSlot is not null && slot != inspectSlot)) continue;
                inspectSlot = slot;
                if (read.Error != "save-storage-unavailable" && read.BackupError != "save-storage-unavailable")
                    receipt = slot;
                break;
            }
        }
        bool savePage = state == "save-slots";
        var choices = new List<(string Label, Action Choose, int Slot, string Cue)>();
        (string Label, Action Choose, int Slot, string Cue)? create = !continuing && page.NewSlot is int fresh
            ? (GameText.Get("slot.create", fresh), () =>
            {
                _historySlot = fresh; _historyCreate = true;
                if (NeedsInspection(fresh)) SaveError("save-publication-uncertain");
                else choose(fresh, new(new(null, null), new(null, null)));
            }, fresh, NeedsInspection(fresh) ? GameText.Get("entry.inspect")
                : "+ " + GameText.Get(savePage ? "entry.save" : "entry.new")) : null;
        if (savePage && create is { } first) choices.Add(first);
        int firstRow = choices.Count;
        foreach (var (slot, read) in page.Rows)
        {
            choices.Add((Label(slot, read, definition, continuing), () =>
            {
                _historySlot = slot; _historyCreate = false;
                if (NeedsInspection(slot)) SaveError("save-publication-uncertain");
                else if (!continuing && read.WriteError is { } blocked)
                    ShowBlockedWrite(read, blocked, BackToHistory, create is { } choice ? (choice.Label, choice.Choose) : null);
                else choose(slot, read);
            }, slot, GameText.Get(HistoryCue(slot, read))));
        }
        if (!savePage && create is { } last) choices.Add(last);

        // Returning to a numbered row must never select Create, even if the last file vanished
        // and its number is now the next fresh destination.
        int selected = direction > 0 ? firstRow : direction < 0 ? firstRow + page.Rows.Length - 1 : 0;
        if (direction == 0 && (inspectSlot ?? _historySlot) is int target)
        {
            bool creating = !continuing && _historyCreate;
            selected = choices.FindIndex(c => c.Slot == target);
            if (creating != (create?.Slot == target)) selected = -1;
        }
        if (selected < 0 || direction != 0 && page.Index != requested)
        {
            SaveError("save-record-changed");
            return;
        }

        string heading = _outputFile is null ? message : message + "\n" + GameText.Get("slot.output", System.IO.Path.GetFileName(_outputFile));
        if (CurrentCampaign is { } current) heading += "\n" + GameText.CurrentCampaign(current);
        _historyPage = page.Index;
        _slots!.Cancel = cancel;
        _slots.ShowChoices(state, heading, choices.Select(choice => (choice.Label, choice.Choose)).ToArray());
        _slots.ShowPage(page.Index, page.Count, selected, i =>
            GameText.Get("slot.status", choices[i].Slot, choices[i].Cue), Reload);
        // Acknowledge only the published, readable Continue target. Paging and Back never review.
        if (receipt is int admitted) _pendingInspections.Remove(store.PrimaryPath(admitted));

        bool NeedsInspection(int slot) => _pendingInspections.ContainsKey(store.PrimaryPath(slot));
        string HistoryCue(int slot, SlotRead read)
        {
            if (slot != receipt && NeedsInspection(slot)) return "entry.inspect";
            if (continuing)
            {
                if (read.Primary is not null) return "entry.load-menu";
                return read.CanRecover ? "entry.recover" : "actionbar.battle-details";
            }
            if (read.WriteError is not null) return "actionbar.battle-details";
            if (read.Primary is not null || read.HasIncompatiblePrimary) return "settings.replace";
            return savePage ? "entry.save" : "entry.new";
        }

        void BackToHistory() => Reload(0);
        async void Reload(int step)
        {
            if (_entryLoading) return;
            _slots!.Cancel = cancel;
            try { await ShowHistory(store, definition, state, message, choose, cancel, direction: step); }
            catch (ArgumentException error) { SaveError(error.Message); }
            catch (OperationCanceledException) { }
        }
    }

    private void ShowBlockedWrite(SlotRead read, string blocked, Action back, (string, Action)? create)
    {
        bool backupBlocks = read.Error is null || read.HasIncompatiblePrimary;
        string reason = SlotStatus(blocked);
        if (blocked == CompositionMismatch)
            reason = backupBlocks ? CampaignError(read.Previous.RequiredCampaign, "slot.backup-status")
                : CampaignError(read.Main.RequiredCampaign, "save.primary");
        else if (backupBlocks) reason = GameText.Get("slot.backup-status", reason);
        string message = GameText.Get(read.CanRecover ? "save.slot-recoverable" : "save.slot-protected", reason);
        var backChoice = (GameText.Get("entry.back"), back);
        _slots!.Cancel = back;
        _slots.ShowChoices("error", message, create is { } fresh ? [backChoice, fresh] : [backChoice]);
        _slots.ShowDetail(GameText.Get("save.details", blocked), campaignMismatch: blocked == CompositionMismatch);
        DisarmInput();
    }

    private void OpenSavePanel(bool overEntry = false)
    {
        if (_slots is not null) return;
        _historySlot = null; _historyPage = 0; _historyCreate = false;
        if (_entry is not null && !overEntry) _entry.Hide();
        _slots = new SaveSlotView { Name = "SaveSlotView", Cancel = BackFromSavePanel, OverEntry = overEntry, Input = _input };
        if (overEntry) _entry?.Setup(true);
        _hostUi.AddChild(_slots); CoverSystemMenu(); ApplyHostPause(); DisarmInput();
    }
    private void BackFromSavePanel()
    {
        // Direct seed startup has no previous scene to return to. Successful mounting
        // still calls CloseSavePanel directly and must not take this user-cancel path.
        if (_seedFile is not null && _session is null && _entry is null) GetTree().Quit();
        else CloseSavePanel();
    }
    private void CloseSavePanel()
    {
        if (_entryLoading) return;
        RemoveSavePanel();
        if (_session is not null) GameText.Bind(_session.Definition, Selected("SF2_DISPLAY_CATALOG"));
        if (_entry is not null) { _entry.Show(); _entry.ReturnFromSetup(); }
        if (_battleSaveCaller) { _battleSaveCaller = false; _battle?.ReturnFromBattleSave(); }
        ReturnToSystemMenu();
        ApplyHostPause();
        DisarmInput();
    }

    private void RemoveSavePanel()
    {
        if (_slots is not { } slots) return;
        _slots = null; _hostUi.RemoveChild(slots); slots.QueueFree();
    }

    private string CampaignError(CampaignIdentity? required, string? role = null)
    {
        var current = CurrentCampaign;
        string reason = GameText.RequiredCampaign(current, required);
        if (role is not null) reason = GameText.Get(role, reason);
        return GameText.CurrentCampaign(current) + "\n" + reason + "\n" + GameText.Get(required is null ? "save.legacy" : "save.restart");
    }

    private void SaveError(string code, string? message = null, Action? returnTo = null)
    {
        bool uncertain = code == "save-publication-uncertain";
        returnTo ??= BackFromSavePanel;
        _slots!.Cancel = returnTo;
        string back = GameText.Get(_seedFile is not null && _session is null && _entry is null ? "entry.quit" : "entry.back");
        _slots.ShowChoices(uncertain ? "save-uncertain" : "error", message ?? Explain(code),
            uncertain ? [(GameText.Get("entry.inspect"), InspectPublication),
                (back, returnTo)] : [(back, returnTo)]);
        _slots.ShowDetail(GameText.Get("save.details", code), campaignMismatch: code == CompositionMismatch);
    }
    private void QuitFromMenu() { CloseSavePanel(); RequestQuit(); }
    private static string Explain(string code) => code switch
    {
        "bonus-battle-suspend" => GameText.Get("bonus.no-suspend"),
        "save-record-changed" => GameText.Get("save.error.changed"),
        "save-seed-read-only" => GameText.Get("save.error.read-only"),
        "save-seed-missing" => GameText.Get("save.error.seed-missing"),
        "save-location-unavailable" => GameText.Get("save.error.location"),
        "save-profile-unavailable" or "save-battle-profile-unavailable" or "save-battle-route-unavailable" => GameText.Get("save.error.profile"),
        var error when error == CompositionMismatch || SlotRead.IsIncompatible(error) => GameText.Get("save.error.compatibility"),
        "save-version" or "save-kind" or "save-shape" or "save-battle-recipe-version" => GameText.Get("slot.unsupported"),
        var corrupt when SlotRead.IsCorrupt(corrupt) => GameText.Get("slot.damaged"),
        "save-publication-uncertain" => GameText.Get("save.error.uncertain"),
        "save-storage-unavailable" => GameText.Get("save.error.storage"),
        "save-slot-empty" => GameText.Get("save.error.empty"),
        "restore-music-phase" => GameText.Get("save.error.music-phase"),
        "field-snapshot-busy" or "field-visit-action-pending" or "field-visit-sprite-pending" or
            "save-busy" or "save-player-unsettled" or "save-entity-unsettled" or "save-story-motion" =>
            GameText.Get("save.error.busy"),
        "save-stale-revision" => GameText.Get("save.error.stale"),
        "save-battle-cancel-movement" => GameText.Get("save.error.battle-preview"),
        "save-battle-selection-busy" => GameText.Get("save.error.battle-selection"),
        "save-battle-movement-busy" => GameText.Get("save.error.battle-movement"),
        "save-battle-busy" or "save-battle-story-busy" or "save-battle-actor-unavailable" => GameText.Get("save.error.battle-busy"),
        "save-battle-music-unknown" or "save-battle-music-observation" or "save-battle-music-disagreement" => GameText.Get("save.error.battle-music"),
        var battle when battle.StartsWith("save-battle-", StringComparison.Ordinal) => GameText.Get("save.error.battle-context"),
        "save-entry-budget" => GameText.Get("save.error.entry-limit"),
        "save-entry-cancelled" or "save-entry-paused" or "save-entry-quit" => GameText.Get("save.error.entry-cancelled"),
        "save-entry-transition" => GameText.Get("save.error.entry-transition"),
        "save-root-configuration" or "save-root-inside-worktree" or "save-root-inside-worktree-or-link" =>
            GameText.Get("save.error.config"),
        _ => GameText.Get("save.error.other"),
    };

    private bool BonusSuspendRefused => _session?.Current.ForbidsBattleSuspend == true;

    private void ShowSave()
    {
        if (_session is null || _slots is not null) return;
        if (BonusSuspendRefused) return;
        if (_systemMenu is not null) ShowSettledSave();
        else RequestFieldEntry(() => ShowSettledSave());
    }

    private void ShowBattleQuit()
    {
        if (_session is null || _entry is not null || _systemMenu is not null || _settings is not null ||
            _slots is not null || _nameEntry is not null || _windowRecovery is not null || _windowQuit is not null ||
            _battle?.CanOpenBattleQuit != true) return;
        if (BonusSuspendRefused) return;
        _battleSaveCaller = true;
        ShowSettledSave();
    }

    private async void ShowSettledSave(bool church = false)
    {
        if (_session is null) return;
        // Freeze dispatch before music publication and the revision-bound query.
        OpenSavePanel();
        _slots!.Cancel = CloseSavePanel;
        if (_fieldEntryFailure is { } entryError) { SaveError(entryError); return; }
        if (ObserveSaveMusic() is { } musicError) { SaveError(musicError); return; }
        try
        {
            var offer = SaveOffer(church: church);
            if (offer.Error is { } error) { SaveError(error); return; }
            var store = Store(_session.Definition);
            await ShowHistory(store, _session.Definition, "save-slots",
                GameText.Get(_session.Current.Active is ActiveBattle ? "save.battle-offer" : "save.offer", offer.Destination),
                (slot, seen) => ConfirmSave(slot, seen, store, offer, church), CloseSavePanel);
        }
        catch (ArgumentException error) { SaveError(error.Message); }
        catch (OperationCanceledException) { }
    }

    private string Label(int slot, SlotRead read, ScenarioDefinition definition, bool forContinue = false)
    {
        string label = read.Primary switch
        {
            OpeningSaveRecord record => RecordLabel(record, record.Data.Names,
                SaveLocationNames.Field(definition, record.Data.Map, new(record.Data.X, record.Data.Y))),
            FieldSnapshotRecord snapshot => RecordLabel(snapshot, snapshot.Data.Names,
                SaveLocationNames.Field(definition, snapshot.Data.Landing)),
            BattleSaveRecord battle => RecordLabel(battle, battle.Data.Story.Names,
                SaveLocationNames.Battle(definition, battle.Data.Battle.Encounter)),
            _ when read.Error == CompositionMismatch => GameText.Get("slot.status", slot,
                GameText.Get("save.primary", GameText.RequiredCampaign(CurrentCampaign, read.Main.RequiredCampaign))),
            _ => GameText.Get("slot.status", slot, SlotStatus(read.Error ?? (read.Backup is not null || read.BackupError is not null
                ? "save-primary-missing" : null))),
        };
        if (read.CanRecover) return label + GameText.Get("slot.backup-review");
        if (read.BackupError == CompositionMismatch)
            return label + "\n" + GameText.Get("slot.backup-status", GameText.RequiredCampaign(CurrentCampaign, read.Previous.RequiredCampaign));
        if (read.BackupError is { } backupError && (!forContinue || read.Primary is null || backupError == "save-storage-unavailable"))
            return label + " · " + GameText.Get("slot.backup-status", SlotStatus(backupError));
        return label;

        string RecordLabel(SaveRecord record, IReadOnlyDictionary<string, string> names, string place) =>
            GameText.Get("slot.record", slot, DisplayNames.Member(definition, names, 0), SavedLevel(record, definition), SavedTime(record))
            + "\n" + GameText.Get("slot.record-place", GameText.Get(record is BattleSaveRecord ? "slot.in-battle" : "slot.exploring"), place);
    }

    private static string SlotStatus(string? error) => error switch
    {
        var code when code == CompositionMismatch || SlotRead.IsIncompatible(code) => GameText.Get("slot.matching"),
        "save-version" or "save-kind" or "save-shape" or "save-battle-recipe-version" => GameText.Get("slot.unsupported"),
        var corrupt when SlotRead.IsCorrupt(corrupt) => GameText.Get("slot.damaged"),
        "save-storage-unavailable" => GameText.Get("slot.unreadable"),
        "save-primary-missing" => GameText.Get("slot.primary-missing"),
        null => GameText.Get("slot.empty"),
        _ => GameText.Get("slot.unavailable"),
    };

    private static string BattleDestination(ScenarioDefinition definition, IReadOnlyDictionary<string, string> names,
        string encounter, int round, string actor)
    {
        var deployment = definition.Encounters[encounter].Deployments.Single(row => row.Actor.Value == actor);
        string name = deployment.Initialization?.AllyPartyMember is { } member
            ? DisplayNames.Member(definition, names, member) : names.GetValueOrDefault(actor) ?? GameText.Get("party.name-unavailable");
        return GameText.Get("save.battle-location", SaveLocationNames.Battle(definition, encounter), round, name);
    }

    private void ConfirmSave(int slot, SlotRead existing, LocalSaveStore store, HostSaveOffer offer, bool church)
    {
        _slots!.Cancel = BackToSave;
        string message = GameText.Get(existing.HasIncompatiblePrimary ? "save.overwrite-incompatible"
            : existing.Primary is not null ? "save.overwrite" : "save.confirm", slot);
        _slots.ShowChoices("confirm-save", message, (GameText.Get("entry.cancel"), BackToSave),
            (GameText.Get("save.and-return"), () => PublishSave(false)), (GameText.Get("save.and-quit"), () => PublishSave(true)));

        void BackToSave() { ShowSettledSave(church); }
        async void PublishSave(bool quit)
        {
            if (_entryLoading) return;
            try
            {
                var session = _session!;
                var result = await PublishSlot(store, slot, () =>
                {
                    if (session.Current.Active is ActiveBattle)
                    {
                        var capture = session.CaptureBattleSave(offer.SessionId, offer.Revision);
                        return capture.Data is { } data ? store.Write(slot, existing, data) : new SlotWrite(false, capture.Error);
                    }
                    if (church)
                    {
                        SlotWrite? written = null;
                        var recorded = session.RecordChurchSnapshot(offer.SessionId, offer.Revision,
                            data => (written = store.Write(slot, existing, data)).Success);
                        return written ?? new SlotWrite(false, recorded.Error);
                    }
                    var field = session.CaptureFieldSnapshot(offer.SessionId, offer.Revision);
                    return field.Data is { } progress ? store.Write(slot, existing, progress) : new SlotWrite(false, field.Error);
                });
                if (!result.Success) { SaveError(result.Error!); return; }
                MarkSaved(session);
                if (quit) { FinishConfirmedQuit(); return; }
                void ReturnToPlay() { CloseSavePanel(); CloseSystemMenu(); }
                _slots!.Cancel = ReturnToPlay;
                _slots.ShowChoices("saved", GameText.Get("save.saved", slot, offer.Destination), (GameText.Get("entry.return"), ReturnToPlay));
                DisarmInput();
            }
            catch (OperationCanceledException) { }
            catch (ArgumentException error) { SaveError(error.Message); }
        }
    }

    private void ShowInGameLoad()
    {
        if (_session is null || _slots is not null || _entryLoading || _entry is not null) return;
        RequestInGameLoad(ShowContinue);
    }

    private void RequestInGameLoad(Action load)
    {
        // Replacement admits the same settled boundary as Save; opening a host menu
        // during an action never grants permission to discard its pending consumers.
        if ((_fieldEntryFailure ?? SaveOffer(previewMusic: _battle?.Inspecting == true).Error) is { } error)
        {
            if (_slots is not null) SaveError(error, GameText.Get("system.save-load-notice", Explain(error)));
            return;
        }
        if (!HasUnsavedProgress)
        { load(); return; }
        OpenSavePanel();
        _slots!.Cancel = CloseSavePanel;
        _slots.ShowChoices("confirm-load", GameText.Get("save.load-dirty"),
            (GameText.Get("entry.cancel"), CloseSavePanel), (GameText.Get("entry.load-menu"), load));
        DisarmInput();
    }

    private void ShowContinue() => ShowContinue(loadSeed: SeedOnly);

    private void InspectPublication() => ShowContinue(loadSeed: false, inspect: true);

    private async void ShowContinue(bool loadSeed, SessionEntryView? witch = null, bool inspect = false, bool returning = false)
    {
        if (_entryLoading || _input is null) return;
        OpenSavePanel(overEntry: _entry is not null);
        if (returning) _slots!.Cancel = CloseSavePanel;
        try
        {
            var source = RestoreSource();
            var read = await LoadEntry(source.Read);
            if (read is not ExplorationReadAccepted admitted)
            {
                if (_session is null) GameText.ClearWorld();
                SaveError(read is ScenarioReadRejected rejected ? rejected.Failure.Code : "save-content-required"); return;
            }
            GameText.Bind(admitted.Definition, Selected("SF2_DISPLAY_CATALOG"));
            if (loadSeed)
            {
                var seed = await LoadEntry(() => LocalSaveStore.ReadSeed(_seedFile!));
                if (seed.Record is null) SaveError(seed.Error ?? "save-seed-missing");
                else RestoreRecord(seed.Record, admitted.Definition);
                return;
            }
            var store = Store(admitted.Definition);
            Action returnToHistory = inspect ? CloseSavePanel : () => ShowContinue(false, witch, returning: true);
            Action back = _entry is not null ? returnToHistory : CloseSavePanel;
            int? target = inspect ? _historySlot ?? _pendingInspections.Values.First() : null;
            await ShowHistory(store, admitted.Definition, "continue-slots", GameText.Get("save.choose"),
                Choose, CloseSavePanel, inspectSlot: target, review: !returning);

            void Choose(int slot, SlotRead seen)
            {
                // Inspect must remain available even when the current action forbids replacement.
                void Load() => ContinueSlot(slot, seen, store, admitted.Definition, witch, back, returnToHistory);
                if (inspect && _session is not null && (seen.Primary is not null || seen.CanRecover))
                    RequestInGameLoad(Load);
                else Load();
            }
        }
        catch (ArgumentException error) { SaveError(error.Message); }
        catch (OperationCanceledException) { }
    }

    private async void ContinueSlot(int slot, SlotRead seen, LocalSaveStore store, ScenarioDefinition definition,
        SessionEntryView? witch, Action back, Action returnToHistory)
    {
        try
        {
            if (_entryLoading || !EnsureWindowSupport()) return;
            var content = RestoreSource();
            var read = await LoadEntry(() =>
            {
                if (content.Read() is not ExplorationReadAccepted current || !ReferenceEquals(current.Definition, definition))
                    throw new ArgumentException("save-content-changed");
                return store.Read(slot);
            });
            if (!read.Matches(seen)) { SaveError("save-record-changed", returnTo: back); return; }
            if (read.Primary is { } primary) { RestoreRecord(primary, definition, witch: witch); return; }
            if (read.Backup is { } backup && read.CanRecover)
            {
                _slots!.Cancel = returnToHistory;
                _slots.ShowChoices("recover-backup", GameText.Get("save.recovery-record", Label(slot,
                    new(read.Previous, new(null, null)), definition)),
                    (GameText.Get("entry.cancel"), returnToHistory), (GameText.Get("entry.recover"), () =>
                        RestoreRecord(backup, definition, () => PublishSlot(store, slot, () => store.Recover(slot, read)), witch)));
                _slots.ShowDetail(GameText.Get("save.details", read.Error ?? GameText.Get("slot.primary-missing")));
                return;
            }
            if (read.BackupError is { } backupError && read.Error is null)
            {
                _slots!.Cancel = back;
                string message = backupError == CompositionMismatch ? CampaignError(read.Previous.RequiredCampaign, "slot.backup-status")
                    : GameText.Get("slot.backup-status", SlotStatus(backupError));
                _slots.ShowChoices("error", message,
                    (GameText.Get("entry.back"), back));
                _slots.ShowDetail(GameText.Get("save.details", backupError), campaignMismatch: backupError == CompositionMismatch);
                return;
            }
            SaveError(read.Error ?? "save-slot-empty", read.Error == CompositionMismatch
                ? CampaignError(read.Main.RequiredCampaign, "save.primary") : null, back);
        }
        catch (OperationCanceledException) { }
        catch (ArgumentException error) { SaveError(error.Message); }
    }

    private async void RestoreRecord(SaveRecord saved, ScenarioDefinition definition, Func<Task<SlotWrite>>? recover = null,
        SessionEntryView? witch = null)
    {
        try
        {
            if (_entryLoading || !EnsureWindowSupport()) return;
            var content = RestoreSource();
            var result = await LoadEntry(() =>
            {
                if (content.Read() is not ExplorationReadAccepted current || !ReferenceEquals(current.Definition, definition))
                    throw new ArgumentException("save-content-changed");
                return SaveRecordRestore.Restore(definition, saved, RuleCompositions.ForGame());
            });
            if (result is SessionStartFailed failed)
            {
                SaveError(failed.Failure.Code, failed.Failure.Code == CompositionMismatch
                    ? CampaignError(CampaignIdentity.RequiredBy(saved))
                    : null);
                return;
            }
            // The admitted initial recipe runs ordinary on-load and starts fresh-map playback.
            // Settled savepoints instead restore their saved music/history generation.
            var started = (SessionStarted)result;
            await MountSession(started, restoring: saved is not OpeningSaveRecord { Data.Recipe: "new-game" },
                settledField: saved is FieldSnapshotRecord, recover: recover, witch: witch);
            MarkSaved(started.Session);
        }
        catch (OperationCanceledException) { }
        catch (ArgumentException error) { SaveError(error.Message); }
    }

    private async Task<bool> PresentContinueFarewell(SessionEntryView witch, SessionStarted started)
    {
        if (_entry != witch || !GodotObject.IsInstanceValid(witch) || !witch.IsInsideTree()) return false;
        RemoveSavePanel();
        bool acknowledged = false;
        string hero = DisplayNames.Member(started.Session.Definition, started.Session.Current.Story, 0);
        witch.ShowContinueFarewell(hero, () => acknowledged = true);
        ApplyHostPause(); DisarmInput();
        var tree = GetTree();
        while (_entry == witch && GodotObject.IsInstanceValid(witch) && witch.IsInsideTree())
        {
            if (acknowledged && _windowRecovery is null && _windowQuit is null) return true;
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }
        return false;
    }

    private static string SavedLevel(SaveRecord record, ScenarioDefinition definition)
    {
        var protagonist = definition.Encounters.Values.SelectMany(encounter => encounter.Deployments)
            .FirstOrDefault(row => row.Faction == Sf2.Remake.Domain.Battles.BattleFaction.Ally &&
                row.Initialization?.AllyPartyMember == 0)?.Actor.Value;
        byte? level = protagonist is null ? null : record switch
        {
            OpeningSaveRecord old => old.Data.Allies.FirstOrDefault(ally => ally.Actor == protagonist)?.Level,
            FieldSnapshotRecord field => field.Data.SavedLevel(protagonist),
            BattleSaveRecord battle => battle.Data.Battle.Actors.FirstOrDefault(actor => actor.Actor == protagonist) is { } actor
                ? actor.Progress?.Level
                : battle.Data.Story.Player.RetainedAllies.FirstOrDefault(ally => ally.Actor.Value == protagonist)?.Progress?.Level,
            _ => null,
        };
        return level is { } value ? GameText.Get("slot.level", value) : GameText.Get("slot.level-unknown");
    }

    private static string SavedTime(SaveRecord record) => record.SavedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture);

    public override void _Notification(int what)
    { SettingsNotification(what); }
    private void FinishConfirmedQuit()
    {
        if (_pendingInspections.Count == 0) QuitGame();
        else RequestQuit();
    }

    private void PrepareQuitInspection()
    {
        _bonusTerminal = null;
        if (_nameEntry is not null || _preparedNewGame is not null) CancelNewGame();
        if (_session is null && _entry is null) ShowEntry();
        OpenSavePanel(overEntry: _entry is not null);
        _historySlot = null;
    }

    private void RequestQuit()
    {
        if (_entryLoading)
        {
            _entryQuitRequested = true;
            _slots?.ShowDetail(GameText.Get("entry.quit-pending"));
            return;
        }
        _exploration?.CancelMenuEntry("save-entry-quit");
        if (_pendingInspections.Count != 0)
        {
            if (_windowRecovery is not null) { ShowWindowQuit(); return; }
            PrepareQuitInspection();
            SaveError("save-publication-uncertain");
            return;
        }
        if (_bonusTerminal is { } terminal && _session?.Current.SessionId == terminal.Session)
        {
            terminal.Quit();
            return;
        }
        if (_session is null) { QuitGame(); return; }
        if (_windowRecovery is not null) { ShowWindowQuit(); return; }
        if (_slots is not null) return;
        OpenSavePanel(); PresentQuitChoices(_slots!, CloseSavePanel);
    }
    private void PresentQuitChoices(SaveSlotView view, Action cancel)
    {
        if (_pendingInspections.Count != 0)
        {
            view.ShowChoices("save-uncertain", Explain("save-publication-uncertain"),
                (GameText.Get("entry.inspect"), () => { cancel(); PrepareQuitInspection(); InspectPublication(); }),
                (GameText.Get("entry.cancel"), cancel));
            return;
        }
        view.ShowChoices("confirm-quit", GameText.Get(HasUnsavedProgress ? "save.quit-dirty" : "save.quit-clean"),
            (GameText.Get("entry.cancel"), cancel), (GameText.Get("entry.quit"), QuitGame));
    }
}
