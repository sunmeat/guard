using System.Globalization;

namespace Sunmeat.Guard.Tests;

public sealed class ValidatorTests
{
    [Fact]
    public void RuleSelectorsSupportNonNullableStringsAndConcreteCollections()
    {
        var guard = Guard.For<Project>().Rule(x => x.Name).NotWhiteSpace()
            .Collection(x => x.Tasks).Unique().Build();
        Assert.True(guard.Validate(new Project("Example", [1, 2])).IsValid);
        Assert.False(guard.Validate(new Project(" ", [1, 1])).IsValid);
    }

    private sealed record Project(string Name, int[] Tasks);

    [Fact]
    public void NestedMembersAndCollectionsUseIndexedPaths()
    {
        var address = Guard.For<Address?>().Rule(x => x!.City).NotWhiteSpace().Build();
        var validator = Guard.For<Customer>()
            .Include(x => x.Address, address)
            .ForEach(x => x.Contacts, rule => rule.Rule(x => x.Email).Email())
            .Build();

        var result = validator.Validate(new Customer(new Address(""), [new Contact("valid@example.org"), new Contact("private-data")]));
        Assert.Equal(["Address.City", "Contacts[1].Email"], result.Errors.Select(error => error.Property));
        Assert.Contains("Contacts[1].Email", result.ToDictionary().Keys);
        Assert.DoesNotContain("private-data", result.ToJson(), StringComparison.Ordinal);
        Assert.False(validator.Validate(new Customer(null, [])).IsValid);
    }

    [Fact]
    public void MissingIntermediateMembersAreSafe()
    {
        var validator = Guard.For<Customer>().Rule(x => x.Address!.City).NotWhiteSpace().Build();
        var result = validator.Validate(new Customer(null, []));
        Assert.False(result.IsValid);
        Assert.Equal("Address.City", Assert.Single(result.Errors).Property);
    }

    [Fact]
    public void ConditionsApplyToTheirRuleOrExplicitGroup()
    {
        var validator = Guard.For<Account>()
            .Rule(x => x.Email).Email().When(x => x.ExpectsEmail)
            .Group(group => group.Rule(x => x.Name).NotWhiteSpace().MinLength(3)).Unless(x => x.ReadOnly)
            .Build();
        Assert.True(validator.Validate(new Account("", "", false, true)).IsValid);
        Assert.Equal(3, validator.Validate(new Account("", "", true, false)).ErrorCount);
        Assert.Equal(2, validator.Validate(new Account("bad", "", false, false)).ErrorCount);
    }

    [Fact]
    public void RulesCanBeExtendedAndWarningsDoNotBlock()
    {
        var result = Guard.Check(new Contact("example"))
            .Rule(x => x.Email).Use(new CompanyRule()).WithSeverity(ValidationSeverity.Warning)
            .Validate(new GuardOptions { Culture = CultureInfo.GetCultureInfo("uk-UA") });
        Assert.True(result.IsValid);
        Assert.Equal(1, result.WarningCount);
        Assert.Empty(result.ToDictionary());
        Assert.Equal("COMPANY_EMAIL", Assert.Single(result.Errors).Code);
        Assert.Contains("корпоративну", result.ToText(), StringComparison.Ordinal);
        result.ThrowIfInvalid();

        var rejected = Guard.Check(new Contact("bad")).Rule(x => x.Email).Email().Validate();
        var exception = Assert.Throws<GuardValidationException>(rejected.ThrowIfInvalid);
        Assert.Same(rejected, exception.Result);
        Assert.Equal(2, result.Merge(rejected).Errors.Length);
    }

    [Fact]
    public async Task ImmutableValidatorsCanBeReusedAcrossConcurrentRequests()
    {
        var builder = Guard.For<Contact>().Rule(x => x.Email).Email();
        var validator = builder.Build();
        builder.WithCode("AFTER_BUILD");
        var tasks = Enumerable.Range(0, 64).Select(i => Task.Run(() => validator.Validate(new Contact(i % 2 == 0 ? "ok@example.org" : "no"))));
        var results = await Task.WhenAll(tasks);
        Assert.Equal(32, results.Count(x => x.IsValid));
        Assert.All(results.Where(x => !x.IsValid), result => Assert.Equal("EMAIL", Assert.Single(result.Errors).Code));
    }

