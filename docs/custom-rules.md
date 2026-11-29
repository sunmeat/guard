# Custom rules

[Українська](uk/custom-rules.md) · [README](../README.md)

Use `Must(value => ...)` on a property for a boolean condition. For comparisons across properties, use a model-level `Must` on the builder returned by `Guard.For<T>()`. Implement `IGuardRule<T>` for structured diagnostics, or `IAsyncGuardRule<T>` for cancellable I/O. The context supplies the path, culture, clock, and token. Use stable application error codes and keep diagnostic messages free of values.
