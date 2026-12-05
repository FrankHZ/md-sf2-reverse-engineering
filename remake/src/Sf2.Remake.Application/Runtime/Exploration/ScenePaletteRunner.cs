using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

// The special actor owns one indexed bank. Its clock is the existing service tick;
// equal RGB values in different slots must never collapse into a color lookup.
public sealed record SpecialPaletteState(NazcaShipVisual Resource, IReadOnlyList<ushort> Target,
    IReadOnlyList<ushort> Copy, long StartedAt, bool Return)
{
    public IReadOnlyList<ushort> ColorsAt(long tick)
    {
        long elapsed = Math.Max(0, tick - StartedAt);
        // A nonzero low timer byte is not consumed: every completion exchanges
        // BASE/COPY and starts another 32 services until a low-zero request.
        long phase = Return && elapsed > 0 ? (elapsed - 1) / 32 : 0;
        bool returning = (phase & 1) != 0;
        int timer = (int)Math.Clamp(32 - (elapsed - phase * 32), 0, 32);
        int t = timer >> 2;
        var source = returning ? Target : Copy;
        var target = returning ? Copy : Target;
        return Array.AsReadOnly(target.Select((word, index) =>
        {
            int result = 0;
            for (int shift = 0; shift <= 8; shift += 4)
                result |= (((((source[index] >> shift) & 14) * t + ((word >> shift) & 14) * (8 - t)) >> 3) & 14) << shift;
            return (ushort)result;
        }).ToArray());
    }
    public bool Restored(long tick) => !Return && tick - StartedAt >= 32 && Target.SequenceEqual(Resource.Colors);
}

public sealed record ScenePaletteState(ScenePaletteDefinition Resource, IReadOnlyList<ushort> Terrain, int ActorOffset)
{
    public static ushort Offset(ushort word, int offset) => (ushort)(
        Math.Clamp((word & 14) + offset * 2, 0, 14) |
        Math.Clamp(((word >> 4) & 14) + offset * 2, 0, 14) << 4 |
        Math.Clamp(((word >> 8) & 14) + offset * 2, 0, 14) << 8);
    internal IReadOnlyList<ushort>? CopiedTerrain { get; init; }
    internal int CopiedActorOffset { get; init; }
    internal PalettePair CurrentPair => new(Terrain[2], Terrain[3]);

    internal bool MatchesCopy(ExplorationDisplay display) =>
        CopiedTerrain is not null && Terrain.SequenceEqual(CopiedTerrain) && ActorOffset == CopiedActorOffset &&
        display.Current == CurrentPair && display.Base == display.Current && display.Visibility == FullFadeVisibility.BaseRestored;

    internal ScenePaletteState Fade(int banks, int offset) => this with
    {
        Terrain = Array.AsReadOnly((CopiedTerrain ?? Resource.Base).Select(color => Offset(color, offset)).ToArray()),
        ActorOffset = banks == 15 ? Math.Clamp(CopiedActorOffset + offset, -7, 7) : ActorOffset,
    };
}

public sealed record ScenePaletteWait(WaitToken Token, ScenePaletteOperation Operation,
    ScenePaletteState Previous, int Elapsed = 0, bool ActualDone = false) : ProgramWait(Token)
{
    public int Duration => Operation switch
    {
        FadeScenePalette fade => (fade.Offsets.Count + 1) * fade.Period + 1,
        PulseScenePalette pulse => pulse.Ticks * 2,
        _ => throw new InvalidOperationException("scene-palette-operation"),
    };
    public bool LogicalDone => Elapsed >= Duration;
}
public sealed record SceneEndWait(WaitToken Token) : ProgramWait(Token);

internal static class ScenePaletteRunner
{
    internal static ExplorationDisplay SetBase(SessionSnapshot current, bool copyCurrent)
    {
        if (current.Exploration is null || current.Story.Display is not { } display)
            throw new BattleRuleException("base-palette-context", "story.display", true);
        if (!copyCurrent) return display with { Base = new(0, 0) };
        if (display.Scene is not { } scene) return display with { Base = display.Current };
        // A scene fade owns the visible bank while the ordinary control pair can still be black.
        return display with { Base = scene.CurrentPair, Current = scene.CurrentPair, Visibility = FullFadeVisibility.BaseRestored,
            Scene = scene with { CopiedTerrain = scene.Terrain, CopiedActorOffset = scene.ActorOffset } };
    }

    internal static NazcaShipVisual SpecialResource(ScenarioDefinition definition, SessionSnapshot current, EntityRef entity)
    {
        if (!current.Exploration!.TryResolveEntity(entity, out var actor) || actor.Sprite != 253 ||
            definition.Exploration!.Visuals?.Sprites.GetValueOrDefault(253)?.Composite is not { } resource)
            throw new BattleRuleException("special-palette-entity", "program.entity", true);
        return resource;
    }