    [Fact]
    public void LocalizationUsesStableCodesAndAnEnglishFallback()
    {
        var validator = Guard.For<Contact>().Rule(x => x.Email).Email().Build();
        var bad = new Contact("bad");
        var en = validator.Validate(bad, new GuardOptions { Culture = CultureInfo.GetCultureInfo("en-US") });
        var uk = validator.Validate(bad, new GuardOptions { Culture = CultureInfo.GetCultureInfo("uk-UA") });
        var fr = validator.Validate(bad, new GuardOptions { Culture = CultureInfo.GetCultureInfo("fr-FR") });
        var custom = validator.Validate(bad, new GuardOptions { MessageProvider = new AppMessages() });
        Assert.Equal(Assert.Single(en.Errors).Code, Assert.Single(uk.Errors).Code);
        Assert.NotEqual(en.Errors[0].Message, uk.Errors[0].Message);
        Assert.Equal(en.Errors[0].Message, fr.Errors[0].Message);
        Assert.Equal("Custom translation", Assert.Single(custom.Errors).Message);
    }

    [Fact]
    public void ReportsEscapeDiagnosticMarkupAndTerminalControls()
    {
        const string markup = "<script>alert(1)</script>\u001b[31m";
        var result = Guard.Check(new Contact("bad")).Rule(x => x.Email).Email().WithMessage(markup).Validate();
        Assert.DoesNotContain("<script>", result.ToHtml(), StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;", result.ToHtml(), StringComparison.Ordinal);
        Assert.DoesNotContain("<script>", result.ToMarkdown(), StringComparison.Ordinal);
        Assert.DoesNotContain("\u001b", result.ToText(), StringComparison.Ordinal);
        Assert.Contains("EMAIL", result.ToJson(), StringComparison.Ordinal);
    }

    [Fact]
    public void ResultAndCollectionLimitsCannotReportFalseSuccess()
    {
        var validator = Guard.For<Customer>().ForEach(x => x.Contacts, rule => rule.Rule(x => x.Email).Email()).Build();
        var valid = new Customer(null, [new Contact("ok@example.org"), new Contact("ok@example.org")]);
        var limited = validator.Validate(valid, new GuardOptions { MaxCollectionSize = 1 });
        Assert.False(limited.IsValid);
        Assert.Single(limited.Errors);
        var invalid = new Customer(null, [new Contact("bad"), new Contact("bad"), new Contact("bad")]);
        Assert.Single(validator.Validate(invalid, new GuardOptions { StopOnFirstFailure = true }).Errors);
        Assert.False(validator.Validate(invalid, new GuardOptions { MaxErrors = 1 }).IsValid);
    }

    [Fact]
    public async Task AsyncPlansPropagateCancellationAndEnforceTheirDeadline()
    {
        var validator = Guard.For<Contact>().Rule(x => x.Email).MustAsync(async (_, token) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return true;
        }).Build();
        Assert.True(validator.RequiresAsync);
        Assert.Throws<InvalidOperationException>(() => validator.Validate(new Contact("hello")));
        using var cancelled = new CancellationTokenSource();
        var pending = validator.ValidateAsync(new Contact("hello"), cancellationToken: cancelled.Token).AsTask();
        await cancelled.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        await Assert.ThrowsAsync<TimeoutException>(() => validator.ValidateAsync(new Contact("hello"),
            new GuardOptions { AsyncTimeout = TimeSpan.FromMilliseconds(40) }).AsTask());
    }

    [Fact]
    public async Task AsyncNestedCustomRulePreservesThePropertyPath()
    {
        var child = Guard.For<Contact>().Rule(x => x.Email).UseAsync(new AsyncCompanyRule()).Build();
        var validator = Guard.For<ContactWrapper>().Include(x => x.Contact, child).Build();
        var result = await validator.ValidateAsync(new ContactWrapper(new Contact("bad")));
        Assert.Equal("Contact.Email", Assert.Single(result.Errors).Property);
        Assert.Equal("COMPANY_EMAIL", result.Errors[0].Code);
    }

    private sealed record Contact(string? Email);
    private sealed record ContactWrapper(Contact Contact);
    private sealed record Address(string? City);
    private sealed record Customer(Address? Address, IReadOnlyList<Contact> Contacts);
    private sealed record Account(string? Email, string? Name, bool ExpectsEmail, bool ReadOnly);

    private sealed class CompanyRule : IGuardRule<string?>
    {
        public ValidationError? Validate(string? value, ValidationContext context) =>
            value?.EndsWith("@example.org", StringComparison.OrdinalIgnoreCase) == true ? null :
                new(context.PropertyPath, "COMPANY_EMAIL", "Введіть корпоративну адресу.", "Company", ValidationSeverity.Error);
    }

    private sealed class AsyncCompanyRule : IAsyncGuardRule<string?>
    {
        public async ValueTask<ValidationError?> ValidateAsync(string? value, ValidationContext context)
        {
            await Task.Yield();
            context.CancellationToken.ThrowIfCancellationRequested();
            return new CompanyRule().Validate(value, context);
        }
    }

    private sealed class AppMessages : IGuardMessageProvider
    {
        public string? GetMessage(string code, CultureInfo culture) => code == "EMAIL" ? "Custom translation" : null;
    }
}
