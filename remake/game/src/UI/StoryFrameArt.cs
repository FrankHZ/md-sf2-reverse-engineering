using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

// Project-authored 9-slice window frame and high-resolution panel backdrop generator (#2789).
// Uses a 256x256 9-slice texture (TextureMargin=24) with continuous brushed gold bevel rails,
// chamfered SF2-inspired corner clasps/medallions, and a silky 2D royal-sapphire gradient +
// inner vignette + dark-gold hairline inner accent (all frame chrome stays strictly within
// 0..11px so default 14x12 ContentMargin never collides with glyphs).
internal static class StoryFrameArt
{
    internal const int Size = 256;
    internal const int Margin = 24;
    private const int BorderThickness = 10;

    internal static Image CreateImage(bool hd)
    {
        var image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        PaintBackdrop(image, hd);
        if (hd) PaintHdFrame(image);
        else PaintOriginalFrame(image);
        ApplyCornerChamfer(image, hd);
        return image;
    }

    // Deep royal-blue vertical + gentle upper-center radial sheen + 14px soft inner vignette
    // + ultra-subtle silk luminance texture (HD) + dark-gold hairline inner accent at offset 11px.
    private static void PaintBackdrop(Image image, bool hd)
    {
        var topSheen = hd ? new Color("154288") : new Color("113775");
        var midRoyal = hd ? new Color("0b2a60") : new Color("0a275b");
        var bottomDeep = hd ? new Color("05173b") : new Color("061b44");
        var shadowColor = new Color("020c20");
        var hairlineColor = new Color("ddb566");
        float alpha = hd ? 0.955f : 0.965f;

        int innerMin = BorderThickness;
        int innerMax = Size - 1 - BorderThickness;
        float span = innerMax - innerMin;
        float center = (Size - 1) * 0.5f;
        float halfSpan = span * 0.5f;

        for (int y = innerMin; y <= innerMax; y++)
        {
            float v = (y - innerMin) / span;
            if (!hd) v = MathF.Floor(v * 16f) / 16f;
            var verticalBase = v < 0.48f
                ? topSheen.Lerp(midRoyal, v / 0.48f)
                : midRoyal.Lerp(bottomDeep, (v - 0.48f) / 0.52f);

            int edgeDistY = Math.Min(y - innerMin, innerMax - y);
            for (int x = innerMin; x <= innerMax; x++)
            {
                int edgeDistX = Math.Min(x - innerMin, innerMax - x);
                int edgeDist = Math.Min(edgeDistX, edgeDistY);
                float nx = (x - center) / halfSpan;
                float ny = (y - (innerMin + span * 0.28f)) / halfSpan;
                var c = verticalBase;

                // Soft upper-center royal-sapphire bloom + subtle corner falloff (2D depth without stripes).
                if (hd)
                {
                    float radial = Math.Clamp(nx * nx * 0.45f + ny * ny * 0.35f, 0f, 1.2f);
                    float glow = MathF.Max(0f, 1f - radial) * 0.022f;
                    float cornerDepth = Math.Clamp((nx * nx + (v - 0.35f) * (v - 0.35f)) * 0.14f, 0f, 0.18f);
                    c = AdjustLuminance(c, glow);
                    c = c.Lerp(shadowColor, cornerDepth);

                    // Ultra-subtle low-frequency diagonal silk/vellum sheen (<= 0.9% luminance, zero harsh bars).
                    float silk = MathF.Sin((x + y) * MathF.Tau / 56f) * MathF.Cos((x - y) * MathF.Tau / 56f);
                    float edgeFade = Math.Clamp(edgeDist / 14f, 0f, 1f);
                    c = AdjustLuminance(c, silk * 0.0085f * edgeFade);
                }

                // 14px smooth inner perimeter vignette inside the fixed 24px 9-slice margin band.
                if (edgeDist < 14)
                {
                    float t = 1f - edgeDist / 14f;
                    float strength = hd ? 0.30f * t * t : 0.18f * (MathF.Floor(t * 4f) / 4f);
                    c = c.Lerp(shadowColor, strength);
                }

                // Crisp recessed inner shadow directly beneath the inner gold rim (offset 10px).
                if (edgeDist == 0)
                    c = c.Lerp(shadowColor, hd ? 0.65f : 0.48f);
                // Delicate dark-gold hairline inner accent (offset 11px), strictly clear of 14x12 text.
                else if (edgeDist == 1)
                {
                    bool cornerAccent = edgeDistX <= 7 && edgeDistY <= 7;
                    float blend = hd ? (cornerAccent ? 0.44f : 0.22f) : (cornerAccent ? 0.28f : 0.14f);
                    c = c.Lerp(hairlineColor, blend);
                }

                c.A = alpha;
                image.SetPixel(x, y, c);
            }
        }
    }

