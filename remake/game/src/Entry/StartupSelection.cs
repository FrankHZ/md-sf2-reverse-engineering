namespace Sf2.Remake.GodotAdapter.Entry;

internal sealed class StartupSelection
{
    private static readonly string[] ReaderRoles = [
        "SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_PRIVATE_ENTRY_CONTENT", "SF2_ENTRY_DISPLAY_CATALOG", "SF2_DISPLAY_CATALOG",
        "SF2_PRIVATE_CONTROLLED_START", "SF2_PRIVATE_BATTLEFIELD_CONTENT", "SF2_PRIVATE_OPENING_CONTENT"
    ];
    private static readonly string[] Roles = [
        .. ReaderRoles, "SF2_SAVE_ROOT", "SF2_SAVE_NAMESPACE", "SF2_DEBUG_PORT", "SF2_DEBUG_BACKGROUND_CLOCK"
    ];
    private readonly Dictionary<string, string> _paths = Roles.ToDictionary(key => key,
        key => Environment.GetEnvironmentVariable(key) ?? "", StringComparer.Ordinal);
    internal string this[string role] => _paths[role];

    internal bool MatchesDebugReaders(Dictionary<string, string> expected) =>
        expected.Count == ReaderRoles.Length && ReaderRoles.All(key =>
            expected.TryGetValue(key, out var path) && path is not null &&
            path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar) ==
            this[key].Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar));

    internal string StorageBoundary { get; } = PackagedStartup.StorageBoundary;
    internal bool HasProfile => Path.IsPathFullyQualified(this["SF2_SAVE_ROOT"]) &&
        !string.IsNullOrWhiteSpace(this["SF2_SAVE_NAMESPACE"]);
}
