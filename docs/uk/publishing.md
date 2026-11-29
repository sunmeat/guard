# Збирання й публікація пакетів NuGet

[English](../publishing.md) · [README](../../README.uk.md)

З кореня репозиторію запустіть перевірки випуску.

```shell
dotnet restore
dotnet format --verify-no-changes --no-restore
dotnet build -c Release
dotnet test -c Release
dotnet pack -c Release -o artifacts
bash scripts/check-readme.sh
bash scripts/check-package.sh artifacts
```

У Windows використовуйте `./scripts/check-readme.ps1` та `./scripts/check-package.ps1 artifacts`. Перевірка пакунків охоплює архіви, символи, Source Link і встановлення в тимчасовий застосунок на кожній версії .NET. Для збирання тільки ядра виконайте таку команду.

```shell
dotnet pack src/Sunmeat.Guard/Sunmeat.Guard.csproj -c Release -o artifacts
```

Готовий файл має назву `artifacts/Sunmeat.Guard.1.0.0.nupkg`. В іншому проєкті встановіть пакет із цього каталогу командою `dotnet add package Sunmeat.Guard --version 1.0.0 --source /absolute/path/to/guard/artifacts`.

Для першого випуску дозвольте в політиці довіреної публікації створення пакунка `Sunmeat.Guard` і пакунків його інтеграцій.

Після погодження публікації запустіть **Publish NuGet** з гілки `main`. Налаштуйте довірену публікацію на NuGet.org для `sunmeat/guard`, файлу `publish.yml` і середовища `nuget`. Укажіть облікове ім’я NuGet.org у змінній `NUGET_USER` репозиторію або середовища. Для ручного запуску введіть `Sunmeat.Guard`. Workflow публікує ядро перед інтеграціями й завантажує символи. Після індексації перевірте відображення README. Для першого випуску збережіть версію `1.0.0`.

[Workflow публікації](https://github.com/sunmeat/guard/actions/workflows/publish.yml) · [Довірена публікація NuGet](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)
