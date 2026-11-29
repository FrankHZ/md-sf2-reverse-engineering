using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Only the committed captain call can open this chart. The map admission is
// independent of that root, even when a skip delivers both in one submit.
internal sealed class VoyagePresentation(ExplorationDefinition definition)
{
    internal static readonly MapId Grans = new("map-66"), Parmecia = new("map-73");
    internal enum Leg { Inactive, Boarding, CastOff, GransShore, Departing, AwaitArrival, AtSea, Crossing, Approach, Grounding, Ashore, Crowd, Hold, BelowDeck }
    internal Leg Stage { get; private set; }
    internal int SeaReload { get; private set; }
    internal bool AfterQuake { get; private set; }
    internal long StartTick { get; private set; }
    internal long LegTick { get; private set; }
    private WorkingMapLayout? _gransLayout;
    internal WorkingMapLayout GransLayout => _gransLayout ?? definition.Maps[Grans].Layout;
    internal WorkingMapLayout CoastLayout => definition.Maps[Parmecia].Layout;

    internal void Consume(SessionSnapshot before, SessionResult result)
    {
        var current = result.Snapshot;
        if (result.Failure is not null || current.Exploration is null || current.SessionId != before.SessionId)
        {
            Stage = Leg.Inactive;
            _gransLayout = null;
            return;
        }
        if (Stage == Leg.Inactive && before.Exploration?.Map.Value != "map-44") return;
        foreach (var row in result.Observations)
        {
            if (row.Kind == "map-transferred" && Stage != Leg.Inactive)
            {
                if (Stage != Leg.AwaitArrival || current.Exploration.Map != Parmecia) Stage = Leg.Inactive;
                continue;
            }
            if (row.Kind != "program-instruction" || row.Program is not { } location) continue;
            var program = location.Program;
            if (Stage == Leg.Inactive && program != "map44-1fb-entityevent7") continue;
            var op = definition.Programs[program].Instructions[location.Instruction];
            if (Stage == Leg.AtSea && program == "cs-503a6" && op is ReloadSceneMap) SeaReload++;
            if (Stage == Leg.GransShore && program == "cs-54578" && op is CopyMapLayout) AfterQuake = true;
            var next = (Stage, program, op) switch
            {
                (Leg.Inactive, "map44-1fb-entityevent7", CallProgram { Target.Program: "cs-54578" }) => Leg.Boarding,
                (Leg.Boarding, "cs-54578", CallProgram { Target.Program: "csub-54714" }) => Leg.CastOff,
                (Leg.CastOff, "cs-54578", LoadSceneMap { Map.Value: "map-66" }) => Leg.GransShore,
                (Leg.GransShore, "cs-54578", SetMapQuake { Amount: 0 }) => Leg.Departing,
                (Leg.Departing, "cs-54578", QueueMapWarp { Map.Value: "map-73" }) => Leg.AwaitArrival,
                (Leg.AwaitArrival, "ms-map73-initfunction", CallProgram { Target.Program: "cs-503a6" }) => Leg.AtSea,
                (Leg.AtSea, "cs-503a6", CallProgram { Target.Program: "sub-5036e" }) => Leg.Crossing,
                (Leg.Crossing, "cs-50426", CallProgram { Target.Program: "sub-50380" }) => Leg.Approach,
                (Leg.Approach, "cs-50426", CallProgram { Target.Program: "sub-5039e" }) => Leg.Grounding,
                (Leg.Grounding, "cs-50426", LoadSceneMap { Map.Value: "map-14" }) => Leg.Ashore,
                (Leg.Ashore, "cs-50426", LoadSceneEntities) => Leg.Crowd,
                (Leg.Crowd, "cs-50426", LoadSceneMap { Map.Value: "map-14" }) => Leg.Hold,
                (Leg.Hold, "cs-50426", LoadSceneEntities) => Leg.BelowDeck,
                (Leg.BelowDeck, "cs-50624", StartEntityMotion { Entity.Value: "entity-3" }) => Leg.Inactive,
                _ => Stage
            };
            if (Stage == next) continue;
            Stage = next;
            LegTick = current.Story.SimulationTick;
            if (next == Leg.Boarding)
            {
                StartTick = LegTick;
                SeaReload = 0;
                AfterQuake = false;
            }
        }
        if (current.Exploration.Map == Grans && Stage != Leg.Inactive)
            _gransLayout = current.Exploration.Layout;
        if (current.CanWaitAtInput) Stage = Leg.Inactive;
        if (Stage == Leg.Inactive) _gransLayout = null;
    }

    internal (Vector2 Cell, byte Facing) Hull(SessionSnapshot current)
    {
        var field = current.Exploration!;
        var elapsed = current.Story.SimulationTick - LegTick;
        float Travel(float from, float to, int ticks) =>
            Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, Mathf.Clamp((float)elapsed / ticks, 0, 1)));
        if (Stage == Leg.GransShore && field.PlayerEntity.Sprite == 211)
        {
            var motion = field.PlayerEntity.Motion;
            return (new Vector2(motion.X, motion.Y) / 384f, motion.Facing);
        }
        if (Stage == Leg.Grounding && field.TryResolveEntity(new("entity-132"), out var ship) && ship.Sprite == 211)
            return (new(86 + Mathf.Clamp(ship.Motion.X / 384f - 5, 0, 1), 28), 0);
        return Stage switch
        {
            Leg.Departing => (new(Travel(40, 57, 120), 28), 0),
            Leg.AwaitArrival or Leg.AtSea => (new(57, 28), 0),
            Leg.Crossing => (new(Travel(57, 72, 164), 28), 0),
            // The B-plane call precedes waits of 240 and 205 ticks, eleven
            // one-tick scroll decrements, then 48 ticks before the hull action.
            Leg.Approach => (new(Travel(72, 86, 240 + 205 + 11 + 48), 28), 0),
            Leg.Grounding or Leg.Ashore or Leg.Crowd or Leg.Hold or Leg.BelowDeck => (new(87, 28), 0),
            _ => (new(34, 33), 0)
        };
    }
}
