![Логотип Sunmeat.Guard](https://raw.githubusercontent.com/sunmeat/guard/main/docs/guard.png)

# Sunmeat.Guard

**Validate everything. Complicate nothing.**

Guard перевіряє аргументи, об’єкти, колекції, текст, числа, файли та документи через єдиний API для .NET.

[![NuGet](https://img.shields.io/nuget/v/Sunmeat.Guard?label=NuGet)](https://www.nuget.org/packages/Sunmeat.Guard)
[![CI](https://github.com/sunmeat/guard/actions/workflows/ci.yml/badge.svg)](https://github.com/sunmeat/guard/actions/workflows/ci.yml)
[![MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/sunmeat/guard/blob/main/LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Підтримати розробку](https://img.shields.io/badge/Support_development-EA4AAA?logo=githubsponsors&logoColor=white)](https://sunmeat.dev/support)

[English](https://github.com/sunmeat/guard/blob/main/README.md)

## Встановлення

Поточна опублікована версія — **1.0.0**. Пакет доступний на NuGet; також можна зібрати й установити його локально. [Збирання та публікація](https://github.com/sunmeat/guard/blob/main/docs/uk/publishing.md)

Встановіть цю версію через .NET CLI:

```shell
dotnet add package Sunmeat.Guard --version 1.0.0
```

Guard орієнтований на .NET **8, 9, 10 і 11**. Перевірені середовища наведено в матриці сумісності. [Сумісність](https://github.com/sunmeat/guard/blob/main/docs/uk/compatibility.md)

## Швидкий старт

### Перевірки аргументів

```csharp
using Sunmeat.Guard;

string name = Guard.NotWhiteSpace("Ada");
int age = Guard.InRange(32, 18, 120);
```

### Логічні перевірки

```csharp
using Sunmeat.Guard;

bool canContinue = Guard.IsEmail("user@example.org") && Guard.IsPhone("+12025550123");
```

### Ланцюжкова валідація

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

## Правила валідації

Ядро перевіряє відсутні й порожні значення, текст Unicode, числа, дати, колекції, переліки, паролі, вебадреси, міжнародні ідентифікатори, сигнатури файлів, JSON та XML. Ланцюжкові правила підтримують умови, вкладені моделі, власні перевірки та скасування. Результати доступні англійською й українською у форматах JSON, текст, Markdown та HTML.

[Каталог вбудованих правил](https://github.com/sunmeat/guard/blob/main/docs/uk/built-in-rules.md) · [Ланцюжкова валідація](https://github.com/sunmeat/guard/blob/main/docs/uk/fluent-validation.md) · [Безпека](https://github.com/sunmeat/guard/blob/main/docs/uk/security.md)

## Додаткові пакети

| Пакет | Призначення |
| --- | --- |
| `Sunmeat.Guard.Documents` | [YAML, TOML, CBOR та XML Schema](https://github.com/sunmeat/guard/blob/main/docs/uk/documents.md) |
| `Sunmeat.Guard.AspNetCore` | [Фільтри маршрутів і Problem Details](https://github.com/sunmeat/guard/blob/main/docs/uk/aspnetcore.md) |
| `Sunmeat.Guard.Blazor` | [Валідація форм через EditContext](https://github.com/sunmeat/guard/blob/main/docs/uk/blazor.md) |
| `Sunmeat.Guard.Prism` | [Експорт звітів у шість форматів](https://github.com/sunmeat/guard/blob/main/docs/uk/prism.md) |
| `Sunmeat.Guard.Pulse` | [Структуровані лічильники й звіти в терміналі](https://github.com/sunmeat/guard/blob/main/docs/uk/pulse.md) |

## Документація та приклади

[Початок роботи й приклади](https://github.com/sunmeat/guard/blob/main/docs/uk/getting-started.md) · [Результати вимірювань](https://github.com/sunmeat/guard/blob/main/docs/uk/benchmarks.md) · [Локалізація](https://github.com/sunmeat/guard/blob/main/docs/uk/localization.md)

## Екосистема Sunmeat

Незалежні бібліотеки .NET зі спільною філософією: простий API, модульність і відкритий код.

| Бібліотека | Призначення | NuGet / Статус |
| --- | --- | --- |
| [Sunmeat.Prism](https://github.com/sunmeat/prism) | Серіалізація та перетворення форматів | [NuGet](https://www.nuget.org/packages/Sunmeat.Prism) |
| [Sunmeat.Pulse](https://github.com/sunmeat/pulse) | Структуроване логування | [NuGet](https://www.nuget.org/packages/Sunmeat.Pulse) |
| [Sunmeat.Nexus](https://github.com/sunmeat/nexus) | HTTP-запити та взаємодія з API | [NuGet](https://www.nuget.org/packages/Sunmeat.Nexus) |
| [Sunmeat.Lens](https://github.com/sunmeat/lens) | Аналіз коду та візуалізація архітектури | [NuGet](https://www.nuget.org/packages/Sunmeat.Lens) · [Roslyn](https://www.nuget.org/packages/Sunmeat.Lens.Roslyn) · [Raster](https://www.nuget.org/packages/Sunmeat.Lens.Raster) |
| [Sunmeat.Guard](https://github.com/sunmeat/guard) **(цей проєкт)** | Валідація та перевірка аргументів | [NuGet](https://www.nuget.org/packages/Sunmeat.Guard) |
| [Sunmeat.Diff](https://github.com/sunmeat/diff) | Порівняння даних і патчі | [NuGet](https://www.nuget.org/packages/Sunmeat.Diff) |
| [Sunmeat.Morph](https://github.com/sunmeat/morph) | Зіставлення та перетворення об’єктів | [NuGet](https://www.nuget.org/packages/Sunmeat.Morph) |
| [Sunmeat.Forge](https://github.com/sunmeat/forge) | Синтетичні та тестові дані | [NuGet](https://www.nuget.org/packages/Sunmeat.Forge) |
| [Sunmeat.Signal](https://github.com/sunmeat/signal) | Багатоканальні сповіщення | [NuGet](https://www.nuget.org/packages/Sunmeat.Signal) · [Extensions.DependencyInjection](https://www.nuget.org/packages/Sunmeat.Signal.Extensions.DependencyInjection) |
| [Sunmeat.Vault](https://github.com/sunmeat/vault) | Криптографія та зберігання секретів | [NuGet](https://www.nuget.org/packages/Sunmeat.Vault) |
| [Sunmeat.Portal](https://github.com/sunmeat/portal) | Файлові системи, сховища та резервні копії | [NuGet](https://www.nuget.org/packages/Sunmeat.Portal/) |
| [Sunmeat.Scribe](https://github.com/sunmeat/scribe) | Створення та обробка документів | [NuGet 1.0.0](https://www.nuget.org/packages/Sunmeat.Scribe/1.0.0) |
| [Sunmeat.Flux](https://github.com/sunmeat/flux) | Внутрішньопроцесний Mediator, CQRS та Event Bus | [NuGet 1.0.0](https://www.nuget.org/packages/Sunmeat.Flux/) |
| [Sunmeat.Synapse](https://github.com/sunmeat/synapse) | Єдиний API для хмарних і локальних ШІ-моделей, маршрутизація та контроль витрат | [NuGet 1.0.0](https://www.nuget.org/packages/Sunmeat.Synapse/) |

[Усі опубліковані пакети](https://www.nuget.org/profiles/sunmeat) · [Сайт екосистеми](https://sunmeat.dev/dotnet)

---

## ❤️ Підтримайте проєкт

Sunmeat.Guard — безкоштовне програмне забезпечення
з відкритим вихідним кодом, яке створює та підтримує
незалежний розробник.

Якщо Guard заощаджує ваш час, спрощує валідацію
або стає корисною частиною ваших проєктів,
ви можете підтримати його подальший розвиток.

Ваша підтримка допомагає фінансувати:

- Нові правила валідації та формати даних.
- Покращення продуктивності й оптимізацію.
- Локалізацію та підтримку міжнародних стандартів.
- Документацію, приклади й автоматизовані тести.
- Довгострокову підтримку та сумісність.
- Нові відкриті .NET-бібліотеки й інструменти для розробників.

Кожен внесок, незалежно від його розміру, має значення.

[![Підтримати розробку](https://img.shields.io/badge/Support_development-EA4AAA?style=for-the-badge&logo=githubsponsors&logoColor=white)](https://sunmeat.dev/support)
[![Patreon](https://img.shields.io/badge/Patreon-000000?style=for-the-badge&logo=patreon&logoColor=white)](https://www.patreon.com/sunmeat)
[![Monobank](https://img.shields.io/badge/Monobank-181717?style=for-the-badge&logoColor=white)](https://send.monobank.ua/2YRyvEGWAn)
[![Зірка на GitHub](https://img.shields.io/badge/Star_on_GitHub-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/sunmeat/guard)
[![Сайт розробника](https://img.shields.io/badge/sunmeat.dev-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://sunmeat.dev/)


Ви також можете підтримати проєкт, поставивши зірочку на GitHub, повідомивши про помилки, долучившись до розробки або розповівши про Guard іншим розробникам.


---

**Створено з допитливістю. Відкрито для спільноти.**

Copyright © 2026 Oleksandr Zahoruiko · [sunmeat.dev](https://sunmeat.dev/)
