# ASP.NET Core

[Українська](uk/aspnetcore.md) · [README](../README.md)

Reference `Sunmeat.Guard.AspNetCore`. Register options with `AddGuard()` and the reusable validator with `AddGuardValidator(plan)`. Add `ValidateWithGuard<T>()` to a Minimal API route with exactly one handler argument of type T. It awaits the plan with `RequestAborted` and sends a standard HTTP 400 response before calling the handler if the model is invalid. MVC and Razor Pages can validate explicitly and return `result.ToMvcValidationProblem()`. The integration leaves the application's model binding and other validation active.
