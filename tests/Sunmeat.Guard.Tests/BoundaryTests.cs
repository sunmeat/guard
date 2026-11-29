using System.Formats.Cbor;
using System.Text.Json;
using Sunmeat.Guard.Documents;

namespace Sunmeat.Guard.Tests;

public sealed class BoundaryTests
{
    [Fact]
    public void RandomIntegerRangesAgreeWithInclusiveAndExclusiveReferenceChecks()
    {
        var random = new Random(0x47554152);
        for (var index = 0; index < 1_000; index++)
        {
            var first = NextInteger(random);
            var second = NextInteger(random);
            var value = index % 3 == 0 ? first : NextInteger(random);
            var minimum = Math.Min(first, second);
            var maximum = Math.Max(first, second);
            Assert.Equal(minimum <= value && value <= maximum, Guard.IsInRange(value, minimum, maximum));
            Assert.Equal(minimum < value && value < maximum, Guard.IsInRange(value, minimum, maximum, inclusive: false));
            Assert.Equal(value < minimum || value > maximum, Guard.IsOutOfRange(value, minimum, maximum));
        }
    }

    [Fact]
    public void BoundedDocumentParsersAcceptGeneratedDocumentsAndRejectTruncatedFrames()
    {
        var random = new Random(0x444F43);
        var limits = new DocumentLimits { MaxCharacters = 256, MaxDepth = 8 };
        for (var index = 0; index < 200; index++)
        {
            var value = random.Next(100_000);
            var json = JsonSerializer.Serialize(new { id = value, label = "приклад😀" });
            Assert.True(Guard.IsJson(json, limits));
            Assert.False(Guard.IsJson(json[..^1], limits));
            Assert.True(Guard.IsXml($"<entry id=\"{value}\" />", limits));
            Assert.False(Guard.IsXml($"<entry id=\"{value}\"", limits));
            Assert.True(GuardDocuments.IsYaml($"count: {value}\nlabels: [one, two]", limits));
            Assert.False(GuardDocuments.IsYaml($"count: {value}\nlabels: [one, two", limits));
            Assert.True(GuardDocuments.IsToml($"count = {value}\nlabels = [\"one\", \"two\"]", limits));
            Assert.False(GuardDocuments.IsToml($"count = {value}\nlabels = [\"one\", \"two\"", limits));

            var cbor = new CborWriter();
            cbor.WriteStartArray(1);
            cbor.WriteInt32(value);
            cbor.WriteEndArray();
            var bytes = cbor.Encode();
            Assert.True(GuardDocuments.IsCbor(bytes, maxBytes: 128, maxDepth: 8));
            Assert.False(GuardDocuments.IsCbor(bytes[..^1], maxBytes: 128, maxDepth: 8));
        }
    }

    [Fact]
    public void MalformedBytesAndTextAreHandledWithinParserLimits()
    {
        var random = new Random(0x43424F52);
        var limits = new DocumentLimits { MaxCharacters = 96, MaxDepth = 6 };
        const string punctuation = "[]{}<>!&*:'\\0,ab0123\n\t";
        for (var index = 0; index < 256; index++)
        {
            var data = new byte[random.Next(1, 96)];
            random.NextBytes(data);
            // Appended data cannot turn an already complete single value into another valid top-level document.
            if (GuardDocuments.IsCbor(data, maxBytes: 96, maxDepth: 6))
                Assert.False(GuardDocuments.IsCbor(data.Append((byte)0).ToArray(), maxBytes: 96, maxDepth: 6));

            var text = new string(Enumerable.Range(0, random.Next(1, 64)).Select(_ => punctuation[random.Next(punctuation.Length)]).ToArray());
            Assert.False(Guard.IsJson("\0" + text, limits));
            Assert.False(Guard.IsXml("\0" + text, limits));
        }
    }

    [Fact]
    public void LeapDayAndDaylightSavingTimeUseTheSelectedZone()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        var now = new DateTimeOffset(2026, 11, 1, 18, 0, 0, TimeSpan.Zero);
        var clock = new ZonedClock(now, zone);
        Assert.True(Guard.IsPast(new DateTime(2026, 3, 8, 3, 30, 0), clock));
        Assert.False(Guard.IsPast(new DateTime(2026, 3, 8, 2, 30, 0), clock));
        Assert.False(Guard.IsPast(new DateTime(2026, 11, 1, 1, 30, 0), clock));
        Assert.True(Guard.IsPast(new DateTime(2026, 11, 1, 1, 30, 0, DateTimeKind.Utc), clock));
        var leapClock = new ZonedClock(new DateTimeOffset(2026, 2, 28, 12, 0, 0, TimeSpan.Zero), zone);
        Assert.True(Guard.IsMinimumAge(new DateOnly(2008, 2, 29), 18, leapClock));
        Assert.False(Guard.IsMinimumAge(new DateOnly(2008, 3, 1), 18, leapClock));
    }

    [Fact]
    public void RegexTimeoutsDoNotKeepTheInputOrOriginalException()
    {
        var value = new string('a', 256) + " private-marker!";
        var exception = Assert.Throws<TimeoutException>(() => Guard.IsMatches(value, @"^(a+)+$", TimeSpan.FromMilliseconds(1)));
        Assert.Null(exception.InnerException);
        Assert.DoesNotContain("private-marker", exception.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void PathsRejectSymlinksAndCorruptArchivesAreUnrecognized()
    {
        var directory = Directory.CreateTempSubdirectory("guard-boundary-");
        try
        {
            var path = Path.Combine(directory.FullName, "damaged.zip");
            File.WriteAllBytes(path, [0x50, 0x4b, 0x03, 0x04]);
            Assert.Equal(FileContent.Unknown, Guard.DetectFileContent(path));
            Assert.True(Guard.IsPathWithinDirectory(path, directory.FullName));
            if (!OperatingSystem.IsWindows())
            {
                var link = Path.Combine(directory.FullName, "linked.zip");
                File.CreateSymbolicLink(link, path);
                Assert.False(Guard.IsPathWithinDirectory(link, directory.FullName));
            }
        }
        finally { directory.Delete(recursive: true); }
    }

    private static int NextInteger(Random random) => (int)random.NextInt64(int.MinValue, (long)int.MaxValue + 1);

    private sealed class ZonedClock(DateTimeOffset now, TimeZoneInfo zone) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
        public override TimeZoneInfo LocalTimeZone => zone;
    }
}
