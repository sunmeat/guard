using System.ComponentModel.DataAnnotations;
using Ardalis.GuardClauses;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using FluentValidation;
using Sunmeat.Guard;
using ArdalisGuard = Ardalis.GuardClauses.Guard;
using DiagnosticsGuard = CommunityToolkit.Diagnostics.Guard;
using Guard = Sunmeat.Guard.Guard;

BenchmarkSwitcher.FromAssembly(typeof(ClauseBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class ClauseBenchmarks
{
    private readonly object present = new();

    [Benchmark(Baseline = true)]
    public object StandardDotNet()
    {
        ArgumentNullException.ThrowIfNull(present);
        return present;
    }

    [Benchmark]
    public object Sunmeat() => Guard.NotNull(present);

    [Benchmark]
    public object Ardalis() => ArdalisGuard.Against.Null(present);

    [Benchmark]
    public object CommunityToolkit()
    {
        DiagnosticsGuard.IsNotNull(present);
        return present;
    }

    [Benchmark]
    public object Manual() => present ?? throw new ArgumentNullException(nameof(present));
}

[MemoryDiagnoser]
public class FailureBenchmarks
{
    private object? missing;

    [GlobalSetup]
    public void Setup() => missing = null;

    [Benchmark(Baseline = true)]
    public Type StandardDotNet()
    {
        try { ArgumentNullException.ThrowIfNull(missing); }
        catch (ArgumentException error) { return error.GetType(); }
        throw new InvalidOperationException();
    }

    [Benchmark]
    public Type Sunmeat()
    {
        try { Guard.NotNull(missing); }
        catch (ArgumentException error) { return error.GetType(); }
        throw new InvalidOperationException();
    }
}

[MemoryDiagnoser]
public class PredicateBenchmarks
{
    [Params(-1, 42)] public int Value { get; set; }

    [Benchmark(Baseline = true)]
    public bool Manual() => Value is >= 0 and <= 100;

    [Benchmark]
    public bool Sunmeat() => Guard.IsInRange(Value, 0, 100);
}

[MemoryDiagnoser]
public class ValidationBenchmarks
{
    [Params(false, true)] public bool Valid { get; set; }

    private Person input = null!;
    private Sunmeat.Guard.GuardValidator<Person> sunmeat = null!;
    private PersonValidator fluent = null!;
    private System.ComponentModel.DataAnnotations.ValidationContext annotations = null!;

    [GlobalSetup]
    public void Setup()
    {
        input = Valid ? new Person("Ada", 32) : new Person("", 130);
        sunmeat = BuildGuard();
        fluent = new PersonValidator();
        annotations = new System.ComponentModel.DataAnnotations.ValidationContext(input);
    }

    [Benchmark(Baseline = true)]
    public int GuardReuse() => sunmeat.Validate(input).ErrorCount;

    [Benchmark]
    public int FluentValidationReuse() => fluent.Validate(input).Errors.Count;

    [Benchmark]
    public int DataAnnotationsReuse()
    {
        var errors = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        Validator.TryValidateObject(input, annotations, errors, validateAllProperties: true);
        return errors.Count;
    }

    [Benchmark]
    public int ManualErrorCount() =>
        (string.IsNullOrWhiteSpace(input.Name) ? 1 : 0) + (input.Age is < 18 or > 120 ? 1 : 0);

    [Benchmark]
    public int GuardBuildAndValidate() => BuildGuard().Validate(input).ErrorCount;

    [Benchmark]
    public int FluentValidationBuildAndValidate() => new PersonValidator().Validate(input).Errors.Count;

    internal static Sunmeat.Guard.GuardValidator<Person> BuildGuard() =>
        Guard.For<Person>().Rule(x => x.Name).NotWhiteSpace().Rule(x => x.Age).Between(18, 120).Build();

    public sealed record Person([property: Required] string? Name, [property: Range(18, 120)] int Age);

    internal sealed class PersonValidator : AbstractValidator<Person>
    {
        public PersonValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Age).InclusiveBetween(18, 120);
        }
    }
}

[MemoryDiagnoser]
public class CollectionBenchmarks
{
    private readonly Address[] addresses = Enumerable.Range(0, 24).Select(i => new Address(i < 23 ? "Kyiv" : "")).ToArray();
    private readonly Sunmeat.Guard.GuardValidator<Household> plan;
    private readonly Household household;

    public CollectionBenchmarks()
    {
        household = new Household(addresses);
        plan = Guard.For<Household>().ForEach(x => x.Addresses, rules => rules.Rule(x => x.City).NotWhiteSpace()).Build();
    }

    [Benchmark]
    public bool AllCitiesPresent() => Guard.IsAll(addresses, static item => !string.IsNullOrWhiteSpace(item.City));

    [Benchmark]
    public int IndexedDiagnostics() => plan.Validate(household).ErrorCount;

    [Benchmark]
    public int EightConcurrentValidations() => Parallel.For(0, 8, _ => plan.Validate(household)).IsCompleted ? 8 : 0;

    private sealed record Address(string? City);
    private sealed record Household(Address[] Addresses);
}

[MemoryDiagnoser]
public class ColdStartBenchmarks
{
    private readonly ValidationBenchmarks.Person input = new("Ada", 32);

    [Benchmark(Baseline = true)]
    public int GuardFirstValidation() => ValidationBenchmarks.BuildGuard().Validate(input).ErrorCount;

    [Benchmark]
    public int FluentValidationFirstValidation() => new ValidationBenchmarks.PersonValidator().Validate(input).Errors.Count;
}
