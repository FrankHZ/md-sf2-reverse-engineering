namespace Sf2.Remake.Application.Content.Scenarios;

public sealed record EndingWitchMaterial(IReadOnlyList<byte> Tiles, IReadOnlyList<ushort> Layout,
    IReadOnlyList<ushort> Palette);
public sealed record EndingWitchDefinition(EndingWitchMaterial Old, EndingWitchMaterial Restored, EndingWitchMaterial Jewels);
