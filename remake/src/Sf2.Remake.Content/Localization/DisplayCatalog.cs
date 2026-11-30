using System.Collections.ObjectModel;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;

namespace Sf2.Remake.Content.Localization;

public sealed record DisplayDiagnostic(string Code, string Key);
public sealed record DisplayResult(string Text, string EffectiveLocale, string? Reason,
    IReadOnlyList<DisplayDiagnostic>? NameDiagnostics = null);

// Admitted rows carry their complete source mapping. A rejected row never contributes a map.
public sealed class DisplayCatalog
{
    internal sealed record Row(IReadOnlyList<ExplorationTextToken> Tokens, IReadOnlyList<int> SourceTokens);
    private readonly IReadOnlyDictionary<int, Row> _rows;
    private readonly IReadOnlyDictionary<int, string> _rejected;
    private readonly IReadOnlyDictionary<(string Namespace, int Index), string> _names;
    public string Locale { get; }
    public int MessageCount => _rows.Count;
    public int NameCount => _names.Count;
    public IReadOnlyList<DisplayDiagnostic> Diagnostics { get; }
    internal DisplayCatalog(string locale, IDictionary<int, Row> rows, IDictionary<int, string> rejected,
        IEnumerable<DisplayDiagnostic> diagnostics, IDictionary<(string, int), string>? names = null)
    {
        Locale = locale; _rows = new ReadOnlyDictionary<int, Row>(new Dictionary<int, Row>(rows));
        _rejected = new ReadOnlyDictionary<int, string>(new Dictionary<int, string>(rejected));
        _names = new ReadOnlyDictionary<(string, int), string>(new Dictionary<(string, int), string>(names ?? new Dictionary<(string, int), string>()));
        Diagnostics = Array.AsReadOnly(diagnostics.ToArray());
    }
    private static readonly DisplayCatalog English = new("en", new Dictionary<int, Row>(), new Dictionary<int, string>(), []);
    public DisplayResult ResolveName(string space, int? index, string canonical, string? custom = null) =>
        custom is not null ? new(custom, Locale, null) : index is null ? new(canonical, "en", "display-operands") :
        _names.TryGetValue((space, index.Value), out var value) ? new(value, Locale, null) :
        new(canonical, "en", "missing-name-translation");
    public static DisplayResult CanonicalEntry(int text, EntryPresentation source, string? leader = null)
    {
        var result = English.ResolveEntry(text, source, leader);
        return result.Reason == "missing-translation" ? result with { Reason = null } : result;
    }
    public DisplayResult ResolveEntry(int text, EntryPresentation source, string? leader = null)
    {
        if (!source.Dialogue.TryGetValue(text.ToString(System.Globalization.CultureInfo.InvariantCulture), out var original))
            return new("Text unavailable (display-operands).", "en", "display-operands");
        var tokens = ExplorationTextTokens.Read(original);
        DisplayNameBinding[] names = leader is null ? [] : tokens.Select((token, index) => (token, index))
            .Where(pair => pair.token is { Kind: ExplorationTextTokenKind.MemberName, Member: 0 })
            .Select(pair => new DisplayNameBinding(pair.index, 0, leader, leader)).ToArray();
        return ResolveRange(text, tokens, names, 0, int.MaxValue);
    }
    public static DisplayResult Canonical(FieldTextWait wait, ExplorationDefinition source, bool reflow = false)
    {
        var result = English.Resolve(wait, source, reflow);
        return result.Reason == "missing-translation" ? result with { Reason = null } : result;
    }
    public DisplayResult Resolve(FieldTextWait wait, ExplorationDefinition source, bool reflow = false)
    {
        if (!source.TextTokens.TryGetValue(wait.Text, out var canonical) || wait.DisplayNames is null || wait.SourceTokenCount != canonical.Count ||
            wait.DisplayStart < 0 || wait.DisplayStart > wait.DisplayEnd || wait.DisplayEnd > canonical.Count)
            return new("Text unavailable (display-operands).", "en", "display-operands");
        return ResolveRange(wait.Text, canonical, wait.DisplayNames, wait.DisplayStart, wait.DisplayEnd, Breaks(wait.Text, source, reflow));
    }
    // Search reads complete rows. The legacy W1 view supplies its existing source-token end.
    public static DisplayResult Canonical(int text, ExplorationDefinition source, IReadOnlyList<DisplayNameBinding> names,
        bool reflow = false, int end = int.MaxValue)
    {
        var result = English.Resolve(text, source, names, reflow, end);
        return result.Reason == "missing-translation" ? result with { Reason = null } : result;
    }
    public DisplayResult Resolve(int text, ExplorationDefinition source, IReadOnlyList<DisplayNameBinding> names,
        bool reflow = false, int end = int.MaxValue) =>
        source.TextTokens.TryGetValue(text, out var tokens)
            ? ResolveRange(text, tokens, names, 0, Math.Clamp(end, 0, tokens.Count), Breaks(text, source, reflow))
            : new("Text unavailable (display-operands).", "en", "display-operands");

