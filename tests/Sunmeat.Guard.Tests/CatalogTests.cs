namespace Sunmeat.Guard.Tests;

public sealed class CatalogTests
{
    [Fact]
    public void StringsRulesAgreeAcrossApiModes()
    {
        Check("NOT_EMPTY", "a", "",
            value => Guard.IsNotEmpty(value), value => Guard.NotEmpty(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).NotEmpty().Validate());

        Check("EMPTY", "", "a",
            value => Guard.IsEmpty(value), value => Guard.Empty(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Empty().Validate());

        Check("NOT_WHITE_SPACE", "a", "  ",
            value => Guard.IsNotWhiteSpace(value), value => Guard.NotWhiteSpace(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).NotWhiteSpace().Validate());

        Check("MIN_LENGTH", "ab", "a",
            value => Guard.IsMinLength(value, 2), value => Guard.MinLength(value, 2),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).MinLength(2).Validate());

        Check("MAX_LENGTH", "ab", "abc",
            value => Guard.IsMaxLength(value, 2), value => Guard.MaxLength(value, 2),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).MaxLength(2).Validate());

        Check("LENGTH", "ab", "",
            value => Guard.IsLength(value, 2), value => Guard.Length(value, 2),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Length(2).Validate());

        Check("LENGTH_BETWEEN", "abc", "abcd",
            value => Guard.IsLengthBetween(value, 2, 3), value => Guard.LengthBetween(value, 2, 3),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).LengthBetween(2, 3).Validate());

        Check("CONTAINS", "abcd", "ab",
            value => Guard.IsContains(value, "cd"), value => Guard.Contains(value, "cd"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Contains("cd").Validate());

        Check("DOES_NOT_CONTAIN", "ab", "abcd",
            value => Guard.IsDoesNotContain(value, "cd"), value => Guard.DoesNotContain(value, "cd"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).DoesNotContain("cd").Validate());

        Check("STARTS_WITH", "abc", "cab",
            value => Guard.IsStartsWith(value, "ab"), value => Guard.StartsWith(value, "ab"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).StartsWith("ab").Validate());

        Check("ENDS_WITH", "zab", "bca",
            value => Guard.IsEndsWith(value, "ab"), value => Guard.EndsWith(value, "ab"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).EndsWith("ab").Validate());

        Check("MATCHES", "AB", "a1",
            value => Guard.IsMatches(value, "^[A-Z]{2}$"), value => Guard.Matches(value, "^[A-Z]{2}$"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Matches("^[A-Z]{2}$").Validate());

        Check("ALPHANUMERIC", "\u04572", "a!",
            value => Guard.IsAlphanumeric(value), value => Guard.Alphanumeric(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Alphanumeric().Validate());

        Check("ALPHABETIC", "\u0457", "a2",
            value => Guard.IsAlphabetic(value), value => Guard.Alphabetic(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Alphabetic().Validate());

        Check("NUMERIC", "12", "1a",
            value => Guard.IsNumeric(value), value => Guard.Numeric(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Numeric().Validate());

        Check("ASCII", "a", "\u0457",
            value => Guard.IsAscii(value), value => Guard.Ascii(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Ascii().Validate());

        Check("NO_CONTROL", "a", "\u001b",
            value => Guard.IsNoControlCharacters(value), value => Guard.NoControlCharacters(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).NoControlCharacters().Validate());

        Check("NO_WHITE_SPACE", "ab", "a b",
            value => Guard.IsNoWhiteSpace(value), value => Guard.NoWhiteSpace(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).NoWhiteSpace().Validate());

        Check("UPPER_CASE", "AB", "Ab",
            value => Guard.IsUpperCase(value), value => Guard.UpperCase(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).UpperCase().Validate());

        Check("LOWER_CASE", "ab", "Ab",
            value => Guard.IsLowerCase(value), value => Guard.LowerCase(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).LowerCase().Validate());

        Check("UNICODE", "\ud83d\ude00", "\ud800",
            value => Guard.IsUnicode(value), value => Guard.Unicode(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Unicode().Validate());

        Check("NORMALIZED", "\u00e9", "e\u0301",
            value => Guard.IsNormalized(value), value => Guard.Normalized(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Normalized().Validate());

        Check("ALLOWED_CHARACTERS", "caa", "bcc",
            value => Guard.IsAllowedCharacters(value, "ac"), value => Guard.AllowedCharacters(value, "ac"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).AllowedCharacters("ac").Validate());

        Check("FORBIDDEN_CHARACTERS", "ab", "cab",
            value => Guard.IsForbiddenCharacters(value, "c"), value => Guard.ForbiddenCharacters(value, "c"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).ForbiddenCharacters("c").Validate());

        Check("WORD_COUNT", "two words", "justone",
            value => Guard.IsWordCount(value, 2, 2), value => Guard.WordCount(value, 2, 2),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).WordCount(2, 2).Validate());

        Check("LINE_COUNT", "first\nsecond", "single",
            value => Guard.IsLineCount(value, 2, 2), value => Guard.LineCount(value, 2, 2),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).LineCount(2, 2).Validate());

        Check("REPEATED_CHARACTERS", "aab", "aaab",
            value => Guard.IsNoRepeatedCharacters(value, 2), value => Guard.NoRepeatedCharacters(value, 2),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).NoRepeatedCharacters(2).Validate());
    }

    [Fact]
    public void NumbersRulesAgreeAcrossApiModes()
    {
        Check("POSITIVE", 1, 0,
            value => Guard.IsPositive(value), value => Guard.Positive(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).Positive().Validate());

        Check("NEGATIVE", -1, 0,
            value => Guard.IsNegative(value), value => Guard.Negative(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).Negative().Validate());

        Check("NON_NEGATIVE", 0, -1,
            value => Guard.IsNonNegative(value), value => Guard.NonNegative(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).NonNegative().Validate());

        Check("NON_POSITIVE", 0, 1,
            value => Guard.IsNonPositive(value), value => Guard.NonPositive(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).NonPositive().Validate());

        Check("NON_ZERO", 1, 0,
            value => Guard.IsNonZero(value), value => Guard.NonZero(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).NonZero().Validate());

        Check("GREATER_THAN", 2, 1,
            value => Guard.IsGreaterThan(value, 1), value => Guard.GreaterThan(value, 1),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).GreaterThan(1).Validate());

        Check("GREATER_OR_EQUAL", 1, 0,
            value => Guard.IsGreaterThanOrEqual(value, 1), value => Guard.GreaterThanOrEqual(value, 1),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).GreaterThanOrEqual(1).Validate());

        Check("LESS_THAN", 0, 1,
            value => Guard.IsLessThan(value, 1), value => Guard.LessThan(value, 1),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).LessThan(1).Validate());

        Check("LESS_OR_EQUAL", 1, 2,
            value => Guard.IsLessThanOrEqual(value, 1), value => Guard.LessThanOrEqual(value, 1),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).LessThanOrEqual(1).Validate());

        Check("IN_RANGE", 1, 3,
            value => Guard.IsInRange(value, 1, 2), value => Guard.InRange(value, 1, 2),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).Between(1, 2).Validate());

        Check("OUT_OF_RANGE", 3, 1,
            value => Guard.IsOutOfRange(value, 1, 2), value => Guard.OutOfRange(value, 1, 2),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).OutOfRange(1, 2).Validate());

        Check("EVEN", 2, 1,
            value => Guard.IsEven(value), value => Guard.Even(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).Even().Validate());

        Check("ODD", 1, 2,
            value => Guard.IsOdd(value), value => Guard.Odd(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).Odd().Validate());

        Check("MULTIPLE_OF", 4, 5,
            value => Guard.IsMultipleOf(value, 2), value => Guard.MultipleOf(value, 2),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).MultipleOf(2).Validate());

        Check("FINITE", 1.0, double.PositiveInfinity,
            value => Guard.IsFinite(value), value => Guard.Finite(value),
            value => Guard.Check(new Input<double>(value))
                .Rule(x => x.Value).Finite().Validate());

        Check("NOT_NAN", 1.0, double.NaN,
            value => Guard.IsNotNaN(value), value => Guard.NotNaN(value),
            value => Guard.Check(new Input<double>(value))
                .Rule(x => x.Value).NotNaN().Validate());
    }

    [Fact]
    public void InternetRulesAgreeAcrossApiModes()
    {
        Check("PORT", 65535, 0,
            value => Guard.IsPort(value), value => Guard.Port(value),
            value => Guard.Check(new Input<int>(value))
                .Rule(x => x.Value).Port().Validate());

        Check("EMAIL", "user@example.org", "example",
            value => Guard.IsEmail(value), value => Guard.Email(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Email().Validate());

        Check("PHONE", "+12025550123", "0123",
            value => Guard.IsPhone(value), value => Guard.Phone(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Phone().Validate());

        Check("URL", "https://example.org/", "ftp://example.org/",
            value => Guard.IsUrl(value), value => Guard.Url(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Url().Validate());

        Check("URI", "manual.pdf", "bad uri",
            value => Guard.IsUri(value, UriKind.Relative), value => Guard.Uri(value, UriKind.Relative),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Uri(UriKind.Relative).Validate());

        Check("DOMAIN", "example.org", "bad..org",
            value => Guard.IsDomain(value), value => Guard.Domain(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Domain().Validate());

        Check("IP_ADDRESS", "192.0.2.1", "192.02.1.1",
            value => Guard.IsIpAddress(value), value => Guard.IpAddress(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).IpAddress().Validate());

        Check("IPV4", "192.0.2.1", "2001:db8::1",
            value => Guard.IsIpv4(value), value => Guard.Ipv4(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Ipv4().Validate());

        Check("IPV6", "2001:db8::1", "192.0.2.1",
            value => Guard.IsIpv6(value), value => Guard.Ipv6(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Ipv6().Validate());

        Check("CIDR", "192.0.2.0/24", "192.0.2.0/33",
            value => Guard.IsCidr(value), value => Guard.Cidr(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Cidr().Validate());

        Check("MAC_ADDRESS", "00:11:22:AA:BB:CC", "00:11:22:AA:BB:XX",
            value => Guard.IsMacAddress(value), value => Guard.MacAddress(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).MacAddress().Validate());

        Check("POSTAL_CODE", "01001", "01001-01",
            value => Guard.IsPostalCode(value, "UA"), value => Guard.PostalCode(value, "UA"),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).PostalCode("UA").Validate());
    }

    [Fact]
    public void IdentifiersRulesAgreeAcrossApiModes()
    {
        Check("GUID", "db0bc839-657f-4548-a67a-36b0cac6481f", "not-a-guid",
            value => Guard.IsGuid(value), value => Guard.Guid(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Guid().Validate());

        Check("ULID", "01ARZ3NDEKTSV4RRFFQ69G5FAV", "81ARZ3NDEKTSV4RRFFQ69G5FAV",
            value => Guard.IsUlid(value), value => Guard.Ulid(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Ulid().Validate());

        Check("ISBN_10", "0306406152", "0306406153",
            value => Guard.IsIsbn10(value), value => Guard.Isbn10(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Isbn10().Validate());

        Check("ISBN_13", "9780306406157", "9780306406158",
            value => Guard.IsIsbn13(value), value => Guard.Isbn13(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Isbn13().Validate());

        Check("ISSN", "0378-5955", "0378-5956",
            value => Guard.IsIssn(value), value => Guard.Issn(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Issn().Validate());

        Check("EAN_8", "96385074", "96385075",
            value => Guard.IsEan8(value), value => Guard.Ean8(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Ean8().Validate());

        Check("EAN_13", "4006381333931", "4006381333932",
            value => Guard.IsEan13(value), value => Guard.Ean13(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Ean13().Validate());

        Check("UPC_A", "036000291452", "036000291453",
            value => Guard.IsUpcA(value), value => Guard.UpcA(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).UpcA().Validate());

        Check("GTIN", "00012345600012", "00012345600013",
            value => Guard.IsGtin(value), value => Guard.Gtin(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Gtin().Validate());

        Check("IBAN", "DE89370400440532013000", "DE89370400440532013001",
            value => Guard.IsIban(value), value => Guard.Iban(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Iban().Validate());

        Check("BIC", "DEUTDEFF", "DEUTXXFF",
            value => Guard.IsBic(value), value => Guard.Bic(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Bic().Validate());

        Check("CREDIT_CARD_NUMBER", "4111111111111111", "4111111111111112",
            value => Guard.IsCreditCardNumber(value), value => Guard.CreditCardNumber(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).CreditCardNumber().Validate());

        Check("LUHN", "79927398713", "79927398714",
            value => Guard.IsLuhnChecksum(value), value => Guard.LuhnChecksum(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).LuhnChecksum().Validate());

        Check("SEMVER", "1.2.3-alpha.1", "1.2.3-alpha.01",
            value => Guard.IsSemanticVersion(value), value => Guard.SemanticVersion(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).SemanticVersion().Validate());

        Check("HEX", "00aF", "00z",
            value => Guard.IsHex(value), value => Guard.Hex(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Hex().Validate());

        Check("HEX_COLOR", "#ab0", "#abcde",
            value => Guard.IsHexColor(value), value => Guard.HexColor(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).HexColor().Validate());

        Check("RGB", "rgb(0, 0, 255)", "rgb(0, 0, 256)",
            value => Guard.IsRgb(value), value => Guard.Rgb(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Rgb().Validate());

        Check("RGBA", "rgba(0, 0, 255, 0.5)", "rgba(0, 0, 255, 1.5)",
            value => Guard.IsRgba(value), value => Guard.Rgba(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Rgba().Validate());

        Check("HSL", "hsl(10, 20%, 30%)", "hsl(10, 101%, 30%)",
            value => Guard.IsHsl(value), value => Guard.Hsl(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Hsl().Validate());

        Check("BASE64", "YQ==", "YR==",
            value => Guard.IsBase64(value), value => Guard.Base64(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Base64().Validate());

        Check("BASE64_URL", "YQ", "YQ==",
            value => Guard.IsBase64Url(value), value => Guard.Base64Url(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Base64Url().Validate());

        Check("MIME_TYPE", "text/plain", "text",
            value => Guard.IsMimeType(value), value => Guard.MimeType(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).MimeType().Validate());

        Check("CURRENCY_CODE", "UAH", "ZZZ",
            value => Guard.IsCurrencyCode(value), value => Guard.CurrencyCode(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).CurrencyCode().Validate());

        Check("COUNTRY_CODE", "UA", "XX",
            value => Guard.IsCountryCode(value), value => Guard.CountryCode(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).CountryCode().Validate());

        Check("LANGUAGE_CODE", "uk-UA", "zz-XX-!",
            value => Guard.IsLanguageCode(value), value => Guard.LanguageCode(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).LanguageCode().Validate());
    }

    [Fact]
    public void DocumentsRulesAgreeAcrossApiModes()
    {
        Check("JSON", "{\"name\":\"Ada\"}", "{",
            value => Guard.IsJson(value), value => Guard.Json(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Json().Validate());

        Check("XML", "<item />", "<item>",
            value => Guard.IsXml(value), value => Guard.Xml(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Xml().Validate());
    }

    [Fact]
    public void PasswordsRulesAgreeAcrossApiModes()
    {
        Check("PASSWORD", "example policy phrase", "short",
            value => Guard.IsPassword(value), value => Guard.Password(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).Password().Validate());

        Check("STRONG_PASSWORD", "sample-policy-phrase", "1111111111111111",
            value => Guard.IsStrongPassword(value), value => Guard.StrongPassword(value),
            value => Guard.Check(new Input<string?>(value))
                .Rule(x => x.Value).StrongPassword().Validate());
    }

    private static void Check<T>(string code, T accepted, T rejected, Func<T, bool> predicate,
        Func<T, T> clause, Func<T, ValidationResult> fluent)
    {
        Assert.True(predicate(accepted), $"Predicate should accept the {code} fixture.");
        Assert.False(predicate(rejected), $"Predicate should reject the {code} fixture.");
        Assert.Equal(accepted, clause(accepted));
        Assert.ThrowsAny<ArgumentException>(() => clause(rejected));
        Assert.True(fluent(accepted).IsValid, $"Fluent validation should accept the {code} fixture.");
        Assert.Equal(code, Assert.Single(fluent(rejected).Errors).Code);
    }

    private sealed record Input<T>(T Value);
}
