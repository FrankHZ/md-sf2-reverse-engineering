using System.Collections.ObjectModel;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Content.Scenarios;

public sealed record ExplorationEntityDefinition(EntityRef Entity, MapPosition Position, byte Facing, ushort Speed,
    bool Visible = true, bool Obstruction = false, int? Sprite = null, EntityActionProgram? Actions = null);
public sealed record ExplorationFollowerDefinition(int Flag, int Character, int Sprite);
public sealed record ExplorationAllySprite(int Character, int Sprite, int? JoinedFlag, int? UnjoinedSprite,
    IReadOnlyDictionary<byte, int>? PromotionSprites = null)
{
    public int? PromotedSprite(byte? classId) =>
        classId is { } id && PromotionSprites?.TryGetValue(id, out int sprite) == true ? sprite : null;
    public int ForClass(byte? classId) => PromotedSprite(classId) ?? Sprite;
    internal IEnumerable<int?> ReferencedSprites() =>
        new int?[] { Sprite, UnjoinedSprite }.Concat(PromotionSprites?.Values.Select(sprite => (int?)sprite) ?? []);
}
public sealed record ExplorationPopulation(int AllyCount, int NonAllyStart, int PlayerSprite,
    IReadOnlyList<ExplorationFollowerDefinition> Followers, IReadOnlyList<ExplorationAllySprite>? AllySprites = null);
public sealed record ExplorationDoor(MapPosition Trigger, WorkingMapBlockCopy Copy);
public sealed record ExplorationFlagCopy(int Flag, WorkingMapBlockCopy Copy);
public sealed record ExplorationLayoutEvents(IReadOnlyList<ExplorationDoor> Doors,
    IReadOnlyList<ExplorationFlagCopy> Flags, MapBlockCopyActionTable Roofs);
public sealed class ExplorationRaster
{
    private readonly byte[] _bytes;
    internal ExplorationRaster(int width, int height, string format, byte[] bytes)
    { Width = width; Height = height; Format = format; _bytes = [.. bytes]; }
    public int Width { get; }
    public int Height { get; }
    public string Format { get; }
    public byte[] CopyBytes() => [.. _bytes];
}
public sealed record MapOverlayOffset(int X, int Y);
public sealed record ExplorationViewArea(int MinX, int MinY, int MaxX, int MaxY,
    int ForegroundX, int ForegroundY, int BackgroundX, int BackgroundY,
    int ParallaxAX, int ParallaxAY, int ParallaxBX, int ParallaxBY,
    int AutoscrollAX, int AutoscrollAY, int AutoscrollBX, int AutoscrollBY, int Layer);
// Explicit logical settings inherited from the declared start, never host display preferences.
public sealed record ExplorationTextSettings(byte MessageSpeed, byte MouthControl, ushort ViewSpeed);
public sealed record ExplorationTextFont(IReadOnlyList<byte> AsciiToSymbol, IReadOnlyList<byte> Advances);
public sealed record ExplorationMapMusic(int Field, int Battle);
// Row-major 3x3 source-plane block IDs. -1 marks the outside of the active area.
public readonly record struct BlockNeighborhood(int NW, int N, int NE, int W, int Center, int E, int SW, int S, int SE);
public sealed record ExplorationMapVisual(MapId Map, ExplorationRaster Atlas, int Scale,
    IReadOnlyList<IReadOnlyList<ushort>> Blocks, IReadOnlyList<ExplorationMapMusic> Music,
    IReadOnlyList<ExplorationRaster>? HdBlocks = null,
    IReadOnlyDictionary<BlockNeighborhood, ExplorationRaster>? HdBlockContexts = null,
    MapTileAnimation? TileAnimation = null, ScenePaletteDefinition? ScenePalette = null);
public sealed record ExplorationSpriteVisual(int Sprite, IReadOnlyList<ExplorationRaster> Directions, int? Portrait, int Speech,
    IReadOnlyList<ExplorationRaster>? HdDirections = null,
    IReadOnlyDictionary<string, IReadOnlyList<ExplorationRaster>>? Graphics = null,
    IReadOnlyDictionary<string, IReadOnlyList<ExplorationRaster>>? HdGraphics = null,
    NazcaShipVisual? Composite = null);

public sealed record ShipSpritePart(int X, int Y, int Width, int Height, int SourceX, int SourceY);
public sealed record ShipSpriteProjection(ShipSpritePart Part, int Group, int X, int Y, bool Hidden);

