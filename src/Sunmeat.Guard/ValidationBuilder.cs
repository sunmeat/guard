using System.Collections.Immutable;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace Sunmeat.Guard;

internal sealed record Step<T>(
    Action<ValidationRun, T, Step<T>, string, int>? Sync,
    Func<ValidationRun, T, Step<T>, string, int, ValueTask>? Async)
{
    public Func<T, bool>? Condition { get; init; }
    public string? Name { get; init; }
    public string? Message { get; init; }
    public string? Code { get; init; }
    public ValidationSeverity? Severity { get; init; }
}

internal sealed class Definition<T>
{
    public List<Step<T>> Steps { get; } = [];
    public T? Model { get; init; }
    public bool Bound { get; init; }
}

internal sealed class ValidationRun(GuardOptions options, CancellationToken token)
{
    private readonly ImmutableArray<ValidationError>.Builder diagnostics = ImmutableArray.CreateBuilder<ValidationError>();
    private readonly Dictionary<object, HashSet<object>> active = new(ReferenceEqualityComparer.Instance);
    private bool hasError;
    private bool truncated;

    public CultureInfo Culture { get; } = CultureInfo.ReadOnly((CultureInfo)(options.Culture ?? CultureInfo.CurrentUICulture).Clone());
    public GuardOptions Options => options;
    public CancellationToken Token => token;
    public bool Stop => truncated || hasError && options.StopOnFirstFailure;

    public ValidationContext Context(string path) => new(options with { Culture = Culture }, path, token);

    public void Add<T>(Step<T> step, string path, string code, string rule, ValidationError? error = null)
    {
        code = step.Code ?? error?.Code ?? code;
        var finalPath = path.Length == 0 ? "$" : path;
        Add(new ValidationError(finalPath, code, step.Message ?? error?.Message ?? Translated(code, rule),
            error?.Rule ?? rule, step.Severity ?? error?.Severity ?? ValidationSeverity.Error)
        {
            Parameters = error?.Parameters ?? ImmutableDictionary<string, string>.Empty
        });
    }

    private string Translated(string code, string fallback) =>
        options.MessageProvider?.GetMessage(code, Culture) ??
        (GuardMessages.Contains(code) ? GuardMessages.Get(code, Culture) : GuardMessages.Get(fallback, Culture));

    public void Limit(string path, string code) => Add(new ValidationError(path.Length == 0 ? "$" : path, code, GuardMessages.Get(code, Culture), code));

    private void Add(ValidationError error)
    {
        if (diagnostics.Count >= options.MaxErrors)
        {
            diagnostics[^1] = new ValidationError("$", "ERROR_LIMIT", GuardMessages.Get("ERROR_LIMIT", Culture), "ERROR_LIMIT");
            truncated = true;
            hasError = true;
            return;
        }

        diagnostics.Add(error);
        hasError |= error.Severity == ValidationSeverity.Error;
    }

    public bool Enter<T>(T model, object validator, string path, int depth)
    {
        token.ThrowIfCancellationRequested();
        if (Stop)
            return false;
        if (depth > options.MaxDepth)
        {
            Limit(path, "DEPTH_LIMIT");
            return false;
        }
        if (model is null)
        {
            Limit(path, "NOT_NULL");
            return false;
        }

        if (typeof(T).IsValueType)
            return true;
        if (!active.TryGetValue(model, out var validators))
        {
            validators = new HashSet<object>(ReferenceEqualityComparer.Instance);
            active.Add(model, validators);
        }
        if (validators.Add(validator))
            return true;
        Limit(path, "CYCLE");
        return false;
    }

    public void Exit<T>(T model, object validator)
    {
        if (model is not null && !typeof(T).IsValueType && active.TryGetValue(model, out var validators))
        {
            validators.Remove(validator);
            if (validators.Count == 0)
                active.Remove(model);
        }
    }

    public ValidationResult Result() => new(diagnostics.ToImmutable(), Culture);

    public static string Join(string prefix, string path) => prefix.Length == 0 ? path :
        path.Length == 0 ? prefix : prefix + "." + path;
}

internal readonly record struct Selection<T>(bool Available, T Value);

