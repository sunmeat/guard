# Benchmarks

[Українська](uk/benchmarks.md)

BenchmarkDotNet measures successful and failing clauses, boolean checks, model validation, building and reusing validators, collection diagnostics, and concurrent batches on .NET 10.0. Use Release and the same job when comparing runs.

```shell
dotnet run -c Release --project benchmarks/Sunmeat.Guard.Benchmarks -- --filter '*Clause*' '*Failure*' '*Predicate*' '*ValidationBenchmarks*' '*Collection*' --job short --warmupCount 1 --iterationCount 3 --iterationTime 65 --launchCount 1
```

The workflow publishes raw results. Collection benchmarks report separate operations because boolean and structured outcomes carry different work. Manual model checks return only an error count.

[Benchmark workflow](https://github.com/sunmeat/guard/actions/workflows/benchmarks.yml)

## Hosted benchmark run

GitHub Actions ran BenchmarkDotNet ShortRun on Ubuntu 26.04.1, AMD EPYC 7763 (four logical CPUs), and .NET 10.0.15 x64. The warm job used one process launch, three warmup iterations, and three measurements. The fresh-process Dry job measured one iteration per implementation.

| Guard operation | Mean | Managed allocations |
| --- | ---: | ---: |
| Successful null clause | 1.295 ns | 0 B |
| Failing null clause with caught exception | 1.895 μs | 224 B |
| Reuse, valid two-field model | 461.098 ns | 1,560 B |
| Reuse, invalid two-field model | 621.833 ns | 1,760 B |
| Build and validate, valid two-field model | 296.621 μs | 19,784 B |
| Indexed diagnostics for 24 entries | 4.119 μs | 8,552 B |
| First validation in a fresh process | 26.11 ms | 19.77 KiB |

The shortest boolean checks are close to timer overhead. The warm results support building a plan once when validating the same model repeatedly.

[GitHub Actions reports](https://github.com/sunmeat/guard/actions/runs/46290234298/artifacts/15322350491)

## Local Measurement environment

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
