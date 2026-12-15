using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class ExplorationPresentationReader
{
    internal static PresentCue Read(JsonElement row)
    {
        ObjectOptional(row, "present", ["op", "kind", "resource", "entity", "position"],
            "fullBlack", "durationTicks", "soundCommand");
        string kind = Text(row, "kind");
        Require(kind is not (nameof(PresentationCueKind.EndingKiss) or nameof(PresentationCueKind.EndingCredits)) &&
            Enum.GetNames<PresentationCueKind>().Contains(kind), "presentation-cue", "program.kind", true);

        int? soundCommand = row.TryGetProperty("soundCommand", out _) ? Number(row, "soundCommand", 65, 120) : null;
        if (soundCommand is not null)
            Require(kind == "Sound" && row.GetProperty("resource").ValueKind == JsonValueKind.Null,
                "sound-command-binding", "program.soundCommand", true);

        FullBlackFade? fullBlack = null;
        if (row.TryGetProperty("fullBlack", out var full))
        {
            Object(full, "fullBlack", "period");
            Require(kind is "FadeIn" or "FadeOut" && Text(row, "resource") == "black",
                "full-black-fade-binding", "program.fullBlack", true);
            fullBlack = new(full.GetProperty("period").ValueKind == JsonValueKind.Null ? null : (byte)Number(full, "period", 1, 255));
        }

        return new PresentCue(Enum.Parse<PresentationCueKind>(kind),
            row.GetProperty("resource").ValueKind == JsonValueKind.Null ? null : Text(row, "resource"),
            row.GetProperty("entity").ValueKind == JsonValueKind.Null ? null : new EntityRef(Id(row, "entity")),
            row.GetProperty("position").ValueKind == JsonValueKind.Null ? null : ExplorationContentReader.Position(row.GetProperty("position")),
            fullBlack, row.TryGetProperty("durationTicks", out _) ? Number(row, "durationTicks", 1, 65535) : null, soundCommand);
    }
}
