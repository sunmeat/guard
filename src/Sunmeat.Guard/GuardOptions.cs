using System.Globalization;

namespace Sunmeat.Guard;

/// <summary>Determines which diagnostics invalidate a result.</summary>
public enum ValidationSeverity
{
    /// <summary>Informational diagnostic.</summary>
    Info,
    /// <summary>Non-blocking warning.</summary>
    Warning,
    /// <summary>Validation error.</summary>
    Error
}

/// <summary>Provides an optional localized translation for a stable error code.</summary>
public interface IGuardMessageProvider
{
    /// <summary>Returns a translation, or null to use the built-in message.</summary>
    string? GetMessage(string code, CultureInfo culture);
}

/// <summary>Per-run culture, limits, time provider and error policy.</summary>
public sealed record GuardOptions
{
    /// <summary>Run culture. Null uses CurrentUICulture.</summary>
    public CultureInfo? Culture { get; init; }
    /// <summary>Optional message overrides.</summary>
    public IGuardMessageProvider? MessageProvider { get; init; }
    /// <summary>Clock used by time-dependent custom rules.</summary>
    public TimeProvider TimeProvider { get; init; } = TimeProvider.System;
    /// <summary>Stops after the first diagnostic with Error severity.</summary>
    public bool StopOnFirstFailure { get; init; }
    /// <summary>Maximum diagnostics, including an explicit limit diagnostic when necessary.</summary>
    public int MaxErrors { get; init; } = 100;
    /// <summary>Maximum recursive validator depth.</summary>
    public int MaxDepth { get; init; } = 16;
    /// <summary>Maximum items traversed by a collection rule.</summary>
    public int MaxCollectionSize { get; init; } = 10_000;
    /// <summary>Optional validation deadline for the asynchronous run.</summary>
    public TimeSpan? AsyncTimeout { get; init; }

    internal void Check()
    {
        if (MaxErrors is < 1 or > 10_000 || MaxDepth is < 1 or > 64 ||
            MaxCollectionSize is < 1 or > 1_000_000 ||
            AsyncTimeout is { } timeout && (timeout <= TimeSpan.Zero || timeout > TimeSpan.FromDays(1)))
            throw new ArgumentException("Invalid Guard validation limits.");
        ArgumentNullException.ThrowIfNull(TimeProvider);
    }
}

/// <summary>Run state given to a custom rule.</summary>
public sealed class ValidationContext
{
    internal ValidationContext(GuardOptions options, string path, CancellationToken token)
    {
        Culture = CultureInfo.ReadOnly((CultureInfo)(options.Culture ?? CultureInfo.CurrentUICulture).Clone());
        TimeProvider = options.TimeProvider;
        PropertyPath = path;
        CancellationToken = token;
    }

    /// <summary>Culture of this validation run.</summary>
    public CultureInfo Culture { get; }
    /// <summary>Configured clock.</summary>
    public TimeProvider TimeProvider { get; }
    /// <summary>Current property path.</summary>
    public string PropertyPath { get; }
    /// <summary>Cancellation token for this run.</summary>
    public CancellationToken CancellationToken { get; }
}

/// <summary>Contract for a reusable custom synchronous rule. Implementations shared by callers must be thread-safe.</summary>
public interface IGuardRule<in T>
{
    /// <summary>Reports a sanitized error, or null for success.</summary>
    ValidationError? Validate(T value, ValidationContext context);
}

/// <summary>Contract for a reusable asynchronous rule.</summary>
public interface IAsyncGuardRule<in T>
{
    /// <summary>Reports a sanitized error, or null for success.</summary>
    ValueTask<ValidationError?> ValidateAsync(T value, ValidationContext context);
}