internal sealed class MemberSelector<T, TMember>
{
    public MemberSelector(Expression<Func<T, TMember>> expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        var chain = new Stack<MemberInfo>();
        Expression? node = expression.Body;
        if (node is UnaryExpression { NodeType: ExpressionType.Convert } conversion &&
            typeof(TMember).IsAssignableFrom(conversion.Operand.Type))
            node = conversion.Operand;
        while (node is MemberExpression { Expression: not null } member)
        {
            chain.Push(member.Member);
            node = member.Expression;
        }
        if (node != expression.Parameters[0] || chain.Count is 0 or > 64)
            throw new ArgumentException("A validation selector must be a property or field path.", nameof(expression));

        Path = string.Join('.', chain.Select(member => member.Name));
        Getter = Expression.Lambda<Func<T, Selection<TMember>>>(Build(expression.Parameters[0], chain), expression.Parameters)
            .Compile(preferInterpretation: !System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported);
    }

    public string Path { get; }
    public Func<T, Selection<TMember>> Getter { get; }

    private static Expression Build(Expression receiver, Stack<MemberInfo> chain)
    {
        if (chain.Count == 0)
        {
            var constructor = typeof(Selection<TMember>).GetConstructor([typeof(bool), typeof(TMember)])!;
            return Expression.New(constructor, Expression.Constant(true), Expression.Convert(receiver, typeof(TMember)));
        }

        var member = Expression.MakeMemberAccess(receiver, chain.Pop());
        var value = Expression.Variable(member.Type);
        var body = Expression.Block([value], Expression.Assign(value, member), Build(value, chain));
        if (!receiver.Type.IsValueType)
        {
            return Expression.Condition(Expression.ReferenceEqual(receiver, Expression.Constant(null, receiver.Type)),
                Expression.Default(typeof(Selection<TMember>)), body);
        }
        if (Nullable.GetUnderlyingType(receiver.Type) is not null && member.Member.Name == "Value")
        {
            return Expression.Condition(Expression.Property(receiver, "HasValue"), body,
                Expression.Default(typeof(Selection<TMember>)));
        }
        return body;
    }
}

/// <summary>Mutable configuration for a typed validation plan. Build before sharing across threads.</summary>
public class ValidationBuilder<T>
{
    internal Definition<T> Definition { get; }

    internal ValidationBuilder() : this(new Definition<T>()) { }
    internal ValidationBuilder(T model) : this(new Definition<T> { Bound = true, Model = model }) { }
    internal ValidationBuilder(Definition<T> definition) => Definition = definition;

    /// <summary>Begins checks on a property or field path.</summary>
    public PropertyRules<T, TValue> Rule<TValue>(Expression<Func<T, TValue>> selector) =>
        new(Definition, new MemberSelector<T, TValue>(selector));

    /// <summary>Begins string checks on a property or field path regardless of its nullability annotation.</summary>
    public PropertyRules<T, string?> Rule(Expression<Func<T, string?>> selector) => Rule<string?>(selector);

    /// <summary>Begins collection-wide checks on a sequence property.</summary>
    public PropertyRules<T, IEnumerable<TItem>?> Collection<TItem>(Expression<Func<T, IEnumerable<TItem>?>> selector) =>
        Rule(selector);

