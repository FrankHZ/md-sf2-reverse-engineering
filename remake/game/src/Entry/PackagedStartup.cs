using Godot;
using Environment = System.Environment;

namespace Sf2.Remake.GodotAdapter.Entry;

// The local candidate carries the same reader inputs as the development host.
internal static class PackagedStartup
{
    internal static string StorageBoundary => OS.HasFeature("local_candidate")
        ? System.IO.Path.GetDirectoryName(OS.GetExecutablePath())!
        : System.IO.Path.GetFullPath(System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", ".."));

    internal static Dictionary<string, string> Readers(string gameplay, string entry, string opening, string catalog)
    {
        var paths = new Dictionary<string, string>
        {
            ["SF2_PRIVATE_EXPLORATION_CONTENT"] = Path.Combine(gameplay, "world.json"),
            ["SF2_PRIVATE_BATTLE_SCENE_CONTENT"] = Path.Combine(gameplay, "main-scenes.json"),
            ["SF2_PRIVATE_ENTRY_CONTENT"] = Path.Combine(entry, "entry.json"),
            ["SF2_ENTRY_DISPLAY_CATALOG"] = Path.Combine(entry, "entry.zh-CN.json"),
            ["SF2_DISPLAY_CATALOG"] = Path.Combine(catalog, "world.zh-CN.json"),
            ["SF2_PRIVATE_OPENING_CONTENT"] = Path.Combine(opening, "opening", "opening.json"),
        };
        foreach (string name in new[] { "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
            "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD" })
            paths[name] = Path.Combine(gameplay, "opening-inputs", name + ".json");
        return paths;
    }

    internal static void Configure()
    {
        if (!OS.HasFeature("local_candidate")) return;
        string content = Path.Combine(StorageBoundary, "content");
        foreach (var (name, path) in Readers(content, Path.Combine(content, "entry"), content, content))
            Environment.SetEnvironmentVariable(name, path);
        // Explicit isolated operator namespaces remain supported by the existing store.
        if (string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("SF2_SAVE_ROOT")))
            System.Environment.SetEnvironmentVariable("SF2_SAVE_ROOT", System.IO.Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "Sf2Remake", "saves"));
        if (string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("SF2_SAVE_NAMESPACE")))
            System.Environment.SetEnvironmentVariable("SF2_SAVE_NAMESPACE", "local-candidate");
    }
}
