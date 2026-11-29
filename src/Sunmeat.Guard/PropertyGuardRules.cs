using System.Numerics;
using System.Text;

namespace Sunmeat.Guard;

/// <summary>Core property rules shared with Guard clauses and boolean predicates.</summary>
public static partial class PropertyGuardRules
{
    /// <summary>Adds the NotEmpty rule to this property.</summary>
    public static PropertyRules<T, string?> NotEmpty<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsNotEmpty(value), "NOT_EMPTY");

    /// <summary>Adds the Empty rule to this property.</summary>
    public static PropertyRules<T, string?> Empty<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsEmpty(value), "EMPTY");

    /// <summary>Adds the NotWhiteSpace rule to this property.</summary>
    public static PropertyRules<T, string?> NotWhiteSpace<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsNotWhiteSpace(value), "NOT_WHITE_SPACE");

    /// <summary>Adds the MinLength rule to this property.</summary>
    public static PropertyRules<T, string?> MinLength<T>(this PropertyRules<T, string?> rule, int minimum) =>
        rule.Test(value => Guard.IsMinLength(value, minimum), "MIN_LENGTH");

    /// <summary>Adds the MaxLength rule to this property.</summary>
    public static PropertyRules<T, string?> MaxLength<T>(this PropertyRules<T, string?> rule, int maximum) =>
        rule.Test(value => Guard.IsMaxLength(value, maximum), "MAX_LENGTH");

    /// <summary>Adds the Length rule to this property.</summary>
    public static PropertyRules<T, string?> Length<T>(this PropertyRules<T, string?> rule, int length) =>
        rule.Test(value => Guard.IsLength(value, length), "LENGTH");

    /// <summary>Adds the LengthBetween rule to this property.</summary>
    public static PropertyRules<T, string?> LengthBetween<T>(this PropertyRules<T, string?> rule, int minimum, int maximum) =>
        rule.Test(value => Guard.IsLengthBetween(value, minimum, maximum), "LENGTH_BETWEEN");

    /// <summary>Adds the Contains rule to this property.</summary>
    public static PropertyRules<T, string?> Contains<T>(this PropertyRules<T, string?> rule, string part, StringComparison comparison = StringComparison.Ordinal) =>
        rule.Test(value => Guard.IsContains(value, part, comparison), "CONTAINS");

    /// <summary>Adds the DoesNotContain rule to this property.</summary>
    public static PropertyRules<T, string?> DoesNotContain<T>(this PropertyRules<T, string?> rule, string part, StringComparison comparison = StringComparison.Ordinal) =>
        rule.Test(value => Guard.IsDoesNotContain(value, part, comparison), "DOES_NOT_CONTAIN");

    /// <summary>Adds the StartsWith rule to this property.</summary>
    public static PropertyRules<T, string?> StartsWith<T>(this PropertyRules<T, string?> rule, string part, StringComparison comparison = StringComparison.Ordinal) =>
        rule.Test(value => Guard.IsStartsWith(value, part, comparison), "STARTS_WITH");

    /// <summary>Adds the EndsWith rule to this property.</summary>
    public static PropertyRules<T, string?> EndsWith<T>(this PropertyRules<T, string?> rule, string part, StringComparison comparison = StringComparison.Ordinal) =>
        rule.Test(value => Guard.IsEndsWith(value, part, comparison), "ENDS_WITH");

    /// <summary>Adds the Matches rule to this property.</summary>
    public static PropertyRules<T, string?> Matches<T>(this PropertyRules<T, string?> rule, string pattern, TimeSpan? timeout = null) =>
        rule.Test(value => Guard.IsMatches(value, pattern, timeout), "MATCHES");

    /// <summary>Adds the Alphanumeric rule to this property.</summary>
    public static PropertyRules<T, string?> Alphanumeric<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsAlphanumeric(value), "ALPHANUMERIC");

    /// <summary>Adds the Alphabetic rule to this property.</summary>
    public static PropertyRules<T, string?> Alphabetic<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsAlphabetic(value), "ALPHABETIC");

    /// <summary>Adds the Numeric rule to this property.</summary>
    public static PropertyRules<T, string?> Numeric<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsNumeric(value), "NUMERIC");

    /// <summary>Adds the Ascii rule to this property.</summary>
    public static PropertyRules<T, string?> Ascii<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsAscii(value), "ASCII");

    /// <summary>Adds the NoControlCharacters rule to this property.</summary>
    public static PropertyRules<T, string?> NoControlCharacters<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsNoControlCharacters(value), "NO_CONTROL");

    /// <summary>Adds the NoWhiteSpace rule to this property.</summary>
    public static PropertyRules<T, string?> NoWhiteSpace<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsNoWhiteSpace(value), "NO_WHITE_SPACE");

    /// <summary>Adds the UpperCase rule to this property.</summary>
    public static PropertyRules<T, string?> UpperCase<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsUpperCase(value), "UPPER_CASE");

    /// <summary>Adds the LowerCase rule to this property.</summary>
    public static PropertyRules<T, string?> LowerCase<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsLowerCase(value), "LOWER_CASE");

    /// <summary>Adds the Unicode rule to this property.</summary>
    public static PropertyRules<T, string?> Unicode<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsUnicode(value), "UNICODE");

    /// <summary>Adds the Normalized rule to this property.</summary>
    public static PropertyRules<T, string?> Normalized<T>(this PropertyRules<T, string?> rule, NormalizationForm form = NormalizationForm.FormC) =>
        rule.Test(value => Guard.IsNormalized(value, form), "NORMALIZED");

    /// <summary>Adds the AllowedCharacters rule to this property.</summary>
    public static PropertyRules<T, string?> AllowedCharacters<T>(this PropertyRules<T, string?> rule, string characters) =>
        rule.Test(value => Guard.IsAllowedCharacters(value, characters), "ALLOWED_CHARACTERS");

    /// <summary>Adds the ForbiddenCharacters rule to this property.</summary>
    public static PropertyRules<T, string?> ForbiddenCharacters<T>(this PropertyRules<T, string?> rule, string characters) =>
        rule.Test(value => Guard.IsForbiddenCharacters(value, characters), "FORBIDDEN_CHARACTERS");

    /// <summary>Adds the WordCount rule to this property.</summary>
    public static PropertyRules<T, string?> WordCount<T>(this PropertyRules<T, string?> rule, int minimum, int maximum) =>
        rule.Test(value => Guard.IsWordCount(value, minimum, maximum), "WORD_COUNT");

    /// <summary>Adds the LineCount rule to this property.</summary>
    public static PropertyRules<T, string?> LineCount<T>(this PropertyRules<T, string?> rule, int minimum, int maximum) =>
        rule.Test(value => Guard.IsLineCount(value, minimum, maximum), "LINE_COUNT");

    /// <summary>Adds the NoRepeatedCharacters rule to this property.</summary>
    public static PropertyRules<T, string?> NoRepeatedCharacters<T>(this PropertyRules<T, string?> rule, int maximum = 3) =>
        rule.Test(value => Guard.IsNoRepeatedCharacters(value, maximum), "REPEATED_CHARACTERS");

    /// <summary>Adds the Positive rule to this property.</summary>
    public static PropertyRules<T, TNumber> Positive<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsPositive(value), "POSITIVE");

    /// <summary>Adds the Negative rule to this property.</summary>
    public static PropertyRules<T, TNumber> Negative<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsNegative(value), "NEGATIVE");

    /// <summary>Adds the NonNegative rule to this property.</summary>
    public static PropertyRules<T, TNumber> NonNegative<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsNonNegative(value), "NON_NEGATIVE");

    /// <summary>Adds the NonPositive rule to this property.</summary>
    public static PropertyRules<T, TNumber> NonPositive<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsNonPositive(value), "NON_POSITIVE");

    /// <summary>Adds the NonZero rule to this property.</summary>
    public static PropertyRules<T, TNumber> NonZero<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsNonZero(value), "NON_ZERO");

    /// <summary>Adds the GreaterThan rule to this property.</summary>
    public static PropertyRules<T, TNumber> GreaterThan<T, TNumber>(this PropertyRules<T, TNumber> rule, TNumber bound) where TNumber : INumber<TNumber> =>
        rule.Test(value => Guard.IsGreaterThan(value, bound), "GREATER_THAN");

    /// <summary>Adds the GreaterThanOrEqual rule to this property.</summary>
    public static PropertyRules<T, TNumber> GreaterThanOrEqual<T, TNumber>(this PropertyRules<T, TNumber> rule, TNumber bound) where TNumber : INumber<TNumber> =>
        rule.Test(value => Guard.IsGreaterThanOrEqual(value, bound), "GREATER_OR_EQUAL");

    /// <summary>Adds the LessThan rule to this property.</summary>
    public static PropertyRules<T, TNumber> LessThan<T, TNumber>(this PropertyRules<T, TNumber> rule, TNumber bound) where TNumber : INumber<TNumber> =>
        rule.Test(value => Guard.IsLessThan(value, bound), "LESS_THAN");

    /// <summary>Adds the LessThanOrEqual rule to this property.</summary>
    public static PropertyRules<T, TNumber> LessThanOrEqual<T, TNumber>(this PropertyRules<T, TNumber> rule, TNumber bound) where TNumber : INumber<TNumber> =>
        rule.Test(value => Guard.IsLessThanOrEqual(value, bound), "LESS_OR_EQUAL");

    /// <summary>Adds the InRange rule to this property.</summary>
    public static PropertyRules<T, TNumber> Between<T, TNumber>(this PropertyRules<T, TNumber> rule, TNumber minimum, TNumber maximum, bool inclusive = true) where TNumber : INumber<TNumber> =>
        rule.Test(value => Guard.IsInRange(value, minimum, maximum, inclusive), "IN_RANGE");

    /// <summary>Adds the OutOfRange rule to this property.</summary>
    public static PropertyRules<T, TNumber> OutOfRange<T, TNumber>(this PropertyRules<T, TNumber> rule, TNumber minimum, TNumber maximum, bool inclusive = true) where TNumber : INumber<TNumber> =>
        rule.Test(value => Guard.IsOutOfRange(value, minimum, maximum, inclusive), "OUT_OF_RANGE");

    /// <summary>Adds the Even rule to this property.</summary>
    public static PropertyRules<T, TNumber> Even<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsEven(value), "EVEN");

    /// <summary>Adds the Odd rule to this property.</summary>
    public static PropertyRules<T, TNumber> Odd<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsOdd(value), "ODD");

    /// <summary>Adds the MultipleOf rule to this property.</summary>
    public static PropertyRules<T, TNumber> MultipleOf<T, TNumber>(this PropertyRules<T, TNumber> rule, TNumber divisor) where TNumber : INumber<TNumber> =>
        rule.Test(value => Guard.IsMultipleOf(value, divisor), "MULTIPLE_OF");

    /// <summary>Adds the Finite rule to this property.</summary>
    public static PropertyRules<T, TNumber> Finite<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsFinite(value), "FINITE");

    /// <summary>Adds the NotNaN rule to this property.</summary>
    public static PropertyRules<T, TNumber> NotNaN<T, TNumber>(this PropertyRules<T, TNumber> rule) where TNumber : INumber<TNumber> =>
        rule.Test(static value => Guard.IsNotNaN(value), "NOT_NAN");

    /// <summary>Adds the Port rule to this property.</summary>
    public static PropertyRules<T, int> Port<T>(this PropertyRules<T, int> rule) =>
        rule.Test(static value => Guard.IsPort(value), "PORT");

    /// <summary>Adds the Email rule to this property.</summary>
    public static PropertyRules<T, string?> Email<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsEmail(value), "EMAIL");

    /// <summary>Adds the Phone rule to this property.</summary>
    public static PropertyRules<T, string?> Phone<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsPhone(value), "PHONE");

    /// <summary>Adds the Url rule to this property.</summary>
    public static PropertyRules<T, string?> Url<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsUrl(value), "URL");

    /// <summary>Adds the Uri rule to this property.</summary>
    public static PropertyRules<T, string?> Uri<T>(this PropertyRules<T, string?> rule, UriKind kind = UriKind.RelativeOrAbsolute) =>
        rule.Test(value => Guard.IsUri(value, kind), "URI");

    /// <summary>Adds the Domain rule to this property.</summary>
    public static PropertyRules<T, string?> Domain<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsDomain(value), "DOMAIN");

    /// <summary>Adds the IpAddress rule to this property.</summary>
    public static PropertyRules<T, string?> IpAddress<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsIpAddress(value), "IP_ADDRESS");

    /// <summary>Adds the Ipv4 rule to this property.</summary>
    public static PropertyRules<T, string?> Ipv4<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsIpv4(value), "IPV4");

    /// <summary>Adds the Ipv6 rule to this property.</summary>
    public static PropertyRules<T, string?> Ipv6<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsIpv6(value), "IPV6");

    /// <summary>Adds the Cidr rule to this property.</summary>
    public static PropertyRules<T, string?> Cidr<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsCidr(value), "CIDR");

    /// <summary>Adds the MacAddress rule to this property.</summary>
    public static PropertyRules<T, string?> MacAddress<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsMacAddress(value), "MAC_ADDRESS");

    /// <summary>Adds the PostalCode rule to this property.</summary>
    public static PropertyRules<T, string?> PostalCode<T>(this PropertyRules<T, string?> rule, string country) =>
        rule.Test(value => Guard.IsPostalCode(value, country), "POSTAL_CODE");

    /// <summary>Adds the Guid rule to this property.</summary>
    public static PropertyRules<T, string?> Guid<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsGuid(value), "GUID");

    /// <summary>Adds the Ulid rule to this property.</summary>
    public static PropertyRules<T, string?> Ulid<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsUlid(value), "ULID");

    /// <summary>Adds the Isbn10 rule to this property.</summary>
    public static PropertyRules<T, string?> Isbn10<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsIsbn10(value), "ISBN_10");

    /// <summary>Adds the Isbn13 rule to this property.</summary>
    public static PropertyRules<T, string?> Isbn13<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsIsbn13(value), "ISBN_13");

    /// <summary>Adds the Issn rule to this property.</summary>
    public static PropertyRules<T, string?> Issn<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsIssn(value), "ISSN");

    /// <summary>Adds the Ean8 rule to this property.</summary>
    public static PropertyRules<T, string?> Ean8<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsEan8(value), "EAN_8");

    /// <summary>Adds the Ean13 rule to this property.</summary>
    public static PropertyRules<T, string?> Ean13<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsEan13(value), "EAN_13");

    /// <summary>Adds the UpcA rule to this property.</summary>
    public static PropertyRules<T, string?> UpcA<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsUpcA(value), "UPC_A");

    /// <summary>Adds the Gtin rule to this property.</summary>
    public static PropertyRules<T, string?> Gtin<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsGtin(value), "GTIN");

    /// <summary>Adds the Iban rule to this property.</summary>
    public static PropertyRules<T, string?> Iban<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsIban(value), "IBAN");

    /// <summary>Adds the Bic rule to this property.</summary>
    public static PropertyRules<T, string?> Bic<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsBic(value), "BIC");

    /// <summary>Adds the CreditCardNumber rule to this property.</summary>
    public static PropertyRules<T, string?> CreditCardNumber<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsCreditCardNumber(value), "CREDIT_CARD_NUMBER");

    /// <summary>Adds the LuhnChecksum rule to this property.</summary>
    public static PropertyRules<T, string?> LuhnChecksum<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsLuhnChecksum(value), "LUHN");

    /// <summary>Adds the SemanticVersion rule to this property.</summary>
    public static PropertyRules<T, string?> SemanticVersion<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsSemanticVersion(value), "SEMVER");

    /// <summary>Adds the Hex rule to this property.</summary>
    public static PropertyRules<T, string?> Hex<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsHex(value), "HEX");

    /// <summary>Adds the HexColor rule to this property.</summary>
    public static PropertyRules<T, string?> HexColor<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsHexColor(value), "HEX_COLOR");

    /// <summary>Adds the Rgb rule to this property.</summary>
    public static PropertyRules<T, string?> Rgb<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsRgb(value), "RGB");

    /// <summary>Adds the Rgba rule to this property.</summary>
    public static PropertyRules<T, string?> Rgba<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsRgba(value), "RGBA");

    /// <summary>Adds the Hsl rule to this property.</summary>
    public static PropertyRules<T, string?> Hsl<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsHsl(value), "HSL");

    /// <summary>Adds the Base64 rule to this property.</summary>
    public static PropertyRules<T, string?> Base64<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsBase64(value), "BASE64");

    /// <summary>Adds the Base64Url rule to this property.</summary>
    public static PropertyRules<T, string?> Base64Url<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsBase64Url(value), "BASE64_URL");

    /// <summary>Adds the MimeType rule to this property.</summary>
    public static PropertyRules<T, string?> MimeType<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsMimeType(value), "MIME_TYPE");

    /// <summary>Adds the CurrencyCode rule to this property.</summary>
    public static PropertyRules<T, string?> CurrencyCode<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsCurrencyCode(value), "CURRENCY_CODE");

    /// <summary>Adds the CountryCode rule to this property.</summary>
    public static PropertyRules<T, string?> CountryCode<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsCountryCode(value), "COUNTRY_CODE");

    /// <summary>Adds the LanguageCode rule to this property.</summary>
    public static PropertyRules<T, string?> LanguageCode<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsLanguageCode(value), "LANGUAGE_CODE");

    /// <summary>Adds the Json rule to this property.</summary>
    public static PropertyRules<T, string?> Json<T>(this PropertyRules<T, string?> rule, DocumentLimits? limits = null) =>
        rule.Test(value => Guard.IsJson(value, limits), "JSON");

    /// <summary>Adds the Xml rule to this property.</summary>
    public static PropertyRules<T, string?> Xml<T>(this PropertyRules<T, string?> rule, DocumentLimits? limits = null) =>
        rule.Test(value => Guard.IsXml(value, limits), "XML");

    /// <summary>Adds the Password rule to this property.</summary>
    public static PropertyRules<T, string?> Password<T>(this PropertyRules<T, string?> rule, Action<PasswordPolicy>? configure = null) =>
        rule.Test(value => Guard.IsPassword(value, configure), "PASSWORD");

    /// <summary>Adds the StrongPassword rule to this property.</summary>
    public static PropertyRules<T, string?> StrongPassword<T>(this PropertyRules<T, string?> rule) =>
        rule.Test(static value => Guard.IsStrongPassword(value), "STRONG_PASSWORD");

}