    // Classic 16-bit SF2-inspired double-gold frame quantized on a crisp 2x2 pixel grid.
    private static void PaintOriginalFrame(Image image)
    {
        var outline = new Color("301910");
        var bronzeDark = new Color("8a5522");
        var bronzeMid = new Color("bf8239");
        var goldBright = new Color("f7d27d");
        var ivory = new Color("fff3c8");
        var moat = new Color("0a1c3c");
        var innerGold = new Color("a87738");
        var innerGoldDark = new Color("744c21");

        // Crisp 2px-stepped concentric rails (0..9px), directional top-left lighting.
        DrawBevelBand(image, 0, 2, outline, outline);
        DrawBevelBand(image, 2, 2, bronzeMid, bronzeDark);
        DrawBevelBand(image, 4, 2, goldBright, bronzeMid);
        DrawBevelBand(image, 6, 2, moat, moat);
        DrawBevelBand(image, 8, 2, innerGold, innerGoldDark);

        // Stepped SF2-inspired gilded corner clasps & riveted corner bosses (inside 0..20px edge band).
        foreach (bool right in new[] { false, true })
        foreach (bool bottom in new[] { false, true })
        {
            bool lit = !right && !bottom;
            FillCornerRect(image, right, bottom, 2, 2, 18, 2, lit ? ivory : goldBright);
            FillCornerRect(image, right, bottom, 2, 2, 2, 18, lit ? ivory : goldBright);
            FillCornerRect(image, right, bottom, 18, 2, 2, 4, bronzeDark);
            FillCornerRect(image, right, bottom, 2, 18, 4, 2, bronzeDark);

            // Corner boss / rivet (2..10px).
            FillCornerRect(image, right, bottom, 2, 2, 8, 8, outline);
            FillCornerRect(image, right, bottom, 4, 4, 4, 4, lit ? ivory : goldBright);
            FillCornerRect(image, right, bottom, 6, 6, 2, 2, bronzeDark);

            // Inner corner finial (8..12px, leaves (14,12) completely open).
            FillCornerRect(image, right, bottom, 8, 8, 4, 4, goldBright);
            FillCornerRect(image, right, bottom, 10, 10, 2, 2, innerGoldDark);
        }
    }