    internal static StoryState ReplaceSpecial(ScenarioDefinition definition, SessionSnapshot current,
        EntityRef entity, IReadOnlyList<ushort>? colors, bool returns)
    {
        var resource = SpecialResource(definition, current, entity);
        var display = current.Story.Display ?? throw new BattleRuleException("special-palette-display", "story.display", true);
        var previous = display.Special;
        if (previous is not null && !ReferenceEquals(previous.Resource, resource))
            throw new BattleRuleException("special-palette-resource", "story.display", true);
        var target = colors ?? resource.Colors;
        if (target.Count != 16 || target.Any(color => !PaletteColorTransition.Valid(color)))
            throw new BattleRuleException("special-palette-colors", "program.colors", true);
        var state = new SpecialPaletteState(resource, Array.AsReadOnly(target.ToArray()),
            previous?.ColorsAt(current.Story.SimulationTick) ?? resource.Colors, current.Story.SimulationTick, returns);
        return current.Story.Copy(ProgramRunner.Next(current.Story.Cursor!.Value), display: display with { Special = state });
    }

    internal static StoryState Begin(ScenarioDefinition definition, SessionSnapshot current,
        ScenePaletteOperation operation, WaitToken token)
    {
        ExplorationTextRunner.ValidateContext(current);
        var display = current.Story.Display ?? throw new BattleRuleException("scene-palette-display", "story.display", true);
        if (definition.Exploration!.Visuals?.Maps.GetValueOrDefault(current.Exploration!.Map)?.ScenePalette is not { } resource)
            throw new BattleRuleException("scene-palette-resource", "map.scenePalette", true);
        var previous = display.Scene ?? new ScenePaletteState(resource,
            Array.AsReadOnly(resource.Base.Select(color => display.Visibility == FullFadeVisibility.Black ? (ushort)0 : color).ToArray()),
            display.Visibility == FullFadeVisibility.Black ? -7 : 0);
        if (!ReferenceEquals(previous.Resource, resource))
            throw new BattleRuleException("scene-palette-map", "map.scenePalette", true);
        Validate(operation);
        var scene = operation is PulseScenePalette pulse ? previous with { Terrain = pulse.Colors } : previous;
        return current.Story.Copy(current.Story.Cursor, new ScenePaletteWait(token, operation, previous),
            display: display with { Scene = scene });
    }

    private static void Validate(ScenePaletteOperation operation)
    {
        bool valid = operation switch
        {
            FadeScenePalette fade => fade.Banks is 1 or 15 && fade.Period is > 0 and <= 60 &&
                fade.Offsets.Count is > 0 and <= 8 && fade.Offsets.All(offset => offset is >= -7 and <= 7),
            PulseScenePalette pulse => pulse.Bank == 0 && pulse.Ticks is > 0 and <= 60 &&
                pulse.Colors.Count == 16 && pulse.Colors.All(PaletteColorTransition.Valid),
            _ => false,
        };
        if (!valid) throw new BattleRuleException("scene-palette-operands", "program.palette", true);
    }

    internal static SessionSnapshot Tick(ScenarioDefinition definition, SessionSnapshot current, List<SessionObservation> observations)
    {
        var wait = (ScenePaletteWait)current.Story.Wait!;
        int elapsed = wait.Elapsed + 1;
        var display = current.Story.Display!;
        var scene = display.Scene!;
        if (wait.Operation is FadeScenePalette fade && elapsed % fade.Period == 0 && elapsed / fade.Period <= fade.Offsets.Count)
            scene = scene.Fade(fade.Banks, fade.Offsets[elapsed / fade.Period - 1]);
        if (wait.Operation is PulseScenePalette pulse && elapsed == pulse.Ticks) scene = wait.Previous;
        current = current.WithStory(current.Story.Copy(current.Story.Cursor, wait with { Elapsed = elapsed },
            display: display with { Scene = scene }));
        current = ExplorationDispatcher.Service(definition, current, observations, "scene-palette-service");
        return Finish(current, observations);
    }

    internal static SessionSnapshot Finish(SessionSnapshot current, List<SessionObservation> observations)
    {
        if (current.Story.Wait is not ScenePaletteWait { LogicalDone: true, ActualDone: true }) return current;
        return ProgramRunner.Commit(current, current.Active,
            current.Story.Copy(ProgramRunner.Next(current.Story.Cursor!.Value)), observations, "scene-palette-completed");
    }

    internal static StoryState End(SessionSnapshot current, WaitToken token)
    {
        if (current.Story.TextWindow is not ClosedTextWindow || current.Story.PortraitWindow is not ClosedPortraitWindow)
            throw new BattleRuleException("scene-end-windows", "story.windows", true);
        var display = current.Story.Display ?? throw new BattleRuleException("scene-end-display", "story.display", true);
        return current.Story.Copy(current.Story.Cursor, new SceneEndWait(token), display: display with { Scene = null, Special = null });
    }
}
