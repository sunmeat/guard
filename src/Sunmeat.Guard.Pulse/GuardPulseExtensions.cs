using Sunmeat.Pulse;

namespace Sunmeat.Guard.Pulse;

/// <summary>Optional Pulse logging and terminal rendering.</summary>
public static class GuardPulseExtensions
{
    /// <summary>Logs counts only. Omits inputs, paths and diagnostic messages.</summary>
    public static void LogToPulse(this ValidationResult result, PulseLogger logger)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(logger);
        if (result.IsValid)
            logger.Info("Validation passed with {WarningCount} warnings", result.WarningCount);
        else
            logger.Warning("Validation failed with {ErrorCount} errors and {WarningCount} warnings", result.ErrorCount, result.WarningCount);
    }

    /// <summary>Explicitly renders the human-readable diagnostics in a Pulse panel.</summary>
    public static void ShowInPulse(this ValidationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        global::Sunmeat.Pulse.Pulse.Panel(result.ToText(), "Sunmeat.Guard");
    }
}
