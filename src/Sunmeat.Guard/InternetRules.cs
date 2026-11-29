using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;

namespace Sunmeat.Guard;

internal static class InternetRules
{
    public static bool Email(string? value)
    {
        if (value is not { Length: > 2 and <= 254 } || value.Any(char.IsControl) || value != value.Trim() ||
            !MailAddress.TryCreate(value, out var address) || address.Address != value ||
            address.User.Length is 0 or > 64)
            return false;
        return Domain(address.Host);
    }

    public static bool Phone(string? value) => value is { Length: >= 3 and <= 16 } && value[0] == '+' &&
        value[1] is >= '1' and <= '9' && AllAsciiDigits(value.AsSpan(1));

    public static bool Url(string? value) => value is { Length: > 0 and <= 4096 } &&
        !value.Any(char.IsWhiteSpace) && !value.Any(char.IsControl) && !value.Contains('\\') &&
        System.Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        uri.Scheme is "http" or "https" && string.IsNullOrEmpty(uri.UserInfo) &&
        (uri.HostNameType is UriHostNameType.IPv4 or UriHostNameType.IPv6 || Domain(uri.Host));

    public static bool Uri(string? value, UriKind kind)
    {
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        return value is { Length: > 0 and <= 4096 } && !value.Any(char.IsWhiteSpace) && !value.Any(char.IsControl) &&
            System.Uri.IsWellFormedUriString(value, kind);
    }

    public static bool Domain(string? value)
    {
        if (value is not { Length: > 0 and <= 254 } || value.Any(char.IsControl) || value.Any(char.IsWhiteSpace))
            return false;
        string ascii;
        try { ascii = new IdnMapping { UseStd3AsciiRules = true }.GetAscii(value); }
        catch (ArgumentException) { return false; }
        if (ascii.EndsWith('.'))
            ascii = ascii[..^1];
        if (ascii.Length is 0 or > 253)
            return false;
        foreach (var label in ascii.Split('.'))
        {
            if (label.Length is < 1 or > 63 || label[0] == '-' || label[^1] == '-' ||
                !label.All(character => char.IsAsciiLetterOrDigit(character) || character == '-'))
                return false;
        }
        return true;
    }

    public static bool Address(string? value, AddressFamily? family)
    {
        if (value is not { Length: > 0 and <= 128 } || value.Any(char.IsWhiteSpace) || value.AsSpan().IndexOfAny('%', '[', ']') >= 0)
            return false;
        if (value.Contains(':'))
            return family != AddressFamily.InterNetwork && IPAddress.TryParse(value, out var ip) &&
                ip.AddressFamily == AddressFamily.InterNetworkV6;
        if (family == AddressFamily.InterNetworkV6)
            return false;
        var parts = value.Split('.');
        return parts.Length == 4 && parts.All(part => part.Length is >= 1 and <= 3 &&
            (part.Length == 1 || part[0] != '0') && AllAsciiDigits(part) &&
            byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _));
    }

    public static bool Cidr(string? value)
    {
        if (value is not { Length: > 0 and <= 132 })
            return false;
        var separator = value.IndexOf('/');
        if (separator <= 0)
            return false;
        var address = value[..separator];
        var prefix = value.AsSpan(separator + 1);
        return Address(address, null) && AllAsciiDigits(prefix) &&
            int.TryParse(prefix, NumberStyles.None, CultureInfo.InvariantCulture, out var bits) &&
            bits <= (address.Contains(':') ? 128 : 32);
    }

    public static bool Mac(string? value)
    {
        if (value is not { Length: 12 or 17 })
            return false;
        if (value.Length == 12)
            return value.All(char.IsAsciiHexDigit);
        var separator = value[2];
        if (separator is not (':' or '-'))
            return false;
        for (var i = 0; i < value.Length; i++)
        {
            if (i % 3 == 2 ? value[i] != separator : !char.IsAsciiHexDigit(value[i]))
                return false;
        }
        return true;
    }

    public static bool PostalCode(string? value, string country)
    {
        ArgumentNullException.ThrowIfNull(country);
        var normalized = country.ToUpperInvariant();
        if (normalized is not ("UA" or "US" or "DE" or "FR" or "PL" or "CA"))
            throw new ArgumentException("No postal syntax is configured for this country.", nameof(country));
        if (value is null)
            return false;
        return normalized switch
        {
            "UA" or "DE" or "FR" => value.Length == 5 && AllAsciiDigits(value),
            "US" => value.Length == 5 && AllAsciiDigits(value) || value.Length == 10 && value[5] == '-' &&
                AllAsciiDigits(value.AsSpan(0, 5)) && AllAsciiDigits(value.AsSpan(6)),
            "PL" => value.Length == 6 && value[2] == '-' && AllAsciiDigits(value.AsSpan(0, 2)) && AllAsciiDigits(value.AsSpan(3)),
            _ => value.Length == 7 && value[3] == ' ' && CanadianLetter(value[0], true) &&
                CanadianLetter(value[2], false) && CanadianLetter(value[5], false) &&
                char.IsAsciiDigit(value[1]) && char.IsAsciiDigit(value[4]) && char.IsAsciiDigit(value[6])
        };
    }

    private static bool CanadianLetter(char value, bool first)
    {
        var upper = char.ToUpperInvariant(value);
        return (first ? "ABCEGHJKLMNPRSTVXY" : "ABCEGHJKLMNPRSTVWXYZ").Contains(upper);
    }

    internal static bool AllAsciiDigits(ReadOnlySpan<char> digits) => !digits.IsEmpty && digits.IndexOfAnyExceptInRange('0', '9') < 0;
}
