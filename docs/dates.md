# Dates and times

[Українська](uk/dates.md) · [README](../README.md)

Pass a `TimeProvider` to date predicates, or set `GuardOptions.TimeProvider` for fluent rules. `DateTimeOffset` comparisons are instant-based. `DateOnly` uses the clock's local calendar. Unspecified/local wall time is resolved with the relevant time zone and rejects nonexistent or ambiguous local times. `MinimumAge` checks the calendar anniversary, using .NET leap-day adjustment.
