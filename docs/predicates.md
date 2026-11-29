# Boolean predicates

[Українська](uk/predicates.md) · [README](../README.md)

Use `Guard.IsEmail(value)`, `Guard.IsInRange(value, 1, 100)`, or `Guard.IsAll(values, predicate)` in branches. A failed check returns `false`. Invalid rule configuration, exceptions from user delegates, cancellation, and file I/O failures can still propagate. Compose checks with `&&` or `||` for short-circuiting.
