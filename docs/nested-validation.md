# Nested validation

[Українська](uk/nested-validation.md) · [README](../README.md)

`Include` attaches a reusable validator to a member. `ForEach` builds an item plan and adds array-style indexes to errors, such as `Contacts[1].Email`. Missing intermediate members produce a diagnostic instead of a null dereference. Group, nesting, traversal, and diagnostic limits protect the per-run engine. Nested dictionaries can be enumerated as key-value pairs, with numeric indexes in paths.
