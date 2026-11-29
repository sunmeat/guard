using System.Numerics;

namespace Sunmeat.Guard;

public static partial class Guard
{
    private static bool CheckBound<T>(T value) where T : INumber<T> =>
        !T.IsNaN(value) ? true : throw new ArgumentException("A numeric bound cannot be NaN.");

    private static bool CheckNumberRange<T>(T value, T minimum, T maximum, bool inclusive, bool outside) where T : INumber<T>
    {
        if (!CheckBound(minimum) || !CheckBound(maximum) || minimum > maximum)
            throw new ArgumentException("The configured numeric range is invalid.");
        if (T.IsNaN(value))
            return false;
        var isInside = inclusive ? value >= minimum && value <= maximum : value > minimum && value < maximum;
        return isInside != outside;
    }

    private static bool CheckMultiple<T>(T value, T divisor) where T : INumber<T>
    {
        if (!T.IsFinite(divisor) || divisor == T.Zero)
            throw new ArgumentException("The divisor must be finite and nonzero.", nameof(divisor));
        if (!T.IsFinite(value))
            return false;
        if ((divisor == T.One || T.IsNegative(divisor) && divisor == -T.One) && T.IsInteger(value))
            return true;
        return value % divisor == T.Zero;
    }
}
