using Sunmeat.Prism;

namespace Sunmeat.Guard.Prism;

/// <summary>Exports structured diagnostics using Sunmeat.Prism.</summary>
public static class GuardPrismExtensions
{
    /// <summary>Serializes a validation report in the selected Prism format.</summary>
    public static byte[] ToPrism(this ValidationResult result, PrismFormat format = PrismFormat.Binary, PrismOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(result);
        var document = new GuardPrismReport
        {
            IsValid = result.IsValid,
            ErrorCount = result.ErrorCount,
            WarningCount = result.WarningCount,
            Diagnostics = result.Errors.Select(error => new GuardPrismDiagnostic
            {
                Property = error.Property,
                Code = error.Code,
                Rule = error.Rule,
                Message = error.Message,
                Severity = error.Severity.ToString()
            }).ToArray()
        };
        return global::Sunmeat.Prism.Prism.Serialize(document, format, options);
    }
}

/// <summary>A portable Prism validation report.</summary>
public sealed class GuardPrismReport
{
    /// <summary>Whether the validated model passed.</summary>
    public bool IsValid { get; set; }
    /// <summary>Number of errors.</summary>
    public int ErrorCount { get; set; }
    /// <summary>Number of warnings.</summary>
    public int WarningCount { get; set; }
    /// <summary>Report diagnostics in validation order.</summary>
    public GuardPrismDiagnostic[] Diagnostics { get; set; } = [];
}

/// <summary>A diagnostic serialized independently of the validated value.</summary>
public sealed class GuardPrismDiagnostic
{
    /// <summary>Member path.</summary>
    public string Property { get; set; } = "";
    /// <summary>Machine-readable code.</summary>
    public string Code { get; set; } = "";
    /// <summary>Rule identifier.</summary>
    public string Rule { get; set; } = "";
    /// <summary>Localized diagnostic.</summary>
    public string Message { get; set; } = "";
    /// <summary>Diagnostic severity.</summary>
    public string Severity { get; set; } = "";
}
