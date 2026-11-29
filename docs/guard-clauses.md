# Guard clauses

[Українська](uk/guard-clauses.md) · [README](../README.md)

`Guard.NotNull(value)` returns the same reference. When the argument fails, clauses throw `ArgumentNullException`, `ArgumentOutOfRangeException`, or `ArgumentException` depending on the rule. They use a safe parameter name when the calling expression looks like a member path. Supply an explicit `name` to label a complex expression.
