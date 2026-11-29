using System.Collections;

namespace Sunmeat.Guard;

public static partial class PropertyGuardRules
{
    /// <summary>Requires a non-null selected value.</summary>
    public static PropertyRules<T, TValue> NotNull<T, TValue>(this PropertyRules<T, TValue> rule) =>
        rule.Test(static value => value is not null, "NOT_NULL");
    /// <summary>Requires a null selected value.</summary>
    public static PropertyRules<T, TValue> Null<T, TValue>(this PropertyRules<T, TValue> rule) =>
        rule.Test(static value => value is null, "NULL");
    /// <summary>Requires a non-default selected value.</summary>
    public static PropertyRules<T, TValue> NotDefault<T, TValue>(this PropertyRules<T, TValue> rule) =>
        rule.Test(Guard.IsNotDefault, "NOT_DEFAULT");
    /// <summary>Requires a nonempty collection.</summary>
    public static PropertyRules<T, TValue> NotEmpty<T, TValue>(this PropertyRules<T, TValue> rule) where TValue : IEnumerable =>
        rule.Test(value => Guard.IsNotEmpty(value), "NOT_EMPTY");
    /// <summary>Requires an empty collection.</summary>
    public static PropertyRules<T, TValue> Empty<T, TValue>(this PropertyRules<T, TValue> rule) where TValue : IEnumerable =>
        rule.Test(value => Guard.IsEmpty(value), "EMPTY");
    /// <summary>Requires a minimum number of items.</summary>
    public static PropertyRules<T, IEnumerable<TItem>?> MinCount<T, TItem>(this PropertyRules<T, IEnumerable<TItem>?> rule, int minimum) =>
        rule.Test((value, options) => Guard.IsMinCount(value, minimum, options.MaxCollectionSize), "MIN_COUNT");
    /// <summary>Requires a maximum number of items.</summary>
    public static PropertyRules<T, IEnumerable<TItem>?> MaxCount<T, TItem>(this PropertyRules<T, IEnumerable<TItem>?> rule, int maximum) =>
        rule.Test((value, options) => Guard.IsMaxCount(value, maximum, options.MaxCollectionSize), "MAX_COUNT");
    /// <summary>Requires unique items.</summary>
    public static PropertyRules<T, IEnumerable<TItem>?> Unique<T, TItem>(this PropertyRules<T, IEnumerable<TItem>?> rule, IEqualityComparer<TItem>? comparer = null) =>
        rule.Test((value, options) => Guard.IsUnique(value, comparer, options.MaxCollectionSize), "UNIQUE");
    /// <summary>Requires unique keys selected from the items.</summary>
    public static PropertyRules<T, IEnumerable<TItem>?> UniqueBy<T, TItem, TKey>(
        this PropertyRules<T, IEnumerable<TItem>?> rule, Func<TItem, TKey> select, IEqualityComparer<TKey>? comparer = null) =>
        rule.Test((value, options) => Guard.IsUniqueBy(value, select, comparer, options.MaxCollectionSize), "UNIQUE");
    /// <summary>Requires every item to satisfy the predicate within the run's collection limit.</summary>
    public static PropertyRules<T, IEnumerable<TItem>?> All<T, TItem>(
        this PropertyRules<T, IEnumerable<TItem>?> rule, Func<TItem, bool> predicate) =>
        rule.Test((value, options) => Guard.IsAll(value, predicate, options.MaxCollectionSize), "ALL");
    /// <summary>Requires at least one item to satisfy the predicate.</summary>
    public static PropertyRules<T, IEnumerable<TItem>?> Any<T, TItem>(
        this PropertyRules<T, IEnumerable<TItem>?> rule, Func<TItem, bool> predicate) =>
        rule.Test((value, options) => Guard.IsAny(value, predicate, options.MaxCollectionSize), "ANY");
    /// <summary>Requires that no item satisfy the predicate within the run's collection limit.</summary>
    public static PropertyRules<T, IEnumerable<TItem>?> None<T, TItem>(
        this PropertyRules<T, IEnumerable<TItem>?> rule, Func<TItem, bool> predicate) =>
        rule.Test((value, options) => Guard.IsNone(value, predicate, options.MaxCollectionSize), "NONE");
    /// <summary>Requires a declared enum constant.</summary>
    public static PropertyRules<T, TValue> EnumDefined<T, TValue>(this PropertyRules<T, TValue> rule) where TValue : struct, Enum =>
        rule.Test(Guard.IsEnumDefined, "ENUM_DEFINED");
    /// <summary>Requires an allowed enum constant.</summary>
    public static PropertyRules<T, TValue> EnumAllowed<T, TValue>(this PropertyRules<T, TValue> rule, params TValue[] allowed) where TValue : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(allowed);
        var snapshot = allowed.ToArray();
        return rule.Test(value => Guard.IsEnumAllowed(value, snapshot), "ENUM_ALLOWED");
    }
    /// <summary>Requires a valid combination of enum flags.</summary>
    public static PropertyRules<T, TValue> ValidFlags<T, TValue>(this PropertyRules<T, TValue> rule) where TValue : struct, Enum =>
        rule.Test(Guard.IsValidFlags, "FLAGS");
    /// <summary>Requires a minimum age using the validation run's clock.</summary>
    public static PropertyRules<T, DateOnly> MinimumAge<T>(this PropertyRules<T, DateOnly> rule, int age) =>
        rule.Test((date, options) => Guard.IsMinimumAge(date, age, options.TimeProvider), "MINIMUM_AGE");
    /// <summary>Requires a date in the past using the validation run's clock.</summary>
    public static PropertyRules<T, DateOnly> Past<T>(this PropertyRules<T, DateOnly> rule) =>
        rule.Test((date, options) => Guard.IsPast(date, options.TimeProvider), "PAST");
    /// <summary>Requires a date in the future using the validation run's clock.</summary>
    public static PropertyRules<T, DateOnly> Future<T>(this PropertyRules<T, DateOnly> rule) =>
        rule.Test((date, options) => Guard.IsFuture(date, options.TimeProvider), "FUTURE");
    /// <summary>Requires a time in the past.</summary>
    public static PropertyRules<T, DateTime> Past<T>(this PropertyRules<T, DateTime> rule) =>
        rule.Test((date, options) => Guard.IsPast(date, options.TimeProvider), "PAST");
    /// <summary>Requires a time in the past.</summary>
    public static PropertyRules<T, DateTimeOffset> Past<T>(this PropertyRules<T, DateTimeOffset> rule) =>
        rule.Test((date, options) => Guard.IsPast(date, options.TimeProvider), "PAST");
    /// <summary>Requires a time in the future.</summary>
    public static PropertyRules<T, DateTime> Future<T>(this PropertyRules<T, DateTime> rule) =>
        rule.Test((date, options) => Guard.IsFuture(date, options.TimeProvider), "FUTURE");
    /// <summary>Requires a time in the future.</summary>
    public static PropertyRules<T, DateTimeOffset> Future<T>(this PropertyRules<T, DateTimeOffset> rule) =>
        rule.Test((date, options) => Guard.IsFuture(date, options.TimeProvider), "FUTURE");
    /// <summary>Requires a date on the validation run’s local calendar day.</summary>
    public static PropertyRules<T, DateTime> Today<T>(this PropertyRules<T, DateTime> rule) =>
        rule.Test((date, options) => Guard.IsToday(date, options.TimeProvider), "TODAY");
    /// <summary>Requires a date on the validation run’s local calendar day.</summary>
    public static PropertyRules<T, DateTimeOffset> Today<T>(this PropertyRules<T, DateTimeOffset> rule) =>
        rule.Test((date, options) => Guard.IsToday(date, options.TimeProvider), "TODAY");
    /// <summary>Requires a date on the validation run’s local calendar day.</summary>
    public static PropertyRules<T, DateOnly> Today<T>(this PropertyRules<T, DateOnly> rule) =>
        rule.Test((date, options) => Guard.IsToday(date, options.TimeProvider), "TODAY");
    /// <summary>Requires a date before the boundary.</summary>
    public static PropertyRules<T, TValue> Before<T, TValue>(this PropertyRules<T, TValue> rule, TValue boundary)
        where TValue : struct, IComparable<TValue> =>
        rule.Test(value => Guard.IsBefore(value, boundary), "BEFORE");
    /// <summary>Requires a date after the boundary.</summary>
    public static PropertyRules<T, TValue> After<T, TValue>(this PropertyRules<T, TValue> rule, TValue boundary)
        where TValue : struct, IComparable<TValue> =>
        rule.Test(value => Guard.IsAfter(value, boundary), "AFTER");
    /// <summary>Requires a weekday.</summary>
    public static PropertyRules<T, DateOnly> Weekday<T>(this PropertyRules<T, DateOnly> rule) =>
        rule.Test(Guard.IsWeekday, "WEEKDAY");
    /// <summary>Requires a weekend day.</summary>
    public static PropertyRules<T, DateOnly> Weekend<T>(this PropertyRules<T, DateOnly> rule) =>
        rule.Test(Guard.IsWeekend, "WEEKEND");
    /// <summary>Requires a date in an inclusive range.</summary>
    public static PropertyRules<T, TValue> DateBetween<T, TValue>(this PropertyRules<T, TValue> rule, TValue start, TValue end)
        where TValue : struct, IComparable<TValue> =>
        rule.Test(value => Guard.IsDateBetween(value, start, end), "DATE_BETWEEN");
}
