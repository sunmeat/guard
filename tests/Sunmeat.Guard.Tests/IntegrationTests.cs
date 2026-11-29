using System.Formats.Cbor;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Sunmeat.Guard.AspNetCore;
using Sunmeat.Guard.Blazor;
using Sunmeat.Guard.Documents;
using Sunmeat.Guard.Prism;
using Sunmeat.Guard.Pulse;
using Sunmeat.Prism;
using Sunmeat.Pulse;

namespace Sunmeat.Guard.Tests;

public sealed class IntegrationTests
{
    [Fact]
    public void OptionalTextParsersApplyTheirDocumentPolicies()
    {
        Assert.True(GuardDocuments.IsYaml("name: Ada\nroles: [user, staff]\n"));
        Assert.False(GuardDocuments.IsYaml("items: [broken\n"));
        Assert.False(GuardDocuments.IsYaml("value: &value [1]\ncopy: *value"));
        Assert.False(GuardDocuments.IsYaml("value: !example text"));
        Assert.False(GuardDocuments.IsYaml("---\na: 1\n---\nb: 2"));
        Assert.False(GuardDocuments.IsYaml("[[[1]]]", new DocumentLimits { MaxDepth = 2 }));
        Assert.True(GuardDocuments.IsToml("[server]\nport = 8443\n"));
        Assert.False(GuardDocuments.IsToml("name = 'a'\nname = 'b'"));
        Assert.False(GuardDocuments.IsToml("list = ["));
        Assert.False(GuardDocuments.IsToml("a = [[[1]]]", new DocumentLimits { MaxDepth = 1 }));
        Assert.Equal("a: 1", GuardDocuments.Yaml("a: 1"));
        Assert.Throws<ArgumentException>(() => GuardDocuments.Toml("a = "));
        var invalid = Guard.Check(new Request("a =")).Rule(x => x.Email).Toml().Validate();
        Assert.Equal("TOML", Assert.Single(invalid.Errors).Code);
        Assert.Contains("TOML", invalid.Errors[0].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void CborRejectsTrailingDuplicateAndOverdeepValues()
    {
        var writer = new CborWriter();
        writer.WriteStartArray(2);
        writer.WriteInt32(42);
        writer.WriteTextString("Ada");
        writer.WriteEndArray();
        Assert.True(GuardDocuments.IsCbor(writer.Encode()));
        Assert.False(GuardDocuments.IsCbor(new byte[] { 0x00, 0x01 }));
        Assert.False(GuardDocuments.IsCbor(new byte[] { 0xa2, 0x00, 0x00, 0x00, 0x01 }));
        Assert.False(GuardDocuments.IsCbor(new byte[] { 0x81, 0x81, 0x00 }, maxDepth: 1));
        Assert.False(GuardDocuments.IsCbor(new byte[] { 0xc0, 0xc0, 0x00 }, maxDepth: 1));
        Assert.False(GuardDocuments.IsCbor(new byte[] { 0x81 }));
        Assert.False(GuardDocuments.IsCbor(new byte[] { 0x81, 0x00 }, maxBytes: 1));
    }

    [Fact]
    public void XsdValidatesLocalSchemaAndRejectsExternalImports()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="score" type="xs:positiveInteger"/>
            </xs:schema>
            """;
        const string external = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:include schemaLocation="https://example.org/other.xsd"/>
            </xs:schema>
            """;
        Assert.True(GuardDocuments.IsXmlSchema("<score>4</score>", schema));
        Assert.False(GuardDocuments.IsXmlSchema("<score>-4</score>", schema));
        Assert.False(GuardDocuments.IsXmlSchema("<score>4</score>", external));
        Assert.False(GuardDocuments.IsXmlSchema("<unknown/>", schema));
    }

    [Theory]
    [InlineData(PrismFormat.Binary)]
    [InlineData(PrismFormat.Json)]
    [InlineData(PrismFormat.Xml)]
    [InlineData(PrismFormat.Yaml)]
    [InlineData(PrismFormat.Toml)]
    [InlineData(PrismFormat.Cbor)]
    public void PrismRoundTripsDiagnosticsInEachFormat(PrismFormat format)
    {
        var result = MakeValidator().Validate(new Request("private-data"));
        var exported = result.ToPrism(format);
        var restored = global::Sunmeat.Prism.Prism.Deserialize<GuardPrismReport>(exported, format);
        Assert.False(restored.IsValid);
        Assert.Equal(1, restored.ErrorCount);
        Assert.Equal("EMAIL", Assert.Single(restored.Diagnostics).Code);
        Assert.DoesNotContain("private-data", restored.Diagnostics[0].Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PulseRecordsStructuredCountsWithoutMessagesOrInputs()
    {
        var sink = new PulseMemorySink();
        await using var logger = global::Sunmeat.Pulse.Pulse.CreateLogger().WriteTo(sink).Build();
        var result = Guard.Check(new Request("private-data")).Rule(x => x.Email).Email().WithMessage("internal detail").Validate();
        result.LogToPulse(logger);
        MakeValidator().Validate(new Request("user@example.org")).LogToPulse(logger);
        await logger.FlushAsync();
        Assert.Equal(2, sink.Events.Length);
        var failure = sink.Events[0];
        Assert.Equal(PulseLevel.Warning, failure.Level);
        var logged = PulseEventJson.Serialize(failure);
        Assert.Contains("ErrorCount", logged, StringComparison.Ordinal);
        Assert.DoesNotContain("private-data", logged, StringComparison.Ordinal);
        Assert.DoesNotContain("internal detail", logged, StringComparison.Ordinal);
        Assert.Equal(PulseLevel.Info, sink.Events[1].Level);
    }

    [Fact]
    public async Task MinimalApiReturnsProblemDetailsBeforeInvokingTheHandler()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddGuard(new GuardOptions { Culture = CultureInfo.GetCultureInfo("uk-UA") });
        builder.Services.AddGuardValidator(MakeValidator());
        await using var web = builder.Build();
        var calls = 0;
        web.MapPost("/requests", (Request request) =>
        {
            Interlocked.Increment(ref calls);
            return Results.NoContent();
        }).ValidateWithGuard<Request>();
        await web.StartAsync();
        using var http = new HttpClient { BaseAddress = new Uri(web.Urls.Single()) };
        using var rejected = await http.PostAsJsonAsync("/requests", new Request("invalid"));
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        Assert.Equal("application/problem+json", rejected.Content.Headers.ContentType?.MediaType);
        using var body = JsonDocument.Parse(await rejected.Content.ReadAsStringAsync());
        Assert.Contains("електронна", body.RootElement.GetProperty("errors").GetProperty("Email")[0].GetString()!.ToLowerInvariant(), StringComparison.Ordinal);
        Assert.Equal(0, calls);
        using var accepted = await http.PostAsJsonAsync("/requests", new Request("user@example.org"));
        Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);
        Assert.Equal(1, calls);
        var mvc = MakeValidator().Validate(new Request("invalid")).ToMvcValidationProblem();
        Assert.Equal(400, mvc.StatusCode);
    }

    [Fact]
    public async Task BlazorIgnoresOutdatedResultsAndKeepsSyncSubmitBlocked()
    {
        using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var model = new Request("old");
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var validator = Guard.For<Request>().Rule(x => x.Email).MustAsync((value, _) =>
            value == "old" ? new ValueTask<bool>(gate.Task) : ValueTask.FromResult(Guard.IsEmail(value))).Build();
        var context = new EditContext(model);
        var harness = new FormState(context, validator);

        await renderer.Dispatcher.InvokeAsync(async () =>
        {
            await renderer.RenderComponentAsync<TestForm>(ParameterView.FromDictionary(new Dictionary<string, object?> { ["State"] = harness }));
#if NET11_0_OR_GREATER
            model.Email = "bad";
            Assert.False(await context.ValidateAsync());
            Assert.Single(context.GetValidationMessages());
            model.Email = "old";
#else
            Assert.False(context.Validate());
#endif
            var first = harness.Validator!.ValidateAsync().AsTask();
            model.Email = "user@example.org";
            Assert.True(await harness.Validator.ValidateAsync());
            gate.SetResult(false);
            Assert.False(await first);
            Assert.Empty(context.GetValidationMessages());
            model.Email = "invalid";
            context.NotifyFieldChanged(context.Field(nameof(Request.Email)));
            Assert.Single(context.GetValidationMessages(context.Field(nameof(Request.Email))));
        });
    }

    private static GuardValidator<Request> MakeValidator() => Guard.For<Request>().Rule(x => x.Email).Email().Build();

    public sealed class Request(string? email)
    {
        public string? Email { get; set; } = email;
    }

    public sealed class FormState(EditContext context, GuardValidator<Request> definition)
    {
        public EditContext Context { get; } = context;
        public GuardValidator<Request> Definition { get; } = definition;
        public GuardEditValidator<Request>? Validator { get; set; }
    }

    public sealed class TestForm : ComponentBase
    {
        [Parameter] public FormState State { get; set; } = null!;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<CascadingValue<EditContext>>(0);
            builder.AddAttribute(1, "Value", State.Context);
            builder.AddAttribute(2, "ChildContent", (RenderFragment)(child =>
            {
                child.OpenComponent<GuardEditValidator<Request>>(0);
                child.AddAttribute(1, "Validator", State.Definition);
                child.AddComponentReferenceCapture(2, component => State.Validator = (GuardEditValidator<Request>)component);
                child.CloseComponent();
            }));
            builder.CloseComponent();
        }
    }
}
