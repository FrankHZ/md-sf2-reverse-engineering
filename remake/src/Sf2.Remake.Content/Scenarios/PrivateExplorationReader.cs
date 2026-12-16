using System.Text.Json;
using System.Text.RegularExpressions;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

// A prepared private world and separately declared party are admitted once. Runtime never rereads them.
public sealed class PrivateExplorationReader : IScenarioSource
{
    private readonly string path;
    private readonly string? startPath;
    private readonly IScenarioSource? partySource;
    private readonly PrivateBattleContentReader? newGame;
    private readonly bool initializeParty;
    private readonly FrozenCampaignSelection? selection;
    public PrivateExplorationReader(string path, string startPath, IScenarioSource partySource)
    { this.path = path; this.startPath = startPath; this.partySource = partySource; }
    internal PrivateExplorationReader(string path, PrivateBattleContentReader newGame, bool initializeParty = true,
        string? startPath = null, FrozenCampaignSelection? selection = null)
    {
        this.path = path; this.newGame = newGame; this.initializeParty = initializeParty;
        this.selection = selection; this.startPath = startPath;
    }

    public static PrivateExplorationReader CampaignStart(string worldPath, string startPath, string placementPath,
        string scenePath, string terrainPath, string staticPath, string enemyPath, string goldPath, string? battleSceneContentPath,
        FrozenCampaignSelection? selection = null)
        => new(worldPath, new PrivateBattleContentReader(placementPath, scenePath, terrainPath, staticPath, enemyPath, goldPath,
            0x90430000, 0x8c340000, battleSceneContentPath), startPath: startPath, selection: selection);

