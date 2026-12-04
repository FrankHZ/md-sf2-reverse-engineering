using System.Text.Json;
using System.Text.RegularExpressions;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Persistence;

internal sealed class EndingCompletionStore
{
    private static ReadOnlySpan<byte> Record => "{\"version\":1,\"endingCompleted\":true}"u8;
    private readonly string _path;
    private readonly string _boundary;

    internal EndingCompletionStore(string root, string space, string worktree)
    {
        if (!Path.IsPathFullyQualified(root) || !Regex.IsMatch(space, @"\A[A-Za-z0-9_-]{1,64}\z",
            RegexOptions.CultureInvariant))
            throw new ArgumentException("completion-profile");
        _path = Path.Combine(Path.GetFullPath(root), space, "sf2-completion", "ending.json");
        _boundary = Path.TrimEndingDirectorySeparator(Path.GetFullPath(worktree));
    }

    private void InspectPath(string path)
    {
        if (path.StartsWith(_boundary + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new IOException("completion-inside-worktree");
        for (string? node = path; node is not null; node = Path.GetDirectoryName(node))
        {
            try
            {
                var attributes = File.GetAttributes(node);
                if (attributes.HasFlag(FileAttributes.ReparsePoint)) throw new IOException("completion-link");
                if (attributes.HasFlag(FileAttributes.Directory) && (Directory.Exists(Path.Combine(node, ".git")) ||
                    File.Exists(Path.Combine(node, ".git")))) throw new IOException("completion-inside-worktree");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }
    }

    internal CompletionResult Read() => Read(_path);

    private CompletionResult Read(string path)
    {
        try
        {
            InspectPath(path);
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (stream.Length is < 1 or > 256) return CompletionResult.Invalid;
            byte[] bytes = new byte[(int)stream.Length];
            stream.ReadExactly(bytes);
            using var doc = JsonDocument.Parse(bytes);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 2 ||
                !root.TryGetProperty("version", out var version) || version.ValueKind != JsonValueKind.Number ||
                !version.TryGetInt32(out int v) || v != 1 || !root.TryGetProperty("endingCompleted", out var completed) ||
                completed.ValueKind != JsonValueKind.True) return CompletionResult.Invalid;
            return CompletionResult.Confirmed;
        }
        catch (FileNotFoundException) { return CompletionResult.Missing; }
        catch (DirectoryNotFoundException) { return CompletionResult.Missing; }
        catch (JsonException) { return CompletionResult.Invalid; }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return CompletionResult.Unavailable; }
    }

    internal CompletionResult RecordCompletion()
    {
        var present = Read();
        if (present != CompletionResult.Missing) return present;
        string directory = Path.GetDirectoryName(_path)!;
        string temp = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
        bool owned = false, attempted = false;
        try
        {
            InspectPath(_path);
            Directory.CreateDirectory(directory);
            InspectPath(temp);
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                owned = true;
                stream.Write(Record);
                stream.Flush(true);
            }
            if (Read(temp) != CompletionResult.Confirmed) return CompletionResult.WriteFailed;
            InspectPath(temp);
            InspectPath(_path);
            attempted = true;
            File.Move(temp, _path, overwrite: false);
            owned = false;
            return Read() == CompletionResult.Confirmed ? CompletionResult.Confirmed : CompletionResult.Uncertain;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            if (!attempted) return CompletionResult.WriteFailed;
            // Another caller can win create-only publication. Only a validated final read confirms it.
            return Read() == CompletionResult.Confirmed ? CompletionResult.Confirmed : CompletionResult.Uncertain;
        }
        finally
        {
            if (owned)
                try { InspectPath(temp); File.Delete(temp); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }
}