    // High-resolution continuous brushed-gold 9-slice frame with smooth directional specular sheen,
    // sculpted corner clasps, riveted corner medallions, and stepped inner finials.
    private static void PaintHdFrame(Image image)
    {
        var outerEdge = new Color("24110a");
        var darkBronze = new Color("5d3417");
        var midBronze = new Color("9f6729");
        var warmGold = new Color("cf9540");
        var brightGold = new Color("f3ca70");
        var specular = new Color("fff4cb");
        var moatDeep = new Color("07142e");
        var moatMid = new Color("0e2349");
        var innerLit = new Color("c28f45");
        var innerShade = new Color("7c5424");

        // 1px precision directional metallic bevel across 0..9px:
        DrawBevelBand(image, 0, 1, outerEdge, outerEdge);
        DrawBevelBand(image, 1, 1, midBronze, darkBronze);
        DrawBevelBand(image, 2, 1, brightGold, midBronze);
        DrawBevelBand(image, 3, 1, specular, warmGold);
        DrawBevelBand(image, 4, 1, warmGold, brightGold);
        DrawBevelBand(image, 5, 1, darkBronze, darkBronze);
        DrawBevelBand(image, 6, 1, moatDeep, moatMid);
        DrawBevelBand(image, 7, 1, moatMid, moatDeep);
        DrawBevelBand(image, 8, 1, innerLit, innerShade);
        DrawBevelBand(image, 9, 1, innerShade, darkBronze);

        // Smooth brushed metallic sheen along the top and bottom rails (brighter champagne center,
        // richer antique gold toward corners — stretches seamlessly without dotted artifacts).
        float center = (Size - 1) * 0.5f;
        float railHalf = Size * 0.5f - Margin;
        for (int x = Margin; x < Size - Margin; x++)
        {
            float d = MathF.Abs(x - center) / railHalf;
            float glint = MathF.Max(0f, 1f - d * d);
            image.SetPixel(x, 2, brightGold.Lerp(specular, glint * 0.45f));
            image.SetPixel(x, 3, specular);
            image.SetPixel(x, 4, warmGold.Lerp(brightGold, glint * 0.55f));
            image.SetPixel(x, Size - 4, warmGold.Lerp(brightGold, glint * 0.35f));
            image.SetPixel(x, Size - 5, brightGold.Lerp(specular, glint * 0.25f));
        }

        // Sculpted SF2-inspired gilded corner clasps, riveted medallions, and inner finials.
        foreach (bool right in new[] { false, true })
        foreach (bool bottom in new[] { false, true })
        {
            var armHighlight = (!right && !bottom) ? specular : brightGold;
            var armBody = (!right && !bottom) ? brightGold : warmGold;

            // Gilded L-clasp sleeves along 1..21px (staying strictly inside 1..5px outer rail).
            FillCornerRect(image, right, bottom, 1, 1, 21, 1, darkBronze);
            FillCornerRect(image, right, bottom, 1, 1, 1, 21, darkBronze);
            FillCornerRect(image, right, bottom, 2, 2, 19, 1, armHighlight);
            FillCornerRect(image, right, bottom, 2, 2, 1, 19, armHighlight);
            FillCornerRect(image, right, bottom, 3, 3, 17, 1, armBody);
            FillCornerRect(image, right, bottom, 3, 3, 1, 17, armBody);
            FillCornerRect(image, right, bottom, 4, 4, 15, 1, midBronze);
            FillCornerRect(image, right, bottom, 4, 4, 1, 15, midBronze);

            // Crisp clasp end-collars at 20..21px.
            FillCornerRect(image, right, bottom, 20, 1, 1, 5, darkBronze);
            FillCornerRect(image, right, bottom, 21, 2, 1, 3, specular);
            FillCornerRect(image, right, bottom, 1, 20, 5, 1, darkBronze);
            FillCornerRect(image, right, bottom, 2, 21, 3, 1, specular);

            // Corner sculpted medallion / rivet stud (1..10px) with beveled rim & bright gem catchlight.
            FillCornerRect(image, right, bottom, 1, 1, 10, 10, outerEdge);
            FillCornerRect(image, right, bottom, 2, 2, 8, 8, darkBronze);
            FillCornerRect(image, right, bottom, 3, 3, 6, 6, warmGold);
            FillCornerRect(image, right, bottom, 3, 3, 5, 1, specular);
            FillCornerRect(image, right, bottom, 3, 3, 1, 5, specular);
            FillCornerRect(image, right, bottom, 4, 4, 4, 4, brightGold);
            FillCornerRect(image, right, bottom, 4, 4, 2, 1, specular);
            FillCornerRect(image, right, bottom, 4, 4, 1, 2, specular);
            FillCornerRect(image, right, bottom, 6, 6, 3, 3, midBronze);
            FillCornerRect(image, right, bottom, 7, 7, 2, 2, darkBronze);

            // Inner corner finial (9..12px) neatly linking medallion, moat, and dark-gold inner hairline.
            FillCornerRect(image, right, bottom, 9, 9, 4, 4, darkBronze);
            FillCornerRect(image, right, bottom, 10, 10, 2, 2, brightGold);
            FillCornerRect(image, right, bottom, 10, 10, 1, 1, specular);
        }
    }

    // Subtle 2px outer corner chamfer (transparent outer corner pixel + wrapped dark contour)
    // for an authentic 16-bit fantasy plaque silhouette instead of a rigid 90-degree office box.
    private static void ApplyCornerChamfer(Image image, bool hd)
    {
        var contour = hd ? new Color("24110a") : new Color("301910");
        foreach (bool right in new[] { false, true })
        foreach (bool bottom in new[] { false, true })
        {
            FillCornerRect(image, right, bottom, 0, 0, 2, 2, Colors.Transparent);
            if (hd)
            {
                FillCornerRect(image, right, bottom, 2, 0, 1, 1, contour);
                FillCornerRect(image, right, bottom, 0, 2, 1, 1, contour);
                FillCornerRect(image, right, bottom, 1, 1, 1, 1, contour);
            }
            else
            {
                FillCornerRect(image, right, bottom, 2, 0, 2, 2, contour);
                FillCornerRect(image, right, bottom, 0, 2, 2, 2, contour);
            }
        }
    }

    private static void DrawBevelBand(Image image, int inset, int thickness, Color topLeft, Color bottomRight)
    {
        int span = Size - inset * 2;
        if (span <= 0) return;
        image.FillRect(new(inset, inset, span, thickness), topLeft);
        image.FillRect(new(inset, inset, thickness, span), topLeft);
        image.FillRect(new(inset, Size - inset - thickness, span, thickness), bottomRight);
        image.FillRect(new(Size - inset - thickness, inset, thickness, span), bottomRight);
    }

    private static void FillCornerRect(Image image, bool right, bool bottom,
        int x, int y, int width, int height, Color color) =>
        image.FillRect(new(
            right ? Size - x - width : x,
            bottom ? Size - y - height : y,
            width, height), color);

    private static Color AdjustLuminance(Color c, float delta) => new(
        Math.Clamp(c.R + delta, 0f, 1f),
        Math.Clamp(c.G + delta, 0f, 1f),
        Math.Clamp(c.B + delta * 1.15f, 0f, 1f),
        c.A);
}
