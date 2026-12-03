# Testing

Test projects: Sunmeat.Guard.Tests. Run `dotnet test -c Release` from the solution root. Review [CI](../.github/workflows/ci.yml) for the actual matrix. Regression priorities: boundary values, nulls, nested validation, cancellation and localization. Use deterministic fixtures, isolated temporary resources and sanitized data. Record environment, commands and failures; keep performance tests separate in `Sunmeat.Guard.Benchmarks`.
