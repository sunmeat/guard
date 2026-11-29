using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Sunmeat.Guard;

public static partial class Guard
{
    /// <summary>Default limit for rules that may enumerate an entire sequence.</summary>
    public const int DefaultCollectionLimit = 10_000;

    /// <summary>Checks for at least one item, moving a lazy enumerator at most once.</summary>
    public static bool IsNotEmpty([NotNullWhen(true)] IEnumerable? value)
    {
        if (value is null)
            return false;
        if (value is ICollection collection)
            return collection.Count > 0;
        var iterator = value.GetEnumerator();
        try { return iterator.MoveNext(); }
        finally { (iterator as IDisposable)?.Dispose(); }
    }

    /// <summary>Checks whether a collection is present and empty.</summary>
    public static bool IsEmpty([NotNullWhen(true)] IEnumerable? value) => value is not null && !IsNotEmpty(value);

    /// <summary>Returns the original nonempty collection.</summary>
    [return: NotNull]
    public static T NotEmpty<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string? name = null) where T : class, IEnumerable =>
        IsNotEmpty(value) ? value : throw InvalidArgument("NOT_EMPTY", name);

    /// <summary>Returns the original empty collection.</summary>
    [return: NotNull]
    public static T Empty<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string? name = null) where T : class, IEnumerable =>
        IsEmpty(value) ? value : throw InvalidArgument("EMPTY", name);

    /// <summary>Checks if the span has at least one element.</summary>
    public static bool IsNotEmpty<T>(ReadOnlySpan<T> value) => !value.IsEmpty;

    /// <summary>Returns a nonempty span without enumerating it.</summary>
    public static ReadOnlySpan<T> NotEmpty<T>(ReadOnlySpan<T> value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        value.IsEmpty ? throw InvalidArgument("NOT_EMPTY", name) : value;

    /// <summary>Checks a Guid against Guid.Empty.</summary>
    public static bool IsNotEmpty(Guid value) => value != System.Guid.Empty;

    /// <summary>Returns a nonempty Guid.</summary>
    public static Guid NotEmpty(Guid value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        Require(IsNotEmpty(value), value, "NOT_EMPTY", name);

    /// <summary>Checks for a minimum number of elements.</summary>
    public static bool IsMinCount<T>(IEnumerable<T>? values, int minimum, int limit = DefaultCollectionLimit) =>
        Count(values, minimum, limit, minimumCheck: true);

    /// <summary>Checks for a maximum number of elements.</summary>
    public static bool IsMaxCount<T>(IEnumerable<T>? values, int maximum, int limit = DefaultCollectionLimit) =>
        Count(values, maximum, limit, minimumCheck: false);

    /// <summary>Returns a collection with the required minimum count.</summary>
    public static IEnumerable<T> MinCount<T>(IEnumerable<T>? values, int minimum, int limit = DefaultCollectionLimit,
        [CallerArgumentExpression(nameof(values))] string? name = null) =>
        Require(IsMinCount(values, minimum, limit), values, "MIN_COUNT", name)!;

    /// <summary>Returns a collection with an allowed maximum count.</summary>
    public static IEnumerable<T> MaxCount<T>(IEnumerable<T>? values, int maximum, int limit = DefaultCollectionLimit,
        [CallerArgumentExpression(nameof(values))] string? name = null) =>
        Require(IsMaxCount(values, maximum, limit), values, "MAX_COUNT", name)!;

    private static bool Count<T>(IEnumerable<T>? values, int bound, int limit, bool minimumCheck)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bound);
        ValidateLimit(limit);
        if (values is null)
            return false;
        if (minimumCheck && bound == 0)
            return true;
        if (values.TryGetNonEnumeratedCount(out var count))
            return minimumCheck ? count >= bound : count <= bound;
        if (bound > limit || !minimumCheck && bound == limit)
            throw new ArgumentException("The count bound cannot be decided within the enumeration limit.");
        count = 0;
        foreach (var _ in values)
        {
            count++;
            if (minimumCheck ? count >= bound : count > bound)
                return minimumCheck;
        }
        return !minimumCheck;
    }

    /// <summary>Checks that all items satisfy the predicate within the enumeration budget.</summary>
    public static bool IsAll<T>(IEnumerable<T>? values, Func<T, bool> predicate, int limit = DefaultCollectionLimit,
        CancellationToken cancellationToken = default) => Quantify(values, predicate, limit, cancellationToken, expected: false) == SearchResult.NotFound;

    /// <summary>Checks that at least one item satisfies the predicate.</summary>
    public static bool IsAny<T>(IEnumerable<T>? values, Func<T, bool> predicate, int limit = DefaultCollectionLimit,
        CancellationToken cancellationToken = default) => Quantify(values, predicate, limit, cancellationToken, expected: true) == SearchResult.Found;

    /// <summary>Checks that no item satisfies the predicate within the enumeration budget.</summary>
    public static bool IsNone<T>(IEnumerable<T>? values, Func<T, bool> predicate, int limit = DefaultCollectionLimit,
        CancellationToken cancellationToken = default) => Quantify(values, predicate, limit, cancellationToken, expected: true) == SearchResult.NotFound;

    /// <summary>Returns a collection whose items all satisfy the predicate.</summary>
    public static IEnumerable<T> All<T>(IEnumerable<T>? values, Func<T, bool> predicate, int limit = DefaultCollectionLimit,
        [CallerArgumentExpression(nameof(values))] string? name = null) =>
        Require(IsAll(values, predicate, limit), values, "ALL", name)!;

    /// <summary>Returns a collection with a matching item.</summary>
    public static IEnumerable<T> Any<T>(IEnumerable<T>? values, Func<T, bool> predicate, int limit = DefaultCollectionLimit,
        [CallerArgumentExpression(nameof(values))] string? name = null) =>
        Require(IsAny(values, predicate, limit), values, "ANY", name)!;

    /// <summary>Returns a collection with no matching items.</summary>
    public static IEnumerable<T> None<T>(IEnumerable<T>? values, Func<T, bool> predicate, int limit = DefaultCollectionLimit,
        [CallerArgumentExpression(nameof(values))] string? name = null) =>
        Require(IsNone(values, predicate, limit), values, "NONE", name)!;

    private enum SearchResult { Found, NotFound, Incomplete }

    private static SearchResult Quantify<T>(IEnumerable<T>? values, Func<T, bool> predicate, int limit,
        CancellationToken token, bool expected)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ValidateLimit(limit);
        token.ThrowIfCancellationRequested();
        if (values is null)
            return SearchResult.Incomplete;
        var count = 0;
        foreach (var item in values)
        {
            token.ThrowIfCancellationRequested();
            if (count++ == limit)
                return SearchResult.Incomplete;
            if (predicate(item) == expected)
                return SearchResult.Found;
        }
        return SearchResult.NotFound;
    }

    /// <summary>Checks for a matching element using an optional comparer.</summary>
    public static bool IsContains<T>(IEnumerable<T>? values, T item, IEqualityComparer<T>? comparer = null, int limit = DefaultCollectionLimit)
    {
        comparer ??= EqualityComparer<T>.Default;
        return IsAny(values, value => comparer.Equals(value, item), limit);
    }

    /// <summary>Returns a collection containing the given element.</summary>
    public static IEnumerable<T> Contains<T>(IEnumerable<T>? values, T item, IEqualityComparer<T>? comparer = null,
        int limit = DefaultCollectionLimit, [CallerArgumentExpression(nameof(values))] string? name = null) =>
        Require(IsContains(values, item, comparer, limit), values, "CONTAINS", name)!;

    /// <summary>Checks that elements are unique.</summary>
    public static bool IsUnique<T>(IEnumerable<T>? values, IEqualityComparer<T>? comparer = null,
        int limit = DefaultCollectionLimit, CancellationToken cancellationToken = default) =>
        IsUniqueBy(values, static item => item, comparer, limit, cancellationToken);

    /// <summary>Checks that keys selected from elements are unique.</summary>
    public static bool IsUniqueBy<T, TKey>(IEnumerable<T>? values, Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null, int limit = DefaultCollectionLimit, CancellationToken cancellationToken = default)
    {
        var set = new HashSet<TKey>(comparer);
        ArgumentNullException.ThrowIfNull(keySelector);
        return IsAll(values, item => set.Add(keySelector(item)), limit, cancellationToken);
    }

    /// <summary>Returns a collection with unique elements.</summary>
    public static IEnumerable<T> Unique<T>(IEnumerable<T>? values, IEqualityComparer<T>? comparer = null, int limit = DefaultCollectionLimit,
        [CallerArgumentExpression(nameof(values))] string? name = null) => Require(IsUnique(values, comparer, limit), values, "UNIQUE", name)!;

    /// <summary>Returns a collection with unique selected keys.</summary>
    public static IEnumerable<T> UniqueBy<T, TKey>(IEnumerable<T>? values, Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null, int limit = DefaultCollectionLimit,
        [CallerArgumentExpression(nameof(values))] string? name = null) =>
        Require(IsUniqueBy(values, keySelector, comparer, limit), values, "UNIQUE", name)!;

    /// <summary>Checks an asynchronous sequence within the configured limit.</summary>
    public static async ValueTask<bool> IsAllAsync<T>(IAsyncEnumerable<T>? values,
        Func<T, CancellationToken, ValueTask<bool>> predicate, int limit = DefaultCollectionLimit,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ValidateLimit(limit);
        cancellationToken.ThrowIfCancellationRequested();
        if (values is null)
            return false;
        var count = 0;
        await foreach (var item in values.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (count++ == limit || !await predicate(item, cancellationToken).ConfigureAwait(false))
                return false;
        }
        return true;
    }

    private static void ValidateLimit(int limit)
    {
        if (limit is < 1 or > 1_000_000)
            throw new ArgumentOutOfRangeException(nameof(limit));
    }

    /// <summary>Checks whether a value names a declared enum constant.</summary>
    public static bool IsEnumDefined<T>(T value) where T : struct, Enum => Enum.IsDefined(value);

    /// <summary>Returns a declared enum constant.</summary>
    public static T EnumDefined<T>(T value, [CallerArgumentExpression(nameof(value))] string? name = null) where T : struct, Enum =>
        Require(IsEnumDefined(value), value, "ENUM_DEFINED", name);

    /// <summary>Checks whether an enum value belongs to the given allowlist.</summary>
    public static bool IsEnumAllowed<T>(T value, params T[] allowed) where T : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(allowed);
        return Array.IndexOf(allowed, value) >= 0;
    }

    /// <summary>Returns an enum value from the given allowlist.</summary>
    public static T EnumAllowed<T>(T value, params T[] allowed) where T : struct, Enum =>
        Require(IsEnumAllowed(value, allowed), value, "ENUM_ALLOWED", nameof(value));

    /// <summary>Checks a flags value against the union of its declared bits.</summary>
    public static bool IsValidFlags<T>(T value) where T : struct, Enum => Flags<T>.Defined && (Flags<T>.ToBits(value) & ~Flags<T>.Mask) == 0;

    /// <summary>Returns a valid combination of declared flags.</summary>
    public static T ValidFlags<T>(T value, [CallerArgumentExpression(nameof(value))] string? name = null) where T : struct, Enum =>
        Require(IsValidFlags(value), value, "FLAGS", name);

    private static class Flags<T> where T : struct, Enum
    {
        public static readonly bool Defined = typeof(T).IsDefined(typeof(FlagsAttribute), false);
        public static readonly ulong Mask = Enum.GetValues<T>().Aggregate(0UL, (bits, item) => bits | ToBits(item));

        public static ulong ToBits(T value) => Enum.GetUnderlyingType(typeof(T)) == typeof(ulong)
            ? Convert.ToUInt64(value, System.Globalization.CultureInfo.InvariantCulture)
            : unchecked((ulong)Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>Checks that the exact runtime type is T.</summary>
    public static bool IsType<T>([NotNullWhen(true)] object? value) => value?.GetType() == typeof(T);

    /// <summary>Checks whether the value is assignable to T, including derived types and interfaces.</summary>
    public static bool IsAssignableTo<T>([NotNullWhen(true)] object? value) => value is T;

    /// <summary>Returns the value as T when assignable.</summary>
    public static T AssignableTo<T>(object? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        value is T typed ? typed : throw InvalidArgument("ASSIGNABLE_TO", name);

    /// <summary>Returns the value when its exact runtime type is T.</summary>
    public static T ExactType<T>(object? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        value is T typed && IsType<T>(typed) ? typed : throw InvalidArgument("EXACT_TYPE", name);
}