    public ScenarioReadResult Read()
    {
        string stage = "base";
        ScenarioReadRejected Failure(string code, string field) =>
            Rejected(code, selection is null ? field : $"mods.{stage}.{field}");
        try
        {
            // The selected gameplay path remains the anchor for encounters and visuals.
            if (selection?.Rejection is { } rejectedSelection) return rejectedSelection;
            string input = selection?.BasePath ?? path;
            Require(new FileInfo(input).Length <= 128 * 1024 * 1024, "document-size", "world");
            byte[] bytes = File.ReadAllBytes(input);
            Require(bytes.Length <= 128 * 1024 * 1024, "document-size", "world");
            selection?.Verify(path, bytes);
            var admission = selection?.Admission;
            var mod = admission?.Delta;
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32 });
            var root = document.RootElement;
            ObjectOptional(root, "private-world", "encounters", ["formatVersion", "profile", "package", "provenance", "world"]);
            var world = root.GetProperty("world");
            int version = Number(root, "formatVersion", 1, 2);
            if (selection is not null)
                Require(version == 2 && Id(root, "package") == "private-battle01-to-battle02" &&
                    Number(world, "gameplayRevision", 1, int.MaxValue) == 4, "base-mismatch", "world");
            var rows = new EffectiveFieldRows(world);
            if (mod is { } delta)
            {
                stage = $"compose.{PrivateVoyageMod.Voyage}";
                PrivateVoyageMod.Apply(rows, delta);
                Require(world.TryGetProperty("presentation", out _), "voyage-donors", "voyage.terrain");
            }
            stage = "items";
            byte[] fieldItems = version == 2 ? PrivateBattleContentReader.FieldItems(rows).Distinct().ToArray() : [];
            stage = "party";
            var party = partySource is PrivateBattleScenarioReader controlledParty ? controlledParty.Read(fieldItems) : partySource?.Read();
            if (party is ScenarioReadRejected rejected) return rejected;
            if (newGame is not null)
            {
                Require(world.TryGetProperty("growth", out var growth), "initial-growth-required", "world.growth");
                newGame.SelectOpening(growth, fieldItems);
                party = newGame.Read();
            }
            Require(party is ScenarioReadAccepted { Definition.PrivateDefinitions: not null }, "private-party-required", "party");
            var admitted = (ScenarioReadAccepted)party!;
            stage = "encounters";
            if (root.TryGetProperty("encounters", out var encounters))
                admitted = PrivateWorldEncounterReader.Read(encounters, path, admitted, newGame, fieldItems);
            stage = "provenance";
            Require(Text(root, "profile") == "private-local-controlled-start", "profile", "profile");
            var provenance = root.GetProperty("provenance");
            Object(provenance, "provenance", "repository", "commit", "romSha256", "sources", "controlledBoundary");
            var expected = admitted.Definition.PrivateDefinitions!.Encounter.PlacementSource;
            Require(Text(provenance, "repository") == expected.Repository && Text(provenance, "commit") == expected.Commit,
                "world-source-identity", "provenance");
            Require(Regex.IsMatch(Text(provenance, "romSha256"), "^[A-Fa-f0-9]{64}$", RegexOptions.CultureInvariant),
                "source-digest", "provenance.romSha256");
            Require(admitted.Definition.PrivateDefinitions!.EnemyGold.Values.All(gold =>
                string.Equals(gold.RomSha256, Text(provenance, "romSha256"), StringComparison.OrdinalIgnoreCase)),
                "world-rom-identity", "provenance.romSha256");
            Require(!string.IsNullOrWhiteSpace(Text(provenance, "controlledBoundary")), "controlled-provenance", "provenance");
            var paths = new HashSet<string>(StringComparer.Ordinal);
            var sources = new List<EncounterSource>();
            foreach (var source in Array(provenance, "sources"))
            {
                Object(source, "source", "path", "sha256");
                string relative = Text(source, "path");
                Require(!string.IsNullOrWhiteSpace(relative) && !Path.IsPathRooted(relative) && !relative.Split('/', '\\').Contains("..") && paths.Add(relative),
                    "source-path", "provenance.sources");
                Require(Regex.IsMatch(Text(source, "sha256"), "^[A-Fa-f0-9]{64}$", RegexOptions.CultureInvariant),
                    "source-digest", "provenance.sources");
                sources.Add(new(expected.Repository, expected.Commit, relative, Text(source, "sha256")));
            }
            Require(paths.Count > 0, "source-required", "provenance.sources");
            using var startDocument = startPath is not null
                ? JsonDocument.Parse(File.ReadAllBytes(startPath), new JsonDocumentOptions { MaxDepth = 16 }) : null;
            JsonElement start;
            string startBoundary = "Product New Game; no controlled checkpoint supplied.";
            if (startDocument is not null)
            {
                var controlled = startDocument.RootElement;
                Object(controlled, "controlled-exploration-start", "formatVersion", "controlledBoundary", "start");
                _ = Number(controlled, "formatVersion", 1, 1);
                Require(!string.IsNullOrWhiteSpace(Text(controlled, "controlledBoundary")), "controlled-provenance", "start");
                start = controlled.GetProperty("start");
                Require(newGame is null || start.TryGetProperty("textSettings", out _),
                    "campaign-start-text-settings", "start.textSettings");
                startBoundary = Text(controlled, "controlledBoundary");
            }
            else start = PrivateBattleContentReader.Start();
            void SetStage(string phase) => stage = mod is null ? phase : $"{phase}.{PrivateVoyageMod.Voyage}";
            SetStage("world");
            var result = ExplorationContentReader.Read(Id(root, "package"), world, start, admitted,
                new(expected.Repository, expected.Commit, Text(provenance, "romSha256"), sources, Text(provenance, "controlledBoundary") + " Start: " + startBoundary)
                { Composition = admission?.Composition },
                worldDirectory: Path.GetDirectoryName(Path.GetFullPath(path)), rows: rows, setStage: selection is null ? null : SetStage);
            stage = "start";
            if (result.Definition.Exploration!.Visuals is { } visuals)
                foreach (var scene in result.Definition.EncounterScenes.Values)
                    if (scene.FieldDeath is { } field)
                        Require((newGame is null || admitted.Definition.PrivateDefinitions.Allies.Keys.All(id => field.AllySprites.ContainsKey(id))) &&
                            field.AllySprites.Values.All(visuals.Sprites.ContainsKey) &&
                            (scene.Species?.Values.All(value => value.MapSprite == 254 || visuals.Sprites.ContainsKey(value.MapSprite)) ?? true) &&
                            field.EnemySprites.Values.All(sprite => sprite == 254 || visuals.Sprites.ContainsKey(sprite)) &&
                            (field.Neutrals is null || field.Neutrals.All(neutral => visuals.Sprites.ContainsKey(neutral.Sprite))),
                            "field-actor-resource-unavailable", "world.presentation.sprites");
            return newGame is null ? result : initializeParty
                ? newGame.Initialize(result, startDocument is null ? null : startBoundary)
                : newGame.Definitions(result);
        }
        catch (AdmissionIssue error)
        {
            var failure = error.Failure;
            return new ScenarioReadRejected(selection is null || failure.Field.StartsWith("mods.", StringComparison.Ordinal)
                ? failure : failure with { Field = $"mods.{stage}.{failure.Field}" });
        }
        catch (BattleRuleException error)
        { return new ScenarioReadRejected(new(error.Unsupported ? SessionFailureKind.UnsupportedCapability : SessionFailureKind.ContentError,
            error.Code, selection is null ? error.Field : $"mods.{stage}.{error.Field}", error.Code.Replace('-', ' '))); }
        catch (IOException) { return Failure("content-read", "world"); }
        catch (UnauthorizedAccessException) { return Failure("content-read", "world"); }
        catch (JsonException) { return Failure("json-syntax", "world"); }
        catch (PrivateBattleEncounterReader.EncounterReadException error)
        { return Failure("private-definition-input", error.Diagnostic.Field); }
        catch (InvalidOperationException) { return Failure("invalid-definition", "world"); }
        catch (KeyNotFoundException) { return Failure("missing-definition-field", "world"); }
        catch (FormatException) { return Failure("invalid-definition-field", "world"); }
        catch (ArgumentException) { return Failure("invalid-input-selection", "world"); }
    }
}
