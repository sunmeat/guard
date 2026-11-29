# ASP.NET Core

[English](../aspnetcore.md) · [README](../../README.uk.md)

Додайте `Sunmeat.Guard.AspNetCore`. Зареєструйте налаштування через `AddGuard()`, а готовий валідатор через `AddGuardValidator(plan)`. Додайте `ValidateWithGuard<T>()` до маршруту Minimal API з одним аргументом типу T. Фільтр очікує перевірку з `RequestAborted` і повертає стандартну відповідь HTTP 400 до виклику обробника, якщо модель невалідна. У MVC та Razor Pages можна виконати перевірку явно й повернути `result.ToMvcValidationProblem()`. Інтеграція зберігає чинне прив’язування моделей та інші правила застосунку.
