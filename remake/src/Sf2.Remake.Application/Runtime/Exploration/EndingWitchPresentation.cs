using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class EndingWitchPresentation
{
    internal static EndingWitchState Patch(EndingWitchState state, EndingWitchMaterial material,
        int source, int destination, int width, int height)
    {
        var plane = state.Plane.ToArray();
        for (int row = 0; row < height; row++)
            for (int x = 0; x < width; x++)
                plane[destination / 2 + row * 32 + x] = material.Layout[source / 2 + row * width + x];
        return state with { Plane = Array.AsReadOnly(plane) };
    }

    internal static EndingWitchState Face(EndingWitchState state, EndingWitchDefinition art, bool typing, ref uint seed)
    {
        if (state.Phase is not (EndingPhase.OldSpeech or EndingPhase.RestoredSpeech or EndingPhase.FaceHold or
            EndingPhase.FadeBackground)) return state;
        bool old = state.Form == EndingForm.Old;
        var material = old ? art.Old : art.Restored;
        int eye = state.EyeCounter - 1, mouth = state.MouthCounter;
        if (eye == 3)
        {
            state = old ? Patch(state, material, 0x762, 0x21e, 3, 2) : Patch(state, material, 0x700, 0xdc, 4, 3);
            state = state with { EyesClosed = true };
        }
        if (eye == 0)
        {
            state = old ? Patch(state, material, 0x700, 0x15c, 7, 5) : Patch(state, material, 0x720, 0xdc, 4, 3);
            state = state with { EyesClosed = false };
            eye = 30 + Random(ref seed, 120);
        }
        if (typing) mouth--;
        bool open = typing && mouth == 5;
        if (open || mouth == 0 || !typing && mouth <= 5)
        {
            state = old ? Patch(state, material, open ? 0x780 : 0x77a, 0x29e, 3, 1)
                        : Patch(state, material, open ? 0x718 : 0x738, 0x19c, 4, 1);
            state = state with { MouthOpen = open };
            if (!open) mouth = 10 + Random(ref seed, 5);
        }
        return state with { EyeCounter = eye, MouthCounter = mouth };
    }

    private static int Random(ref uint seed, ushort range)
    {
        var draw = BattleRandom.NextMain(seed, range);
        seed = draw.After;
        return draw.Value;
    }
}
