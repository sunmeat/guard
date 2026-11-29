using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Sunmeat.Guard;

internal static partial class IdentifierRules
{
    private static readonly ConcurrentDictionary<string, Regex> BbanPatterns = new(StringComparer.Ordinal);

    [GeneratedRegex(@"\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(?:-(?:(?:0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*)(?:\.(?:0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*))*))?(?:\+[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?\z", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking, 250)]
    private static partial Regex SemVerPattern();

    public static bool SemVer(string? value) => value is { Length: > 0 and <= 512 } && SemVerPattern().IsMatch(value);
    public static bool Country(string? value) => value is { Length: 2 } && Countries.Contains(value);
    public static bool Currency(string? value) => value is { Length: 3 } && Currencies.Contains(value);

    public static bool Language(string? value)
    {
        if (value is not { Length: >= 2 and <= 85 } || value.Contains('_'))
            return false;
        var parts = value.Split('-');
        if (parts[0] == "x" || parts[0] == "X")
            return parts.Length > 1 && parts.Skip(1).All(x => x.Length is >= 1 and <= 8 && x.All(char.IsAsciiLetterOrDigit));
        if (parts[0].Length is < 2 or > 8 || !parts[0].All(char.IsAsciiLetter) ||
            parts.Skip(1).Any(x => x.Length is < 1 or > 8 || !x.All(char.IsAsciiLetterOrDigit)))
            return false;
        try { return CultureInfo.GetCultureInfo(value).Name.Length > 0; }
        catch (CultureNotFoundException) { return false; }
    }

    public static bool Ulid(string? value) => value is { Length: 26 } && value[0] is >= '0' and <= '7' &&
        value.All(x => "0123456789ABCDEFGHJKMNPQRSTVWXYZ".Contains(char.ToUpperInvariant(x)) && char.IsAscii(x));

    public static bool Isbn10(string? input) => Mod11(Compact(input, 25, '-'), 10);
    public static bool Issn(string? input) => Mod11(Compact(input, 16, '-'), 8);

    private static bool Mod11(string? value, int count)
    {
        if (value is null || value.Length != count || !InternetRules.AllAsciiDigits(value.AsSpan(0, count - 1)))
            return false;
        var last = value[^1] is 'X' or 'x' ? 10 : value[^1] - '0';
        if (!(char.IsAsciiDigit(value[^1]) || value[^1] is 'X' or 'x'))
            return false;
        var sum = last;
        for (var i = 0; i < count - 1; i++)
            sum += (value[i] - '0') * (count - i);
        return sum % 11 == 0;
    }

    public static bool Gtin(string? input, int? width, bool isbn = false)
    {
        var value = isbn ? Compact(input, 28, '-') : input;
        if (value is null || value.Length is not (8 or 12 or 13 or 14) || width is { } expected && value.Length != expected ||
            !InternetRules.AllAsciiDigits(value) || isbn && !(value.StartsWith("978", StringComparison.Ordinal) || value.StartsWith("979", StringComparison.Ordinal)))
            return false;
        var total = 0;
        var multiplier = 1;
        for (var i = value.Length - 1; i >= 0; i--)
        {
            total += (value[i] - '0') * multiplier;
            multiplier = 4 - multiplier;
        }
        return total % 10 == 0;
    }

    public static bool Iban(string? input)
    {
        var value = Compact(input, 64, ' ')?.ToUpperInvariant();
        if (value is not { Length: >= 5 and <= 34 } || !Ibans.TryGetValue(value[..2], out var spec) ||
            spec.Length != value.Length || !InternetRules.AllAsciiDigits(value.AsSpan(2, 2)) ||
            !value.All(char.IsAsciiLetterOrDigit))
            return false;

        var remainder = 0;
        for (var i = 0; i < value.Length; i++)
        {
            var c = value[(i + 4) % value.Length];
            remainder = c <= '9' ? (remainder * 10 + c - '0') % 97 : (remainder * 100 + c - 'A' + 10) % 97;
        }
        if (remainder != 1)
            return false;
        return BbanPatterns.GetOrAdd(value[..2], static (key, _) =>
            new Regex(Ibans[key].Pattern, RegexOptions.CultureInvariant | RegexOptions.NonBacktracking, TimeSpan.FromMilliseconds(250)), 0)
            .IsMatch(value.AsSpan(4));
    }