// Finite indexed geometry, not an alternative actor or a hardware sprite interpreter.
public sealed class NazcaShipVisual
{
    private readonly byte[] _indices;
    public int Width { get; }
    public int Height { get; }
    public IReadOnlyList<ShipSpritePart> Parts { get; }
    public IReadOnlyList<ushort> Colors { get; }
    public NazcaShipVisual(int width, int height, IEnumerable<byte> indices,
        IEnumerable<ShipSpritePart> parts, IEnumerable<ushort> colors)
    {
        Width = width; Height = height; _indices = indices.ToArray();
        Parts = Array.AsReadOnly(parts.ToArray()); Colors = Array.AsReadOnly(colors.ToArray());
        if (width is < 1 or > 256 || height is < 1 or > 256 || _indices.Length != width * height ||
            _indices.Any(index => index > 15) || Parts.Count != 18 || Colors.Count != 16 ||
            Colors.Any(color => !Runtime.Exploration.PaletteColorTransition.Valid(color)) ||
            Parts.Any(p => p.Width is < 1 or > 32 || p.Height is < 1 or > 32 ||
                p.X is < -256 or > 256 || p.Y is < -256 or > 256 || p.SourceX < 0 || p.SourceY < 0 ||
                p.SourceX + p.Width > width || p.SourceY + p.Height > height))
            throw new ArgumentException("ship-composite-resource");
    }
    public byte Index(int x, int y) => _indices[y * Width + x];
    public IReadOnlyList<ShipSpriteProjection> Project(byte layer, long tick) =>
        Array.AsReadOnly(Parts.Select((part, i) => new ShipSpriteProjection(part, i / 9,
            part.X - (i < 9 ? 0 : layer), part.Y - (i < 9 ? layer : 0),
            i >= 9 && (tick & 1) == 0)).ToArray());
}
public sealed record PortraitTileChange(byte X, byte Y, byte AlternateX, byte AlternateY);
public sealed record ExplorationPortraitVisual(int Portrait, ExplorationRaster Raster,
    IReadOnlyList<PortraitTileChange>? Eyes = null, IReadOnlyList<PortraitTileChange>? Mouth = null, ExplorationRaster? HdRaster = null);
public sealed class ExplorationAudio
{
    private readonly byte[] _pcm;
    internal ExplorationAudio(int command, int timerB, int sampleRate, int channels, byte[] pcm, string pcmSha256, int? loopBegin, int? loopEnd, int? modernEndStep = null, int? defaultForCommand = null)
    { Command = command; TimerB = timerB; SampleRate = sampleRate; Channels = channels; _pcm = [.. pcm]; PcmSha256 = pcmSha256; LoopBegin = loopBegin; LoopEnd = loopEnd; ModernEndStep = modernEndStep; DefaultForCommand = defaultForCommand; }
    public int Command { get; }
    public int TimerB { get; }
    // Explicit remake presentation choice on this existing finite same-command resource.
    public int? DefaultForCommand { get; }
    public string PcmSha256 { get; }
    public int SampleRate { get; }
    public int Channels { get; }
    public int SampleFrames => _pcm.Length / (Channels * 2);
    public int? LoopBegin { get; }
    public int? LoopEnd { get; }
    // Normalized logical services, never PCM samples, seconds or original VInts.
    public int? ModernEndStep { get; }
    public byte[] CopyPcm() => [.. _pcm];

    public static string SelectCue(IReadOnlyDictionary<string, ExplorationAudio> assets, int command, int? timerB)
    {
        var candidates = assets.Where(pair => pair.Value.Command == command).ToArray();
        if (command < 65)
            return candidates.FirstOrDefault().Key ?? throw new InvalidOperationException("audio-command-unavailable");
        var exact = candidates.Where(pair => pair.Value.TimerB == timerB).ToArray();
        if (exact.Length == 1) return exact[0].Key;
        if (exact.Length > 1) throw new InvalidOperationException("audio-command-ambiguous");
        var defaults = candidates.Where(pair => pair.Value.DefaultForCommand == command).ToArray();
        if (defaults.Length == 1) return defaults[0].Key;
        if (defaults.Length > 1) throw new InvalidOperationException("audio-command-ambiguous");
        var finite = candidates.Where(pair => pair.Value.LoopBegin is null).ToArray();
        return finite.Length switch
        {
            1 => finite[0].Key,
            0 => throw new InvalidOperationException("audio-command-unavailable"),
            _ => throw new InvalidOperationException("audio-command-ambiguous"),
        };
    }
}
public sealed record ExplorationVisuals(IReadOnlyDictionary<MapId, ExplorationMapVisual> Maps,
    IReadOnlyDictionary<int, ExplorationSpriteVisual> Sprites, IReadOnlyDictionary<int, ExplorationPortraitVisual> Portraits,
    IReadOnlyDictionary<string, ExplorationAudio> Audio,
    IReadOnlyDictionary<string, ExplorationRaster>? ChurchMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? FieldMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? IdentityIcons = null,
    IReadOnlyDictionary<string, ExplorationRaster>? ItemMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? ShopMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? HdIdentityIcons = null,
    IReadOnlyDictionary<string, ExplorationRaster>? HdChurchMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? HdFieldMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? HdItemMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? HdShopMenu = null,
    EndingKissPicture? EndingKiss = null, EndingCreditsDefinition? EndingCredits = null, EndingWitchDefinition? EndingWitch = null,
    IReadOnlyDictionary<string, ExplorationRaster>? CaravanMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? DepotMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? HdCaravanMenu = null,
    IReadOnlyDictionary<string, ExplorationRaster>? HdDepotMenu = null);
