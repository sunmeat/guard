# Fluent validation

[Українська](uk/fluent-validation.md) · [README](../README.md)

Use `Guard.Check(model)` for a one-off check and `Guard.For<T>()` to build a reusable plan. A rule takes a field or property selector. Chain checks, and apply `When`, `Unless`, `WithCode`, `WithName`, `WithMessage` or `WithSeverity` to the latest check. Use `Group` to configure a block under one condition. After `Build`, the plan can be shared with concurrent callers. Custom delegates must be thread-safe for this usage.