    public static bool Bic(string? value) => value is { Length: 8 or 11 } &&
        value.All(c => c is >= 'A' and <= 'Z' || char.IsAsciiDigit(c)) &&
        value.AsSpan(4, 2).IndexOfAnyExceptInRange('A', 'Z') < 0 && Country(value.Substring(4, 2));

    public static bool Luhn(string? input, int minimum, int maximum)
    {
        var value = Compact(input, maximum * 2, '-');
        if (value is null || value.Length < minimum || value.Length > maximum ||
            !InternetRules.AllAsciiDigits(value) || value.AsSpan().IndexOfAnyExcept('0') < 0)
            return false;
        var sum = 0;
        var doubled = false;
        for (var i = value.Length - 1; i >= 0; i--)
        {
            var digit = value[i] - '0';
            if (doubled)
            {
                digit *= 2;
                if (digit > 9)
                    digit -= 9;
            }
            sum += digit;
            doubled = !doubled;
        }
        return sum % 10 == 0;
    }

    private static string? Compact(string? input, int bound, char extra) =>
        input is { Length: > 0 } && input.Length <= bound
            ? input.Replace(" ", "", StringComparison.Ordinal).Replace(extra.ToString(), "", StringComparison.Ordinal)
            : null;

    public static bool Base64(string? value, bool url)
    {
        if (value is not { Length: > 0 and <= 1_000_000 })
            return false;
        var firstPad = value.IndexOf('=');
        var padding = firstPad < 0 ? 0 : value.Length - firstPad;
        var length = value.Length - padding;
        if (length == 0 || (url ? padding != 0 || length % 4 == 1 : padding > 2 || value.Length % 4 != 0))
            return false;
        for (var i = 0; i < length; i++)
        {
            if (AlphabetIndex(value[i], url) < 0)
                return false;
        }
        if (padding > 0 && value.AsSpan(length).IndexOfAnyExcept('=') >= 0)
            return false;
        var last = AlphabetIndex(value[length - 1], url);
        return (length % 4) switch
        {
            2 => (last & 15) == 0,
            3 => (last & 3) == 0,
            0 => true,
            _ => false
        };
    }

    private static int AlphabetIndex(char c, bool url) => c switch
    {
        >= 'A' and <= 'Z' => c - 'A',
        >= 'a' and <= 'z' => c - 'a' + 26,
        >= '0' and <= '9' => c - '0' + 52,
        '-' when url => 62,
        '_' when url => 63,
        '+' when !url => 62,
        '/' when !url => 63,
        _ => -1
    };

    public static bool HexColor(string? value) => value is { Length: 4 or 5 or 7 or 9 } && value[0] == '#' &&
        value.Skip(1).All(char.IsAsciiHexDigit);

    public static bool Color(string? value, string name, bool hsl)
    {
        if (value is not { Length: > 0 and <= 128 } || !value.StartsWith(name + "(", StringComparison.OrdinalIgnoreCase) || !value.EndsWith(')'))
            return false;
        var channels = value[(name.Length + 1)..^1].Split(',', StringSplitOptions.TrimEntries);
        if (channels.Length != (name == "rgba" ? 4 : 3))
            return false;
        for (var i = 0; i < channels.Length; i++)
        {
            var channel = channels[i];
            var percentage = hsl && i > 0;
            if (percentage)
            {
                if (!channel.EndsWith('%'))
                    return false;
                channel = channel[..^1];
            }
            var max = hsl ? i == 0 ? 360 : 100 : i == 3 ? 1 : 255;
            if (!decimal.TryParse(channel, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number) ||
                number > max || !hsl && i < 3 && decimal.Truncate(number) != number)
                return false;
        }
        return true;
    }
}