public enum ExplorationEventKind { Step, Interact, Warp, SourceZone, UseItem }
public sealed record ExplorationEvent(ExplorationEventKind Kind, int? X, int? Y,
    EntityRef? Entity, ProgramLocation? Program, MapId? DestinationMap = null,
    MapPosition? Destination = null, byte Facing = 0, ushort? RequiredMarker = null,
    int? RequiredFlag = null, bool RequiredFlagValue = true, byte? EntityFlags = null, MapLoadMode LoadMode = MapLoadMode.Rebuild,
    EntityActionProgram? SourceInit = null, string? Unavailable = null, byte? Item = null, byte? ItemFacing = null,
    bool RetainDestinationX = false, bool RetainDestinationY = false)
{
    public bool RequiresPartyItem { get; init; }
}
public sealed record ExplorationBattleRoute(string Encounter, int? UnlockedFlag, int? CompletedFlag,
    int? IntroFlag, ProgramLocation? BeforeProgram, ProgramLocation? StartProgram, ProgramLocation? LoadProgram = null,
    ExplorationOutcomeRoute? Outcome = null, int? TriggerX = null, int? TriggerY = null, bool Unavailable = false,
    byte? RepeatUpgradeLevel = null, ResetAfterBonusRoute? ResetAfterBonus = null)
{
    public bool MatchesPosition(MapPosition? position) =>
        (TriggerX is null || TriggerX == position?.X) && (TriggerY is null || TriggerY == position?.Y);
}
public sealed record ResetAfterBonusRoute(ProgramLocation After, ProgramLocation Defeated, ProgramLocation Defeat,
    int JoinMember, IReadOnlyDictionary<MapId, Runtime.Exploration.FieldReturnAnchor> Savepoints)
{
    public int BoardArea { get; internal init; }
}

public sealed record ExplorationOutcomeRoute(ProgramLocation AfterProgram, int JoinMember,
    ProgramLocation DefeatedProgram, ProgramLocation DefeatProgram, ProgramLocation ReturnProgram, MapId BattleMap, byte VictoryFacing,
    MapId EgressMap, MapPosition EgressPosition, byte EgressFacing, MapPosition? BattleOrigin = null, bool PaidRetreat = false, MapId? CompletedDefeatMap = null,
    IReadOnlyDictionary<int, MapPosition>? DeathPositions = null, bool DefeatedScene = false, bool FixedEgress = false);

// The source compares the LONG containing palette colors 2 and 3. These are
// logical CRAM words, independent of the host's rendered brightness.
public sealed record PalettePair(ushort Color2, ushort Color3)
{
    public bool Valid => (Color2 & ~0xEEE) == 0 && (Color3 & ~0xEEE) == 0;
    public bool Black => Color2 == 0 && Color3 == 0;
    public bool White => Color2 == 0xEEE && Color3 == 0xEEE;
}
public enum FullFadeVisibility { Black, BaseRestored, Transitioning, White }
public sealed record ExplorationDisplay(byte Period, PalettePair Base, PalettePair Current, FullFadeVisibility Visibility,
    Runtime.Exploration.PaletteColorTransition? Colors = null, Runtime.Exploration.ScenePaletteState? Scene = null,
    Runtime.Exploration.SpecialPaletteState? Special = null);

internal readonly record struct FieldMapBody(MapId Map, MapSetupId? Setup);

