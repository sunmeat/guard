# Getting started

[Українська](uk/getting-started.md) · [README](../README.md)

Install the core package using the [local feed or NuGet instructions](publishing.md). Add `using Sunmeat.Guard;`. Check method arguments with `Guard.NotNull`, branch with `Guard.IsEmail`, or prepare an immutable validator with `Guard.For<T>().Rule(...).Build()`.

Run the console playground and switch diagnostic messages to Ukrainian with `--uk`. The menu accepts your own input. The report flag uses synthetic values and can create an HTML report.

```shell
dotnet run --project samples/Guard.Playground -- --uk
dotnet run --project samples/Guard.Playground -- --report guard-report.html
dotnet run --project samples/Guard.Web --urls http://localhost:5090
```

The web sample serves a Blazor registration form at `/`, a Minimal API at `/api/registrations`, and a bounded raw upload endpoint at `/api/upload`. The upload sample validates only the streaming size and the `X-File-Name` header. It saves no files.

[Builtin rules](built-in-rules.md) · [Web integration](aspnetcore.md) · [Blazor integration](blazor.md)

## Examples in use

![Blazor form showing errors for empty fields](registration-example.png)

![HTML report with Ukrainian diagnostic messages](validation-report.png)