    private static IReadOnlySet<int>? Breaks(int text, ExplorationDefinition source, bool reflow) =>
        reflow ? SourceTextLayout.PreservedBreaks(text, source) ??
            (source.Provenance is null ? SourceTextLayout.NoSemanticBreaks : null) : null;

    private DisplayResult ResolveRange(int text, IReadOnlyList<ExplorationTextToken> canonical,
        IReadOnlyList<DisplayNameBinding> names, int start, int end,
        IReadOnlySet<int>? preservedBreaks = null)
    {
        bool translated = _rows.TryGetValue(text, out var row);
        var tokens = translated ? row!.Tokens : canonical;
        string? nameReason = null;
        var nameDiagnostics = new List<DisplayDiagnostic>();
        DisplayNameBinding? Binding(int index) => names.FirstOrDefault(name =>
            name.SourceToken == (translated ? row!.SourceTokens[index] : index));
        string Name(int index, DisplayNameBinding binding)
        {
            if (!translated) return binding.CustomName ?? binding.CanonicalName;
            bool isClass = tokens[index].Kind == ExplorationTextTokenKind.ClassName;
            bool isItem = tokens[index].Kind == ExplorationTextTokenKind.ItemName;
            string category = isItem ? "name.item" : isClass ? "name.class" : "name.ally";
            int? identity = isItem ? binding.ItemId : isClass ? binding.ClassId : binding.Member;
            var result = ResolveName(category, identity,
                binding.CanonicalName, isClass ? null : binding.CustomName);
            nameReason ??= result.Reason;
            if (result.Reason is { } reason)
            {
                string key = $"{category}/{identity?.ToString() ?? "unknown"}";
                var issue = new DisplayDiagnostic(reason, key);
                if (!nameDiagnostics.Contains(issue)) nameDiagnostics.Add(issue);
            }
            return result.Text;
        }
        string? Boundary(int index) => index < 0 || index >= tokens.Count ? null :
            tokens[index].Kind == ExplorationTextTokenKind.Literal ? tokens[index].Value :
            Binding(index) is { } name ? Name(index, name) : null;
        var output = new System.Text.StringBuilder();
        for (int i = 0; i < tokens.Count; i++)
        {
            int original = translated ? row!.SourceTokens[i] : i;
            if (original < start || original >= end) continue;
            var token = tokens[i];
            if (token.Kind == ExplorationTextTokenKind.Literal) output.Append(token.Value);
            else if (token.Kind == ExplorationTextTokenKind.Newline) output.Append(preservedBreaks is not null && !preservedBreaks.Contains(original) ?
                SourceTextLayout.Break(tokens, i, translated ? Locale : "en", Boundary(i - 1), Boundary(i + 1)) : "\n");
            else if (token.Kind is ExplorationTextTokenKind.MemberName or ExplorationTextTokenKind.ClassName or ExplorationTextTokenKind.ItemName)
            {
                var binding = Binding(i);
                if (binding is null) return new("Text unavailable (display-operands).", "en", "display-operands");
                output.Append(Name(i, binding));
            }
        }
        return new(output.ToString(), translated ? Locale : "en", translated ? nameReason :
            _rejected.ContainsKey(text) ? "invalid-translation" : "missing-translation", nameDiagnostics.Count == 0 ? null : nameDiagnostics.AsReadOnly());
    }
}
