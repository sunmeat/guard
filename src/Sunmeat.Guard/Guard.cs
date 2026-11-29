using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Sunmeat.Guard;

/// <summary>Argument clauses, boolean predicates, and fluent validation entry points.</summary>
public static partial class Guard
{
    /// <summary>Returns a non-null value or throws a localized argument exception.</summary>
    [return: NotNull]
    public static T NotNull<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        value is not null ? value : throw new ArgumentNullException(SafeName(name), GuardMessages.Get("NOT_NULL"));

    /// <summary>Returns the value if it is null.</summary>
    public static T? Null<T>(T? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(value is null, value, "NULL", name);

    /// <summary>Checks that a value is not null.</summary>
    public static bool IsNotNull<T>([NotNullWhen(true)] T? value) => value is not null;

    /// <summary>Checks that a value is null.</summary>
    public static bool IsNull<T>([NotNullWhen(false)] T? value) => value is null;

    /// <summary>Returns a value that differs from the type's default.</summary>
    [return: NotNull]
    public static T NotDefault<T>([NotNull] T value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNotDefault(value) ? value : throw InvalidArgument("NOT_DEFAULT", name);

    /// <summary>Uses the type's default equality comparer to compare against default.</summary>
    public static bool IsNotDefault<T>([NotNullWhen(true)] T value) =>
        value is not null && !EqualityComparer<T>.Default.Equals(value, default!);

    /// <summary>Returns a value that satisfies a custom predicate.</summary>
    public static T Must<T>(T value, Func<T, bool> predicate, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return Require(predicate(value), value, "PREDICATE", name);
    }

    /// <summary>Evaluates a custom predicate.</summary>
    public static bool IsSatisfied<T>(T value, Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return predicate(value);
    }

    /// <summary>Starts a fluent validator bound to one supplied model.</summary>
    public static ValidationBuilder<T> Check<T>(T value) => new(value);

    /// <summary>Starts a reusable validator definition.</summary>
    public static ValidationBuilder<T> For<T>() => new();

    internal static T Require<T>(bool valid, T value, string code, string? name, bool range = false)
    {
        if (valid)
            return value;
        throw InvalidArgument(code, name, range);
    }

    internal static ArgumentException InvalidArgument(string code, string? name, bool range = false)
    {
        var message = GuardMessages.Get(code, CultureInfo.CurrentUICulture);
        return range ? new ArgumentOutOfRangeException(SafeName(name), message) : new ArgumentException(message, SafeName(name));
    }

    private static string SafeName(string? name)
    {
        if (string.IsNullOrEmpty(name) || name.Length > 128)
            return "value";
        var nextIdentifier = true;
        foreach (var character in name)
        {
            if (nextIdentifier)
            {
                if (!(char.IsLetter(character) || character == '_'))
                    return "value";
                nextIdentifier = false;
            }
            else if (character == '.')
            {
                nextIdentifier = true;
            }
            else if (!(char.IsLetterOrDigit(character) || character == '_'))
            {
                return "value";
            }
        }
        return nextIdentifier ? "value" : name;
    }
}
