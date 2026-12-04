using Sf2.Remake.Application.Content.Scenarios;

namespace Sf2.Remake.Application.Runtime.Exploration;

public enum EndingKissPhase { AwaitMount, Running, AwaitRemoval }

public sealed record EndingKissWait(WaitToken Token, EndingKissPhase Phase, int Elapsed) : ProgramWait(Token)
{
    public int FillPass => Math.Min(64, Elapsed);
    // Each new request starts after the previous interpolation has settled.
    public ushort TerrainTint => Elapsed < 424 ? ActorTint : EndingKissRunner.DimToBlack(Elapsed - 424);
    public ushort ActorTint => Elapsed < 1294 ? EndingKissRunner.ToDim(Elapsed - 48) : EndingKissRunner.DimToBlack(Elapsed - 1294);
    public ushort PictureColor(ushort color) => EndingKissRunner.ToBlack(color, Elapsed - 1294);
}

internal static class EndingKissRunner
{
    // Reuse the field's 32-step interpolation. Its eight levels are shared by all
    // pixels. Palette *indices* remain distinct in the picture during the reveal.
    private static readonly ushort[] Dim = Enumerable.Range(0, 512)
        .Select(i => (ushort)((PaletteColorTransition.Word(i) >> 1) & 0xEEE)).ToArray();
    private static readonly ushort[] Black = new ushort[512];
    private static readonly PaletteColorTransition Darken = PaletteColorTransition.Request(null, Dim, 0);
    private static readonly PaletteColorTransition Fade = PaletteColorTransition.Request(null, Black, 0);
    private static readonly IReadOnlyList<ushort>[] FadeLevels = Enumerable.Range(0, 9)
        .Select(i => Fade.ColorsAt(i * 4)).ToArray();
    private static readonly ushort[] DimLevels = Enumerable.Range(0, 9)
        .Select(i => Darken.ColorsAt(i * 4)[511]).ToArray();
    private static int Level(int elapsed) => (Math.Clamp(elapsed, 0, 32) + 3) / 4;
    internal static ushort ToDim(int elapsed) => DimLevels[Level(elapsed)];
    internal static ushort DimToBlack(int elapsed) => ToBlack(Dim[511], elapsed);
    internal static ushort ToBlack(ushort color, int elapsed) => FadeLevels[Level(elapsed)][PaletteColorTransition.Index(color)];

    internal static SessionSnapshot Tick(ScenarioDefinition definition, SessionSnapshot current, EndingKissWait wait,
        List<SessionObservation> observations)
    {
        current = ExplorationDispatcher.Service(definition, current, observations, "ending-kiss-service");
        int elapsed = wait.Elapsed + 1;
        bool remove = elapsed == 1474;
        var next = remove ? new EndingKissWait(new(current.ObservationSequence + 1), EndingKissPhase.AwaitRemoval, elapsed)
            : wait with { Elapsed = elapsed };
        var story = current.Story.Copy(current.Story.Cursor, next, display: remove
            ? new ExplorationDisplay(5, new(0, 0), new(0, 0), FullFadeVisibility.Black) : current.Story.Display);
        return ProgramRunner.Commit(current, current.Active, story, observations, remove ? "ending-kiss-remove" : "ending-kiss-progress");
    }
}
