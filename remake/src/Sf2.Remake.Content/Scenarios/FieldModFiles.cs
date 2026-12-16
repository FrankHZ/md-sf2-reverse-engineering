using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using static Sf2.Remake.Content.Scenarios.FieldModSelection;

namespace Sf2.Remake.Content.Scenarios;

internal static class FieldModFiles
{
    internal static byte[] Read(string root, string basePath, FieldModRelease mod, int remaining, string? gameplayPath = null)
    {
        string field = $"read.{mod}.file";
        if (!OperatingSystem.IsWindows())
            throw Error("mod-platform", field, "Use a local Windows directory for Mods.");
        try
        {
            if (string.IsNullOrWhiteSpace(root) || !Path.IsPathFullyQualified(root) ||
                root.Length <= 3 || !char.IsAsciiLetter(root[0]) || root[1] != ':' || root.AsSpan(2).Contains(':'))
                throw new IOException();
            string directory = Path.TrimEndingDirectorySeparator(root.Replace('/', '\\'));
            if (Path.GetFullPath(directory) != directory || new DriveInfo(directory).DriveType != DriveType.Fixed ||
                directory.Equals(Path.GetDirectoryName(Path.GetFullPath(basePath)), StringComparison.OrdinalIgnoreCase) ||
                gameplayPath is not null && directory.Equals(Path.GetDirectoryName(Path.GetFullPath(gameplayPath)), StringComparison.OrdinalIgnoreCase))
                throw new IOException();
            for (DirectoryInfo? parent = new(directory); parent is not null; parent = parent.Parent)
                if ((parent.Attributes & FileAttributes.ReparsePoint) != 0 ||
                    parent.Name.EndsWith(' ') || parent.Name.EndsWith('.'))
                    throw new IOException();

            string name = FormattableString.Invariant($"{mod.Id}-{mod.Version}.json");
            string path = Path.Combine(directory, name);
            using var handle = CreateFileW(path, GenericRead, FileShare.Read, IntPtr.Zero,
                FileMode.Open, OpenReparsePoint, IntPtr.Zero);
            if (handle.IsInvalid || GetFileType(handle) != FileTypeDisk ||
                !GetFileInformationByHandle(handle, out var info) || info.Links != 1 ||
                (info.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint | FileAttributes.Device)) != 0)
                throw new IOException();

            // Check the normalized DOS path of the same handle that supplies the bytes.
            var buffer = new char[32768];
            uint count = GetFinalPathNameByHandleW(handle, buffer, (uint)buffer.Length, 0);
            if (count == 0 || count >= buffer.Length) throw new IOException();
            string actual = new(buffer, 0, (int)count);
            if (!actual.Equals(@"\\?\" + path, StringComparison.OrdinalIgnoreCase) ||
                !actual.EndsWith(@"\" + name, StringComparison.Ordinal))
                throw new IOException();

            long length = RandomAccess.GetLength(handle);
            if (length > 256 * 1024 || length > remaining)
                throw Error("mod-size", field, "Limit each file to 256 KiB and the selection to 1 MiB.");
            using var stream = new FileStream(handle, FileAccess.Read);
            byte[] bytes = new byte[(int)length];
            stream.ReadExactly(bytes);
            return bytes;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            throw Error("mod-file", field, "Check the dedicated absolute local directory and exact filename. Remove links and aliases.");
        }
    }

    private const uint GenericRead = 0x80000000, OpenReparsePoint = 0x00200000, FileTypeDisk = 1;

    [StructLayout(LayoutKind.Explicit, Size = 52)]
    private struct FileInformation
    {
        [FieldOffset(0)] internal FileAttributes Attributes;
        [FieldOffset(40)] internal uint Links;
    }

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateFileW(string name, uint access, FileShare share,
        IntPtr security, FileMode mode, uint flags, IntPtr template);

    [DllImport("kernel32.dll")]
    private static extern uint GetFileType(SafeFileHandle file);

    [DllImport("kernel32.dll")]
    private static extern bool GetFileInformationByHandle(SafeFileHandle file, out FileInformation info);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern uint GetFinalPathNameByHandleW(SafeFileHandle file, [Out] char[] path, uint size, uint flags);
}
