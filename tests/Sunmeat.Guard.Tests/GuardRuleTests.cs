using System.Globalization;
using System.IO.Compression;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace Sunmeat.Guard.Tests;

public sealed class GuardRuleTests
{
    [Fact]
    public void ClausesPreserveValuesAndDescribeArgumentsWithoutRevealingExpressions()
    {
        var value = new object();
        Assert.Same(value, Guard.NotNull(value));
        Assert.Equal(42, Guard.InRange(42, 1, 100));
        string? missing = null;
        Assert.Equal(nameof(missing), Assert.Throws<ArgumentNullException>(() => Guard.NotNull(missing)).ParamName);
        var error = Assert.Throws<ArgumentException>(() => Guard.Email("private-credential"));
        Assert.DoesNotContain("private-credential", error.ToString(), StringComparison.Ordinal);
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.InRange(0, 1, 100));
        Assert.Throws<ArgumentException>(() => Guard.IsInRange(1, 10, 0));
        Assert.False(Guard.IsNotDefault(0));
        Assert.True(Guard.IsNull<string>(null));
        Assert.Null(Guard.Null<string>(null));
    }

    [Theory]
    [InlineData("name@example.com", true)]
    [InlineData("post@книги.example", true)]
    [InlineData("name", false)]
    [InlineData("Someone <name@example.com>", false)]
    [InlineData("name@example.com\n", false)]
    [InlineData("name@a..com", false)]
    [InlineData(null, false)]
    public void EmailMatchesAcrossModes(string? input, bool valid)
    {
        Assert.Equal(valid, Guard.IsEmail(input));
        var check = Guard.Check(new Sample(input)).Rule(item => item.Value).Email().Validate();
        Assert.Equal(valid, check.IsValid);
        if (valid)
            Assert.Equal(input, Guard.Email(input));
        else
            Assert.Equal("EMAIL", Assert.Single(check.Errors).Code);
    }

    [Theory]
    [InlineData("+380501234567", true)]
    [InlineData("+12025550123", true)]
    [InlineData("+0123456789", false)]
    [InlineData("0501234567", false)]
    [InlineData("+380-50-123-4567", false)]
    [InlineData("+1234567890123456", false)]
    public void PhoneUsesExplicitE164Syntax(string text, bool valid) => Assert.Equal(valid, Guard.IsPhone(text));

    [Theory]
    [InlineData("127.0.0.1", true)]
    [InlineData("2001:db8::1", true)]
    [InlineData("::ffff:192.0.2.1", true)]
    [InlineData("127.1", false)]
    [InlineData("0x7f000001", false)]
    [InlineData("127.00.0.1", false)]
    [InlineData("[2001:db8::1]", false)]
    [InlineData("fe80::1%eth0", false)]
    public void IpUsesStrictLiteralSyntax(string text, bool valid) => Assert.Equal(valid, Guard.IsIpAddress(text));

    [Theory]
    [InlineData("https://example.org/path", true)]
    [InlineData("http://192.0.2.1:8080/", true)]
    [InlineData("https://example.org@evil.example/", false)]
    [InlineData("ftp://example.org/path", false)]
    [InlineData("/absolute", false)]
    [InlineData("https://example.org/a b", false)]
    public void UrlAllowsExplicitWebSchemes(string text, bool valid) => Assert.Equal(valid, Guard.IsUrl(text));

    [Fact]
    public void TextDistinguishesUnicodeScalarsAndUtf16Units()
    {
        Assert.True(Guard.IsNotEmpty(" "));
        Assert.False(Guard.IsNotWhiteSpace(" \t"));
        Assert.True(Guard.IsLength("𐍈", 2));
        Assert.False(Guard.IsLength("𐍈", 1));
        Assert.False(Guard.IsUnicode("\ud800"));
        Assert.True(Guard.IsUnicode("😀ська"));
        Assert.True(Guard.IsAlphabetic("Україна"));
        Assert.False(Guard.IsAlphabetic("Україна2"));
        Assert.True(Guard.IsNumeric("١٢"));
        Assert.True(Guard.IsStartsWith("Guard", "gu", StringComparison.OrdinalIgnoreCase));
        Assert.False(Guard.IsStartsWith("Guard", "gu"));
        Assert.True(Guard.IsNoControlCharacters("visible"));
        Assert.False(Guard.IsNoControlCharacters("unsafe\u001b"));
        Assert.Throws<ArgumentException>(() => Guard.IsLength("example", -1));
    }

    [Fact]
    public void NumericChecksHandleNonFiniteAndGenericNumbers()
    {
        Assert.False(Guard.IsInRange(double.NaN, 0.0, 10.0));
        Assert.False(Guard.IsOutOfRange(double.NaN, 0.0, 10.0));
        Assert.False(Guard.IsFinite(double.PositiveInfinity));
        Assert.True(Guard.IsFinite(123.4m));
        Assert.True(Guard.IsInRange(Int128.MaxValue, Int128.MinValue, Int128.MaxValue));
        Assert.True(Guard.IsInRange(BigInteger.Pow(2, 140), BigInteger.Zero, BigInteger.Pow(2, 141)));
        Assert.False(Guard.IsInRange(5u, 5u, 12u, inclusive: false));
        Assert.True(Guard.IsMultipleOf(int.MinValue, -1));
        Assert.True(Guard.IsMultipleOf(28u, 7u));
        Assert.False(Guard.IsMultipleOf(2.5m, 2m));
        Assert.Throws<ArgumentException>(() => Guard.IsMultipleOf(1, 0));
        Assert.Throws<ArgumentException>(() => Guard.IsInRange(1.0, double.NaN, 2.0));
    }

    [Fact]
    public void CalendarRulesUseAnInjectedClockAndInclusiveEndpoints()
    {
        var now = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
        var today = new DateOnly(2026, 1, 15);
        var clock = new FrozenClock(now);
        Assert.True(Guard.IsToday(today, clock));
        Assert.False(Guard.IsPast(today, clock));
        Assert.True(Guard.IsPast(now.AddTicks(-1), clock));
        Assert.True(Guard.IsFuture(now.AddTicks(1), clock));
        Assert.True(Guard.IsMinimumAge(new DateOnly(2008, 1, 15), 18, clock));
        Assert.False(Guard.IsMinimumAge(new DateOnly(2008, 1, 16), 18, clock));
        Assert.True(Guard.IsDateBetween(TimeOnly.MinValue, TimeOnly.MinValue, TimeOnly.MaxValue));
        Assert.True(Guard.IsWeekday(today));
        Assert.True(Guard.IsWeekend(today.AddDays(2)));
        Assert.Throws<ArgumentException>(() => Guard.IsDateBetween(today, today.AddDays(2), today));
    }

    [Fact]
    public void FluentDatesAndQuantifiersUseTheRunOptions()
    {
        var validator = Guard.For<Snapshot>().Rule(x => x.Time).Today().Past()
            .Collection(x => x.Scores).All(x => x >= 0).None(x => x > 10).Any(x => x > 0).Build();
        var now = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
        var options = new GuardOptions { TimeProvider = new FrozenClock(now) };
        Assert.True(validator.Validate(new Snapshot(now.AddSeconds(-2), [2, 0]), options).IsValid);
        Assert.Equal(["TODAY", "ALL", "NONE"], validator.Validate(new Snapshot(now.AddDays(-1), [-2, 11]), options).Errors.Select(e => e.Code));
    }

    [Fact]
    public void TextRulesHandleNormalizationAndBoundaries()
    {
        Assert.True(Guard.IsMatches("AAA", "^[A-Z]{3}$"));
        Assert.False(Guard.IsMatches("AAA!", "^[A-Z]{3}$"));
        Assert.True(Guard.IsNormalized("é"));
        Assert.False(Guard.IsNormalized("e\u0301"));
        Assert.True(Guard.IsAllowedCharacters("é😀", "é😀"));
        Assert.False(Guard.IsForbiddenCharacters("abc", "bc"));
        Assert.True(Guard.IsForbiddenCharacters("abc", "def"));
        Assert.True(Guard.IsLineCount("a\r\nb\nc", 3, 3));
        Assert.True(Guard.IsWordCount("one\ttwo three", 3, 3));
    }

    [Fact]
    public void NetworkAndPresentationFormatsHaveBoundedSyntax()
    {
        Assert.True(Guard.IsCidr("192.0.2.0/24"));
        Assert.True(Guard.IsCidr("2001:db8::/128"));
        Assert.False(Guard.IsCidr("2001:db8::/129"));
        Assert.True(Guard.IsMacAddress("00:11:22:AA:BB:CC"));
        Assert.False(Guard.IsMacAddress("00:11-22:AA:BB:CC"));
        Assert.True(Guard.IsBic("DEUTDEFF"));
        Assert.False(Guard.IsBic("DEUTXXFF"));
        Assert.True(Guard.IsLanguageCode("uk-UA"));
        Assert.True(Guard.IsMimeType("text/plain; charset=utf-8"));
        Assert.True(Guard.IsHexColor("#1199ee"));
        Assert.True(Guard.IsRgb("rgb(17, 153, 238)"));
        Assert.False(Guard.IsRgba("rgba(17, 153, 238, 1.5)"));
        Assert.True(Guard.IsHsl("hsl(210, 80%, 50%)"));
    }

    private sealed record Snapshot(DateTimeOffset Time, int[] Scores);

    [Theory]
    [InlineData("GB82 WEST 1234 5698 7654 32", true)]
    [InlineData("DE89370400440532013000", true)]
    [InlineData("DE89370400440532013001", false)]
    [InlineData("GB82WEST123456987654", false)]
    [InlineData("ZZ89370400440532013000", false)]
    public void IbanChecksCountryShapeAndChecksum(string value, bool valid) => Assert.Equal(valid, Guard.IsIban(value));

    [Fact]
    public void IdentifiersCheckTheirStandardsWithoutNetworkRequests()
    {
        Assert.True(Guard.IsGuid("db0bc839-657f-4548-a67a-36b0cac6481f"));
        Assert.True(Guard.IsUlid("01ARZ3NDEKTSV4RRFFQ69G5FAV"));
        Assert.False(Guard.IsUlid("81ARZ3NDEKTSV4RRFFQ69G5FAV"));
        Assert.True(Guard.IsSemanticVersion("1.2.3-alpha.1+build"));
        Assert.False(Guard.IsSemanticVersion("1.2.3-alpha.01"));
        Assert.True(Guard.IsIsbn10("0-306-40615-2"));
        Assert.True(Guard.IsIsbn13("9780306406157"));
        Assert.False(Guard.IsIsbn13("9780306406158"));
        Assert.True(Guard.IsIssn("0378-5955"));
        Assert.True(Guard.IsEan13("4006381333931"));
        Assert.True(Guard.IsCreditCardNumber("4111111111111111"));
        Assert.False(Guard.IsCreditCardNumber("4111111111111112"));
        Assert.True(Guard.IsBase64("YQ=="));
        Assert.False(Guard.IsBase64("YR=="));
        Assert.True(Guard.IsBase64Url("YQ"));
        Assert.False(Guard.IsBase64Url("YQ=="));
        Assert.True(Guard.IsCountryCode("UA"));
        Assert.True(Guard.IsCurrencyCode("UAH"));
        Assert.True(Guard.IsPostalCode("01001", "UA"));
        Assert.False(Guard.IsPostalCode("01001", "CA"));
    }

    [Fact]
    public void PasswordRulesEnforceLocalPolicyWithoutEchoingPassword()
    {
        var password = "sample-password-with-spaces";
        Assert.True(Guard.IsPassword(password, policy => policy.MinimumLength = 8));
        Assert.False(Guard.IsPassword(password, policy => policy.MinimumLength = 50));
        var check = Guard.Check(new Sample(password)).Rule(x => x.Value).Password(policy => policy.MinimumLength = 50).Validate();
        foreach (var report in new[] { check.ToText(), check.ToHtml(), check.ToMarkdown(), check.ToJson() })
            Assert.DoesNotContain(password, report, StringComparison.Ordinal);
    }

    [Fact]
    public void CollectionChecksShortCircuitAndBoundEnumeration()
    {
        Assert.True(Guard.IsMinCount(Enumerable.Range(0, 1_000_000), 2, 3));
        Assert.False(Guard.IsMaxCount(Enumerable.Range(0, 10), 3));
        Assert.True(Guard.IsAll(new[] { 2, 4 }, n => n % 2 == 0));
        Assert.True(Guard.IsAny(new[] { 2, 3 }, n => n % 2 == 1));
        Assert.True(Guard.IsNone(Array.Empty<int>(), n => n == 0));
        Assert.False(Guard.IsUniqueBy(new[] { "bird", "boat" }, word => word[0]));
        Assert.True(Guard.IsUnique(new[] { "a", "A" }, StringComparer.Ordinal));
        Assert.False(Guard.IsUnique(new[] { "a", "A" }, StringComparer.OrdinalIgnoreCase));
    }

    [Fact]
    public void EnumsAndTypesHaveSeparateExactAndAssignableChecks()
    {
        Assert.True(Guard.IsEnumDefined(DayOfWeek.Monday));
        Assert.False(Guard.IsEnumDefined((DayOfWeek)22));
        Assert.True(Guard.IsEnumAllowed(DayOfWeek.Monday, DayOfWeek.Monday, DayOfWeek.Sunday));
        Assert.True(Guard.IsValidFlags(Mode.Read | Mode.Write));
        Assert.False(Guard.IsValidFlags((Mode)4));
        Assert.False(Guard.IsValidFlags(DayOfWeek.Monday));
        Assert.True(Guard.IsType<string>("text"));
        Assert.True(Guard.IsAssignableTo<IComparable>("text"));
        Assert.False(Guard.IsType<IComparable>("text"));
    }

    [Theory]
    [InlineData("{\"age\":18}", true)]
    [InlineData("null", true)]
    [InlineData("{\"age\":18,}", false)]
    [InlineData("true false", false)]
    [InlineData("{", false)]
    public void JsonValidatesExactlyOneStrictDocument(string text, bool valid) => Assert.Equal(valid, Guard.IsJson(text));

    [Fact]
    public void DocumentLimitsAndSecureXmlAreApplied()
    {
        Assert.False(Guard.IsJson("[[[0]]]", new DocumentLimits { MaxDepth = 2 }));
        Assert.False(Guard.IsJson("true", new DocumentLimits { MaxCharacters = 3 }));
        Assert.True(Guard.IsXml("<user id=\"2\" />"));
        Assert.False(Guard.IsXml(""));
        Assert.False(Guard.IsXml("<root /><other />"));
        Assert.False(Guard.IsXml("<!DOCTYPE root [<!ENTITY name 'unexpected'>]><root>&name;</root>"));
        Assert.False(Guard.IsXml("<a><b/></a>", new DocumentLimits { MaxDepth = 1 }));
        Assert.Throws<ArgumentException>(() => Guard.IsJson("true", new DocumentLimits { MaxDepth = 0 }));
    }

    [Theory]
    [InlineData("report.txt", true)]
    [InlineData("résumé.pdf", true)]
    [InlineData("../report.txt", false)]
    [InlineData("CON.txt", false)]
    [InlineData("report.txt ", false)]
    [InlineData("report:ads", false)]
    public void FileNamesApplyPortableRules(string value, bool valid) => Assert.Equal(valid, Guard.IsFileName(value));

    [Fact]
    public async Task FilesKeepExtensionContentAndContainmentDistinct()
    {
        var sandbox = Directory.CreateTempSubdirectory("guard-");
        try
        {
            var image = Path.Combine(sandbox.FullName, "test.bin");
            await File.WriteAllBytesAsync(image, [0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a]);
            Assert.True(Guard.IsPathWithinDirectory(image, sandbox.FullName));
            Assert.False(Guard.IsPathWithinDirectory(Path.Combine(sandbox.FullName, "..", "elsewhere.bin"), sandbox.FullName));
            Assert.True(Guard.IsFileExists(image));
            Assert.True(Guard.IsDirectoryExists(sandbox.FullName));
            Assert.True(Guard.IsFileExtension(image, ".bin"));
            Assert.False(Guard.IsFileExtension(image, ".png"));
            Assert.True(Guard.IsFileSize(image, 8, 8));
            Assert.Equal(FileContent.Png, await Guard.DetectFileContentAsync(image));
            Assert.True(Guard.IsImageFile(image));
            Assert.False(Guard.IsPdfFile(image));
            Assert.False(Guard.IsUtf8(new byte[] { 0xc3, 0x28 }));
            Assert.True(Guard.IsUtf8(Encoding.UTF8.GetBytes("ї")));
            var docx = Path.Combine(sandbox.FullName, "word.zip");
            using (var zip = ZipFile.Open(docx, ZipArchiveMode.Create))
            {
                zip.CreateEntry("[Content_Types].xml");
                zip.CreateEntry("word/document.xml");
            }
            Assert.Equal(FileContent.Docx, Guard.DetectFileContent(docx));
            Assert.True(Guard.IsZipFile(docx));
            var stream = new MemoryStream([1, 2, 3]);
            Assert.False(await Guard.IsStreamSizeAsync(stream, 2));
            Assert.Equal(0, stream.Position);
        }
        finally { sandbox.Delete(recursive: true); }
    }

    private sealed record Sample(string? Value);
    private sealed class FrozenClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    [Flags]
    private enum Mode { Read = 1, Write = 2 }
}
