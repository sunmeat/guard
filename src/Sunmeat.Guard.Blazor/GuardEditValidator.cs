using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Sunmeat.Guard.Blazor;

/// <summary>Connects a Guard validator to a Blazor form and its validation messages.</summary>
public sealed class GuardEditValidator<T> : ComponentBase, IDisposable where T : class
{
    private EditContext? context;
    private GuardValidator<T>? attachedValidator;
    private ValidationMessageStore? messages;
    private CancellationTokenSource? active;
    private bool validatedForm;

    /// <summary>Form context supplied by EditForm.</summary>
    [CascadingParameter] public EditContext? EditContext { get; set; }

    /// <summary>Reusable validator for the form model.</summary>
    [Parameter, EditorRequired] public GuardValidator<T>? Validator { get; set; }

    /// <summary>Per-form options including the preferred culture.</summary>
    [Parameter] public GuardOptions? Options { get; set; }

    /// <summary>Optionally maps nested Guard paths to model members used by ValidationMessage.</summary>
    [Parameter] public Func<T, string, FieldIdentifier>? MapField { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (EditContext?.Model is not T || Validator is null)
            throw new InvalidOperationException("GuardEditValidator requires an EditForm with a compatible model and validator.");
        if (ReferenceEquals(context, EditContext) && ReferenceEquals(attachedValidator, Validator))
            return;

        Detach();
        context = EditContext;
        attachedValidator = Validator;
        messages = new ValidationMessageStore(context);
        context.OnFieldChanged += OnFieldChanged;
        context.OnValidationRequested += OnValidationRequested;
    }

    /// <summary>Runs the complete form validator. Use this from EditForm.OnSubmit for asynchronous validators.</summary>
    public ValueTask<bool> ValidateAsync(CancellationToken cancellationToken = default) =>
        RunAsync(null, cancellationToken);

    /// <inheritdoc />
    public void Dispose() => Detach();

    private void OnValidationRequested(object? sender, ValidationRequestedEventArgs args)
    {
        CancelActive();
        if (attachedValidator!.RequiresAsync)
        {
#if NET11_0_OR_GREATER
            args.AddAsyncValidator(token => RunAsync(null, token, frameworkValidation: true).AsTask());
#else
            // EditContext.Validate() is synchronous. Keep the form invalid until an awaited OnSubmit runs.
            messages!.Clear();
            validatedForm = false;
            messages.Add(new FieldIdentifier(context!.Model, string.Empty), GuardMessages.Get("ASYNC_FORM", Options?.Culture));
            context.NotifyValidationStateChanged();
#endif
            return;
        }

        var result = attachedValidator.Validate((T)context!.Model, Options);
        Apply(result, null);
    }

    private void OnFieldChanged(object? sender, FieldChangedEventArgs args)
    {
        // Until a full validation has run, report only the edited field. Refresh all previously reported
        // fields together after submit so cross-field messages do not remain attached to old values.
        var field = validatedForm ? (FieldIdentifier?)null : args.FieldIdentifier;
        _ = ValidateChangedFieldAsync(field);
    }

    private async Task ValidateChangedFieldAsync(FieldIdentifier? field)
    {
        try { await RunAsync(field, default); }
        catch (Exception error) { await DispatchExceptionAsync(error); }
    }

    private async ValueTask<bool> RunAsync(FieldIdentifier? field, CancellationToken cancellationToken, bool frameworkValidation = false)
    {
        var validator = attachedValidator ?? throw new InvalidOperationException("The Guard validator is not attached to a form.");
        var model = (T)context!.Model;
        CancelActive();
        using var run = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        active = run;
        try
        {
            var result = await validator.ValidateAsync(model, Options, run.Token);
            cancellationToken.ThrowIfCancellationRequested();
            run.Token.ThrowIfCancellationRequested();
            if (!ReferenceEquals(active, run))
                return Superseded(frameworkValidation);

            Apply(result, field);
            return result.IsValid && !context!.GetValidationMessages().Any();
        }
        catch (OperationCanceledException) when (run.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return Superseded(frameworkValidation);
        }
        finally
        {
            if (ReferenceEquals(active, run))
                active = null;
        }
    }

    private static bool Superseded(bool frameworkValidation) => frameworkValidation
        ? throw new InvalidOperationException("The Guard validation pass was superseded.")
        : false;

    private void Apply(ValidationResult result, FieldIdentifier? field)
    {
        if (field is { } selected)
        {
            messages!.Clear(selected);
        }
        else
        {
            messages!.Clear();
            validatedForm = true;
        }

        var model = (T)context!.Model;
        foreach (var error in result.Errors)
        {
            if (error.Severity != ValidationSeverity.Error)
                continue;
            var target = MapField?.Invoke(model, error.Property) ??
                new FieldIdentifier(model, error.Property == "$" ? string.Empty : error.Property);
            if (field is null || field.Value.Equals(target))
            {
                messages.Add(target, error.Message);
            }
        }

        context.NotifyValidationStateChanged();
    }

    private void CancelActive()
    {
        var previous = active;
        active = null;
        previous?.Cancel();
    }

    private void Detach()
    {
        CancelActive();
        if (context is null)
            return;

        context.OnFieldChanged -= OnFieldChanged;
        context.OnValidationRequested -= OnValidationRequested;
        messages!.Clear();
        validatedForm = false;
        context.NotifyValidationStateChanged();
        context = null;
        attachedValidator = null;
        messages = null;
    }
}
