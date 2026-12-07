using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

// Project-authored 9-slice window frame and royal-cobalt panel surface inspired by SF2 (#2789).
// Uses a 96x96 9-slice texture (TextureMargin=16, 64x64 seamlessly tiled interior on both axes):
// - Continuous 4-way symmetric gold-and-white frame (0..9px straight edges):
//   black outer ink -> burnt amber -> sun-gold -> pure white highlight -> burnt amber inner rim.
// - Corners feature an uninterrupted gold wrap with a hollow black-and-amber corner triangle
//   ornament and a reverse-45-degree white-and-amber chamfered inner corner transition.
// - Calm, uniform matte royal-cobalt interior (zero linear/radial gradient) with a crisp 2px
//   recessed top/left cast shadow and (in HD) an ultra-fine 1:1 tiled matte bookcloth weave.
internal static class StoryFrameArt
{
    internal const int Size = 96;
    internal const int Margin = 16;
    internal const int BorderThickness = 10;

    // 7x7 classic corner motif (in 2px logical units -> 14x14px corner zone, 10px straight edges).
    // '.' transparent outer chamfer, 'K' black ink / hollow triangle core, 'A' burnt amber,
    // 'G' continuous sun-gold, 'W' pure white highlight (reverse-45 diagonal), 'B' royal blue.
    private static readonly string[] ClassicCorner =
    [
        ".KKKKKK",
        "KKAAAAA",
        "KAAGGGG",
        "KAGKAGW",
        "KAGAGWA",
        "KAGGWAB",
        "KAGWABB",
    ];

    internal static Image CreateImage(bool hd)
    {
        var image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        PaintInterior(image, hd);
        if (hd) PaintHdFrame(image);
        else PaintOriginalFrame(image);
        return image;
    }

    // Calm, uniform royal-cobalt plaque interior (zero linear/radial PPT gradient).
    // Crisp 2px recessed top/left cast shadow + subtle HD bottom/right bevel and 1:1 matte weave.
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

                // Ultra-fine 1:1 tiled matte bookcloth micro-texture in HD (<= 1.5% contrast,
                // seamless across the 64x64 center tile, zero stripes and zero gradient banding).
                if (hd)
                {
                    int tx = (x - Margin) & 63;
                    int ty = (y - Margin) & 63;
                    bool warp = ((tx + ty) & 3) == 0;
                    bool weft = ((tx - ty) & 3) == 0;
                    uint hash = unchecked((uint)tx * 374761393u + (uint)ty * 668265263u);
                    hash = (hash ^ (hash >> 13)) * 1274126177u;
                    float grain = (((hash >> 24) & 0xFF) / 255f - 0.5f) * 0.013f;
                    float weave = (warp ? 0.0055f : 0f) - (weft ? 0.0045f : 0f);
                    c = AdjustLuminance(c, weave + grain);
                }

                // Crisp 2px physical cast shadow along top/left straight edges and top-left reverse-45 inner chamfer.
                int topLeftDiag = fromTop + fromLeft;
                int bottomRightDiag = fromBottom + fromRight;
                if (fromTop == 0 || fromLeft == 0 || topLeftDiag <= 2)
                    c = c.Lerp(topLeftShadow, hd ? 0.56f : 0.46f);
                else if (fromTop == 1 || fromLeft == 1 || topLeftDiag == 3)
                    c = c.Lerp(topLeftShadow, hd ? 0.22f : 0.16f);
                else if (hd && (fromBottom == 0 || fromRight == 0 || bottomRightDiag == 2))
                    c = c.Lerp(bottomRightBevel, 0.28f);

