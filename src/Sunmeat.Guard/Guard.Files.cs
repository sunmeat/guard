using System.Buffers;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;

namespace Sunmeat.Guard;

/// <summary>Recognizable file formats. Recognition alone is weaker than full decoding.</summary>
public enum FileContent
{
    /// <summary>Unrecognized input.</summary>
    Unknown,
    /// <summary>JPEG image.</summary>
    Jpeg,
    /// <summary>PNG image.</summary>
    Png,
    /// <summary>GIF image.</summary>
    Gif,
    /// <summary>WebP image.</summary>
    Webp,
    /// <summary>BMP image.</summary>
    Bmp,
    /// <summary>TIFF image.</summary>
    Tiff,
    /// <summary>SVG image with a recognizable namespaced XML root.</summary>
    Svg,
    /// <summary>PDF document.</summary>
    Pdf,
    /// <summary>ZIP archive.</summary>
    Zip,
    /// <summary>GZip stream.</summary>
    Gzip,
    /// <summary>MP3 audio with an ID3 header or MPEG audio frame.</summary>
    Mp3,
    /// <summary>RIFF WAVE audio.</summary>
    Wav,
    /// <summary>ISO Base Media container with an MP4-compatible major brand.</summary>
    Mp4,
    /// <summary>EBML video with a WebM document type.</summary>
    Webm,
    /// <summary>Open XML word processing document.</summary>
    Docx,
    /// <summary>Open XML spreadsheet.</summary>
    Xlsx,
    /// <summary>Open XML presentation.</summary>
    Pptx
}

public static partial class Guard
{
    /// <summary>Checks for an existing regular file path.</summary>
    public static bool IsFileExists(string? path) => TryAttributes(path, out var attributes) && !attributes.HasFlag(FileAttributes.Directory);
    /// <summary>Checks for an existing directory path.</summary>
    public static bool IsDirectoryExists(string? path) => TryAttributes(path, out var attributes) && attributes.HasFlag(FileAttributes.Directory);
    /// <summary>Returns the path to an existing file.</summary>
    public static string FileExists(string? path, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsFileExists(path), path, "FILE_EXISTS", name)!;
    /// <summary>Returns the path to an existing directory.</summary>
    public static string DirectoryExists(string? path, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsDirectoryExists(path), path, "DIRECTORY_EXISTS", name)!;

    /// <summary>Checks a path for one of the supplied file extensions, ignoring case.</summary>
    public static bool IsFileExtension(string? path, params string[] allowed)
    {
        ArgumentNullException.ThrowIfNull(allowed);
        if (allowed.Length == 0 || allowed.Any(extension => extension is not { Length: >= 2 } || extension[0] != '.' ||
            extension.AsSpan(1).IndexOfAny('.', '/', '\\') >= 0))
            throw new ArgumentException("Supply one or more single extensions starting with a dot.", nameof(allowed));
        if (!IsPath(path))
            return false;
        return allowed.Contains(Path.GetExtension(path)!, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Returns the path when its extension is on the allowlist.</summary>
    public static string FileExtension(string? path, params string[] allowed) =>
        Require(IsFileExtension(path, allowed), path, "FILE_EXTENSION", nameof(path))!;

    /// <summary>Checks that a file's length is within inclusive bounds in bytes.</summary>
    public static bool IsFileSize(string? path, long maxBytes, long minBytes = 0)
    {
        CheckSize(minBytes, maxBytes);
        return IsFileExists(path) && new FileInfo(path!).Length is var length && length >= minBytes && length <= maxBytes;
    }

    /// <summary>Returns a path whose file size is within the bounds.</summary>
    public static string FileSize(string? path, long maxBytes, long minBytes = 0, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsFileSize(path, maxBytes, minBytes), path, "FILE_SIZE", name)!;

    /// <summary>Checks that a file contains at least one byte.</summary>
    public static bool IsFileNotEmpty(string? path) => IsFileSize(path, long.MaxValue, 1);
    /// <summary>Returns a file path when the file is nonempty.</summary>
    public static string FileNotEmpty(string? path, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsFileNotEmpty(path), path, "FILE_NOT_EMPTY", name)!;

    /// <summary>Checks a portable single file name and rejects reserved Windows device names.</summary>
    public static bool IsFileName(string? value)
    {
        if (value is not { Length: > 0 and <= 255 } || value is "." or ".." || value.EndsWith(' ') || value.EndsWith('.') ||
            value.Any(character => char.IsControl(character) || "<>:\"/\\|?*".Contains(character)))
            return false;
        var stem = value.Split('.')[0].TrimEnd().ToUpperInvariant();
        return stem is not ("CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$") &&
            !(stem.Length == 4 && (stem.StartsWith("COM", StringComparison.Ordinal) || stem.StartsWith("LPT", StringComparison.Ordinal)) &&
              (stem[3] is >= '1' and <= '9' or '¹' or '²' or '³'));
    }

    /// <summary>Returns a portable single file name.</summary>
    public static string FileName(string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsFileName(value), value, "FILE_NAME", name)!;

    /// <summary>Checks that the current operating system can normalize the path.</summary>
    public static bool IsPath(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl))
            return false;
        try { return Path.GetFullPath(value).Length > 0; }
        catch (Exception error) when (error is ArgumentException or NotSupportedException or PathTooLongException) { return false; }
    }

