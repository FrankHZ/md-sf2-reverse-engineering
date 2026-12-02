using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class ExplorationPresentation
{
    private NazcaShipProjection? _ship;
    private SpecialPaletteState? _specialPalette;
    private long _specialTick;

    private ImageTexture ShipTexture(NazcaShipVisual resource)
    {
        _ship ??= new(resource);
        var colors = _specialPalette?.ColorsAt(_specialTick) ?? resource.Colors;
        var texture = _ship.Project(colors, SceneActorOffset);
        _resourceSelectors[texture] = new { kind = "ship-composite", sprite = 253,
            width = resource.Width, height = resource.Height, parts = 18, colors,
            paletteStartedAt = _specialPalette?.StartedAt, returnTransition = _specialPalette?.Return ?? false };
        return texture;
    }

    private void DrawShip(ExplorationEntity entity, NazcaShipVisual resource, Vector2 origin, int pass,
        List<object>? actors, List<(ExplorationEntity Entity, ImageTexture Texture, bool Lowered)>? drawn)
    {
        var texture = ShipTexture(resource);
        bool used = false;
        foreach (var part in resource.Project(entity.Motion.Layer, _specialTick))
        {
            var position = new Vector2(entity.Motion.X / 16f + part.X, entity.Motion.Y / 16f - 8 + part.Y);
            var destination = new Rect2((position - origin) * _scale, new Vector2(part.Part.Width, part.Part.Height) * _scale);
            bool visible = !part.Hidden && _screen.Intersects(destination);
            actors?.Add(new { entity = entity.Entity.Value, slot = entity.Slot, sprite = entity.Sprite,
                spriteSlot = entity.SpriteSlot, facing = entity.Motion.Facing, layer = entity.Motion.Layer,
                group = part.Group, hiddenByParity = part.Hidden, pass, highPriority = true,
                x = destination.Position.X, y = destination.Position.Y, width = destination.Size.X, height = destination.Size.Y,
                originX = origin.X, originY = origin.Y, visible, resourceSelector = _resourceSelectors[texture],
                texture = texture.GetInstanceId().ToString() });
            if (!visible) continue;
            texture.DrawRectRegion(FieldCanvas, destination,
                new Rect2(part.Part.SourceX, part.Part.SourceY, part.Part.Width, part.Part.Height));
            used = true;
        }
        if (used) drawn?.Add((entity, texture, false));
    }

    private static int AnimationHalf(ExplorationEntity entity) =>
        (sbyte)entity.Motion.AnimationCounter >= (entity.Sprite is 251 or 252 or 254 or 255 ? 16 : 15) ? 1 : 0;

    private ImageTexture Sprite(ExplorationEntity entity, bool nod, MapId map, int headShift = 0)
    {
        if (_visuals is null || entity.Sprite is not { } sprite || !_visuals.Sprites.TryGetValue(sprite, out var visual))
            throw new InvalidOperationException("entity-sprite-binding");
        if (visual.Composite is { } composite) return ShipTexture(composite);
        int direction = entity.Motion.Facing switch { 1 => 0, 3 => 2, _ => 1 };
        int frameSize = visual.Directions[0].Height;
        int half = AnimationHalf(entity);
        int orientation = entity.Motion.FlagsB & 3;
        int size = entity.RenderSize;
        bool shadowless = entity.ShadowRemovedAt == entity.SpriteRequest;
        string? graphics = _spriteGraphics.GetValueOrDefault(entity.SpriteSlot);
        var original = graphics is null ? visual.Directions :
            visual.Graphics?.GetValueOrDefault(graphics) ?? throw new InvalidOperationException("shared-sprite-graphics-binding");
        var variant = graphics is null ? visual.HdDirections : visual.HdGraphics?.GetValueOrDefault(graphics);
        bool hd = _settings.GraphicsMode == "hd" && variant is not null;
        var key = (sprite, direction, half, nod, headShift, orientation, size, hd, shadowless, graphics, SceneActorOffset);
        if (_sprites.TryGetValue(key, out var texture)) return texture;
        var directions = hd ? variant! : original;
        using var sheet = ExplorationRasterImages.Open(directions[direction]);
        int density = sheet.GetHeight() / frameSize;
        using var image = sheet.GetRegion(new(half * sheet.GetHeight(), 0, sheet.GetHeight(), sheet.GetHeight()));
        if (shadowless)
        {
            using var originalSheet = ExplorationRasterImages.Open(original[direction]);
            using var originalFrame = originalSheet.GetRegion(new(half * frameSize, 0, frameSize, frameSize));
            ExplorationStoryEffects.RemoveShadow(image, originalFrame);
        }
        ExplorationStoryEffects.Transform(image, orientation, size);
        ExplorationStoryEffects.ShiftHead(image, headShift);
        if (nod)
        {
            // sub_45D70 moves the central head band down one pixel and clears the top tile row.
            using var head = image.GetRegion(new(7 * density, 0, 10 * density, 12 * density));
            image.BlitRect(head, new(0, 0, head.GetWidth(), head.GetHeight()), new(7 * density, density));
            image.FillRect(new(0, 0, 24 * density, density), Colors.Transparent);
        }
        OffsetSprite(image, SceneActorOffset);
        _sprites[key] = texture = ImageTexture.CreateFromImage(image);
        _resourceSelectors[texture] = new { kind = "entity", sprite, graphics, direction, half, nod, orientation, size, hd,
            paletteOffset = SceneActorOffset, pixels = image.GetWidth() };
        List<Rect2> ink = [];
        for (int y = 0; y < frameSize; y++)
            for (int x = 0; x < frameSize;)
            {
                if (image.GetPixel(x * density + density / 2, y * density + density / 2).A == 0) { x++; continue; }
                int start = x++;
                while (x < frameSize && image.GetPixel(x * density + density / 2, y * density + density / 2).A != 0) x++;
                ink.Add(new(start, y, x - start, 1));
            }
        _spriteInk[texture] = ink;
        return texture;
    }

}