// The battle loader places a local copy at (0,0) inside the field map's working storage.
public sealed record BattleSceneMapCopy(WorkingMapLayout Field, WorkingMapLayout Installed, int Width, int Height)
{
    // The explicit load reads working storage inside the installed copy, even where
    // the source and destination rectangles overlap. Outside it the field remains in place.
    internal bool StartsInField(int planeX, int planeY) => planeX >= Width * 384 || planeY >= Height * 384;

    public WorkingMapLayout FieldWithSceneEdits(WorkingMapLayout current)
    {
        if (current == Installed) return Field;
        if (current.BlankBlockZero) return current;
        var words = current.Words.ToArray();
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (current[x, y] == Installed[x, y])
                    words[y * WorkingMapLayout.ColumnCount + x] = Field[x, y];
        return current.WithWords(words);
    }
}

public sealed class ExplorationMapDefinition
{
    internal ExplorationMapDefinition(MapId map, WorkingMapLayout layout, OriginalMapTraversal traversal,
        IEnumerable<ExplorationEntityDefinition> entities, IEnumerable<ExplorationEvent> events,
        ProgramLocation? onLoad = null, ExplorationBattleRoute? battle = null, ProgramLocation? inputProgram = null, MapSetupRoute? setup = null,
        ExplorationPopulation? population = null, ExplorationLayoutEvents? layoutEvents = null, IEnumerable<MapOverlayOffset>? overlays = null,
        IEnumerable<WriteFlag>? entryFlags = null, PalettePair? basePalette = null, IEnumerable<ExplorationViewArea>? viewAreas = null,
        IEnumerable<ExplorationSetupDefinition>? setups = null, IEnumerable<ExplorationBattleRoute>? battles = null,
        CaravanDefinition? caravan = null, FieldSearchDefinition? search = null)
    {
        Caravan = caravan; Search = search;
        Map = map; Layout = layout; Traversal = traversal; Entities = Array.AsReadOnly(entities.ToArray());
        Events = Array.AsReadOnly(events.ToArray()); OnLoad = onLoad;
        Battles = Array.AsReadOnly((battles ?? (battle is null ? [] : new[] { battle })).ToArray());
        InputProgram = inputProgram; Setup = setup; Population = population; LayoutEvents = layoutEvents;
        OverlayOffsets = Array.AsReadOnly((overlays ?? traversal.ActiveAreas.Select(_ => new MapOverlayOffset(0, 0))).ToArray());
        EntryFlags = Array.AsReadOnly((entryFlags ?? []).ToArray());
        BasePalette = basePalette; ViewAreas = Array.AsReadOnly((viewAreas ?? []).ToArray());
        Setups = new ReadOnlyDictionary<MapSetupId, ExplorationSetupDefinition>((setups ?? []).ToDictionary(value => value.Id));
    }

    // Only the content reader can establish this after checking the complete setup family.
    internal bool SceneOnly { get; init; }
    private bool BonusFieldBound { get; set; }

    internal ExplorationMapDefinition WithBonusField()
    {
        var field = (ExplorationMapDefinition)MemberwiseClone();
        field.BonusFieldBound = true;
        return field;
    }

    internal void RequireField(IReadOnlyList<int> flags, string field = "map")
    {
        if (SceneOnly) throw new BattleRuleException("scene-only-map", field, true);
        if (Battle?.ResetAfterBonus is null) return;
        if (!BonusFieldBound) throw new BattleRuleException("board-only-map", field, true);
        if (Battle.UnlockedFlag is { } unlock && flags.Contains(unlock))
            throw new BattleRuleException("unsupported-field-bonus", field, true);
    }

    private MapSetupId? BoundSetup { get; init; }
    internal FieldMapBody Body => new(Map, BoundSetup ?? Setup?.DefaultSetup);
    public BattleSceneMapCopy? BattleSceneCopy { get; private set; }

    internal ExplorationMapDefinition WithBattleSceneCopy(BattleSceneMapCopy copy)
    {
        var scene = (ExplorationMapDefinition)MemberwiseClone();
        scene.BattleSceneCopy = copy;
        return scene;
    }

