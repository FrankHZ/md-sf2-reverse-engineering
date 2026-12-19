using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Exploration;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter.UI;

// Sole owner of decoded identity textures. Rows borrow textures and never dispose them.
internal sealed class IdentityIcons : IDisposable
{
    private readonly Dictionary<string, ImageTexture> _textures = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ImageTexture> _hd = new(StringComparer.Ordinal);
    private Dictionary<string, ImageTexture>? _local;
    private bool _required;
    internal InputSettings? Preferences { private get; set; }
    internal string Mode => Preferences?.GraphicsMode ?? "original";
    internal bool Mounted => _required;

    // View-owned art has one texture. Selection is drawn in the slot, independent of the item catalog.
    internal void BindLocal(string identity, ImageTexture texture) =>
        (_local ??= new(StringComparer.Ordinal)).Add(identity, texture);
    internal ImageTexture? Local(string? identity) => identity is null ? null : _local?.GetValueOrDefault(identity);

    internal string? Error(string? identity) => identity is not null && _required &&
        (!_textures.ContainsKey(identity + ".normal") || !_textures.ContainsKey(identity + ".selected")) ? "identity-icon-binding-required" : null;
    internal static string Item(int word) => $"identity-icon.item.{word & 127}";
    internal static string Unarmed => "identity-icon.other.128";
    internal static string? Spell(ScenarioDefinition definition, SpellRef spell) =>
        definition.PrivateDefinitions?.Spells.TryGetValue(spell, out var source) == true
            ? $"identity-icon.spell.{source.BaseId}" : null;
    internal void Configure(IReadOnlyDictionary<string, ExplorationRaster>? rasters,
        IReadOnlyDictionary<string, ExplorationRaster>? hd = null)
    {
        var prepared = new Dictionary<string, ImageTexture>(StringComparer.Ordinal);
        var preparedHd = new Dictionary<string, ImageTexture>(StringComparer.Ordinal);
        try
        {
            Decode(rasters, prepared, 16, 24); Decode(hd, preparedHd, 64, 96);
        }
        catch
        {
            foreach (var texture in prepared.Values.Concat(preparedHd.Values)) texture.Dispose();
            throw;
        }
        Dispose();
        foreach (var row in prepared) _textures.Add(row.Key, row.Value);
        foreach (var row in preparedHd) _hd.Add(row.Key, row.Value);
        _required = _textures.Count > 0;
    }
    private static void Decode(IReadOnlyDictionary<string, ExplorationRaster>? rasters,
        Dictionary<string, ImageTexture> output, int width, int height)
    {
        foreach (var (key, raster) in rasters ?? new Dictionary<string, ExplorationRaster>())
        {
            if (!key.StartsWith("identity-icon.", StringComparison.Ordinal)) continue;
            if (raster.Width != width || raster.Height != height)
                throw new InvalidOperationException("identity-icon-invalid");
            using var image = ExplorationRasterImages.Open(raster, "identity-icon-invalid");
            output.Add(key, ImageTexture.CreateFromImage(image));
        }
    }
    private bool UseHd(string identity) =>
        Mode == "hd" && _hd.ContainsKey(identity + ".normal") && _hd.ContainsKey(identity + ".selected");
    internal string Variant(string? identity) => identity is null ? "text" :
        UseHd(identity) ? "hd" :
        _textures.ContainsKey(identity + ".normal") ? "original" : "text";
    internal ImageTexture? Get(string? identity, bool selected)
    {
        if (identity is null) return null;
        string key = identity + (selected ? ".selected" : ".normal");
        if (UseHd(identity)) return _hd[key];
        return _textures.GetValueOrDefault(key);
    }
    public void Dispose()
    {
        foreach (var texture in _textures.Values.Concat(_hd.Values)) texture.Dispose();
        if (_local is not null)
        {
            foreach (var texture in _local.Values) texture.Dispose();
            _local.Clear();
        }
        _textures.Clear(); _hd.Clear(); _required = false;
    }
}

internal sealed partial class IdentityIcon : Control
{
    private readonly int _pixelScale;
    private ImageTexture? _texture;
    private bool _selected;
    private string? _identity, _resource, _drawn, _error;
    private string _mode = "original", _variant = "text";
    private readonly Label _missing = new() { Name = "MissingIdentityIcon", Text = "!", MouseFilter = MouseFilterEnum.Ignore,
        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Visible = false };
    public override void _Ready()
    {
        AddChild(_missing);
        _missing.AddThemeColorOverride("font_color", Colors.Red);
        _missing.AddThemeFontSizeOverride("font_size", StoryTheme.BodySize);
        _missing.Position = Vector2.Zero;
        _missing.Size = CustomMinimumSize;
        _missing.AddThemeConstantOverride("outline_size", 4);
        _missing.AddThemeColorOverride("font_outline_color", Colors.Black);
    }
    internal IdentityIcon(int pixelScale = 4)
    { _pixelScale = pixelScale; MouseFilter = MouseFilterEnum.Ignore; TextureFilter = TextureFilterEnum.Nearest; CustomMinimumSize = new(16 * pixelScale, 24 * pixelScale); }
    internal void Present(IdentityIcons owner, string? identity, bool selected)
    {
        if (_variant == "local" && identity is null) _drawn = null;
        _selected = selected;
        _identity = identity;
        var local = owner.Local(identity);
        _texture = local ?? owner.Get(identity, selected);
        _error = local is null ? owner.Error(identity) : null;
        _mode = owner.Mode;
        _variant = local is null ? owner.Variant(identity) : "local";
        _missing.Visible = _error is not null; _missing.TooltipText = _error is null ? "" : $"{_error}: {identity}";
        _resource = _texture is null ? null : identity + (selected ? ".selected" : ".normal");
        Visible = identity is not null && (_texture is not null || _error is not null); QueueRedraw();
    }
    public override void _Draw()
    {
        _drawn = null;
        if (_texture is null) return;
        var bounds = new Rect2(Vector2.Zero, CustomMinimumSize);
        if (_variant == "local")
        {
            float height = bounds.Size.X * _texture.GetHeight() / _texture.GetWidth();
            bounds = new(0, (bounds.Size.Y - height) / 2, bounds.Size.X, height);
        }
        DrawTextureRect(_texture, bounds, false);
        if (_variant == "local" && _selected)
            DrawRect(bounds.Grow(-1), StoryTheme.Selected, false, 2);
        _drawn = _resource;
    }
    internal string? PixelDigest()
    {
        if (_texture is null) return null;
        using var image = _texture.GetImage();
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(image.GetData()));
    }
    internal object Observe() => new { identity = _identity, resource = _resource, drawn = _drawn, visible = IsVisibleInTree(),
        error = _error, mode = _mode, variant = _variant, texture = _texture?.GetInstanceId(), width = _texture?.GetWidth(), height = _texture?.GetHeight(),
        scale = _pixelScale, filter = TextureFilter.ToString(), rect = Battles.BattleMapViewport.Rectangle(GetGlobalRect()) };
}
