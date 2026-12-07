using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

// Project-authored 9-slice window frame and royal-cobalt panel surface inspired by SF2 (#2789).
// Uses a 96x96 9-slice texture (TextureMargin=16, 64x64 seamlessly tiled interior on both axes):
// - Single bold cylindrical gold-pipe border with pure black ink outlines, bright cream-white
//   specular core, rounded outer corners, and crisp 45-degree mitered corner joints (0..9px).
// - Calm, uniform matte royal-cobalt interior (zero linear/radial gradient) with a crisp 2px
//   recessed top/left inner shadow and (in HD) an ultra-fine 1:1 tiled tactile weave.
// - All frame chrome and inner shadow stay within 0..11px, clear of default 14x12 ContentMargin.
internal static class StoryFrameArt
{
    internal const int Size = 96;
    internal const int Margin = 16;
    private const int BorderThickness = 10;

    // 10px cross-section from outer edge (0) to inner edge (9) of the cylindrical gold tube.
    // Top/left rails catch direct light; bottom/right rails carry slightly warmer gold shading.
    private static readonly Color[] OriginalLitProfile =
    [
        new("060302"), // 0: crisp black outer ink
        new("b86814"), // 1: deep amber outer lip
        new("f4bc34"), // 2: vivid sun-gold
        new("fffef2"), // 3: signature bright white-cream specular core
        new("fffef2"), // 4: signature bright white-cream specular core
        new("f8cc44"), // 5: bright vivid gold
        new("dc9020"), // 6: rich honey-amber roll
        new("9a4c10"), // 7: warm russet-bronze underside
        new("582406"), // 8: deep bronze bevel
        new("060302"), // 9: crisp black inner ink
    ];

    private static readonly Color[] OriginalShadeProfile =
    [
        new("060302"), // 0: crisp black outer ink
        new("9a4c10"), // 1: russet outer lip
        new("dc9020"), // 2: rich amber-gold
        new("fff5be"), // 3: warm cream-white specular core
        new("f8cc44"), // 4: bright gold
        new("dc9020"), // 5: honey-amber roll
        new("b86814"), // 6: deeper amber
        new("7c3a0c"), // 7: dark bronze underside
        new("461b04"), // 8: deep bronze bevel
        new("060302"), // 9: crisp black inner ink
    ];

    private static readonly Color[] HdLitProfile =
    [
        new("090503"), // 0: crisp dark ink outer contour
        new("6a340b"), // 1: dark burnished bronze edge
        new("c97b1c"), // 2: warm antique gold slope
        new("f8cb4c"), // 3: luminous sun-gold shoulder
        new("fffef5"), // 4: gleaming cream-white specular ridge
        new("fff2b4"), // 5: champagne-gold highlight falloff
        new("e5a32b"), // 6: rich metallic gold body
        new("a95c14"), // 7: warm bronze underside roll
        new("5c2b09"), // 8: deep inner bevel crease
        new("090503"), // 9: crisp dark ink inner contour
    ];

    private static readonly Color[] HdShadeProfile =
    [
        new("090503"), // 0: crisp dark ink outer contour
        new("542708"), // 1: deep bronze shadow edge
        new("ab6215"), // 2: burnished amber slope
        new("eab138"), // 3: rich gold shoulder
        new("fff6c9"), // 4: warm ivory specular ridge
        new("f0bd42"), // 5: vivid gold body
        new("c67a1c"), // 6: warm amber roll
        new("87450f"), // 7: russet bronze underside
        new("482006"), // 8: deep inner bevel crease
        new("090503"), // 9: crisp dark ink inner contour
    ];

    internal static Image CreateImage(bool hd)
    {
        var image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        PaintInterior(image, hd);
        PaintMiteredGoldFrame(image, hd);
        ApplyRoundedOuterCorners(image, hd);
        return image;
    }

    // Calm, uniform royal-cobalt plaque interior (no linear/radial PPT gradient).
    // Uses crisp 2px recessed top/left cast shadow + subtle 1px bottom/right enamel bevel,
    // plus an ultra-fine 1:1 seamless micro-weave in HD mode.
    private static void PaintInterior(Image image, bool hd)
    {
        var baseBlue = hd ? new Color("0b2564") : new Color("09256d");
        var topLeftShadow = hd ? new Color("041136") : new Color("04133e");
        var bottomRightBevel = new Color("194192");
        float alpha = hd ? 0.96f : 0.975f;

        int innerMin = BorderThickness;
        int innerMax = Size - 1 - BorderThickness;

        for (int y = innerMin; y <= innerMax; y++)
        {
            int fromTop = y - innerMin;
            int fromBottom = innerMax - y;
            for (int x = innerMin; x <= innerMax; x++)
            {
                int fromLeft = x - innerMin;
                int fromRight = innerMax - x;
                var c = baseBlue;

                // Ultra-fine 1:1 tiled matte bookcloth/enamel micro-texture in HD (<= 1.6% contrast,
                // seamless across the 64x64 center tile, zero stripes and zero gradient banding).
                if (hd)
                {
                    int tx = (x - Margin) & 63;
                    int ty = (y - Margin) & 63;
                    bool warp = ((tx + ty) & 3) == 0;
                    bool weft = ((tx - ty) & 3) == 0;
                    uint hash = (uint)(tx * 374761393 + ty * 668265263);
                    hash = (hash ^ (hash >> 13)) * 1274126177u;
                    float grain = (((hash >> 24) & 0xFF) / 255f - 0.5f) * 0.014f;
                    float weave = (warp ? 0.006f : 0f) - (weft ? 0.005f : 0f);
                    c = AdjustLuminance(c, weave + grain);
                }

                // Crisp physical cast shadow directly beneath the top & left gold tubes (2px).
                if (fromTop == 0 || fromLeft == 0)
                    c = c.Lerp(topLeftShadow, hd ? 0.62f : 0.52f);
                else if (fromTop == 1 || fromLeft == 1)
                    c = c.Lerp(topLeftShadow, hd ? 0.28f : 0.18f);
                // Subtle 1px inner enamel catchlight along bottom & right recessed bevel (HD).
                else if (hd && (fromBottom == 0 || fromRight == 0))
                    c = c.Lerp(bottomRightBevel, 0.34f);

                c.A = alpha;
                image.SetPixel(x, y, c);
            }
        }
    }

