using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace Sunmeat.Guard;

public static partial class Guard
{
    /// <summary>Returns a nonempty string.</summary>
    public static string NotNullOrEmpty([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) => NotEmpty(value, name);

    /// <summary>Returns a string containing a non-whitespace character.</summary>
    public static string NotNullOrWhiteSpace([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) => NotWhiteSpace(value, name);

    private static bool CheckLength(string? value, int minimum, int maximum)
    {
        CheckNonnegativeRange(minimum, maximum);
        return value is not null && value.Length >= minimum && value.Length <= maximum;
    }

    internal static void CheckNonnegativeRange(int minimum, int maximum)
    {
        if (minimum < 0 || maximum < minimum)
            throw new ArgumentException("The configured bounds are invalid.");
    }

    private static bool CheckComparison(string? value, string part, StringComparison comparison,
        Func<string, string, StringComparison, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(part);
        if (!Enum.IsDefined(comparison))
            throw new ArgumentOutOfRangeException(nameof(comparison));
        return value is not null && predicate(value, part, comparison);
    }

    private static bool CheckRegex(string? value, string pattern, TimeSpan? timeout)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        timeout ??= TimeSpan.FromMilliseconds(250);
        if (timeout <= TimeSpan.Zero || timeout > TimeSpan.FromSeconds(5) || pattern.Length > 4096)
            throw new ArgumentException("Invalid regular expression limits.");
        var expression = new Regex(pattern, RegexOptions.CultureInvariant, timeout.Value);
        if (value is not { Length: <= 1_000_000 })
            return false;
        try { return expression.IsMatch(value); }
        catch (RegexMatchTimeoutException)
        {
            // RegexMatchTimeoutException retains the original input in its Input property.
            throw new TimeoutException("Guard regular expression evaluation timed out.");
        }
    }

    internal static bool ValidUnicode(string value)
    {
        var text = value.AsSpan();
        while (!text.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(text, out _, out var consumed) != OperationStatus.Done)
                return false;
            text = text[consumed..];
        }
        return true;
    }

    private static bool CheckRunes(string? value, Func<Rune, bool> predicate)
    {
        if (string.IsNullOrEmpty(value) || !ValidUnicode(value))
            return false;
        foreach (var rune in value.EnumerateRunes())
        {
            if (!predicate(rune))
                return false;
        }
        return true;
    }

    private static bool ValidCase(string? value, bool upper)
    {
        if (string.IsNullOrEmpty(value) || !ValidUnicode(value))
            return false;
        var found = false;
        foreach (var rune in value.EnumerateRunes())
        {
            if (Rune.ToUpperInvariant(rune) == Rune.ToLowerInvariant(rune))
                continue;
            found = true;
            if (rune != (upper ? Rune.ToUpperInvariant(rune) : Rune.ToLowerInvariant(rune)))
                return false;
        }
        return found;
    }

    private static bool CheckNormalization(string? value, NormalizationForm form)
    {
        if (!Enum.IsDefined(form))
            throw new ArgumentOutOfRangeException(nameof(form));
        return value is not null && ValidUnicode(value) && value.IsNormalized(form);
    }

    private static bool CheckCharacters(string? value, string characters, bool allowed)
    {
        ArgumentNullException.ThrowIfNull(characters);
        if (!ValidUnicode(characters))
            throw new ArgumentException("A character set must contain well-formed Unicode.", nameof(characters));
        if (value is null || !ValidUnicode(value))
            return false;
        var allowedRunes = characters.EnumerateRunes().ToHashSet();
        foreach (var rune in value.EnumerateRunes())
        {
            if (allowedRunes.Contains(rune) != allowed)
                return false;
        }
        return true;
    }

    private static bool CheckUnits(string? value, int minimum, int maximum, bool lines)
    {
        CheckNonnegativeRange(minimum, maximum);
        if (value is null)
            return false;
        var count = lines && value.Length > 0 ? 1 : 0;
        var inside = false;
        for (var i = 0; i < value.Length; i++)
        {
            var character = value[i];
            if (lines)
            {
                if (character == '\r' || character == '\n' && (i == 0 || value[i - 1] != '\r'))
                    count++;
            }
            else
            {
                var previous = inside;
                inside = !char.IsWhiteSpace(character);
                if (inside && !previous)
                    count++;
            }
            if (count > maximum)
                return false;
        }
        return count >= minimum && count <= maximum;
    }

    private static bool CheckRepetition(string? value, int maximum)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maximum, 1);
        if (value is null || !ValidUnicode(value))
            return false;
        Rune? last = null;
        var repetitions = 0;
        foreach (var rune in value.EnumerateRunes())
        {
            repetitions = rune == last ? repetitions + 1 : 1;
            if (repetitions > maximum)
                return false;
            last = rune;
        }
        return true;
    }
}
