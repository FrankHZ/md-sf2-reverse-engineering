using System.Globalization;
using System.Text.Json;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Content.Scenarios;

namespace Sf2.Remake.GodotAdapter.Entry;

internal static partial class CampaignLaunch
{
    // Only the reviewed export's disposable project implements this method.
    static partial void Bind(ref (string Base, string Mod)? pins);

    internal static SessionFailure? Resolve(StartupSelection startup, Dictionary<string, string> options,
        ref FrozenCampaignSelection? selection)
    {
        (string Base, string Mod)? pins = null;
        Bind(ref pins);
        string? request = options.GetValueOrDefault("--mod");
        bool packaged = Godot.OS.HasFeature("local_candidate");
        bool standalone = options.Keys.Any(key => key is "--authored-package" or "--private-battle-start" or "--private-exploration-start");
        string modRoot = Path.Combine(startup.StorageBoundary, "mods");
        if (!packaged && !standalone && selection is null && startup["SF2_PRIVATE_EXPLORATION_CONTENT"].Length != 0)
        {
            try
            {
                (pins, modRoot) = DevelopmentInputs(startup);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or
                JsonException or ArgumentException or NotSupportedException)
            {
                return Error("private-input-selection", "Restore the registered campaign and its reviewed configuration.");
            }
        }
        if (pins is null && request is null) return null;
        if (pins is null || selection is not null)
            return Error("unsupported-mod-launch", "Launch the reviewed campaign or remove --mod.");
        if (standalone)
            return Error("conflicting-startup-options", "Choose a campaign entry for this build.");

        // Explicit files bypass the ordinary profile store's installation boundary.
        if (packaged)
        {
            foreach (var (key, value) in options)
            {
                if (key is "--mod" or "--opening-act") continue;
                string relative = Path.GetRelativePath(startup.StorageBoundary, value);
                if (!Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(@"..\", StringComparison.Ordinal))
                    return Error("conflicting-startup-path", "Keep settings, starts and saves outside the installation.");
            }
        }

        FieldModRelease[] releases = [];
        if (request is not null)
        {
            int at = request.IndexOf('@');
            if (at is < 1 or > 64 || at + 1 == request.Length || request[at + 1] == '0' ||
                !int.TryParse(request.AsSpan(at + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int version))
                return Error("invalid-release", "Use --mod id@version with a positive decimal version.");
            releases = [new(request[..at], version)];
        }
        string world = startup["SF2_PRIVATE_EXPLORATION_CONTENT"];
        selection = new(world, world, pins.Value.Base, modRoot,
            pins.Value.Mod, releases);
        return selection.CheckBase()?.Failure;
    }

    private static ((string Base, string Mod)? Pins, string ModRoot) DevelopmentInputs(StartupSelection startup)
    {
        const string epilogue = "campaign-ending-epilogue-caravan-icons-v1";
        const string hd = "campaign-ending-hd-v1";
        const string catalog = "campaign-zh-cn-ending-village-v1";
        string root = Environment.GetEnvironmentVariable("SF2_SHARED_INPUT_ROOT") ?? "";
        if (!Path.IsPathFullyQualified(root)) throw new IOException();
        string media = Path.Combine(Path.GetFullPath(root), "media");
        bool Matches(string gameplay, string display) => PackagedStartup.Readers(Path.Combine(media, "gameplay", gameplay),
            Path.Combine(media, "entry", "witch-v1"), Path.Combine(media, "opening", "hd-staged-v1"),
            Path.Combine(media, "display-catalog", display)).All(pair =>
                Path.IsPathFullyQualified(startup[pair.Key]) &&
                Path.GetFullPath(startup[pair.Key]).Equals(pair.Value, StringComparison.OrdinalIgnoreCase));

        if (Matches("campaign-ending-tunnel-v1", "campaign-zh-cn-ending-tunnel-v1")) return (null, "");
        string current = epilogue;
        if (Matches(hd, catalog)) current = hd;
        else if (!Matches(epilogue, catalog)) throw new IOException();

        // Resolve only the registered media junction. Mod admission rejects directory aliases below it.
        string canonical = Directory.ResolveLinkTarget(media, true)?.FullName ?? media;
        using var config = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(canonical, "reviews", current, "pins.json")));
        var values = config.RootElement;
        if (values.ValueKind != JsonValueKind.Object || values.EnumerateObject().Count() != 2) throw new JsonException();
        string Pin(string name) => values.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String &&
            value.GetString() is { Length: 64 } hex && hex.All(char.IsAsciiHexDigit) ? hex : throw new JsonException();
        return ((Pin("baseSha256"), Pin("modSha256")), Path.Combine(canonical, "mods", "continuous-voyage-4"));
    }

    private static SessionFailure Error(string code, string action) =>
        new(SessionFailureKind.ContentError, code, "mods.selection", action);
}
