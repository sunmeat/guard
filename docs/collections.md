# Collections and enums

[Українська](uk/collections.md) · [README](../README.md)

`IsAll`, `IsAny`, `IsNone`, `IsUnique`, and `IsUniqueBy` accept enumerables with explicit traversal limits. Collection-wide checks short circuit when the outcome is known. `IsAllAsync` accepts an async enumerable and observes cancellation. In fluent rules use `ForEach` for element diagnostics, or use `Collection(x => x.Items)` for collection-wide extensions. `EnumDefined` tests exact declared values and `ValidFlags` checks the allowed flag mask.
