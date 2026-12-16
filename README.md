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

Current release: **1.0.0**. Install from NuGet or build and install locally. [Build and publish](https://github.com/sunmeat/guard/blob/main/docs/publishing.md)

Install this version using the .NET CLI:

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

Independent .NET libraries with a shared philosophy: simple APIs, modularity and open source.

| Library | Purpose | NuGet / Status |
| --- | --- | --- |
| [Sunmeat.Prism](https://github.com/sunmeat/prism) | Serialization and format conversion | [NuGet](https://www.nuget.org/packages/Sunmeat.Prism) |
| [Sunmeat.Pulse](https://github.com/sunmeat/pulse) | Structured logging | [NuGet](https://www.nuget.org/packages/Sunmeat.Pulse) |
| [Sunmeat.Nexus](https://github.com/sunmeat/nexus) | HTTP requests and API communication | [NuGet](https://www.nuget.org/packages/Sunmeat.Nexus) |
| [Sunmeat.Lens](https://github.com/sunmeat/lens) | Code analysis and architecture visualization | [NuGet](https://www.nuget.org/packages/Sunmeat.Lens) · [Roslyn](https://www.nuget.org/packages/Sunmeat.Lens.Roslyn) · [Raster](https://www.nuget.org/packages/Sunmeat.Lens.Raster) |
| [Sunmeat.Guard](https://github.com/sunmeat/guard) **(this project)** | Validation and argument checks | [NuGet](https://www.nuget.org/packages/Sunmeat.Guard) |
| [Sunmeat.Diff](https://github.com/sunmeat/diff) | Data comparison and patches | [NuGet](https://www.nuget.org/packages/Sunmeat.Diff) |
| [Sunmeat.Morph](https://github.com/sunmeat/morph) | Object mapping and transformation | [NuGet](https://www.nuget.org/packages/Sunmeat.Morph) |
| [Sunmeat.Forge](https://github.com/sunmeat/forge) | Synthetic data and test fixtures | [NuGet](https://www.nuget.org/packages/Sunmeat.Forge) |
| [Sunmeat.Signal](https://github.com/sunmeat/signal) | Multichannel notifications | [NuGet](https://www.nuget.org/packages/Sunmeat.Signal) · [Extensions.DependencyInjection](https://www.nuget.org/packages/Sunmeat.Signal.Extensions.DependencyInjection) |
| [Sunmeat.Vault](https://github.com/sunmeat/vault) | Cryptography and secret storage | [NuGet](https://www.nuget.org/packages/Sunmeat.Vault) |
| [Sunmeat.Portal](https://github.com/sunmeat/portal) | File systems, storage and backups | [NuGet](https://www.nuget.org/packages/Sunmeat.Portal/) |
| [Sunmeat.Scribe](https://github.com/sunmeat/scribe) | Document generation and processing | [NuGet 1.0.0](https://www.nuget.org/packages/Sunmeat.Scribe/1.0.0) |
| [Sunmeat.Flux](https://github.com/sunmeat/flux) | In-process Mediator, CQRS and Event Bus | [NuGet 1.0.0](https://www.nuget.org/packages/Sunmeat.Flux/) |
| [Sunmeat.Synapse](https://github.com/sunmeat/synapse) | Unified API for cloud and local AI models, routing and cost control | [NuGet 1.0.0](https://www.nuget.org/packages/Sunmeat.Synapse/) |

[All published packages](https://www.nuget.org/profiles/sunmeat) · [Ecosystem website](https://sunmeat.dev/dotnet)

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
[![Star on GitHub](https://img.shields.io/badge/Star_on_GitHub-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/sunmeat/guard)
[![Developer website](https://img.shields.io/badge/sunmeat.dev-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://sunmeat.dev/)


You can also support the project by starring the repository, reporting issues, contributing code, or sharing Guard with other developers.


---

**Built with curiosity. Shared with the community.**

Copyright © 2026 Oleksandr Zahoruiko · [sunmeat.dev](https://sunmeat.dev/)
