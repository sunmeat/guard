# Blazor forms

[Українська](uk/blazor.md) · [README](../README.md)

Reference `Sunmeat.Guard.Blazor` and place `GuardEditValidator<T>` inside an `EditForm`. Pass a reusable plan and optionally localized options. Diagnostics appear through `ValidationMessage` and `ValidationSummary`. Use `@ref` and await the component's `ValidateAsync()` from `OnSubmit` for portable async submission. .NET 11 also supports `EditContext.ValidateAsync` with the native async validation event. For nested members, supply `MapField` to map a Guard path to the specific model object and field name. The component cancels superseded validation runs and checks for stale results before editing the message store.
