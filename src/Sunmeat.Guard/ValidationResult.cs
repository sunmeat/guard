using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sunmeat.Guard;

/// <summary>One validation diagnostic. Values supplied by rules must be safe to disclose.</summary>
public sealed record ValidationError(string Property, string Code, string Message, string Rule, ValidationSeverity Severity = ValidationSeverity.Error)
{
    /// <summary>Suggested aliases, labels or trusted rule parameters. Built-in rules retain no input values.</summary>
    public ImmutableDictionary<string, string> Parameters { get; init; } = ImmutableDictionary<string, string>.Empty;
}

/// <summary>Immutable validation diagnostics and portable representations.</summary>
public sealed class ValidationResult
{
    internal ValidationResult(ImmutableArray<ValidationError> errors, CultureInfo culture)
    {
        Errors = errors;
        Culture = culture;
        ErrorCount = errors.Count(item => item.Severity == ValidationSeverity.Error);
    }

    /// <summary>True if there are no Error-severity diagnostics.</summary>
    public bool IsValid => ErrorCount == 0;
    /// <summary>All diagnostics in rule order.</summary>
    public ImmutableArray<ValidationError> Errors { get; }
    /// <summary>Number of Error-severity diagnostics.</summary>
    public int ErrorCount { get; }
    /// <summary>Number of warnings.</summary>
    public int WarningCount => Errors.Count(item => item.Severity == ValidationSeverity.Warning);
    /// <summary>Culture used to render human-readable reports.</summary>
    public CultureInfo Culture { get; }

    /// <summary>Returns the diagnostics associated with a specific property path.</summary>
    public IEnumerable<ValidationError> ErrorsFor(string path) => Errors.Where(item => item.Property == path);

    /// <summary>Returns Error-severity messages grouped by property, suitable for ValidationProblem.</summary>
    public Dictionary<string, string[]> ToDictionary() => Errors.Where(item => item.Severity == ValidationSeverity.Error)
        .GroupBy(item => item.Property, StringComparer.Ordinal)
        .ToDictionary(group => group.Key, group => group.Select(item => item.Message).ToArray(), StringComparer.Ordinal);

    /// <summary>Returns a JSON diagnostic document.</summary>
    public string ToJson() => JsonSerializer.Serialize(new ValidationReport(IsValid, ErrorCount, Errors), GuardJson.Default.ValidationReport);

    /// <summary>Appends diagnostics from another result, preserving each localized message.</summary>
    public ValidationResult Merge(ValidationResult other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new ValidationResult(Errors.AddRange(other.Errors), Culture);
    }

    /// <summary>Throws on a blocking validation error.</summary>
    public void ThrowIfInvalid()
    {
        if (!IsValid)
            throw new GuardValidationException(this);
    }

    /// <summary>Returns a readable multiline report.</summary>
    public string ToText()
    {
        var output = new StringBuilder(Title);
        foreach (var item in Errors)
            output.AppendLine().Append("  ").Append(SafeText(item.Property)).Append(" [").Append(SafeText(item.Code))
                .Append("] ").Append(SafeText(item.Message));
        return output.ToString();
    }

    /// <summary>Returns a GitHub Markdown report, with caller-provided text escaped.</summary>
    public string ToMarkdown()
    {
        var output = new StringBuilder("# ").AppendLine(Title).AppendLine();
        foreach (var item in Errors)
            output.Append("- **").Append(Escape(item.Property)).Append("** · ").Append(Escape(item.Code))
                .Append(" · ").AppendLine(Escape(item.Message));
        return output.ToString();
    }

    /// <summary>Returns a standalone HTML report that escapes diagnostic values.</summary>
    public string ToHtml()
    {
        var output = new StringBuilder("<!doctype html><html lang=\"")
            .Append(Culture.TwoLetterISOLanguageName == "uk" ? "uk" : "en")
            .Append("\"><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">")
            .Append("<title>Sunmeat.Guard</title><style>body{font:16px system-ui;margin:3rem auto;padding:0 1.25rem;max-width:64rem;color:#e5f6ff;background:#0d1729} h1{color:#67dbfb} li{padding:.75rem} strong{color:#b2dcff}</style><main><h1>")
            .Append(HtmlEncoder.Default.Encode(Title)).Append("</h1><ul>");
        foreach (var item in Errors)
            output.Append("<li><strong>").Append(HtmlEncoder.Default.Encode(item.Property)).Append("</strong> · ")
                .Append(HtmlEncoder.Default.Encode(item.Code)).Append(" · ").Append(HtmlEncoder.Default.Encode(item.Message)).Append("</li>");
        return output.Append("</ul></main></html>").ToString();
    }

    private string Title => GuardMessages.Get(IsValid ? "REPORT_VALID" : "REPORT_INVALID", Culture);

    internal static string SafeText(string value) =>
        string.Concat(value.Select(character => char.IsControl(character) || character is >= '\u202A' and <= '\u202E' or >= '\u2066' and <= '\u2069' ? ' ' : character));

    private static string Escape(string value) =>
        string.Concat(SafeText(value).Select(character => character is (>= '!' and <= '/') or (>= ':' and <= '@') or (>= '[' and <= '`') or (>= '{' and <= '~') ? "\\" + character : character.ToString()));
}

/// <summary>Contains structured diagnostics from a failed validation.</summary>
public sealed class GuardValidationException : Exception
{
    /// <summary>Creates an exception from a result without interpolating diagnostic data into Message.</summary>
    public GuardValidationException(ValidationResult result) : base(GuardMessages.Get("REPORT_INVALID", result.Culture)) => Result = result;

    /// <summary>Validation diagnostics.</summary>
    public ValidationResult Result { get; }
}

internal sealed record ValidationReport(bool IsValid, int ErrorCount, ImmutableArray<ValidationError> Errors);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(ValidationReport))]
internal sealed partial class GuardJson : JsonSerializerContext;
