# Results and reports

[Українська](uk/results.md) · [README](../README.md)

`ValidationResult.Errors` contains diagnostics in rule order, including warnings and info. Errors have a property path, code, rule identifier, message, and severity. Only errors invalidate the result. `ToDictionary()` gives error messages grouped by property for HTTP responses. `ToText()`, `ToMarkdown()`, `ToJson()` and `ToHtml()` export self-contained diagnostics. `Merge` preserves messages, and `ThrowIfInvalid` exposes the result through `GuardValidationException.Result`.