    /// <summary>Validates a nested model with a reusable validator.</summary>
    public ValidationBuilder<T> Include<TValue>(Expression<Func<T, TValue>> selector, GuardValidator<TValue> validator)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var member = new MemberSelector<T, TValue>(selector);
        return AddChild(member, validator.RequiresAsync, (run, child, path, depth) => validator.Run(run, child, path, depth),
            (run, child, path, depth) => validator.RunAsync(run, child, path, depth));
    }

    /// <summary>Validates each member of a bounded sequence and annotates diagnostics with its index.</summary>
    public ValidationBuilder<T> ForEach<TItem>(Expression<Func<T, IEnumerable<TItem>?>> selector, Action<ValidationBuilder<TItem>> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        var child = Guard.For<TItem>();
        rules(child);
        var validator = child.Build();
        var member = new MemberSelector<T, IEnumerable<TItem>?>(selector);
        return AddChild(member, validator.RequiresAsync,
            (run, items, path, depth) =>
            {
                if (items is null)
                {
                    run.Limit(path, "NOT_NULL");
                    return;
                }
                var index = 0;
                foreach (var item in items)
                {
                    run.Token.ThrowIfCancellationRequested();
                    if (run.Stop)
                        break;
                    if (index == run.Options.MaxCollectionSize)
                    {
                        run.Limit(path, "COLLECTION_LIMIT");
                        break;
                    }
                    validator.Run(run, item, $"{path}[{index++}]", depth);
                }
            },
            async (run, items, path, depth) =>
            {
                if (items is null)
                {
                    run.Limit(path, "NOT_NULL");
                    return;
                }
                var index = 0;
                foreach (var item in items)
                {
                    run.Token.ThrowIfCancellationRequested();
                    if (run.Stop)
                        break;
                    if (index == run.Options.MaxCollectionSize)
                    {
                        run.Limit(path, "COLLECTION_LIMIT");
                        break;
                    }
                    await validator.RunAsync(run, item, $"{path}[{index++}]", depth).ConfigureAwait(false);
                }
            });
    }

    /// <summary>Composes a group of rules. A following When or Unless condition applies to the entire group.</summary>
    public ValidationBuilder<T> Group(Action<ValidationBuilder<T>> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        var child = Guard.For<T>();
        rules(child);
        var validator = child.Build();
        Definition.Steps.Add(validator.RequiresAsync
            ? new Step<T>(null, (run, model, _, path, depth) => validator.RunAsync(run, model, path, depth + 1))
            : new Step<T>((run, model, _, path, depth) => validator.Run(run, model, path, depth + 1), null));
        return this;
    }

    /// <summary>Runs the last rule or group only when the model satisfies the condition.</summary>
    public ValidationBuilder<T> When(Func<T, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return Change(step => step with { Condition = step.Condition is { } previous ? model => previous(model) && condition(model) : condition });
    }

    /// <summary>Skips the last rule or group when the condition is satisfied.</summary>
    public ValidationBuilder<T> Unless(Func<T, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return When(model => !condition(model));
    }

    /// <summary>Sets a safe custom diagnostic code for the last rule.</summary>
    public ValidationBuilder<T> WithCode(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return Change(step => step with { Code = code });
    }

    /// <summary>Sets a caller-provided safe message for the last rule.</summary>
    public ValidationBuilder<T> WithMessage(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        return Change(step => step with { Message = message });
    }

    /// <summary>Sets a display path for the last rule.</summary>
    public ValidationBuilder<T> WithName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Change(step => step with { Name = name });
    }

    /// <summary>Changes the last rule's severity.</summary>
    public ValidationBuilder<T> WithSeverity(ValidationSeverity severity)
    {
        if (!Enum.IsDefined(severity))
            throw new ArgumentOutOfRangeException(nameof(severity));
        return Change(step => step with { Severity = severity });
    }

    /// <summary>Creates an immutable reusable snapshot of these rules.</summary>
    public GuardValidator<T> Build() => new([.. Definition.Steps]);

    /// <summary>Validates the model passed to Guard.Check.</summary>
    public ValidationResult Validate(GuardOptions? options = null) => Build().Validate(BoundModel(), options);

    /// <summary>Asynchronously validates the model passed to Guard.Check.</summary>
    public ValueTask<ValidationResult> ValidateAsync(CancellationToken cancellationToken = default, GuardOptions? options = null) =>
        Build().ValidateAsync(BoundModel(), options, cancellationToken);

    private ValidationBuilder<T> Change(Func<Step<T>, Step<T>> change)
    {
        if (Definition.Steps.Count == 0)
            throw new InvalidOperationException("Add a rule before customizing it.");
        Definition.Steps[^1] = change(Definition.Steps[^1]);
        return this;
    }

    private T BoundModel() => Definition.Bound ? Definition.Model! :
        throw new InvalidOperationException("Use Build before validating a reusable definition.");

    private ValidationBuilder<T> AddChild<TChild>(MemberSelector<T, TChild> member, bool async,
        Action<ValidationRun, TChild, string, int> runChild, Func<ValidationRun, TChild, string, int, ValueTask> runAsync)
    {
        Definition.Steps.Add(async
            ? new Step<T>(null, (run, model, step, prefix, depth) =>
            {
                var path = ValidationRun.Join(prefix, step.Name ?? member.Path);
                var selected = member.Getter(model);
                if (selected.Available)
                    return runAsync(run, selected.Value, path, depth + 1);
                run.Limit(path, "NOT_NULL");
                return ValueTask.CompletedTask;
            })
            : new Step<T>((run, model, step, prefix, depth) =>
            {
                var path = ValidationRun.Join(prefix, step.Name ?? member.Path);
                var selected = member.Getter(model);
                if (selected.Available)
                    runChild(run, selected.Value, path, depth + 1);
                else
                    run.Limit(path, "NOT_NULL");
            }, null));
        return this;
    }
}

/// <summary>Typed rules for the property selected with Rule.</summary>
public sealed class PropertyRules<T, TValue> : ValidationBuilder<T>
{
    private readonly MemberSelector<T, TValue> selector;

    internal PropertyRules(Definition<T> definition, MemberSelector<T, TValue> selector) : base(definition) => this.selector = selector;

