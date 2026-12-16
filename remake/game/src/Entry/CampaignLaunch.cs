using System.Globalization;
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
        if (pins is null && request is null) return null;
        if (pins is null || !Godot.OS.HasFeature("local_candidate") || selection is not null)
            return Error("unsupported-mod-launch", "Launch a reviewed candidate or remove --mod.");
        if (options.Keys.Any(key => key is "--authored-package" or "--private-battle-start" or "--private-exploration-start"))
            return Error("conflicting-startup-options", "Choose a campaign entry for this build.");

        // Explicit files bypass the ordinary profile store's installation boundary.
        foreach (var (key, value) in options)
        {
            if (key is "--mod" or "--opening-act") continue;
            string relative = Path.GetRelativePath(startup.StorageBoundary, value);
            if (!Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(@"..\", StringComparison.Ordinal))
                return Error("conflicting-startup-path", "Keep settings, starts and saves outside the installation.");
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
        selection = new(world, world, pins.Value.Base, Path.Combine(startup.StorageBoundary, "mods"),
            pins.Value.Mod, releases);
        return selection.CheckBase()?.Failure;
    }

    private static SessionFailure Error(string code, string action) =>
        new(SessionFailureKind.ContentError, code, "mods.selection", action);
}
