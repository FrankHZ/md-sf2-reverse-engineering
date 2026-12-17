using Godot;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Audio;
using Sf2.Remake.GodotAdapter.Entry;
using Sf2.Remake.GodotAdapter.Persistence;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    private NameEntryView? _nameEntry;
    private string _nameDraft = "";
    private EnemyTargeting _newTargeting;
    private int _newSlot = 1;
    private SlotRead? _newSlotSeen;
    private PreparedNewGame? _preparedNewGame;
    private SessionAudio? _preparedAudio;
    private uint? _newMainSeed, _newThinkingSeed;
    private bool _committing;

    private void BeginNewGame()
    {
        if (_entryLoading || _input is null || _slots is not null || _nameEntry is not null) return;
        _newTargeting = EnemyTargeting.UsaNormal;
        _nameDraft = ""; _newSlot = 1; _newMainSeed = _newThinkingSeed = null;
        OpenSavePanel(overEntry: true); ShowNewSlots();
    }

    private async void ShowNewSlots()
    {
        if (_entryLoading) return;
        ClearPreparedNewGame(); CloseName(); _newSlotSeen = null;
        _slots!.Show(); _slots.Cancel = CancelNewGame;
        try
        {
            var source = RestoreSource();
            var read = await LoadEntry(source.Read);
            if (read is not ExplorationReadAccepted admitted)
            {
                if (_session is null) GameText.ClearWorld();
                NewGameError(read is ScenarioReadRejected rejected ? rejected.Failure.Code : "new-game-content-required"); return;
            }
            GameText.Bind(admitted.Definition, Selected("SF2_DISPLAY_CATALOG"));
            var store = Store(admitted.Definition);
            await ShowHistory(store, admitted.Definition, "new-game-slots", GameText.Get("new.slots"), ChooseNewSlot, CancelNewGame);
        }
        catch (ArgumentException error) { NewGameError(error.Message); }
        catch (OperationCanceledException) { }
    }

    private void ChooseNewSlot(int slot, SlotRead seen)
    {
        _newSlot = slot; _newSlotSeen = seen; ShowName();
    }
    private void ShowName()
    {
        ClearPreparedNewGame(); _slots!.Hide(); CloseName();
        _nameEntry = new NameEntryView { Name = "NameEntryView", Draft = _nameDraft,
            Done = name => { _nameDraft = name; CloseName(); ChooseNewTargeting(); },
            Back = name => { _nameDraft = name; ShowNewSlots(); } };
        _hostUi.AddChild(_nameEntry); ApplyHostPause(); DisarmInput();
    }
    private void CloseName()
    {
        if (_nameEntry is not { } view) return;
        _nameEntry = null; _hostUi.RemoveChild(view); view.QueueFree();
    }

    private void ChooseNewTargeting()
    {
        ClearPreparedNewGame();
        ShowTargetingPicker(_newTargeting, ShowName, choice =>
        {
            _newTargeting = choice;
            ConfirmNewGame();
        });
    }

    private void ConfirmNewGame()
    {
        _slots!.Cancel = ChooseNewTargeting;
        string name = _nameDraft.Length == 0 ? GameText.Get("name.default-value", DisplayNames.DefaultMember(0)) : _nameDraft;
        string message = GameText.Get(_newSlotSeen!.HasIncompatiblePrimary ? "new.confirm-incompatible" : "new.confirm",
            name, _newSlot, GameText.Strategy(_newTargeting));
        _slots.ShowChoices("confirm-new-game", message,
            (GameText.Get("entry.back"), ChooseNewTargeting), (GameText.Get("new.start", _newSlot), CommitNewGame));
        DisarmInput();
    }

    private IScenarioSource NewGameSource(uint mainSeed, uint thinkingSeed) =>
        new OpeningNewGameReader(Selected("SF2_PRIVATE_EXPLORATION_CONTENT"),
            Selected("SF2_PRIVATE_BATTLE01_DATA"), Selected("SF2_PRIVATE_BATTLE01_SCENE"), Selected("SF2_PRIVATE_BATTLE01_TERRAIN"),
            Selected("SF2_PRIVATE_STATIC_DATA"), Selected("SF2_PRIVATE_ENEMY_DATA"), Selected("SF2_PRIVATE_ENEMY_GOLD"),
            mainSeed, thinkingSeed, Optional("SF2_PRIVATE_BATTLE_SCENE_CONTENT"), CampaignSelection);

    private async void CommitNewGame()
    {
        if (_entryLoading || _committing || !EnsureWindowSupport()) return;
        _committing = true;
        try
        {
            if (_preparedNewGame is null)
            {
                if (_newMainSeed is null)
                {
                    byte[] seeds = System.Security.Cryptography.RandomNumberGenerator.GetBytes(8);
                    _newMainSeed = BitConverter.ToUInt32(seeds, 0); _newThinkingSeed = BitConverter.ToUInt32(seeds, 4);
                }
                var source = NewGameSource(_newMainSeed.Value, _newThinkingSeed!.Value);
                var options = new NewGameOptions(_nameDraft, _newTargeting);
                var initializedSource = new EntrySource(() => MeasureEntryRead(source.Read));
                _preparedNewGame = await LoadEntry(() => _entryPreparation.Exclusive(() =>
                    GameSession.PrepareNewGame(initializedSource, options, RuleCompositions.ForGame())));
                if (_preparedNewGame.Failure is { } failure)
                { _preparedNewGame = null; NewGameError(failure.Code); return; }
                _preparedAudio = new SessionAudio(this, _preparedNewGame.Started!.Session.Definition.Exploration!);
                if (_preparedAudio.Error is { } audioError) { ClearPreparedNewGame(); NewGameError(audioError); return; }
            }
            var prepared = _preparedNewGame;
            var store = Store(prepared.Started!.Session.Definition);
            var written = await PublishSlot(store, _newSlot, () => store.Write(_newSlot, _newSlotSeen!, prepared.Save!));
            if (!written.Success)
            {
                if (written.Error == "save-publication-uncertain")
                {
                    ClearPreparedNewGame();
                    _slots!.Cancel = CancelNewGame;
                    _slots.ShowChoices("new-game-publication-uncertain", GameText.Get("new.uncertain"),
                        (GameText.Get("entry.inspect"), InspectPublication), (GameText.Get("entry.cancel"), CancelNewGame));
                }
                else NewGameError(written.Error!);
                return;
            }
            var audio = _preparedAudio; _preparedAudio = null; _preparedNewGame = null; _newSlotSeen = null;
            await MountSession(prepared.Started, audio);
            _savedSession = _session!.Current.SessionId; _savedRevision = _session.Current.Revision;
        }
        catch (ArgumentException error) { NewGameError(error.Message); }
        catch (OperationCanceledException) { }
        finally { _committing = false; }
    }

    private void NewGameError(string error)
    {
        _slots!.Show(); _slots.Cancel = CancelNewGame;
        bool review = error is "save-record-changed" or "save-seed-read-only";
        _slots.ShowChoices("new-game-error", error switch
            {
                "enemy-attack-domain" => GameText.StrategyError(error),
                _ when review => Explain(error),
                _ => GameText.Get("new.error", error),
            },
            (GameText.Get("entry.back"), ShowNewSlots), (GameText.Get("entry.retry"), _newSlotSeen is null || _newMainSeed is null || review ? ShowNewSlots : CommitNewGame), (GameText.Get("entry.cancel"), CancelNewGame));
        if (review) _slots.ShowDetail(GameText.Get("save.details", error));
        DisarmInput();
    }
    private void ClearPreparedNewGame() { _preparedAudio?.Dispose(); _preparedAudio = null; _preparedNewGame = null; }
    private void CancelNewGame()
    {
        if (_entryLoading) return;
        ClearPreparedNewGame(); _newSlotSeen = null; CloseName(); CloseSavePanel(); _entry?.ReturnFromSetup(); DisarmInput();
    }
}