                c.A = alpha;
                image.SetPixel(x, y, c);
            }
        }
    }

    // Crisp 2x2-pixel classic rendition of the 4-way symmetric SF2 frame:
    // Black -> Amber -> Sun-Gold -> Pure White -> Amber, hollow black corner triangle & reverse-45 inner bevel.
    private static void PaintOriginalFrame(Image image)
    {
        var black = new Color("050302");
        var amber = new Color("9e4e0c");
        var gold = new Color("f8d64c");
        var white = new Color("ffffff");
        Color[] straight = [black, black, amber, amber, gold, gold, white, white, amber, amber];

        for (int y = 0; y < Size; y++)
        {
            int dy = Math.Min(y, Size - 1 - y);
            for (int x = 0; x < Size; x++)
            {
                int dx = Math.Min(x, Size - 1 - x);
                if (dx < 14 && dy < 14)
                {
                    char token = ClassicCorner[dy / 2][dx / 2];
                    if (token == 'B') continue;
                    image.SetPixel(x, y, token switch
                    {
                        '.' => Colors.Transparent,
                        'K' => black,
                        'A' => amber,
                        'G' => gold,
                        _ => white,
                    });
                    continue;
                }

                int depth = Math.Min(dx, dy);
                if (depth < BorderThickness)
                    image.SetPixel(x, y, straight[depth]);
            }
        }
    }

    // High-resolution 1px metallic rendition of the exact same SF2 frame grammar:
    // continuous sculpted sun-gold rails, pure white highlight band, beveled hollow dark corner
    // triangle, and razor-sharp reverse-45-degree white-and-amber inner chamfer.
    private static void PaintHdFrame(Image image)
    {
        var black = new Color("070301");
        var blackSoft = new Color("240f04");
        var amberDark = new Color("692e07");
        var amberMid = new Color("a6500d");
        var amberBright = new Color("c96e1a");
        var goldDeep = new Color("f0be38");
        var goldBright = new Color("ffe46e");
        var ivory = new Color("fff5d2");
        var white = new Color("ffffff");

        // 10px high-resolution cross-section (outer 0 -> inner 9):
        // 0: black ink, 1: deep bronze-black contour, 2: burnt amber, 3: warm amber shoulder,
        // 4: rich sun-gold, 5: luminous sun-gold crest, 6: pure white highlight, 7: warm ivory sheen,
        // 8: warm amber inner rim, 9: deep burnt-amber lip against royal-cobalt interior.
        Color[] straight =
        [
            black,
            blackSoft,
            amberMid,
            amberBright,
            goldDeep,
            goldBright,
            white,
            ivory,
            amberMid,
            amberDark,
        ];

        for (int y = 0; y < Size; y++)
        {
            int dy = Math.Min(y, Size - 1 - y);
            for (int x = 0; x < Size; x++)
            {
                int dx = Math.Min(x, Size - 1 - x);
                if (dx < 14 && dy < 14)
                {
                    if (TryResolveHdCorner(dx, dy, straight, black, blackSoft, amberDark, amberMid,
                        amberBright, goldDeep, goldBright, out var pixel))
                        image.SetPixel(x, y, pixel);
                    continue;
                }

                int depth = Math.Min(dx, dy);
                if (depth < BorderThickness)
                    image.SetPixel(x, y, straight[depth]);
            }
        }
    }

    private static bool TryResolveHdCorner(int dx, int dy, Color[] straight,
        Color black, Color blackSoft, Color amberDark, Color amberMid, Color amberBright,
        Color goldDeep, Color goldBright, out Color pixel)
    {
        int sum = dx + dy;
        int min = Math.Min(dx, dy);

        // 1. Rounded outer corner cut (45-degree chamfer wrapped cleanly in dark ink).
        if (sum <= 1) { pixel = Colors.Transparent; return true; }
        if (min == 0 || sum == 2) { pixel = black; return true; }
        if (min == 1) { pixel = blackSoft; return true; }

        // 2. Smooth burnt-amber outer shoulder wrapping around the corner (depth 2..3 + (4,4) fillet).
        if (min == 2) { pixel = sum == 4 ? amberDark : amberMid; return true; }
        if (min == 3) { pixel = sum == 6 ? amberMid : amberBright; return true; }
        if (dx == 4 && dy == 4) { pixel = amberBright; return true; }

        // 3. Outer continuous sun-gold rail wrapping seamlessly around the corner (depth 4..5).
        if (min == 4) { pixel = goldDeep; return true; }
        if (min == 5) { pixel = goldBright; return true; }

        // 4. Inside corner cavity (dx >= 6, dy >= 6):
        //    - Hollow black right-triangle ornament (sum <= 13) with burnt-amber diagonal bevel (14..15).
        //    - Continuous sun-gold inner bridge (sum == 16..17).
        //    - Seamless reverse-45-degree white-and-amber inner chamfer (sum >= 18): clamping to
        //      Math.Min(min, sum - 12) guarantees zero seam where the corner meets straight rails (6..9).
        if (sum <= 13) { pixel = black; return true; }
        if (sum == 14) { pixel = amberDark; return true; }
        if (sum == 15) { pixel = amberMid; return true; }
        if (sum == 16) { pixel = goldDeep; return true; }
        if (sum == 17) { pixel = goldBright; return true; }

        int band = Math.Min(min, sum - 12);
        if (band < BorderThickness)
        {
            pixel = straight[band];
            return true;
        }

        pixel = default;
        return false;
    }

    private static Color AdjustLuminance(Color c, float delta) => new(
        Math.Clamp(c.R + delta, 0f, 1f),
        Math.Clamp(c.G + delta, 0f, 1f),
        Math.Clamp(c.B + delta * 1.15f, 0f, 1f),
        c.A);
}