    // Authentic SF2-style single chunky cylindrical gold pipe with 45-degree mitered corners.
    private static void PaintMiteredGoldFrame(Image image, bool hd)
    {
        var lit = hd ? HdLitProfile : OriginalLitProfile;
        var shade = hd ? HdShadeProfile : OriginalShadeProfile;
        var miterDark = hd ? new Color("2f1404") : new Color("1e0b02");
        var miterMid = hd ? new Color("743b0e") : new Color("6e340a");
        var miterGlint = hd ? new Color("fffdf0") : new Color("fffef2");
        var innerInk = hd ? HdLitProfile[9] : OriginalLitProfile[9];

        for (int y = 0; y < Size; y++)
        {
            int dyTop = y;
            int dyBottom = Size - 1 - y;
            int dy = Math.Min(dyTop, dyBottom);

            for (int x = 0; x < Size; x++)
            {
                int dxLeft = x;
                int dxRight = Size - 1 - x;
                int dx = Math.Min(dxLeft, dxRight);

                if (dx >= BorderThickness && dy >= BorderThickness)
                {
                    // Classic 1px inner corner diagonal chamfer step into the blue plaque.
                    if (dx == BorderThickness && dy == BorderThickness)
                        image.SetPixel(x, y, innerInk);
                    continue;
                }

                bool inCorner = dx < BorderThickness && dy < BorderThickness;
                bool useVertical = dx < dy;
                int depth = Math.Min(dx, dy);
                bool isLitEdge = useVertical ? dxLeft <= dxRight : dyTop <= dyBottom;

                Color pixel;
                if (inCorner && dx == dy && depth is >= 1 and <= BorderThickness - 1)
                {
                    // Signature SF2 45-degree diagonal miter seam joining horizontal & vertical tubes.
                    bool outerHalf = depth <= 2 || depth >= BorderThickness - 2;
                    pixel = outerHalf ? miterDark : miterMid;
                }
                else
                {
                    pixel = (isLitEdge ? lit : shade)[depth];

                    // Subtle diagonal bevel catchlight right beside the miter seam on the top-left / bright face.
                    if (inCorner && Math.Abs(dx - dy) == 1 && depth is >= 2 and <= 5)
                    {
                        bool topLeftCorner = dxLeft < dxRight && dyTop < dyBottom;
                        bool brightSide = topLeftCorner || (dx < dy ? dxLeft < dxRight : dyTop < dyBottom);
                        if (brightSide && depth is 3 or 4)
                            pixel = pixel.Lerp(miterGlint, hd ? 0.65f : 0.85f);
                    }
                }

                image.SetPixel(x, y, pixel);
            }
        }
    }

    // Classic SF2 rounded outer corner silhouette (2px outer corner trim wrapped smoothly in dark ink).
    private static void ApplyRoundedOuterCorners(Image image, bool hd)
    {
        var ink = hd ? HdLitProfile[0] : OriginalLitProfile[0];
        var shoulder = hd ? HdLitProfile[1] : OriginalLitProfile[1];
        foreach (bool right in new[] { false, true })
        foreach (bool bottom in new[] { false, true })
        {
            SetCornerPixel(image, right, bottom, 0, 0, Colors.Transparent);
            SetCornerPixel(image, right, bottom, 1, 0, Colors.Transparent);
            SetCornerPixel(image, right, bottom, 0, 1, Colors.Transparent);
            SetCornerPixel(image, right, bottom, 2, 0, ink);
            SetCornerPixel(image, right, bottom, 0, 2, ink);
            SetCornerPixel(image, right, bottom, 1, 1, ink);
            SetCornerPixel(image, right, bottom, 2, 1, ink);
            SetCornerPixel(image, right, bottom, 1, 2, ink);
            if (hd)
            {
                SetCornerPixel(image, right, bottom, 3, 1, shoulder);
                SetCornerPixel(image, right, bottom, 1, 3, shoulder);
            }
        }
    }

    private static void SetCornerPixel(Image image, bool right, bool bottom, int x, int y, Color color) =>
        image.SetPixel(right ? Size - 1 - x : x, bottom ? Size - 1 - y : y, color);

    private static Color AdjustLuminance(Color c, float delta) => new(
        Math.Clamp(c.R + delta, 0f, 1f),
        Math.Clamp(c.G + delta, 0f, 1f),
        Math.Clamp(c.B + delta * 1.15f, 0f, 1f),
        c.A);
}
