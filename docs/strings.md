# Strings

[Українська](uk/strings.md) · [README](../README.md)

`NotEmpty` allows spaces. Use `NotWhiteSpace` when whitespace-only values should fail. Length rules count UTF-16 units. Alphabetic, numeric, and alphanumeric checks use Unicode scalar properties. Use `Unicode` to reject unpaired surrogates. String comparison defaults to ordinal. `Matches` applies a finite timeout and reports timeout without attaching input or pattern.
