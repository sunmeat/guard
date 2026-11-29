# Numbers

[Українська](uk/numbers.md) · [README](../README.md)

Numeric rules use `INumber<T>`, including common integer, floating-point, decimal, `Int128`, and `BigInteger` types. `InRange` includes endpoints by default and rejects NaN. `Finite` rejects NaN and both infinities. `MultipleOf` uses the numeric type's remainder, so floating-point multiples are exact in that representation. Compare with a custom tolerance if required.
