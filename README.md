![Sunmeat.Guard logo](https://raw.githubusercontent.com/sunmeat/guard/main/docs/guard.png)

# Sunmeat.Guard

**Validate everything. Complicate nothing.**

Guard validates arguments, objects, collections, text, numbers, files, and documents through one API for .NET.

[![NuGet](https://img.shields.io/nuget/v/Sunmeat.Guard?label=NuGet)](https://www.nuget.org/packages/Sunmeat.Guard)
[![CI](https://github.com/sunmeat/guard/actions/workflows/ci.yml/badge.svg)](https://github.com/sunmeat/guard/actions/workflows/ci.yml)
[![MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/sunmeat/guard/blob/main/LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Support development](https://img.shields.io/badge/Support_development-EA4AAA?logo=githubsponsors&logoColor=white)](https://sunmeat.dev/support)

[Українська](https://github.com/sunmeat/guard/blob/main/README.uk.md)

## Install

Version **1.0.0** is prepared for release. Before publication, build and install it from a local feed. [Build and publish](https://github.com/sunmeat/guard/blob/main/docs/publishing.md)

After publication on NuGet.org, install that version using the .NET CLI.

```shell
dotnet add package Sunmeat.Guard --version 1.0.0
```

Guard targets .NET **8, 9, 10, and 11**. See the platform matrix for verified runtimes. [Compatibility](https://github.com/sunmeat/guard/blob/main/docs/compatibility.md)

## Quick start

### Guard clauses

```csharp
using Sunmeat.Guard;

string name = Guard.NotWhiteSpace("Ada");
int age = Guard.InRange(32, 18, 120);
```

### Boolean checks

```csharp
using Sunmeat.Guard;

bool canContinue = Guard.IsEmail("user@example.org") && Guard.IsPhone("+12025550123");
```

### Fluent validation

```csharp
using Sunmeat.Guard;

var validator = Guard.For<Registration>()
    .Rule(x => x.Name).NotWhiteSpace().MinLength(2)
    .Rule(x => x.Email).Email()
    .Rule(x => x.Age).Between(18, 120)
    .Build();

var result = validator.Validate(new Registration("Ada", "user@example.org", 32));
Console.WriteLine(result.ToText());

record Registration(string? Name, string? Email, int Age);
```

## Validation rules

The core covers null and empty values, Unicode text, generic numbers, dates, collections, enumerations, passwords, web addresses, international identifiers, file signatures, JSON, and XML. Fluent rules support conditions, nested models, custom checks, and cancellation. Results can use English or Ukrainian and are available as JSON, text, Markdown, and HTML.

[Built-in rule catalog](https://github.com/sunmeat/guard/blob/main/docs/built-in-rules.md) · [Fluent validation](https://github.com/sunmeat/guard/blob/main/docs/fluent-validation.md) · [Security](https://github.com/sunmeat/guard/blob/main/docs/security.md)

## Optional packages

| Package | Use |
| --- | --- |
| `Sunmeat.Guard.Documents` | [YAML, TOML, CBOR, and XML Schema](https://github.com/sunmeat/guard/blob/main/docs/documents.md) |
| `Sunmeat.Guard.AspNetCore` | [Endpoint filters and Problem Details](https://github.com/sunmeat/guard/blob/main/docs/aspnetcore.md) |
| `Sunmeat.Guard.Blazor` | [EditContext form validation](https://github.com/sunmeat/guard/blob/main/docs/blazor.md) |
| `Sunmeat.Guard.Prism` | [Export reports in six formats](https://github.com/sunmeat/guard/blob/main/docs/prism.md) |
| `Sunmeat.Guard.Pulse` | [Structured counts and terminal reports](https://github.com/sunmeat/guard/blob/main/docs/pulse.md) |

## Documentation and examples

[Getting started and examples](https://github.com/sunmeat/guard/blob/main/docs/getting-started.md) · [Measured benchmarks](https://github.com/sunmeat/guard/blob/main/docs/benchmarks.md) · [Localization](https://github.com/sunmeat/guard/blob/main/docs/localization.md)

## Sunmeat ecosystem

| Library | Purpose |
| --- | --- |
| [Sunmeat.Prism](https://github.com/sunmeat/prism) | Serialization in six formats |
| [Sunmeat.Pulse](https://github.com/sunmeat/pulse) | Structured logs, terminal output, and event pipelines |
| [Sunmeat.Guard](https://github.com/sunmeat/guard) | Argument checks and reusable validators |

---

## ❤️ Support the project

Sunmeat.Guard is free, open-source software created and
maintained by an independent developer.

If Guard saves you time, simplifies validation, or becomes
a valuable part of your projects, consider supporting its
continued development.

Your support helps fund:

- New validation rules and supported data formats.
- Performance improvements and optimizations.
- Localization and international standards support.
- Documentation, examples, and automated tests.
- Long-term maintenance and compatibility.
- New open-source .NET libraries and developer tools.

Every contribution, regardless of its size, makes a difference.

[![Support development](https://img.shields.io/badge/Support_development-EA4AAA?style=for-the-badge&logo=githubsponsors&logoColor=white)](https://sunmeat.dev/support)

[![Patreon](https://img.shields.io/badge/Patreon-000000?style=for-the-badge&logo=patreon&logoColor=white)](https://www.patreon.com/sunmeat)
[![Monobank](https://img.shields.io/badge/Monobank-181717?style=for-the-badge&logoColor=white)](https://send.monobank.ua/2YRyvEGWAn)

You can also support the project by starring the repository, reporting issues, contributing code, or sharing Guard with other developers.

[![Star on GitHub](https://img.shields.io/badge/Star_on_GitHub-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/sunmeat/guard)
[![Developer website](https://img.shields.io/badge/sunmeat.dev-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://sunmeat.dev/)

---

**Built with curiosity. Shared with the community.**

Copyright © 2026 Oleksandr Zahoruiko · [sunmeat.dev](https://sunmeat.dev/)
