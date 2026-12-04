namespace Sf2.Remake.Application.Content.Scenarios;

public sealed record CreditsLine(int Column, string Text);

public sealed record EndingCreditsDefinition(IReadOnlyList<CreditsLine> Staff, IReadOnlyList<byte> FontIndices,
    IReadOnlyList<ushort> FontColors, IReadOnlyList<int> MemberPortraits, IReadOnlyDictionary<int, int> ClassPortraits);
