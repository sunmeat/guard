using System.Text.Json;
using System.Xml;

namespace Sunmeat.Guard;

/// <summary>Resource limits applied before and during document parsing.</summary>
public sealed record DocumentLimits
{
    /// <summary>Maximum characters accepted by text parsers.</summary>
    public int MaxCharacters { get; init; } = 1_048_576;
    /// <summary>Maximum document nesting depth.</summary>
    public int MaxDepth { get; init; } = 64;

    internal static DocumentLimits Default { get; } = new();

    /// <summary>Validates configured resource limits.</summary>
    public void Check()
    {
        if (MaxCharacters is < 1 or > 64 * 1024 * 1024 || MaxDepth is < 1 or > 256)
            throw new ArgumentException("Invalid document limits.");
    }
}

internal static class DocumentRules
{
    public static bool Json(string? value, DocumentLimits? limits)
    {
        limits ??= DocumentLimits.Default;
        limits.Check();
        if (value is null || value.Length > limits.MaxCharacters || !Guard.ValidUnicode(value))
            return false;

        try
        {
            using var document = JsonDocument.Parse(value, new JsonDocumentOptions { MaxDepth = limits.MaxDepth });
            return document.RootElement.ValueKind != JsonValueKind.Undefined;
        }
        catch (JsonException) { return false; }
    }

    public static bool Xml(string? value, DocumentLimits? limits)
    {
        limits ??= DocumentLimits.Default;
        limits.Check();
        if (value is null || value.Length > limits.MaxCharacters)
            return false;

        try
        {
            using var source = new StringReader(value);
            using var reader = XmlReader.Create(source, XmlSettings(limits.MaxCharacters));
            while (reader.Read())
            {
                if (reader.Depth >= limits.MaxDepth)
                    return false;
            }
            return true;
        }
        catch (XmlException) { return false; }
    }

    internal static XmlReaderSettings XmlSettings(int maximum) => new()
    {
        DtdProcessing = DtdProcessing.Prohibit,
        XmlResolver = null,
        MaxCharactersInDocument = maximum,
        MaxCharactersFromEntities = 1,
        ConformanceLevel = ConformanceLevel.Document
    };
}
