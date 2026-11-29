using System.Collections.Immutable;
using System.Globalization;

namespace Sunmeat.Guard;

/// <summary>Immutable, reusable validation plan.</summary>
public sealed class GuardValidator<T>
{
    private readonly ImmutableArray<Step<T>> rules;

    internal GuardValidator(ImmutableArray<Step<T>> rules)
    {
        this.rules = rules;
        RequiresAsync = rules.Any(step => step.Async is not null);
    }

    /// <summary>True when the plan contains asynchronous rules.</summary>
    public bool RequiresAsync { get; }

    /// <summary>Runs a synchronous plan against a model.</summary>
    public ValidationResult Validate(T model, GuardOptions? options = null)
    {
        if (RequiresAsync)
            throw new InvalidOperationException("This validator contains asynchronous rules. Use ValidateAsync.");
        options ??= new GuardOptions();
        options.Check();
        var run = new ValidationRun(options, CancellationToken.None);
        Run(run, model, "", 0);
        return run.Result();
    }

    /// <summary>Runs the plan in rule order with optional cancellation and a deadline.</summary>
    public async ValueTask<ValidationResult> ValidateAsync(T model, GuardOptions? options = null, CancellationToken cancellationToken = default)
    {
        options ??= new GuardOptions();
        options.Check();
        cancellationToken.ThrowIfCancellationRequested();
        using var deadline = options.AsyncTimeout is null ? null : CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (options.AsyncTimeout is { } timeout)
            deadline!.CancelAfter(timeout);
        var token = deadline?.Token ?? cancellationToken;
        var run = new ValidationRun(options, token);
        try
        {
            var validation = RunAsync(run, model, "", 0);
            if (validation.IsCompletedSuccessfully)
                await validation.ConfigureAwait(false);
            else
                await validation.AsTask().WaitAsync(token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return run.Result();
        }
        catch (OperationCanceledException) when (deadline?.IsCancellationRequested == true && !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("The Guard validation deadline was exceeded.");
        }
    }

    internal void Run(ValidationRun run, T model, string path, int depth)
    {
        if (!run.Enter(model, this, path, depth))
            return;
        try
        {
            foreach (var rule in rules)
            {
                if (run.Stop)
                    break;
                run.Token.ThrowIfCancellationRequested();
                if (rule.Condition?.Invoke(model) != false)
                    rule.Sync!(run, model, rule, path, depth);
            }
        }
        finally { run.Exit(model, this); }
    }

    internal async ValueTask RunAsync(ValidationRun run, T model, string path, int depth)
    {
        if (!run.Enter(model, this, path, depth))
            return;
        try
        {
            foreach (var rule in rules)
            {
                if (run.Stop)
                    break;
                run.Token.ThrowIfCancellationRequested();
                if (rule.Condition?.Invoke(model) == false)
                    continue;
                if (rule.Async is { } asynchronous)
                    await asynchronous(run, model, rule, path, depth).ConfigureAwait(false);
                else
                    rule.Sync!(run, model, rule, path, depth);
            }
        }
        finally { run.Exit(model, this); }
    }
}
