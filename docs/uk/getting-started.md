# Початок роботи

[English](../getting-started.md) · [README](../../README.uk.md)

Встановіть основний пакет за [інструкцією для локального джерела або NuGet](publishing.md). Додайте `using Sunmeat.Guard;`. Перевіряйте аргументи методів через `Guard.NotNull`, використовуйте `Guard.IsEmail` в умовах або створюйте незмінний валідатор через `Guard.For<T>().Rule(...).Build()`.

Запустіть консольний приклад і перемкніть повідомлення українською за допомогою `--uk`. У меню можна вводити власні дані. Прапорець звіту використовує вигадані значення й за потреби створює HTML-файл.

```shell
dotnet run --project samples/Guard.Playground -- --uk
dotnet run --project samples/Guard.Playground -- --report guard-report.html
dotnet run --project samples/Guard.Web --urls http://localhost:5090
```

Вебприклад має форму Blazor за маршрутом `/`, Minimal API за `/api/registrations` і маршрут `/api/upload` з лімітом розміру тіла запиту. Приклад завантаження перевіряє розмір потоку та заголовок `X-File-Name`. Файли не зберігаються.

[Вбудовані правила](built-in-rules.md) · [Вебінтеграція](aspnetcore.md) · [Інтеграція Blazor](blazor.md)

## Приклади в роботі

![Форма Blazor показує помилки для порожніх полів](../registration-example.png)

![HTML-звіт із повідомленнями українською мовою](../validation-report.png)
