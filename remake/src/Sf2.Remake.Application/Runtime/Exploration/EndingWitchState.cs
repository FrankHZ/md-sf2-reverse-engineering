using Sf2.Remake.Application.Content.Scenarios;

namespace Sf2.Remake.Application.Runtime.Exploration;

public enum EndingForm { Castle, Old, Restored, Jewels }
public enum EndingPhase { CastleHold, MountOld, OldFade, WindowService, OldSpeech, ToWhite, WhiteDraw,
    White, Completion, MountRestored, RestoredHold, FromWhite, RestoredSpeech, FaceHold, FadeBackground,
    Fall, FadeOverlay, MountJewels, RevealBackground, PatchDraw, PatchHold, AfterPatches, RevealOverlay,
    MusicFade, LongHold, Notice, ToBlack, BlackDraw, Removed }
public enum CompletionResult { Pending, Confirmed, Missing, Invalid, Unavailable, WriteFailed, Uncertain, NoDestination }
public sealed record EndingServiceWait(WaitToken Token) : ProgramWait(Token);
public enum BonusReturn { ResetAfterBonus }
public sealed record BonusBattleRequested(WaitToken Token, int Map, int Battle, int X, int Y, int Width,
    int Height, bool SuspendFlag, BonusReturn Return) : ProgramWait(Token);

public sealed record EndingWitchState(int Period, EndingPhase Phase = EndingPhase.CastleHold)
{
    public EndingForm Form { get; init; }
    public bool Mounted => Form != EndingForm.Castle && Phase != EndingPhase.Removed;
    public int Age { get; init; }
    public int FirstOffset { get; init; } = -7;
    public int SecondOffset { get; init; } = -7;
    public int ForegroundV { get; init; }
    public int Jewel { get; init; } = -1;
    public int EyeCounter { get; init; }
    public int MouthCounter { get; init; }
    public bool EyesClosed { get; init; }
    public bool MouthOpen { get; init; }
    public int? Speech => Form switch { EndingForm.Old => 72, EndingForm.Restored or EndingForm.Jewels => 70, _ => null };
    public IReadOnlyList<ushort> Plane { get; init; } = [];
    public CompletionResult Completion { get; init; }
    public bool AwaitDraw => Phase is EndingPhase.MountOld or EndingPhase.WhiteDraw or EndingPhase.MountRestored
        or EndingPhase.MountJewels or EndingPhase.PatchDraw or EndingPhase.BlackDraw;
    public bool Running => !AwaitDraw && Phase != EndingPhase.Completion;

    internal EndingWitchState Start(EndingPhase phase) => this with { Phase = phase, Age = 0 };
}
