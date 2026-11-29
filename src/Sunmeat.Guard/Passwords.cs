using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace Sunmeat.Guard;

/// <summary>Configurable offline password constraints. Lengths count Unicode scalar values.</summary>
public sealed class PasswordPolicy
{
    /// <summary>Minimum length.</summary>
    public int MinimumLength { get; set; } = 8;
    /// <summary>Maximum length.</summary>
    public int MaximumLength { get; set; } = 128;
    /// <summary>Requires a Unicode decimal digit.</summary>
    public bool RequireDigit { get; set; }
    /// <summary>Requires an uppercase letter.</summary>
    public bool RequireUpperCase { get; set; }
    /// <summary>Requires a lowercase letter.</summary>
    public bool RequireLowerCase { get; set; }
    /// <summary>Requires a symbol or punctuation.</summary>
    public bool RequireSpecialCharacter { get; set; }
    /// <summary>Rejects a small set of widely used passwords.</summary>
    public bool RejectCommonPasswords { get; set; } = true;
    /// <summary>Rejects runs of identical scalars above this count. Null disables this constraint.</summary>
    public int? MaxRepeatedCharacters { get; set; }
    /// <summary>Restricts password scalars to the given set.</summary>
    public string? AllowedCharacters { get; set; }
    /// <summary>Prohibits these scalars.</summary>
    public string? ForbiddenCharacters { get; set; }
    /// <summary>Optional local lookup of compromised values. The callback receives the password and must protect it.</summary>
    public Func<string, bool>? IsCompromised { get; set; }
}

/// <summary>Approximate offline strength classification.</summary>
public enum PasswordStrength
{
    /// <summary>Immediately predictable.</summary>
    VeryWeak,
    /// <summary>Short or easily guessed.</summary>
    Weak,
    /// <summary>Limited resistance to guessing.</summary>
    Fair,
    /// <summary>Longer with more variety.</summary>
    Strong,
    /// <summary>Highest heuristic band.</summary>
    VeryStrong
}

/// <summary>Approximate strength and suggestions, without retaining the source password.</summary>
public sealed record PasswordAssessment(int Score, PasswordStrength Strength, ImmutableArray<string> Suggestions);

public static partial class Guard
{
    /// <summary>Estimates strength locally. The result never contains the password.</summary>
    public static PasswordAssessment AssessPassword(string? value, CultureInfo? culture = null) => PasswordRules.Assess(value, culture);
}

internal static class PasswordRules
{
    private static readonly HashSet<string> Common = new([
        "password", "password1", "password123", "password123!", "12345678", "123456789", "1234567890",
        "qwerty123", "qwertyuiop", "qwerty12345", "letmein", "iloveyou", "welcome123",
        "admin123", "monkey123", "11111111", "123456789012", "correcthorsebatterystaple"
    ], StringComparer.OrdinalIgnoreCase);

    public static bool IsAllowed(string? value, Action<PasswordPolicy>? configure, bool strong = false)
    {
        var policy = strong ? new PasswordPolicy { MinimumLength = 12, MaxRepeatedCharacters = 3 } : new PasswordPolicy();
        configure?.Invoke(policy);
        if (policy.MinimumLength is < 1 or > 4096 || policy.MaximumLength < policy.MinimumLength ||
            policy.MaximumLength > 4096 || policy.MaxRepeatedCharacters is < 1 ||
            policy.AllowedCharacters is { } allowed && !Guard.ValidUnicode(allowed) ||
            policy.ForbiddenCharacters is { } forbidden && !Guard.ValidUnicode(forbidden))
            throw new ArgumentException("Invalid password policy.");

        if (value is null || value.Length > policy.MaximumLength * 2 || !Guard.ValidUnicode(value) ||
            policy.RejectCommonPasswords && Common.Contains(value) ||
            policy.MaxRepeatedCharacters is { } maximum && !Guard.IsNoRepeatedCharacters(value, maximum))
            return false;

        var permitted = policy.AllowedCharacters?.EnumerateRunes().ToHashSet();
        var prohibited = policy.ForbiddenCharacters?.EnumerateRunes().ToHashSet();
        var length = 0;
        var digit = false;
        var upper = false;
        var lower = false;
        var special = false;
        foreach (var rune in value.EnumerateRunes())
        {
            length++;
            if (Rune.IsControl(rune) || permitted?.Contains(rune) == false || prohibited?.Contains(rune) == true)
                return false;
            digit |= Rune.IsDigit(rune);
            upper |= Rune.IsUpper(rune);
            lower |= Rune.IsLower(rune);
            special |= Rune.IsPunctuation(rune) || Rune.IsSymbol(rune);
        }
        return length >= policy.MinimumLength && length <= policy.MaximumLength &&
            (!policy.RequireDigit || digit) && (!policy.RequireUpperCase || upper) &&
            (!policy.RequireLowerCase || lower) && (!policy.RequireSpecialCharacter || special) &&
            policy.IsCompromised?.Invoke(value) != true;
    }

    public static PasswordAssessment Assess(string? value, CultureInfo? culture)
    {
        culture ??= CultureInfo.CurrentUICulture;
        if (value is not { Length: > 0 and <= 8192 } || !Guard.ValidUnicode(value))
            return new(0, PasswordStrength.VeryWeak, [GuardMessages.Get("STRONG_PASSWORD", culture)]);
        var length = value.EnumerateRunes().Count();
        var unique = value.EnumerateRunes().Distinct().Count();
        var score = Math.Min(4, (length / 4 + unique / 5) / 2);
        if (Common.Contains(value))
            score = 0;
        else if (!Guard.IsNoRepeatedCharacters(value, 3))
            score = Math.Min(score, 1);
        return new(score, (PasswordStrength)score,
            score >= 3 ? [] : [GuardMessages.Get("STRONG_PASSWORD", culture)]);
    }
}
