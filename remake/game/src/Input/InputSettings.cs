using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sf2.Remake.GodotAdapter.Input;

internal sealed record ActionBinding(string[] Keys, string[] Buttons, string[] Axes);

// Product settings only; gameplay never reads device bindings or reveal timing.
internal sealed class InputSettings
{
    private static readonly double[] AccelerationMultipliers = [1.5, 2, 2.5, 3];
    private string _language = "en";
    private bool _hasLanguage;

    public required int FormatVersion { get; set; }
    public string ConfirmCancel { get; set; } = "standard";
    public bool RunInBackground { get; set; }
    public bool ReducedFlash { get; set; }
    public bool BattleAnimations { get; set; } = true;
    public string Language
    {
        get => _language;
        set { _language = value; _hasLanguage = true; }
    }
    public int MusicVolume { get; set; } = 100;
    public int SystemEffectsVolume { get; set; } = 100;
    public int BattleEffectsVolume { get; set; } = 100;
    public string GraphicsMode { get; set; } = "original";
    public bool ModernGuidance { get; set; } = true;
    public double AccelerationMultiplier { get; set; } = AccelerationMultipliers[0];
    public bool ShowDebugDiagnostics { get; set; }
    public bool DebugAutoVictory { get; set; }
    public string TextMode { get; set; } = "instant";
    public double CharactersPerSecond { get; set; } = 40;
    public bool SuppressBattleHitCoinMessages { get; set; }
    public Dictionary<string, ActionBinding> Bindings { get; set; } = [];

    // Format 1 can still contain this boolean. The setter validates its type on read.
    [JsonInclude, JsonPropertyName("largeText")]
    private bool RetiredLargeText { set { } }

    internal static InputSettings Load(string? path)
    {
        var settings = path is null ? new InputSettings { FormatVersion = 1 } :
            Parse(System.IO.File.ReadAllBytes(path));
        Validate(settings);
        return settings;
    }

    internal static InputSettings Parse(byte[] bytes, string defaultLanguage = "en")
    {
        var settings = JsonSerializer.Deserialize<InputSettings>(bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? bytes.AsSpan(3) : bytes.AsSpan(), new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            }) ?? throw new ArgumentException("Settings must be an object.");
        if (!settings._hasLanguage) settings.Language = defaultLanguage;
        Validate(settings);
        return settings;
    }

    internal static void Validate(InputSettings settings)
    {
        if (settings.FormatVersion != 1) throw new ArgumentException("formatVersion must be 1.");
        if (settings.ConfirmCancel is not ("standard" or "swapped"))
            throw new ArgumentException("confirmCancel must be standard or swapped.");
        if (settings.Language is not ("en" or "zh-CN")) throw new ArgumentException("language must be en or zh-CN.");
        if (settings.GraphicsMode is not ("original" or "hd")) throw new ArgumentException("graphicsMode must be original or hd.");
        if (settings.TextMode is not ("instant" or "adjustable"))
            throw new ArgumentException("textMode must be instant or adjustable.");
        if (!double.IsFinite(settings.CharactersPerSecond) || settings.CharactersPerSecond is < 1 or > 240)
            throw new ArgumentException("charactersPerSecond must be between 1 and 240.");
        if (!AccelerationMultipliers.Contains(settings.AccelerationMultiplier))
            throw new ArgumentException("accelerationMultiplier must be 1.5, 2, 2.5, or 3.");
        if (settings.MusicVolume is < 0 or > 100 ||
            settings.SystemEffectsVolume is < 0 or > 100 ||
            settings.BattleEffectsVolume is < 0 or > 100)
            throw new ArgumentException("Audio volumes must be between 0 and 100.");
        if (settings.Bindings is null) throw new ArgumentException("bindings must be an object.");
    }

    internal InputSettings Draft(bool defaults = false)
    {
        var draft = defaults ? Load(null) : new InputSettings
        {
            FormatVersion = FormatVersion, ConfirmCancel = ConfirmCancel, ReducedFlash = ReducedFlash,
            Language = Language, GraphicsMode = GraphicsMode, TextMode = TextMode, CharactersPerSecond = CharactersPerSecond,
            ModernGuidance = ModernGuidance, AccelerationMultiplier = AccelerationMultiplier,
            BattleAnimations = BattleAnimations,
            RunInBackground = RunInBackground,
            MusicVolume = MusicVolume, SystemEffectsVolume = SystemEffectsVolume, BattleEffectsVolume = BattleEffectsVolume,
            ShowDebugDiagnostics = ShowDebugDiagnostics, DebugAutoVictory = DebugAutoVictory,
            SuppressBattleHitCoinMessages = SuppressBattleHitCoinMessages,
        };
        draft.Bindings = Bindings.ToDictionary(pair => pair.Key, pair =>
            new ActionBinding([.. pair.Value.Keys], [.. pair.Value.Buttons], [.. pair.Value.Axes]));
        return draft;
    }

    internal void Publish(InputSettings candidate)
    {
        ConfirmCancel = candidate.ConfirmCancel; ReducedFlash = candidate.ReducedFlash;
        BattleAnimations = candidate.BattleAnimations;
        Language = candidate.Language; TextMode = candidate.TextMode; CharactersPerSecond = candidate.CharactersPerSecond;
        RunInBackground = candidate.RunInBackground;
        MusicVolume = candidate.MusicVolume;
        SystemEffectsVolume = candidate.SystemEffectsVolume;
        BattleEffectsVolume = candidate.BattleEffectsVolume;
        GraphicsMode = candidate.GraphicsMode;
        ModernGuidance = candidate.ModernGuidance;
        AccelerationMultiplier = candidate.AccelerationMultiplier;
        ShowDebugDiagnostics = candidate.ShowDebugDiagnostics; DebugAutoVictory = candidate.DebugAutoVictory;
        Bindings = candidate.Bindings;
        SuppressBattleHitCoinMessages = candidate.SuppressBattleHitCoinMessages;
    }

    internal void ChangeAccelerationMultiplier(int direction)
    {
        int index = Array.IndexOf(AccelerationMultipliers, AccelerationMultiplier);
        int count = AccelerationMultipliers.Length;
        AccelerationMultiplier = AccelerationMultipliers[(index + direction + count) % count];
    }

    // Modern reveal presets, not original VInt timing. Merely opening retains custom cps.
    internal int? BattleSpeed => TextMode == "instant" ? 3 : CharactersPerSecond switch
    { 15 => 0, 30 => 1, 60 => 2, _ => null };

    internal void ChangeBattleSpeed(int direction)
    {
        int speed = BattleSpeed is { } current ? (current + direction + 4) % 4 : direction > 0 ? 0 : 3;
        TextMode = speed == 3 ? "instant" : "adjustable";
        if (speed != 3) CharactersPerSecond = new[] { 15.0, 30, 60 }[speed];
    }
}