    /// <summary>Returns a syntactically normalizable path.</summary>
    public static string ValidPath(string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsPath(value), value, "PATH", name)!;

    /// <summary>Checks a descendant of a trusted allowed directory and rejects visible symlink or reparse components.</summary>
    public static bool IsPathWithinDirectory(string? path, string root)
    {
        if (!IsPath(root) || !Path.IsPathFullyQualified(root))
            throw new ArgumentException("The allowed directory must be a fully qualified path.", nameof(root));
        if (!IsPath(path))
            return false;

        root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        var candidate = Path.GetFullPath(path!, root);
        var relative = Path.GetRelativePath(root, candidate);
        if (relative is "." or ".." || Path.IsPathRooted(relative) ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            return false;

        // Ancestors of the configured root belong to the trusted deployment path.
        for (string? current = candidate; current is not null; current = Path.GetDirectoryName(current))
        {
            if (TryAttributes(current, out var attributes) && attributes.HasFlag(FileAttributes.ReparsePoint))
                return false;
            if (Path.GetRelativePath(root, current) == ".")
                return true;
        }
        return false;
    }

    /// <summary>Returns a path inside a trusted allowed directory.</summary>
    public static string PathWithinDirectory(string? path, string root, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsPathWithinDirectory(path, root), path, "PATH_BOUNDARY", name)!;

    /// <summary>Checks UTF-8 including invalid or incomplete multibyte sequences.</summary>
    public static bool IsUtf8(ReadOnlySpan<byte> value)
    {
        try { return FileSignatures.Utf8.GetCharCount(value) >= 0; }
        catch (DecoderFallbackException) { return false; }
    }

    /// <summary>Returns the original UTF-8 span.</summary>
    public static ReadOnlySpan<byte> Utf8(ReadOnlySpan<byte> value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsUtf8(value) ? value : throw InvalidArgument("UTF8", name);

    /// <summary>Inspects a bounded file prefix and optionally inspects a small ZIP directory without extracting entries.</summary>
    public static FileContent DetectFileContent(string? path)
    {
        if (!IsFileExists(path))
            return FileContent.Unknown;
        using var stream = new FileStream(path!, FileMode.Open, FileAccess.Read, FileShare.Read);
        Span<byte> prefix = stackalloc byte[4096];
        var count = stream.ReadAtLeast(prefix, prefix.Length, false);
        return FileSignatures.Recognize(prefix[..count], stream);
    }

    /// <summary>Inspects a bounded prefix with asynchronous file I/O.</summary>
    public static async ValueTask<FileContent> DetectFileContentAsync(string? path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!IsFileExists(path))
            return FileContent.Unknown;
        await using var stream = new FileStream(path!, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
        var prefix = new byte[4096];
        var count = await stream.ReadAtLeastAsync(prefix, prefix.Length, false, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return FileSignatures.Recognize(prefix.AsSpan(0, count), stream);
    }

    /// <summary>Checks a detected file content type, without full decoding.</summary>
    public static bool IsFileContent(string? path, FileContent expected)
    {
        if (expected == FileContent.Unknown || !Enum.IsDefined(expected))
            throw new ArgumentOutOfRangeException(nameof(expected));
        return DetectFileContent(path) == expected;
    }

    /// <summary>Returns a path that has the expected content format.</summary>
    public static string ExpectedFileContent(string? path, FileContent expected, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsFileContent(path, expected), path, "FILE_CONTENT", name)!;

    /// <summary>Checks a recognizable common image format.</summary>
    public static bool IsImageFile(string? path) => FileSignatures.IsImage(DetectFileContent(path));
    /// <summary>Checks a PDF file header.</summary>
    public static bool IsPdfFile(string? path) => IsFileContent(path, FileContent.Pdf);
    /// <summary>Checks a bounded ZIP or Office archive directory without decompression.</summary>
    public static bool IsZipFile(string? path) => DetectFileContent(path) is FileContent.Zip or FileContent.Docx or FileContent.Xlsx or FileContent.Pptx;

    /// <summary>Returns the path to a recognizable image.</summary>
    public static string ImageFile(string? path, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsImageFile(path), path, "IMAGE_FILE", name)!;
    /// <summary>Returns the path to a recognizable PDF.</summary>
    public static string PdfFile(string? path, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsPdfFile(path), path, "PDF_FILE", name)!;
    /// <summary>Returns the path to a recognizable ZIP archive.</summary>
    public static string ZipFile(string? path, [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(IsZipFile(path), path, "ZIP_FILE", name)!;

    /// <summary>Opens a file and reads its first byte asynchronously to verify availability.</summary>
    public static async ValueTask<string> FileAsync(string? path, CancellationToken cancellationToken = default,
        [CallerArgumentExpression(nameof(path))] string? name = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var file = FileExists(path, name);
        await using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
        await stream.ReadAsync(new byte[1], cancellationToken).ConfigureAwait(false);
        return file;
    }

    /// <summary>Returns a path with a recognizable image signature after asynchronous reading.</summary>
    public static async ValueTask<string> ImageFileAsync(string? path, CancellationToken cancellationToken = default,
        [CallerArgumentExpression(nameof(path))] string? name = null) =>
        Require(FileSignatures.IsImage(await DetectFileContentAsync(path, cancellationToken).ConfigureAwait(false)), path, "IMAGE_FILE", name)!;

    /// <summary>Checks remaining stream length. For non-seekable streams consumes at most maxBytes plus a sentinel byte.</summary>
    public static async ValueTask<bool> IsStreamSizeAsync(Stream stream, long maxBytes, long minBytes = 0,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        CheckSize(minBytes, maxBytes);
        cancellationToken.ThrowIfCancellationRequested();
        if (!stream.CanRead)
            throw new ArgumentException("The stream must be readable.", nameof(stream));
        if (stream.CanSeek)
            return stream.Length - stream.Position is var remainder && remainder >= minBytes && remainder <= maxBytes;
        var buffer = ArrayPool<byte>.Shared.Rent(8192);
        try
        {
            long bytes = 0;
            while (true)
            {
                var requested = (int)Math.Min(buffer.Length, maxBytes - bytes);
                if (requested < buffer.Length)
                    requested++;
                var read = await stream.ReadAsync(buffer.AsMemory(0, requested), cancellationToken).ConfigureAwait(false);
                if (read == 0)
                    return bytes >= minBytes;
                if (read > maxBytes - bytes)
                    return false;
                bytes += read;
            }
        }
        finally { ArrayPool<byte>.Shared.Return(buffer, clearArray: true); }
    }

    private static void CheckSize(long minimum, long maximum)
    {
        if (minimum < 0 || maximum < minimum)
            throw new ArgumentException("Invalid byte size limits.");
    }

    private static bool TryAttributes(string? path, out FileAttributes attributes)
    {
        attributes = default;
        if (!IsPath(path))
            return false;
        try { attributes = System.IO.File.GetAttributes(path!); return true; }
        catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { return false; }
    }
}

internal static class FileSignatures
{
    internal static readonly UTF8Encoding Utf8 = new(false, true);
    private const int MaxZipBytes = 16 * 1024 * 1024;
    private const int MaxZipEntries = 2000;

    public static bool IsImage(FileContent type) => type is FileContent.Jpeg or FileContent.Png or FileContent.Gif or
        FileContent.Webp or FileContent.Bmp or FileContent.Tiff or FileContent.Svg;

    public static FileContent Recognize(ReadOnlySpan<byte> b, Stream stream)
    {
        if (b.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a])) return FileContent.Png;
        if (b.StartsWith((ReadOnlySpan<byte>)[0xff, 0xd8, 0xff])) return FileContent.Jpeg;
        if (b.StartsWith("GIF87a"u8) || b.StartsWith("GIF89a"u8)) return FileContent.Gif;
        if (b.StartsWith("%PDF-"u8)) return FileContent.Pdf;
        if (b.StartsWith("BM"u8) && b.Length >= 14) return FileContent.Bmp;
        if (b.StartsWith("II*\0"u8) || b.StartsWith("MM\0*"u8)) return FileContent.Tiff;
        if (b.StartsWith((ReadOnlySpan<byte>)[0x1f, 0x8b, 8])) return FileContent.Gzip;
        if (b.StartsWith("ID3"u8) || b.Length > 3 && b[0] == 0xff && (b[1] & 0xe0) == 0xe0 &&
            (b[1] & 0x18) != 0x08 && (b[1] & 6) != 0 && (b[2] & 0xf0) is not (0 or 0xf0))
            return FileContent.Mp3;
        if (b.Length >= 12 && b.StartsWith("RIFF"u8))
        {
            if (b[8..].StartsWith("WEBP"u8)) return FileContent.Webp;
            if (b[8..].StartsWith("WAVE"u8)) return FileContent.Wav;
        }
        if (b.Length >= 12 && b[4..].StartsWith("ftyp"u8) &&
            (b[8..].StartsWith("isom"u8) || b[8..].StartsWith("iso2"u8) ||
             b[8..].StartsWith("mp41"u8) || b[8..].StartsWith("mp42"u8) || b[8..].StartsWith("avc1"u8)))
            return FileContent.Mp4;
        if (b.StartsWith((ReadOnlySpan<byte>)[0x1a, 0x45, 0xdf, 0xa3]) && b.IndexOf(new byte[] { 0x42, 0x82, 0x84, 0x77, 0x65, 0x62, 0x6d }) >= 0)
            return FileContent.Webm;
        if (b.StartsWith("PK\x03\x04"u8) || b.StartsWith("PK\x05\x06"u8))
            return Zip(stream);
        if (Guard.IsUtf8(b) && TrySvg(b))
            return FileContent.Svg;
        return FileContent.Unknown;
    }

    private static FileContent Zip(Stream stream)
    {
        if (stream.Length > MaxZipBytes)
            return FileContent.Unknown;
        stream.Position = 0;
        try
        {
            using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
            if (zip.Entries.Count > MaxZipEntries)
                return FileContent.Unknown;
            if (zip.GetEntry("[Content_Types].xml") is not null)
            {
                if (zip.GetEntry("word/document.xml") is not null) return FileContent.Docx;
                if (zip.GetEntry("xl/workbook.xml") is not null) return FileContent.Xlsx;
                if (zip.GetEntry("ppt/presentation.xml") is not null) return FileContent.Pptx;
            }
            return FileContent.Zip;
        }
        catch (InvalidDataException) { return FileContent.Unknown; }
    }

    private static bool TrySvg(ReadOnlySpan<byte> data)
    {
        var text = Utf8.GetString(data).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
        if (!text.StartsWith('<'))
            return false;
        try
        {
            using var source = new StringReader(text);
            using var reader = XmlReader.Create(source, DocumentRules.XmlSettings(4096));
            reader.MoveToContent();
            return reader.LocalName == "svg" && reader.NamespaceURI == "http://www.w3.org/2000/svg";
        }
        catch (XmlException) { return false; }
    }
}