    private IReadOnlyList<ExplorationViewArea>? SceneSourceAreas { get; set; }
    internal bool HasBattleSceneArea => SceneSourceAreas is not null;
    public Runtime.Exploration.FieldReturnAnchor? ChurchSavepoint { get; init; }
    public CaravanDefinition? Caravan { get; }
    public FieldSearchDefinition? Search { get; }
    public MapId Map { get; }
    public WorkingMapLayout Layout { get; }
    public OriginalMapTraversal Traversal { get; }
    public IReadOnlyList<ExplorationEntityDefinition> Entities { get; }
    public IReadOnlyList<ExplorationEvent> Events { get; }
    public ProgramLocation? OnLoad { get; }
    public ProgramLocation? InputProgram { get; }
    public MapSetupRoute? Setup { get; }
    public ExplorationPopulation? Population { get; }
    public ExplorationLayoutEvents? LayoutEvents { get; }
    public IReadOnlyList<MapOverlayOffset> OverlayOffsets { get; }
    public ExplorationBattleRoute? Battle => Battles.FirstOrDefault();
    public IReadOnlyList<ExplorationBattleRoute> Battles { get; }
    public IReadOnlyList<WriteFlag> EntryFlags { get; }
    public PalettePair? BasePalette { get; }
    public IReadOnlyList<ExplorationViewArea> ViewAreas { get; private set; }
    public IReadOnlyDictionary<MapSetupId, ExplorationSetupDefinition> Setups { get; }

    internal ExplorationMapDefinition WithBattleSceneArea(MapPosition camera, int width, int height)
    {
        var areas = ViewAreas.ToArray();
        var (index, _) = SelectSceneArea(camera);
        areas[index] = areas[index] with { MinX = 0, MinY = 0, MaxX = width - 1, MaxY = height - 1 };
        var scene = (ExplorationMapDefinition)MemberwiseClone();
        scene.SceneSourceAreas = SceneSourceAreas ?? ViewAreas;
        scene.ViewAreas = Array.AsReadOnly(areas);
        return scene;
    }

    internal (int Index, ExplorationViewArea Source) SelectSceneArea(MapPosition camera)
    {
        var areas = SceneSourceAreas ?? ViewAreas;
        for (int index = 0; index < areas.Count; index++)
        {
            var area = areas[index];
            if (ContainsSceneOrigin(area, camera)) return (index, area);
        }
        throw new BattleRuleException("field-view-area", "program.map", true);
    }

    internal static bool ContainsSceneOrigin(ExplorationViewArea area, MapPosition camera) =>
        camera.X >= area.MinX && camera.X <= area.MaxX && camera.Y >= area.MinY && camera.Y <= area.MaxY;

    internal MapSetupId? SelectedSetup(IReadOnlyList<int> flags) => Setup is null ? null :
        MapSetupSelector.Select(Setup, Setup.DefaultSetup,
            flag => flags.Contains(int.Parse(flag.Value, System.Globalization.CultureInfo.InvariantCulture)));

    internal ExplorationMapDefinition SelectSetup(IReadOnlyList<int> flags)
    {
        return BindSetup(Setup is null ? Body.Setup : SelectedSetup(flags));
    }

    internal ExplorationMapDefinition BindSetup(MapSetupId? selected)
    {
        if (selected == Body.Setup) return this;
        if (selected is null || Setup is null || !Setups.TryGetValue(selected, out var content))
            throw new BattleRuleException("map-setup", selected?.Value ?? Map.Value, true);
        return new(Map, Layout, Traversal, content.Entities, content.Events, content.OnLoad, Battle,
            content.InputProgram, population: content.Population, layoutEvents: LayoutEvents, overlays: OverlayOffsets,
            entryFlags: EntryFlags, basePalette: BasePalette, viewAreas: ViewAreas, battles: Battles, caravan: Caravan,
            search: content.Search) { BoundSetup = selected, BonusFieldBound = BonusFieldBound, ChurchSavepoint = ChurchSavepoint };
    }
}

public sealed record ExplorationSetupDefinition(MapSetupId Id, IReadOnlyList<ExplorationEntityDefinition> Entities,
    IReadOnlyList<ExplorationEvent> Events, ProgramLocation? OnLoad, ProgramLocation? InputProgram,
    ExplorationPopulation Population, FieldSearchDefinition? Search = null);

public sealed class ExplorationProvenance
{
    internal ExplorationProvenance(string repository, string commit, string romSha256,
        IEnumerable<EncounterSource> sources, string controlledBoundary)
    { Repository = repository; Commit = commit; RomSha256 = romSha256;
        Sources = Array.AsReadOnly(sources.ToArray()); ControlledBoundary = controlledBoundary; }
    public string Repository { get; }
    public string Commit { get; }
    public string RomSha256 { get; }
    public IReadOnlyList<EncounterSource> Sources { get; }
    public string ControlledBoundary { get; }
    internal Runtime.Persistence.SaveComposition? Composition { get; init; }
}