    /// <summary>Validates the selected value with a custom predicate.</summary>
    public PropertyRules<T, TValue> Must(Func<TValue, bool> predicate) => Test(predicate, "PREDICATE");

    /// <summary>Validates the selected value asynchronously.</summary>
    public PropertyRules<T, TValue> MustAsync(Func<TValue, CancellationToken, ValueTask<bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        var member = selector;
        Definition.Steps.Add(new Step<T>(null, async (run, model, step, prefix, _) =>
        {
            var path = ValidationRun.Join(prefix, step.Name ?? member.Path);
            var selected = member.Getter(model);
            if (!selected.Available)
                run.Add(step, path, "NOT_NULL", "NOT_NULL");
            else if (!await predicate(selected.Value, run.Token).ConfigureAwait(false))
                run.Add(step, path, "PREDICATE", "PREDICATE");
        }));
        return this;
    }

    /// <summary>Applies a reusable synchronous custom rule.</summary>
    public PropertyRules<T, TValue> Use(IGuardRule<TValue> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        var member = selector;
        Definition.Steps.Add(new Step<T>((run, model, step, prefix, _) =>
        {
            var path = ValidationRun.Join(prefix, step.Name ?? member.Path);
            var selected = member.Getter(model);
            if (!selected.Available)
                run.Add(step, path, "NOT_NULL", "NOT_NULL");
            else if (rule.Validate(selected.Value, run.Context(path)) is { } error)
                run.Add(step, path, "PREDICATE", "PREDICATE", error);
        }, null));
        return this;
    }

    /// <summary>Applies a reusable asynchronous custom rule.</summary>
    public PropertyRules<T, TValue> UseAsync(IAsyncGuardRule<TValue> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        var member = selector;
        Definition.Steps.Add(new Step<T>(null, async (run, model, step, prefix, _) =>
        {
            var path = ValidationRun.Join(prefix, step.Name ?? member.Path);
            var selected = member.Getter(model);
            if (!selected.Available)
                run.Add(step, path, "NOT_NULL", "NOT_NULL");
            else if (await rule.ValidateAsync(selected.Value, run.Context(path)).ConfigureAwait(false) is { } error)
                run.Add(step, path, "PREDICATE", "PREDICATE", error);
        }));
        return this;
    }

    /// <inheritdoc cref="ValidationBuilder{T}.When"/>
    public new PropertyRules<T, TValue> When(Func<T, bool> condition) { base.When(condition); return this; }
    /// <inheritdoc cref="ValidationBuilder{T}.Unless"/>
    public new PropertyRules<T, TValue> Unless(Func<T, bool> condition) { base.Unless(condition); return this; }
    /// <inheritdoc cref="ValidationBuilder{T}.WithCode"/>
    public new PropertyRules<T, TValue> WithCode(string code) { base.WithCode(code); return this; }
    /// <inheritdoc cref="ValidationBuilder{T}.WithMessage"/>
    public new PropertyRules<T, TValue> WithMessage(string message) { base.WithMessage(message); return this; }
    /// <inheritdoc cref="ValidationBuilder{T}.WithName"/>
    public new PropertyRules<T, TValue> WithName(string name) { base.WithName(name); return this; }
    /// <inheritdoc cref="ValidationBuilder{T}.WithSeverity"/>
    public new PropertyRules<T, TValue> WithSeverity(ValidationSeverity severity) { base.WithSeverity(severity); return this; }

    internal PropertyRules<T, TValue> Test(Func<TValue, bool> predicate, string code) => Test((value, _) => predicate(value), code);

    internal PropertyRules<T, TValue> Test(Func<TValue, GuardOptions, bool> predicate, string code)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        var member = selector;
        Definition.Steps.Add(new Step<T>((run, model, step, prefix, _) =>
        {
            var path = ValidationRun.Join(prefix, step.Name ?? member.Path);
            var selected = member.Getter(model);
            if (!selected.Available)
                run.Add(step, path, "NOT_NULL", "NOT_NULL");
            else if (!predicate(selected.Value, run.Options))
                run.Add(step, path, code, code);
        }, null));
        return this;
    }
}

/// <summary>Cross-property validation extensions.</summary>
public static class ModelRules
{
    /// <summary>Validates a model against a cross-property predicate.</summary>
    public static ValidationBuilder<T> Must<T>(this ValidationBuilder<T> builder, Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(predicate);
        builder.Definition.Steps.Add(new Step<T>((run, model, step, prefix, _) =>
        {
            if (!predicate(model))
                run.Add(step, ValidationRun.Join(prefix, step.Name ?? ""), "PREDICATE", "PREDICATE");
        }, null));
        return builder;
    }
}
