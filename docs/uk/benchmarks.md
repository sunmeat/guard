# Вимірювання продуктивності

[English](../benchmarks.md)

BenchmarkDotNet вимірює успішні й неуспішні перевірки аргументів, логічні перевірки, валідацію моделей, створення й повторне використання валідаторів, діагностику колекцій і паралельні запуски на .NET 10.0. Для порівняння використовуйте Release й однакове завдання вимірювання.

```shell
dotnet run -c Release --project benchmarks/Sunmeat.Guard.Benchmarks -- --filter '*Clause*' '*Failure*' '*Predicate*' '*ValidationBenchmarks*' '*Collection*' --job short --warmupCount 1 --iterationCount 3 --iterationTime 65 --launchCount 1
```

Workflow зберігає сирі результати. Операції над колекціями виміряно окремо, бо логічні та структуровані результати потребують різного обсягу роботи. Ручні перевірки моделі повертають тільки кількість помилок.

[Workflow вимірювань](https://github.com/sunmeat/guard/actions/workflows/benchmarks.yml)

## Вимірювання на GitHub Actions

GitHub Actions виконав BenchmarkDotNet ShortRun на Ubuntu 26.04.1, AMD EPYC 7763 (чотири логічні процесори) і .NET 10.0.15 x64. Для прогрітого запуску використано один старт, три ітерації прогрівання й три вимірювання. Холодний запуск Dry виміряв одну ітерацію для кожної реалізації.

| Операція Guard | Середнє | Керована пам’ять |
| --- | ---: | ---: |
| Успішна перевірка null | 1,295 нс | 0 Б |
| Невдала перевірка null із перехопленням винятку | 1,895 мкс | 224 Б |
| Готовий валідатор, коректна модель із двома полями | 461,098 нс | 1 560 Б |
| Готовий валідатор, некоректна модель із двома полями | 621,833 нс | 1 760 Б |
| Побудова й перевірка коректної моделі з двома полями | 296,621 мкс | 19 784 Б |
| Діагностика з індексами для 24 елементів | 4,119 мкс | 8 552 Б |
| Перша перевірка в новому процесі | 26,11 мс | 19,77 КіБ |

Найкоротші логічні перевірки близькі до похибки таймера. Прогріті вимірювання підтверджують користь повторного використання готового плану для одного типу моделі.

[Звіти GitHub Actions](https://github.com/sunmeat/guard/actions/runs/46290234298/artifacts/15322350491)

## Середовище локального вимірювання

Debian GNU/Linux 13, Linux 6.18.57, Intel Xeon Platinum 8573C (2,30 ГГц, три доступні ядра), 8 ГіБ пам’яті в контейнері. BenchmarkDotNet 0.15.8, SDK .NET 11.0.100, середовище виконання .NET 10.0.15 x64 RyuJIT.

Для прогрітого запуску використано один старт, одну ітерацію прогрівання й три ітерації по 65 мс. Деякі виміри мають більшу похибку, ніж середнє, оскільки запуск короткий і виконувався у спільному середовищі. Ці дані ілюструють сценарії. Для висновків щодо швидкості потрібні довші повторні вимірювання на виділеному обладнанні.

Холодний запуск використовує окремий процес для кожної реалізації та лише одну виміряну ітерацію. Час охоплює JIT першої перевірки та побудову валідатора.

```shell
dotnet run -c Release --project benchmarks/Sunmeat.Guard.Benchmarks -- --filter '*ColdStart*' --job dry
```

## Успішні перевірки аргументів

| Метод | Середнє | Виділено |
| ----------------- | -----------: | ----------: |
| StandardDotNet | 1.0027 ns | - |
| Sunmeat | 6.4124 ns | - |
| Ardalis | 15.0390 ns | - |
| CommunityToolkit | 1.8816 ns | - |
| Manual | 0.1800 ns | - |

[Сирі дані CSV](../benchmarks-results/ClauseBenchmarks.csv)

## Винятки для аргументів null

| Метод | Середнє | Виділено |
| --------------- | ----------: | ----------: |
| StandardDotNet | 10.042 μs | 328 B |
| Sunmeat | 3.261 μs | 224 B |

[Сирі дані CSV](../benchmarks-results/FailureBenchmarks.csv)

## Логічна перевірка діапазону

| Метод | Значення | Середнє | Виділено |
| -------- | ------ | ----------: | ----------: |
| Manual | -1 | 0.4580 ns | - |
| Sunmeat | -1 | 0.3254 ns | - |
| Manual | 42 | 1.1816 ns | - |
| Sunmeat | 42 | 1.7727 ns | - |

[Сирі дані CSV](../benchmarks-results/PredicateBenchmarks.csv)

## Повторне використання й створення валідатора

| Метод | Валідний | Середнє | Виділено |
| --------------------------------- | ------ | ----------------: | ----------: |
| GuardReuse | False | 4,063.03 ns | 1760 B |
| FluentValidationReuse | False | 32,209.50 ns | 5272 B |
| DataAnnotationsReuse | False | 11,797.31 ns | 1616 B |
| ManualErrorCount | False | 28.44 ns | - |
| GuardBuildAndValidate | False | 4,641,302.64 ns | 19968 B |
| FluentValidationBuildAndValidate | False | 267,972.53 ns | 9376 B |
| GuardReuse | True | 15,104.00 ns | 1560 B |
| FluentValidationReuse | True | 3,112.33 ns | 632 B |
| DataAnnotationsReuse | True | 39,109.78 ns | 1272 B |
| ManualErrorCount | True | 13.85 ns | - |
| GuardBuildAndValidate | True | 4,953,478.00 ns | 20131 B |
| FluentValidationBuildAndValidate | True | 38,923.77 ns | 4656 B |

[Сирі дані CSV](../benchmarks-results/ValidationBenchmarks.csv)

## Колекції й паралельні перевірки

| Метод | Середнє | Виділено |
| --------------------------- | --------------: | ----------: |
| AllCitiesPresent | 55.78 ns | - |
| IndexedDiagnostics | 80,862.07 ns | 8552 B |
| EightConcurrentValidations | 350,756.85 ns | 74809 B |

[Сирі дані CSV](../benchmarks-results/CollectionBenchmarks.csv)

## Перша перевірка в новому процесі

| Метод | Середнє | Виділено |
| -------------------------------- | ---------: | ----------: |
| GuardFirstValidation | 210.2 ms | 19.77 KB |
| FluentValidationFirstValidation | 481.2 ms | 4.63 KB |

[Сирі дані CSV](../benchmarks-results/ColdStartBenchmarks.csv)
