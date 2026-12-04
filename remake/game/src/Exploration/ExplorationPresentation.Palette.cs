using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class ExplorationPresentation
{
    internal object? KissFieldDraw { get; private set; }
    private EndingKissWait? _kiss;
    private Color _terrainTint = Colors.White, _actorTint = Colors.White;
    private ScenePaletteState? _scenePalette;
    private IReadOnlyList<ushort>? _sceneTerrain;
    private WaitToken? _reducedPulse;
    private IReadOnlyList<ushort>? _reducedTerrain;
    private WaitToken? _sceneEnd;
    private int SceneActorOffset => _reducedFlash ? Math.Min(0, _scenePalette?.ActorOffset ?? 0) : _scenePalette?.ActorOffset ?? 0;
    private Color? SceneBackdrop => _sceneTerrain is { } bank
        ? new Color((bank[0] & 14) / 14f, ((bank[0] >> 4) & 14) / 14f, ((bank[0] >> 8) & 14) / 14f) : null;

    private bool ProjectScenePalette(SessionSnapshot current, List<SessionCommand> completions)
    {
        SelectScenePalette(current);
        if (_scenePalette is not null && current.Story.Wait is FullFadeWait fullFade)
        {
            // Its existing logical service owns all banks. Do not also apply the generic
            // overlay fade to the already transformed scene textures.
            _owner.Modulate = Colors.White;
            if (fullFade.LogicalDone && !fullFade.ActualDone)
                completions.Add(current.Story.EntrySkip is null
                    ? new CompletePresentation(fullFade.Token, fullFade.Kind)
                    : new CompleteSkippedEntryPresentation(fullFade.Token, fullFade.Kind));
            return true;
        }
        if (_scenePalette is not null && current.Story.Wait is not FullFadeWait) _owner.Modulate = Colors.White;
        if (current.Story.Wait is SceneEndWait ended)
        {
            _owner.Modulate = Colors.Black;
            if (_sceneEnd != ended.Token) { _audio.CutMusic(); _sceneEnd = ended.Token; }
            return true;
        }
        if (current.Story.Wait is not ScenePaletteWait palette) return false;
        if (_cue != palette.Token)
        { _gesture = null; _mosaic = null; _storyEffect = null; _shivering = _nodding = false; }
        ActiveCue = "ScenePalette";
        _cue = palette.Token;
        _cueResource = palette.Operation is PulseScenePalette ? "bank-pulse" : "bank-fade";
        if (palette.LogicalDone && !palette.ActualDone)
        {
            completions.Add(current.Story.EntrySkip is null
                ? new CompletePresentation(palette.Token, PresentationCueKind.ScenePalette)
                : new CompleteSkippedEntryPresentation(palette.Token, PresentationCueKind.ScenePalette));
            CompletedCueToken = palette.Token.Value;
            CompletedCueKind = "ScenePalette";
        }
        return true;
    }

    // A completed service can replace the map after Update and before the same frame's Draw.
    // Derive both projections from the snapshot they actually consume.
    private void SelectScenePalette(SessionSnapshot current)
    {
        var display = current.Story.Display;
        if (_kiss is not null && display?.Visibility == FullFadeVisibility.Black) _owner.Modulate = Colors.Black;
        _kiss = current.Story.Wait as EndingKissWait;
        _terrainTint = _kiss is null ? Colors.White : EndingKissView.ColorWord(_kiss.TerrainTint);
        _actorTint = _kiss is null ? Colors.White : EndingKissView.ColorWord(_kiss.ActorTint);
        _specialPalette = display?.Special;
        _specialTick = current.Story.SimulationTick;
        // Scene banks bake darkness into textures with white node modulation.
        // A black map load releases those banks before its first ordinary draw.
        if (_scenePalette is not null && display is { Scene: null, Visibility: FullFadeVisibility.Black })
            _owner.Modulate = Colors.Black;
        _scenePalette = display?.Scene;
        _sceneTerrain = _scenePalette?.Terrain;
        if (_reducedFlash && _scenePalette is { ActorOffset: > 0 }) _sceneTerrain = _scenePalette.Resource.Base;
        if (_reducedFlash && current.Story.Wait is ScenePaletteWait { Operation: PulseScenePalette pulse } storm)
        {
            if (_reducedPulse != storm.Token)
            {
                _reducedPulse = storm.Token;
                _reducedTerrain = Array.AsReadOnly(storm.Previous.Terrain.Select((color, index) =>
                {
                    int target = pulse.Colors[index], result = 0;
                    for (int shift = 0; shift <= 8; shift += 4)
                        result |= ((((color >> shift) & 14) * 3 + ((target >> shift) & 14)) / 4 & 14) << shift;
                    return (ushort)result;
                }).ToArray());
            }
            _sceneTerrain = storm.LogicalDone ? storm.Previous.Terrain : _reducedTerrain;
        }
    }

    internal static void OffsetSprite(Image image, int offset)
    {
        if (offset == 0) return;
        for (int y = 0; y < image.GetHeight(); y++)
            for (int x = 0; x < image.GetWidth(); x++)
            {
                var color = image.GetPixel(x, y);
                image.SetPixel(x, y, new(Math.Clamp(color.R + offset / 7f, 0, 1),
                    Math.Clamp(color.G + offset / 7f, 0, 1), Math.Clamp(color.B + offset / 7f, 0, 1), color.A));
            }
    }
}
