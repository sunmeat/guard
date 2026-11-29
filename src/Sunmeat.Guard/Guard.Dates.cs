using System.Runtime.CompilerServices;

namespace Sunmeat.Guard;

public static partial class Guard
{
    /// <summary>Checks whether the instant precedes the configured clock.</summary>
    public static bool IsPast(DateTimeOffset value, TimeProvider? clock = null) => value < (clock ?? TimeProvider.System).GetUtcNow();
    /// <summary>Checks whether the instant follows the configured clock.</summary>
    public static bool IsFuture(DateTimeOffset value, TimeProvider? clock = null) => value > (clock ?? TimeProvider.System).GetUtcNow();
    /// <summary>Checks whether the wall-clock or UTC instant precedes the configured clock.</summary>
    public static bool IsPast(DateTime value, TimeProvider? clock = null) => TryInstant(value, clock, out var instant) && IsPast(instant, clock);
    /// <summary>Checks whether the wall-clock or UTC instant follows the configured clock.</summary>
    public static bool IsFuture(DateTime value, TimeProvider? clock = null) => TryInstant(value, clock, out var instant) && IsFuture(instant, clock);
    /// <summary>Checks whether the date precedes the clock's local date.</summary>
    public static bool IsPast(DateOnly value, TimeProvider? clock = null) => value < LocalDate(clock);
    /// <summary>Checks whether the date follows the clock's local date.</summary>
    public static bool IsFuture(DateOnly value, TimeProvider? clock = null) => value > LocalDate(clock);
    /// <summary>Checks whether the date is today's date in the configured time zone.</summary>
    public static bool IsToday(DateOnly value, TimeProvider? clock = null) => value == LocalDate(clock);
    /// <summary>Checks whether an instant falls on the configured clock's local date.</summary>
    public static bool IsToday(DateTimeOffset value, TimeProvider? clock = null) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(value, (clock ?? TimeProvider.System).LocalTimeZone).DateTime) == LocalDate(clock);
    /// <summary>Checks whether a date/time falls on the configured clock's local date.</summary>
    public static bool IsToday(DateTime value, TimeProvider? clock = null) => TryInstant(value, clock, out var instant) && IsToday(instant, clock);

    /// <summary>Checks whether scalar value precedes another value.</summary>
    public static bool IsBefore<T>(T value, T boundary) where T : struct, IComparable<T> => value.CompareTo(boundary) < 0;
    /// <summary>Checks whether scalar value follows another value.</summary>
    public static bool IsAfter<T>(T value, T boundary) where T : struct, IComparable<T> => value.CompareTo(boundary) > 0;

    /// <summary>Checks a date, time of day or interval against inclusive bounds.</summary>
    public static bool IsDateBetween<T>(T value, T from, T to) where T : struct, IComparable<T>
    {
        if (from.CompareTo(to) > 0)
            throw new ArgumentException("Invalid temporal bounds.");
        return value.CompareTo(from) >= 0 && value.CompareTo(to) <= 0;
    }

    /// <summary>Checks an age in completed calendar years, using February 28 for leap-day anniversaries.</summary>
    public static bool IsMinimumAge(DateOnly birth, int years, TimeProvider? clock = null)
    {
        if (years is < 0 or > 9998)
            throw new ArgumentOutOfRangeException(nameof(years));
        var today = LocalDate(clock);
        return today.Year - birth.Year >= years && birth.AddYears(years) <= today;
    }

    /// <summary>Checks for Monday through Friday.</summary>
    public static bool IsWeekday(DateOnly value) => value.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
    /// <summary>Checks for Saturday or Sunday.</summary>
    public static bool IsWeekend(DateOnly value) => !IsWeekday(value);

    /// <summary>Returns a date in the past.</summary>
    public static DateOnly Past(DateOnly value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsPast(value, clock), value, "PAST", name, true);
    /// <summary>Returns an instant in the past.</summary>
    public static DateTimeOffset Past(DateTimeOffset value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsPast(value, clock), value, "PAST", name, true);
    /// <summary>Returns a date/time in the past.</summary>
    public static DateTime Past(DateTime value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsPast(value, clock), value, "PAST", name, true);
    /// <summary>Returns a date in the future.</summary>
    public static DateOnly Future(DateOnly value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsFuture(value, clock), value, "FUTURE", name, true);
    /// <summary>Returns an instant in the future.</summary>
    public static DateTimeOffset Future(DateTimeOffset value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsFuture(value, clock), value, "FUTURE", name, true);
    /// <summary>Returns a date/time in the future.</summary>
    public static DateTime Future(DateTime value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsFuture(value, clock), value, "FUTURE", name, true);
    /// <summary>Returns today's date.</summary>
    public static DateOnly Today(DateOnly value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsToday(value, clock), value, "TODAY", name, true);
    /// <summary>Returns an instant that falls on today's local date.</summary>
    public static DateTimeOffset Today(DateTimeOffset value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsToday(value, clock), value, "TODAY", name, true);
    /// <summary>Returns a date/time that falls on today's local date.</summary>
    public static DateTime Today(DateTime value, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsToday(value, clock), value, "TODAY", name, true);
    /// <summary>Returns a birth date meeting the minimum age.</summary>
    public static DateOnly MinimumAge(DateOnly value, int years, TimeProvider? clock = null, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsMinimumAge(value, years, clock), value, "MINIMUM_AGE", name, true);
    /// <summary>Returns an item that compares before the boundary.</summary>
    public static T Before<T>(T value, T boundary, [CallerArgumentExpression(nameof(value))] string? name = null) where T : struct, IComparable<T> =>
        Require(IsBefore(value, boundary), value, "BEFORE", name, true);
    /// <summary>Returns an item that compares after the boundary.</summary>
    public static T After<T>(T value, T boundary, [CallerArgumentExpression(nameof(value))] string? name = null) where T : struct, IComparable<T> =>
        Require(IsAfter(value, boundary), value, "AFTER", name, true);
    /// <summary>Returns an item within inclusive temporal bounds.</summary>
    public static T DateBetween<T>(T value, T from, T to, [CallerArgumentExpression(nameof(value))] string? name = null) where T : struct, IComparable<T> =>
        Require(IsDateBetween(value, from, to), value, "DATE_BETWEEN", name, true);
    /// <summary>Returns a weekday.</summary>
    public static DateOnly Weekday(DateOnly value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsWeekday(value), value, "WEEKDAY", name, true);
    /// <summary>Returns a weekend date.</summary>
    public static DateOnly Weekend(DateOnly value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsWeekend(value), value, "WEEKEND", name, true);

    private static DateOnly LocalDate(TimeProvider? clock) => DateOnly.FromDateTime((clock ?? TimeProvider.System).GetLocalNow().DateTime);

    private static bool TryInstant(DateTime value, TimeProvider? clock, out DateTimeOffset instant)
    {
        if (value.Kind == DateTimeKind.Utc)
        {
            instant = new DateTimeOffset(value, TimeSpan.Zero);
            return true;
        }
        var wallClock = DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
        var zone = (clock ?? TimeProvider.System).LocalTimeZone;
        if (zone.IsInvalidTime(wallClock) || zone.IsAmbiguousTime(wallClock))
        {
            instant = default;
            return false;
        }
        var offset = zone.GetUtcOffset(wallClock);
        var ticks = wallClock.Ticks - offset.Ticks;
        if (ticks < 0 || ticks > DateTime.MaxValue.Ticks)
        {
            instant = default;
            return false;
        }
        instant = new DateTimeOffset(wallClock, offset);
        return true;
    }
}
