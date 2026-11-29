# Benchmarks

[Українська](uk/benchmarks.md)

BenchmarkDotNet measures successful and failing clauses, boolean checks, model validation, building and reusing validators, collection diagnostics, and concurrent batches on .NET 10.0. Use Release and the same job when comparing runs.

```shell
dotnet run -c Release --project benchmarks/Sunmeat.Guard.Benchmarks -- --filter '*Clause*' '*Failure*' '*Predicate*' '*ValidationBenchmarks*' '*Collection*' --job short --warmupCount 1 --iterationCount 3 --iterationTime 65 --launchCount 1
```

The workflow publishes raw results. Collection benchmarks report separate operations because boolean and structured outcomes carry different work. Manual model checks return only an error count.

[Benchmark workflow](https://github.com/sunmeat/guard/actions/workflows/benchmarks.yml)

## Measurement environment

Debian GNU/Linux 13, Linux 6.18.57, Intel Xeon Platinum 8573C (2.30 GHz, three available cores), and an 8 GiB container memory limit. BenchmarkDotNet 0.15.8, SDK 11.0.100, and .NET 10.0.15 x64 RyuJIT.

The warm run used one launch, one warmup, and three measurement iterations at 65 ms. Several error margins exceed the means because this was a short run in a shared environment. Use longer runs on dedicated hardware for performance comparisons.

The cold job uses a separate process per implementation and one measured iteration. It includes JIT work for the first check and construction of the validator.

```shell
dotnet run -c Release --project benchmarks/Sunmeat.Guard.Benchmarks -- --filter '*ColdStart*' --job dry
```

## Successful argument checks

| Method | Mean | Allocated |
| ----------------- | -----------: | ----------: |
| StandardDotNet | 1.0027 ns | - |
| Sunmeat | 6.4124 ns | - |
| Ardalis | 15.0390 ns | - |
| CommunityToolkit | 1.8816 ns | - |
| Manual | 0.1800 ns | - |

[Raw CSV](benchmarks-results/ClauseBenchmarks.csv)

## Exceptions for null arguments

| Method | Mean | Allocated |
| --------------- | ----------: | ----------: |
| StandardDotNet | 10.042 μs | 328 B |
| Sunmeat | 3.261 μs | 224 B |

[Raw CSV](benchmarks-results/FailureBenchmarks.csv)

## Boolean range checks

| Method | Value | Mean | Allocated |
| -------- | ------ | ----------: | ----------: |
| Manual | -1 | 0.4580 ns | - |
| Sunmeat | -1 | 0.3254 ns | - |
| Manual | 42 | 1.1816 ns | - |
| Sunmeat | 42 | 1.7727 ns | - |

[Raw CSV](benchmarks-results/PredicateBenchmarks.csv)

## Reusable and rebuilt validators

| Method | Valid | Mean | Allocated |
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

[Raw CSV](benchmarks-results/ValidationBenchmarks.csv)

## Collection and concurrency scenarios

| Method | Mean | Allocated |
| --------------------------- | --------------: | ----------: |
| AllCitiesPresent | 55.78 ns | - |
| IndexedDiagnostics | 80,862.07 ns | 8552 B |
| EightConcurrentValidations | 350,756.85 ns | 74809 B |

[Raw CSV](benchmarks-results/CollectionBenchmarks.csv)

## First validation in a fresh process

| Method | Mean | Allocated |
| -------------------------------- | ---------: | ----------: |
| GuardFirstValidation | 210.2 ms | 19.77 KB |
| FluentValidationFirstValidation | 481.2 ms | 4.63 KB |

[Raw CSV](benchmarks-results/ColdStartBenchmarks.csv)
