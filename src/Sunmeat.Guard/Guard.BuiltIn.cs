using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Sunmeat.Guard;

public static partial class Guard
{
    /// <summary>Checks the NotEmpty rule.</summary>
    public static bool IsNotEmpty([NotNullWhen(true)] string? value) => !string.IsNullOrEmpty(value);

    /// <summary>Returns the value when the NotEmpty rule succeeds. Throws for invalid arguments.</summary>
    public static string NotEmpty([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNotEmpty(value) ? value : throw InvalidArgument("NOT_EMPTY", name);

    /// <summary>Checks the Empty rule.</summary>
    public static bool IsEmpty([NotNullWhen(true)] string? value) => value is { Length: 0 };

    /// <summary>Returns the value when the Empty rule succeeds. Throws for invalid arguments.</summary>
    public static string Empty([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsEmpty(value) ? value : throw InvalidArgument("EMPTY", name);

    /// <summary>Checks the NotWhiteSpace rule.</summary>
    public static bool IsNotWhiteSpace([NotNullWhen(true)] string? value) => !string.IsNullOrWhiteSpace(value);

    /// <summary>Returns the value when the NotWhiteSpace rule succeeds. Throws for invalid arguments.</summary>
    public static string NotWhiteSpace([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNotWhiteSpace(value) ? value : throw InvalidArgument("NOT_WHITE_SPACE", name);

    /// <summary>Checks the MinLength rule.</summary>
    public static bool IsMinLength([NotNullWhen(true)] string? value, int minimum) => CheckLength(value, minimum, int.MaxValue);

    /// <summary>Returns the value when the MinLength rule succeeds. Throws for invalid arguments.</summary>
    public static string MinLength([NotNull] string? value, int minimum, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsMinLength(value, minimum) ? value : throw InvalidArgument("MIN_LENGTH", name);

    /// <summary>Checks the MaxLength rule.</summary>
    public static bool IsMaxLength([NotNullWhen(true)] string? value, int maximum) => CheckLength(value, 0, maximum);

    /// <summary>Returns the value when the MaxLength rule succeeds. Throws for invalid arguments.</summary>
    public static string MaxLength([NotNull] string? value, int maximum, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsMaxLength(value, maximum) ? value : throw InvalidArgument("MAX_LENGTH", name);

    /// <summary>Checks the Length rule.</summary>
    public static bool IsLength([NotNullWhen(true)] string? value, int length) => CheckLength(value, length, length);

    /// <summary>Returns the value when the Length rule succeeds. Throws for invalid arguments.</summary>
    public static string Length([NotNull] string? value, int length, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsLength(value, length) ? value : throw InvalidArgument("LENGTH", name);

    /// <summary>Checks the LengthBetween rule.</summary>
    public static bool IsLengthBetween([NotNullWhen(true)] string? value, int minimum, int maximum) => CheckLength(value, minimum, maximum);

    /// <summary>Returns the value when the LengthBetween rule succeeds. Throws for invalid arguments.</summary>
    public static string LengthBetween([NotNull] string? value, int minimum, int maximum, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsLengthBetween(value, minimum, maximum) ? value : throw InvalidArgument("LENGTH_BETWEEN", name);

    /// <summary>Checks the Contains rule.</summary>
    public static bool IsContains([NotNullWhen(true)] string? value, string part, StringComparison comparison = StringComparison.Ordinal) => CheckComparison(value, part, comparison, static (value, part, comparison) => value.Contains(part, comparison));

    /// <summary>Returns the value when the Contains rule succeeds. Throws for invalid arguments.</summary>
    public static string Contains([NotNull] string? value, string part, StringComparison comparison = StringComparison.Ordinal, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsContains(value, part, comparison) ? value : throw InvalidArgument("CONTAINS", name);

    /// <summary>Checks the DoesNotContain rule.</summary>
    public static bool IsDoesNotContain([NotNullWhen(true)] string? value, string part, StringComparison comparison = StringComparison.Ordinal) => CheckComparison(value, part, comparison, static (value, part, comparison) => !value.Contains(part, comparison));

    /// <summary>Returns the value when the DoesNotContain rule succeeds. Throws for invalid arguments.</summary>
    public static string DoesNotContain([NotNull] string? value, string part, StringComparison comparison = StringComparison.Ordinal, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsDoesNotContain(value, part, comparison) ? value : throw InvalidArgument("DOES_NOT_CONTAIN", name);

    /// <summary>Checks the StartsWith rule.</summary>
    public static bool IsStartsWith([NotNullWhen(true)] string? value, string part, StringComparison comparison = StringComparison.Ordinal) => CheckComparison(value, part, comparison, static (value, part, comparison) => value.StartsWith(part, comparison));

    /// <summary>Returns the value when the StartsWith rule succeeds. Throws for invalid arguments.</summary>
    public static string StartsWith([NotNull] string? value, string part, StringComparison comparison = StringComparison.Ordinal, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsStartsWith(value, part, comparison) ? value : throw InvalidArgument("STARTS_WITH", name);

    /// <summary>Checks the EndsWith rule.</summary>
    public static bool IsEndsWith([NotNullWhen(true)] string? value, string part, StringComparison comparison = StringComparison.Ordinal) => CheckComparison(value, part, comparison, static (value, part, comparison) => value.EndsWith(part, comparison));

    /// <summary>Returns the value when the EndsWith rule succeeds. Throws for invalid arguments.</summary>
    public static string EndsWith([NotNull] string? value, string part, StringComparison comparison = StringComparison.Ordinal, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsEndsWith(value, part, comparison) ? value : throw InvalidArgument("ENDS_WITH", name);

    /// <summary>Checks the Matches rule.</summary>
    public static bool IsMatches([NotNullWhen(true)] string? value, string pattern, TimeSpan? timeout = null) => CheckRegex(value, pattern, timeout);

    /// <summary>Returns the value when the Matches rule succeeds. Throws for invalid arguments.</summary>
    public static string Matches([NotNull] string? value, string pattern, TimeSpan? timeout = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsMatches(value, pattern, timeout) ? value : throw InvalidArgument("MATCHES", name);

    /// <summary>Checks the Alphanumeric rule.</summary>
    public static bool IsAlphanumeric([NotNullWhen(true)] string? value) => CheckRunes(value, Rune.IsLetterOrDigit);

    /// <summary>Returns the value when the Alphanumeric rule succeeds. Throws for invalid arguments.</summary>
    public static string Alphanumeric([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsAlphanumeric(value) ? value : throw InvalidArgument("ALPHANUMERIC", name);

    /// <summary>Checks the Alphabetic rule.</summary>
    public static bool IsAlphabetic([NotNullWhen(true)] string? value) => CheckRunes(value, Rune.IsLetter);

    /// <summary>Returns the value when the Alphabetic rule succeeds. Throws for invalid arguments.</summary>
    public static string Alphabetic([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsAlphabetic(value) ? value : throw InvalidArgument("ALPHABETIC", name);

    /// <summary>Checks the Numeric rule.</summary>
    public static bool IsNumeric([NotNullWhen(true)] string? value) => CheckRunes(value, Rune.IsDigit);

    /// <summary>Returns the value when the Numeric rule succeeds. Throws for invalid arguments.</summary>
    public static string Numeric([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNumeric(value) ? value : throw InvalidArgument("NUMERIC", name);

    /// <summary>Checks the Ascii rule.</summary>
    public static bool IsAscii([NotNullWhen(true)] string? value) => value is not null && value.All(char.IsAscii);

    /// <summary>Returns the value when the Ascii rule succeeds. Throws for invalid arguments.</summary>
    public static string Ascii([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsAscii(value) ? value : throw InvalidArgument("ASCII", name);

    /// <summary>Checks the NoControlCharacters rule.</summary>
    public static bool IsNoControlCharacters([NotNullWhen(true)] string? value) => value is not null && !value.Any(char.IsControl) && ValidUnicode(value);

    /// <summary>Returns the value when the NoControlCharacters rule succeeds. Throws for invalid arguments.</summary>
    public static string NoControlCharacters([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNoControlCharacters(value) ? value : throw InvalidArgument("NO_CONTROL", name);

    /// <summary>Checks the NoWhiteSpace rule.</summary>
    public static bool IsNoWhiteSpace([NotNullWhen(true)] string? value) => value is not null && !value.Any(char.IsWhiteSpace);

    /// <summary>Returns the value when the NoWhiteSpace rule succeeds. Throws for invalid arguments.</summary>
    public static string NoWhiteSpace([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNoWhiteSpace(value) ? value : throw InvalidArgument("NO_WHITE_SPACE", name);

    /// <summary>Checks the UpperCase rule.</summary>
    public static bool IsUpperCase([NotNullWhen(true)] string? value) => ValidCase(value, true);

    /// <summary>Returns the value when the UpperCase rule succeeds. Throws for invalid arguments.</summary>
    public static string UpperCase([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsUpperCase(value) ? value : throw InvalidArgument("UPPER_CASE", name);

    /// <summary>Checks the LowerCase rule.</summary>
    public static bool IsLowerCase([NotNullWhen(true)] string? value) => ValidCase(value, false);

    /// <summary>Returns the value when the LowerCase rule succeeds. Throws for invalid arguments.</summary>
    public static string LowerCase([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsLowerCase(value) ? value : throw InvalidArgument("LOWER_CASE", name);

    /// <summary>Checks the Unicode rule.</summary>
    public static bool IsUnicode([NotNullWhen(true)] string? value) => value is not null && ValidUnicode(value);

    /// <summary>Returns the value when the Unicode rule succeeds. Throws for invalid arguments.</summary>
    public static string Unicode([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsUnicode(value) ? value : throw InvalidArgument("UNICODE", name);

    /// <summary>Checks the Normalized rule.</summary>
    public static bool IsNormalized([NotNullWhen(true)] string? value, NormalizationForm form = NormalizationForm.FormC) => CheckNormalization(value, form);

    /// <summary>Returns the value when the Normalized rule succeeds. Throws for invalid arguments.</summary>
    public static string Normalized([NotNull] string? value, NormalizationForm form = NormalizationForm.FormC, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNormalized(value, form) ? value : throw InvalidArgument("NORMALIZED", name);

    /// <summary>Checks the AllowedCharacters rule.</summary>
    public static bool IsAllowedCharacters([NotNullWhen(true)] string? value, string characters) => CheckCharacters(value, characters, true);

    /// <summary>Returns the value when the AllowedCharacters rule succeeds. Throws for invalid arguments.</summary>
    public static string AllowedCharacters([NotNull] string? value, string characters, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsAllowedCharacters(value, characters) ? value : throw InvalidArgument("ALLOWED_CHARACTERS", name);

    /// <summary>Checks the ForbiddenCharacters rule.</summary>
    public static bool IsForbiddenCharacters([NotNullWhen(true)] string? value, string characters) => CheckCharacters(value, characters, false);

    /// <summary>Returns the value when the ForbiddenCharacters rule succeeds. Throws for invalid arguments.</summary>
    public static string ForbiddenCharacters([NotNull] string? value, string characters, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsForbiddenCharacters(value, characters) ? value : throw InvalidArgument("FORBIDDEN_CHARACTERS", name);

    /// <summary>Checks the WordCount rule.</summary>
    public static bool IsWordCount([NotNullWhen(true)] string? value, int minimum, int maximum) => CheckUnits(value, minimum, maximum, false);

    /// <summary>Returns the value when the WordCount rule succeeds. Throws for invalid arguments.</summary>
    public static string WordCount([NotNull] string? value, int minimum, int maximum, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsWordCount(value, minimum, maximum) ? value : throw InvalidArgument("WORD_COUNT", name);

    /// <summary>Checks the LineCount rule.</summary>
    public static bool IsLineCount([NotNullWhen(true)] string? value, int minimum, int maximum) => CheckUnits(value, minimum, maximum, true);

    /// <summary>Returns the value when the LineCount rule succeeds. Throws for invalid arguments.</summary>
    public static string LineCount([NotNull] string? value, int minimum, int maximum, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsLineCount(value, minimum, maximum) ? value : throw InvalidArgument("LINE_COUNT", name);

    /// <summary>Checks the NoRepeatedCharacters rule.</summary>
    public static bool IsNoRepeatedCharacters([NotNullWhen(true)] string? value, int maximum = 3) => CheckRepetition(value, maximum);

    /// <summary>Returns the value when the NoRepeatedCharacters rule succeeds. Throws for invalid arguments.</summary>
    public static string NoRepeatedCharacters([NotNull] string? value, int maximum = 3, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsNoRepeatedCharacters(value, maximum) ? value : throw InvalidArgument("REPEATED_CHARACTERS", name);

    /// <summary>Checks the Positive rule.</summary>
    public static bool IsPositive<TNumber>(TNumber value) where TNumber : INumber<TNumber> => value > TNumber.Zero;

    /// <summary>Returns the value when the Positive rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber Positive<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsPositive(value), value, "POSITIVE", name, range: true);

    /// <summary>Checks the Negative rule.</summary>
    public static bool IsNegative<TNumber>(TNumber value) where TNumber : INumber<TNumber> => value < TNumber.Zero;

    /// <summary>Returns the value when the Negative rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber Negative<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsNegative(value), value, "NEGATIVE", name, range: true);

    /// <summary>Checks the NonNegative rule.</summary>
    public static bool IsNonNegative<TNumber>(TNumber value) where TNumber : INumber<TNumber> => value >= TNumber.Zero;

    /// <summary>Returns the value when the NonNegative rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber NonNegative<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsNonNegative(value), value, "NON_NEGATIVE", name, range: true);

    /// <summary>Checks the NonPositive rule.</summary>
    public static bool IsNonPositive<TNumber>(TNumber value) where TNumber : INumber<TNumber> => value <= TNumber.Zero;

    /// <summary>Returns the value when the NonPositive rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber NonPositive<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsNonPositive(value), value, "NON_POSITIVE", name, range: true);

    /// <summary>Checks the NonZero rule.</summary>
    public static bool IsNonZero<TNumber>(TNumber value) where TNumber : INumber<TNumber> => !TNumber.IsNaN(value) && value != TNumber.Zero;

    /// <summary>Returns the value when the NonZero rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber NonZero<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsNonZero(value), value, "NON_ZERO", name, range: true);

    /// <summary>Checks the GreaterThan rule.</summary>
    public static bool IsGreaterThan<TNumber>(TNumber value, TNumber bound) where TNumber : INumber<TNumber> => CheckBound(bound) && value > bound;

    /// <summary>Returns the value when the GreaterThan rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber GreaterThan<TNumber>(TNumber value, TNumber bound, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsGreaterThan(value, bound), value, "GREATER_THAN", name, range: true);

    /// <summary>Checks the GreaterThanOrEqual rule.</summary>
    public static bool IsGreaterThanOrEqual<TNumber>(TNumber value, TNumber bound) where TNumber : INumber<TNumber> => CheckBound(bound) && value >= bound;

    /// <summary>Returns the value when the GreaterThanOrEqual rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber GreaterThanOrEqual<TNumber>(TNumber value, TNumber bound, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsGreaterThanOrEqual(value, bound), value, "GREATER_OR_EQUAL", name, range: true);

    /// <summary>Checks the LessThan rule.</summary>
    public static bool IsLessThan<TNumber>(TNumber value, TNumber bound) where TNumber : INumber<TNumber> => CheckBound(bound) && value < bound;

    /// <summary>Returns the value when the LessThan rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber LessThan<TNumber>(TNumber value, TNumber bound, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsLessThan(value, bound), value, "LESS_THAN", name, range: true);

    /// <summary>Checks the LessThanOrEqual rule.</summary>
    public static bool IsLessThanOrEqual<TNumber>(TNumber value, TNumber bound) where TNumber : INumber<TNumber> => CheckBound(bound) && value <= bound;

    /// <summary>Returns the value when the LessThanOrEqual rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber LessThanOrEqual<TNumber>(TNumber value, TNumber bound, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsLessThanOrEqual(value, bound), value, "LESS_OR_EQUAL", name, range: true);

    /// <summary>Checks the InRange rule.</summary>
    public static bool IsInRange<TNumber>(TNumber value, TNumber minimum, TNumber maximum, bool inclusive = true) where TNumber : INumber<TNumber> => CheckNumberRange(value, minimum, maximum, inclusive, false);

    /// <summary>Returns the value when the InRange rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber InRange<TNumber>(TNumber value, TNumber minimum, TNumber maximum, bool inclusive = true, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsInRange(value, minimum, maximum, inclusive), value, "IN_RANGE", name, range: true);

    /// <summary>Checks the OutOfRange rule.</summary>
    public static bool IsOutOfRange<TNumber>(TNumber value, TNumber minimum, TNumber maximum, bool inclusive = true) where TNumber : INumber<TNumber> => CheckNumberRange(value, minimum, maximum, inclusive, true);

    /// <summary>Returns the value when the OutOfRange rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber OutOfRange<TNumber>(TNumber value, TNumber minimum, TNumber maximum, bool inclusive = true, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsOutOfRange(value, minimum, maximum, inclusive), value, "OUT_OF_RANGE", name, range: true);

    /// <summary>Checks the Even rule.</summary>
    public static bool IsEven<TNumber>(TNumber value) where TNumber : INumber<TNumber> => TNumber.IsEvenInteger(value);

    /// <summary>Returns the value when the Even rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber Even<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsEven(value), value, "EVEN", name, range: true);

    /// <summary>Checks the Odd rule.</summary>
    public static bool IsOdd<TNumber>(TNumber value) where TNumber : INumber<TNumber> => TNumber.IsOddInteger(value);

    /// <summary>Returns the value when the Odd rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber Odd<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsOdd(value), value, "ODD", name, range: true);

    /// <summary>Checks the MultipleOf rule.</summary>
    public static bool IsMultipleOf<TNumber>(TNumber value, TNumber divisor) where TNumber : INumber<TNumber> => CheckMultiple(value, divisor);

    /// <summary>Returns the value when the MultipleOf rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber MultipleOf<TNumber>(TNumber value, TNumber divisor, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsMultipleOf(value, divisor), value, "MULTIPLE_OF", name, range: true);

    /// <summary>Checks the Finite rule.</summary>
    public static bool IsFinite<TNumber>(TNumber value) where TNumber : INumber<TNumber> => TNumber.IsFinite(value);

    /// <summary>Returns the value when the Finite rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber Finite<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsFinite(value), value, "FINITE", name, range: true);

    /// <summary>Checks the NotNaN rule.</summary>
    public static bool IsNotNaN<TNumber>(TNumber value) where TNumber : INumber<TNumber> => !TNumber.IsNaN(value);

    /// <summary>Returns the value when the NotNaN rule succeeds. Throws for invalid arguments.</summary>
    public static TNumber NotNaN<TNumber>(TNumber value, [CallerArgumentExpression(nameof(value))] string? name = null) where TNumber : INumber<TNumber> =>
        Require(IsNotNaN(value), value, "NOT_NAN", name, range: true);

    /// <summary>Checks the Port rule.</summary>
    public static bool IsPort(int value) => value is >= 1 and <= 65535;

    /// <summary>Returns the value when the Port rule succeeds. Throws for invalid arguments.</summary>
    public static int Port(int value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsPort(value), value, "PORT", name, range: true);

    /// <summary>Checks the Email rule.</summary>
    public static bool IsEmail([NotNullWhen(true)] string? value) => InternetRules.Email(value);

    /// <summary>Returns the value when the Email rule succeeds. Throws for invalid arguments.</summary>
    public static string Email([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsEmail(value) ? value : throw InvalidArgument("EMAIL", name);

    /// <summary>Checks the Phone rule.</summary>
    public static bool IsPhone([NotNullWhen(true)] string? value) => InternetRules.Phone(value);

    /// <summary>Returns the value when the Phone rule succeeds. Throws for invalid arguments.</summary>
    public static string Phone([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsPhone(value) ? value : throw InvalidArgument("PHONE", name);

    /// <summary>Checks the Url rule.</summary>
    public static bool IsUrl([NotNullWhen(true)] string? value) => InternetRules.Url(value);

    /// <summary>Returns the value when the Url rule succeeds. Throws for invalid arguments.</summary>
    public static string Url([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsUrl(value) ? value : throw InvalidArgument("URL", name);

    /// <summary>Checks the Uri rule.</summary>
    public static bool IsUri([NotNullWhen(true)] string? value, UriKind kind = UriKind.RelativeOrAbsolute) => InternetRules.Uri(value, kind);

    /// <summary>Returns the value when the Uri rule succeeds. Throws for invalid arguments.</summary>
    public static string Uri([NotNull] string? value, UriKind kind = UriKind.RelativeOrAbsolute, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsUri(value, kind) ? value : throw InvalidArgument("URI", name);

    /// <summary>Checks the Domain rule.</summary>
    public static bool IsDomain([NotNullWhen(true)] string? value) => InternetRules.Domain(value);

    /// <summary>Returns the value when the Domain rule succeeds. Throws for invalid arguments.</summary>
    public static string Domain([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsDomain(value) ? value : throw InvalidArgument("DOMAIN", name);

    /// <summary>Checks the IpAddress rule.</summary>
    public static bool IsIpAddress([NotNullWhen(true)] string? value) => InternetRules.Address(value, null);

    /// <summary>Returns the value when the IpAddress rule succeeds. Throws for invalid arguments.</summary>
    public static string IpAddress([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsIpAddress(value) ? value : throw InvalidArgument("IP_ADDRESS", name);

    /// <summary>Checks the Ipv4 rule.</summary>
    public static bool IsIpv4([NotNullWhen(true)] string? value) => InternetRules.Address(value, AddressFamily.InterNetwork);

    /// <summary>Returns the value when the Ipv4 rule succeeds. Throws for invalid arguments.</summary>
    public static string Ipv4([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsIpv4(value) ? value : throw InvalidArgument("IPV4", name);

    /// <summary>Checks the Ipv6 rule.</summary>
    public static bool IsIpv6([NotNullWhen(true)] string? value) => InternetRules.Address(value, AddressFamily.InterNetworkV6);

    /// <summary>Returns the value when the Ipv6 rule succeeds. Throws for invalid arguments.</summary>
    public static string Ipv6([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsIpv6(value) ? value : throw InvalidArgument("IPV6", name);

    /// <summary>Checks the Cidr rule.</summary>
    public static bool IsCidr([NotNullWhen(true)] string? value) => InternetRules.Cidr(value);

    /// <summary>Returns the value when the Cidr rule succeeds. Throws for invalid arguments.</summary>
    public static string Cidr([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsCidr(value) ? value : throw InvalidArgument("CIDR", name);

    /// <summary>Checks the MacAddress rule.</summary>
    public static bool IsMacAddress([NotNullWhen(true)] string? value) => InternetRules.Mac(value);

    /// <summary>Returns the value when the MacAddress rule succeeds. Throws for invalid arguments.</summary>
    public static string MacAddress([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsMacAddress(value) ? value : throw InvalidArgument("MAC_ADDRESS", name);

    /// <summary>Checks the PostalCode rule.</summary>
    public static bool IsPostalCode([NotNullWhen(true)] string? value, string country) => InternetRules.PostalCode(value, country);

    /// <summary>Returns the value when the PostalCode rule succeeds. Throws for invalid arguments.</summary>
    public static string PostalCode([NotNull] string? value, string country, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsPostalCode(value, country) ? value : throw InvalidArgument("POSTAL_CODE", name);

    /// <summary>Checks the Guid rule.</summary>
    public static bool IsGuid([NotNullWhen(true)] string? value) => System.Guid.TryParse(value, out _);

    /// <summary>Returns the value when the Guid rule succeeds. Throws for invalid arguments.</summary>
    public static string Guid([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsGuid(value) ? value : throw InvalidArgument("GUID", name);

    /// <summary>Checks the Ulid rule.</summary>
    public static bool IsUlid([NotNullWhen(true)] string? value) => IdentifierRules.Ulid(value);

    /// <summary>Returns the value when the Ulid rule succeeds. Throws for invalid arguments.</summary>
    public static string Ulid([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsUlid(value) ? value : throw InvalidArgument("ULID", name);

    /// <summary>Checks the Isbn10 rule.</summary>
    public static bool IsIsbn10([NotNullWhen(true)] string? value) => IdentifierRules.Isbn10(value);

    /// <summary>Returns the value when the Isbn10 rule succeeds. Throws for invalid arguments.</summary>
    public static string Isbn10([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsIsbn10(value) ? value : throw InvalidArgument("ISBN_10", name);

    /// <summary>Checks the Isbn13 rule.</summary>
    public static bool IsIsbn13([NotNullWhen(true)] string? value) => IdentifierRules.Gtin(value, 13, true);

    /// <summary>Returns the value when the Isbn13 rule succeeds. Throws for invalid arguments.</summary>
    public static string Isbn13([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsIsbn13(value) ? value : throw InvalidArgument("ISBN_13", name);

    /// <summary>Checks the Issn rule.</summary>
    public static bool IsIssn([NotNullWhen(true)] string? value) => IdentifierRules.Issn(value);

    /// <summary>Returns the value when the Issn rule succeeds. Throws for invalid arguments.</summary>
    public static string Issn([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsIssn(value) ? value : throw InvalidArgument("ISSN", name);

    /// <summary>Checks the Ean8 rule.</summary>
    public static bool IsEan8([NotNullWhen(true)] string? value) => IdentifierRules.Gtin(value, 8);

    /// <summary>Returns the value when the Ean8 rule succeeds. Throws for invalid arguments.</summary>
    public static string Ean8([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsEan8(value) ? value : throw InvalidArgument("EAN_8", name);

    /// <summary>Checks the Ean13 rule.</summary>
    public static bool IsEan13([NotNullWhen(true)] string? value) => IdentifierRules.Gtin(value, 13);

    /// <summary>Returns the value when the Ean13 rule succeeds. Throws for invalid arguments.</summary>
    public static string Ean13([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsEan13(value) ? value : throw InvalidArgument("EAN_13", name);

    /// <summary>Checks the UpcA rule.</summary>
    public static bool IsUpcA([NotNullWhen(true)] string? value) => IdentifierRules.Gtin(value, 12);

    /// <summary>Returns the value when the UpcA rule succeeds. Throws for invalid arguments.</summary>
    public static string UpcA([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsUpcA(value) ? value : throw InvalidArgument("UPC_A", name);

    /// <summary>Checks the Gtin rule.</summary>
    public static bool IsGtin([NotNullWhen(true)] string? value) => IdentifierRules.Gtin(value, null);

    /// <summary>Returns the value when the Gtin rule succeeds. Throws for invalid arguments.</summary>
    public static string Gtin([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsGtin(value) ? value : throw InvalidArgument("GTIN", name);

    /// <summary>Checks the Iban rule.</summary>
    public static bool IsIban([NotNullWhen(true)] string? value) => IdentifierRules.Iban(value);

    /// <summary>Returns the value when the Iban rule succeeds. Throws for invalid arguments.</summary>
    public static string Iban([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsIban(value) ? value : throw InvalidArgument("IBAN", name);

    /// <summary>Checks the Bic rule.</summary>
    public static bool IsBic([NotNullWhen(true)] string? value) => IdentifierRules.Bic(value);

    /// <summary>Returns the value when the Bic rule succeeds. Throws for invalid arguments.</summary>
    public static string Bic([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsBic(value) ? value : throw InvalidArgument("BIC", name);

    /// <summary>Checks the CreditCardNumber rule.</summary>
    public static bool IsCreditCardNumber([NotNullWhen(true)] string? value) => IdentifierRules.Luhn(value, 12, 19);

    /// <summary>Returns the value when the CreditCardNumber rule succeeds. Throws for invalid arguments.</summary>
    public static string CreditCardNumber([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsCreditCardNumber(value) ? value : throw InvalidArgument("CREDIT_CARD_NUMBER", name);

    /// <summary>Checks the LuhnChecksum rule.</summary>
    public static bool IsLuhnChecksum([NotNullWhen(true)] string? value) => IdentifierRules.Luhn(value, 2, 64);

    /// <summary>Returns the value when the LuhnChecksum rule succeeds. Throws for invalid arguments.</summary>
    public static string LuhnChecksum([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsLuhnChecksum(value) ? value : throw InvalidArgument("LUHN", name);

    /// <summary>Checks the SemanticVersion rule.</summary>
    public static bool IsSemanticVersion([NotNullWhen(true)] string? value) => IdentifierRules.SemVer(value);

    /// <summary>Returns the value when the SemanticVersion rule succeeds. Throws for invalid arguments.</summary>
    public static string SemanticVersion([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsSemanticVersion(value) ? value : throw InvalidArgument("SEMVER", name);

    /// <summary>Checks the Hex rule.</summary>
    public static bool IsHex([NotNullWhen(true)] string? value) => value is { Length: > 0 } && value.All(char.IsAsciiHexDigit);

    /// <summary>Returns the value when the Hex rule succeeds. Throws for invalid arguments.</summary>
    public static string Hex([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsHex(value) ? value : throw InvalidArgument("HEX", name);

    /// <summary>Checks the HexColor rule.</summary>
    public static bool IsHexColor([NotNullWhen(true)] string? value) => IdentifierRules.HexColor(value);

    /// <summary>Returns the value when the HexColor rule succeeds. Throws for invalid arguments.</summary>
    public static string HexColor([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsHexColor(value) ? value : throw InvalidArgument("HEX_COLOR", name);

    /// <summary>Checks the Rgb rule.</summary>
    public static bool IsRgb([NotNullWhen(true)] string? value) => IdentifierRules.Color(value, "rgb", false);

    /// <summary>Returns the value when the Rgb rule succeeds. Throws for invalid arguments.</summary>
    public static string Rgb([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsRgb(value) ? value : throw InvalidArgument("RGB", name);

    /// <summary>Checks the Rgba rule.</summary>
    public static bool IsRgba([NotNullWhen(true)] string? value) => IdentifierRules.Color(value, "rgba", false);

    /// <summary>Returns the value when the Rgba rule succeeds. Throws for invalid arguments.</summary>
    public static string Rgba([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsRgba(value) ? value : throw InvalidArgument("RGBA", name);

    /// <summary>Checks the Hsl rule.</summary>
    public static bool IsHsl([NotNullWhen(true)] string? value) => IdentifierRules.Color(value, "hsl", true);

    /// <summary>Returns the value when the Hsl rule succeeds. Throws for invalid arguments.</summary>
    public static string Hsl([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsHsl(value) ? value : throw InvalidArgument("HSL", name);

    /// <summary>Checks the Base64 rule.</summary>
    public static bool IsBase64([NotNullWhen(true)] string? value) => IdentifierRules.Base64(value, false);

    /// <summary>Returns the value when the Base64 rule succeeds. Throws for invalid arguments.</summary>
    public static string Base64([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsBase64(value) ? value : throw InvalidArgument("BASE64", name);

    /// <summary>Checks the Base64Url rule.</summary>
    public static bool IsBase64Url([NotNullWhen(true)] string? value) => IdentifierRules.Base64(value, true);

    /// <summary>Returns the value when the Base64Url rule succeeds. Throws for invalid arguments.</summary>
    public static string Base64Url([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsBase64Url(value) ? value : throw InvalidArgument("BASE64_URL", name);

    /// <summary>Checks the MimeType rule.</summary>
    public static bool IsMimeType([NotNullWhen(true)] string? value) => value is { Length: > 0 and <= 1024 } && MediaTypeHeaderValue.TryParse(value, out _);

    /// <summary>Returns the value when the MimeType rule succeeds. Throws for invalid arguments.</summary>
    public static string MimeType([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsMimeType(value) ? value : throw InvalidArgument("MIME_TYPE", name);

    /// <summary>Checks the CurrencyCode rule.</summary>
    public static bool IsCurrencyCode([NotNullWhen(true)] string? value) => IdentifierRules.Currency(value);

    /// <summary>Returns the value when the CurrencyCode rule succeeds. Throws for invalid arguments.</summary>
    public static string CurrencyCode([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsCurrencyCode(value) ? value : throw InvalidArgument("CURRENCY_CODE", name);

    /// <summary>Checks the CountryCode rule.</summary>
    public static bool IsCountryCode([NotNullWhen(true)] string? value) => IdentifierRules.Country(value);

    /// <summary>Returns the value when the CountryCode rule succeeds. Throws for invalid arguments.</summary>
    public static string CountryCode([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsCountryCode(value) ? value : throw InvalidArgument("COUNTRY_CODE", name);

    /// <summary>Checks the LanguageCode rule.</summary>
    public static bool IsLanguageCode([NotNullWhen(true)] string? value) => IdentifierRules.Language(value);

    /// <summary>Returns the value when the LanguageCode rule succeeds. Throws for invalid arguments.</summary>
    public static string LanguageCode([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsLanguageCode(value) ? value : throw InvalidArgument("LANGUAGE_CODE", name);

    /// <summary>Checks the Json rule.</summary>
    public static bool IsJson([NotNullWhen(true)] string? value, DocumentLimits? limits = null) => DocumentRules.Json(value, limits);

    /// <summary>Returns the value when the Json rule succeeds. Throws for invalid arguments.</summary>
    public static string Json([NotNull] string? value, DocumentLimits? limits = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsJson(value, limits) ? value : throw InvalidArgument("JSON", name);

    /// <summary>Checks the Xml rule.</summary>
    public static bool IsXml([NotNullWhen(true)] string? value, DocumentLimits? limits = null) => DocumentRules.Xml(value, limits);

    /// <summary>Returns the value when the Xml rule succeeds. Throws for invalid arguments.</summary>
    public static string Xml([NotNull] string? value, DocumentLimits? limits = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsXml(value, limits) ? value : throw InvalidArgument("XML", name);

    /// <summary>Checks the Password rule.</summary>
    public static bool IsPassword([NotNullWhen(true)] string? value, Action<PasswordPolicy>? configure = null) => PasswordRules.IsAllowed(value, configure);

    /// <summary>Returns the value when the Password rule succeeds. Throws for invalid arguments.</summary>
    public static string Password([NotNull] string? value, Action<PasswordPolicy>? configure = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsPassword(value, configure) ? value : throw InvalidArgument("PASSWORD", name);

    /// <summary>Checks the StrongPassword rule.</summary>
    public static bool IsStrongPassword([NotNullWhen(true)] string? value) => PasswordRules.IsAllowed(value, null, strong: true);

    /// <summary>Returns the value when the StrongPassword rule succeeds. Throws for invalid arguments.</summary>
    public static string StrongPassword([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        IsStrongPassword(value) ? value : throw InvalidArgument("STRONG_PASSWORD", name);

}
