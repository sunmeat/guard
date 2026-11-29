# Asynchronous validation

[Українська](uk/async-validation.md) · [README](../README.md)

Add `MustAsync` or `UseAsync` and await `ValidateAsync`. The engine runs checks in order and observes the cancellation token. `GuardOptions.AsyncTimeout` applies a deadline to a run and yields `TimeoutException`. Pass the token through to the underlying I/O. .NET cancellation does not terminate code that ignores the token or blocks synchronously before returning a task.
