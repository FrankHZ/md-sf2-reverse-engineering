using System.Text.RegularExpressions;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Content.Scenarios;

namespace Sf2.Remake.Content.Localization;

// Modern display policy only. Canonical tokens, glyph units and literal paragraphs stay intact.
public static class SourceTextLayout
{
    internal static readonly IReadOnlySet<int> NoSemanticBreaks = new HashSet<int>();

    // Null preserves all explicit breaks. For the pinned US corpus the review defines newline
    // occurrences, which must be located in the canonical tokens before resolving translations.
    internal static IReadOnlySet<int>? PreservedBreaks(int text, ExplorationDefinition source)
    {
        if (source.Provenance is not { Repository: "https://github.com/ShiningForceCentral/SF2DISASM.git",
                Commit: "c834c652b6862bc5679fd7f69a38a7093206efc6",
                RomSha256: "9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9" } ||
            text is < 0 or > 4266 or 330 or 3207 or 3529) return null;

        // Full review index in dialogue-corpus-layout.md#semantic-line-breaks.
        int lastPreserved = text switch
        {
            1350 or 4043 or 4047 or 4048 or 4135 or 4137 or 4141 => 2,
            1709 or 4134 => 3,
            1361 or >= 3484 and <= 3487 or 4035 or 4036 or >= 4039 and <= 4042 or
            >= 4044 and <= 4046 or >= 4049 and <= 4053 or >= 4055 and <= 4057 or 4059 or
            >= 4061 and <= 4063 or >= 4065 and <= 4072 or 4074 or 4075 or >= 4079 and <= 4081 or
            >= 4083 and <= 4089 or 4091 or 4093 or >= 4097 and <= 4100 or >= 4105 and <= 4111 or
            4114 or >= 4117 and <= 4130 or 4132 or 4133 or 4136 or >= 4138 and <= 4140 or
            >= 4142 and <= 4145 or 4152 or 4153 or 4162 or 4163 or 4165 or 4166 or
            >= 4171 and <= 4176 or 4184 or 4185 => 1,
            _ => 0,
        };
        if (lastPreserved == 0) return NoSemanticBreaks;
        if (!source.TextTokens.TryGetValue(text, out var tokens)) return null;
        int first = -1, occurrence = 0;
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i].Kind != ExplorationTextTokenKind.Newline) continue;
            if (++occurrence == 1) first = i;
            if (occurrence == lastPreserved) return i == first ? new HashSet<int> { first } : new HashSet<int> { first, i };
        }
        return null;
    }

    public static string Break(IReadOnlyList<ExplorationTextToken> tokens, int index, string locale,
        string? before = null, string? after = null)
    {
        // Repeated breaks and breaks at control/row boundaries retain their explicit layout.
        if (index == 0 || index + 1 == tokens.Count ||
            !Text(tokens[index - 1]) || !Text(tokens[index + 1])) return "\n";
        before ??= tokens[index - 1].Kind == ExplorationTextTokenKind.Literal ? tokens[index - 1].Value : null;
        after ??= tokens[index + 1].Kind == ExplorationTextTokenKind.Literal ? tokens[index + 1].Value : null;
        // An unbound name has no display characters to inspect; never infer them from {NAME}.
        if (string.IsNullOrEmpty(before) || string.IsNullOrEmpty(after)) return " ";
        return Separator(before[^1], after[0], locale);
    }

    // Entry format v1 deliberately flattened source {N} to LF. This is not a generic
    // newline normalizer: only EntryPresentation dialogue has this legacy contract.
    public static string EntryLines(string text, string locale) =>
        Regex.Replace(text, @"(?<!\n)\n(?!\n)", match =>
            match.Index == 0 || match.Index + 1 == text.Length ? "\n" :
            Separator(text[match.Index - 1], text[match.Index + 1], locale));

    // Legacy source callers already own their operands and presentation controls. Substitute
    // once, treating bound operands as text without interpreting the characters they contain.
    public static string Raw(int text, string raw, ExplorationDefinition? source, Func<string, string?> substitute)
    {
        var breaks = source is not null && source.Texts.GetValueOrDefault(text) == raw ? PreservedBreaks(text, source) : null;
        var tokens = ExplorationTextTokens.Read(raw);
        var values = tokens.Select(token => token.Kind == ExplorationTextTokenKind.Literal ? token.Value :
            token.Kind == ExplorationTextTokenKind.Newline ? null : substitute(token.Value)).ToArray();
        var output = new System.Text.StringBuilder();
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i].Kind != ExplorationTextTokenKind.Newline)
                output.Append(values[i] ?? tokens[i].Value);
            else if (breaks is not null && !breaks.Contains(i) && i > 0 && i + 1 < tokens.Count &&
                tokens[i - 1].Kind != ExplorationTextTokenKind.Clear && tokens[i + 1].Kind != ExplorationTextTokenKind.Clear &&
                values[i - 1] is { Length: > 0 } left && values[i + 1] is { Length: > 0 } right)
                output.Append(Separator(left[^1], right[0], "en"));
            else output.Append('\n');
        }
        return output.ToString();
    }

    private static bool Text(ExplorationTextToken token) => token.Kind is
        ExplorationTextTokenKind.Literal or ExplorationTextTokenKind.MemberName or ExplorationTextTokenKind.ClassName or ExplorationTextTokenKind.ItemName;

    private static string Separator(char left, char right, string locale)
    {
        if (char.IsWhiteSpace(left) || char.IsWhiteSpace(right)) return "";
        // Chinese prose needs no inserted word space. Keep Latin words separated in mixed text.
        return locale == "zh-CN" && !(char.IsAsciiLetterOrDigit(left) && char.IsAsciiLetterOrDigit(right)) ? "" : " ";
    }
}
