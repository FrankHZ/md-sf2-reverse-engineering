using System.Text.Json.Serialization;

namespace Sf2.Remake.Application.Runtime.Persistence;

internal sealed record SavedMod(string Id, int Version, string Sha256);

// Order is the resolved application order. A fresh read owns a different list.
internal sealed record SaveComposition
{
    public SaveComposition(string @base, IReadOnlyList<SavedMod> mods)
    {
        Base = @base;
        Mods = Array.AsReadOnly(mods.ToArray());
    }

    [JsonInclude] public string Base { get; private init; }
    [JsonInclude] public IReadOnlyList<SavedMod> Mods { get; private init; }

    public bool Equals(SaveComposition? other) =>
        other is not null && Base == other.Base && Mods.SequenceEqual(other.Mods);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Base);
        foreach (var mod in Mods) hash.Add(mod);
        return hash.ToHashCode();
    }
}