public enum ExplorationTextTokenKind { Literal, Newline, MemberName, Wait1, Wait2, Unsupported, Delay1, ClassName, Clear, Delay3, ItemName, Delay2 }
public sealed record ExplorationTextToken(ExplorationTextTokenKind Kind, string Value, int? Member = null);

public sealed class ExplorationDefinition
{
    internal ExplorationDefinition(IEnumerable<ExplorationMapDefinition> maps, IEnumerable<StoryProgram> programs, IEnumerable<KeyValuePair<int, string>>? texts = null, ExplorationProvenance? provenance = null, MapPartyFlagLayout? partyFlags = null, ExplorationVisuals? visuals = null, IEnumerable<string>? memberNames = null,
        IEnumerable<KeyValuePair<int, IReadOnlyList<ExplorationTextToken>>>? textTokens = null, ExplorationTextFont? textFont = null)
    {
        Provenance = provenance; PartyFlags = partyFlags; Visuals = visuals; TextFont = textFont;
        MemberNames = Array.AsReadOnly((memberNames ?? []).ToArray());
        Texts = new ReadOnlyDictionary<int, string>((texts ?? []).ToDictionary(pair => pair.Key, pair => pair.Value));
        TextTokens = new ReadOnlyDictionary<int, IReadOnlyList<ExplorationTextToken>>((textTokens ?? [])
            .ToDictionary(pair => pair.Key, pair => (IReadOnlyList<ExplorationTextToken>)Array.AsReadOnly(pair.Value.ToArray())));
        Maps = new ReadOnlyDictionary<MapId, ExplorationMapDefinition>(maps.ToDictionary(map => map.Map));
        Programs = new ReadOnlyDictionary<string, StoryProgram>(programs.ToDictionary(program => program.Id, StringComparer.Ordinal));
    }
    internal int GameplayRevision { get; init; } = 1;
    public IReadOnlyList<FieldGuidanceRule> Guidance { get; internal set; } = [];
    public ExplorationTextFont? TextFont { get; }
    public IReadOnlyDictionary<int, string> Texts { get; }
    public IReadOnlyDictionary<int, IReadOnlyList<ExplorationTextToken>> TextTokens { get; }
    public IReadOnlyList<string> MemberNames { get; }
    public ExplorationProvenance? Provenance { get; }
    public MapPartyFlagLayout? PartyFlags { get; }
    public ExplorationVisuals? Visuals { get; }
    public IReadOnlyDictionary<MapId, ExplorationMapDefinition> Maps { get; }
    public IReadOnlyDictionary<string, StoryProgram> Programs { get; }
}

public sealed class ExplorationStartInput
{
    public ExplorationStartInput(MapId map, EntityRef player, MapPosition position, byte facing, ushort speed,
        IEnumerable<int> flags, BattleStartInput party, ProgramLocation? entryProgram = null,
        IEnumerable<ExplorationEntityStartPhase>? entityPhases = null, ExplorationDisplay? display = null, ExplorationTextSettings? textSettings = null,
        short? stepCounter = null, MapId? egressMap = null)
    { Map = map; Player = player; Position = position; Facing = facing; Speed = speed;
        Flags = Array.AsReadOnly(flags.ToArray()); Party = party; EntryProgram = entryProgram;
        EntityPhases = Array.AsReadOnly((entityPhases ?? []).ToArray()); Display = display; TextSettings = textSettings;
        StepCounter = stepCounter; EgressMap = egressMap; }
    public MapId Map { get; }
    public EntityRef Player { get; }
    public MapPosition Position { get; }
    public byte Facing { get; }
    public ushort Speed { get; }
    public IReadOnlyList<int> Flags { get; }
    public BattleStartInput Party { get; }
    public ProgramLocation? EntryProgram { get; }
    public IReadOnlyList<ExplorationEntityStartPhase> EntityPhases { get; }
    public ExplorationDisplay? Display { get; }
    public ExplorationTextSettings? TextSettings { get; }
    public short? StepCounter { get; }
    public MapId? EgressMap { get; }
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
public sealed record ExplorationEntityStartPhase(EntityRef Entity, int Slot, int ActionCursor, byte NextWaitTicks,
    bool WaitingForMotion, EntityMotionState Motion);
public sealed record ExplorationReadAccepted(ScenarioDefinition Definition, ExplorationStartInput Start) : ScenarioReadResult;
