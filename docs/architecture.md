# Architecture

[Українська](uk/architecture.md) · [README](../README.md)

Static checks and fluent rule extensions share predicates. The core has no third-party dependencies. A mutable builder records rules while a frozen `GuardValidator<T>` reuses compiled selectors and rule definitions. A separate run tracks diagnostics, visited objects and traversal limits. Reports are detached from model values. Documents and runtime adapters reference the core as separate packages. Reflection-based selector compilation and the bundled parser dependencies have no NativeAOT compatibility claim.
