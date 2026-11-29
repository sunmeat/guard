using Sunmeat.Guard.Examples.Web.Components;
using Sunmeat.Guard;
using Sunmeat.Guard.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();
builder.Services.AddGuard();
builder.Services.AddGuardValidator(Guard.For<Registration>().Rule(x => x.Email).Email().Rule(x => x.Name).NotWhiteSpace().Build());
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapPost("/api/registrations", (Registration data) => Results.NoContent()).ValidateWithGuard<Registration>();

const long uploadLimit = 1_048_576;
app.MapPost("/api/upload", async (HttpRequest request, CancellationToken token) =>
{
    if (!Guard.IsFileName(request.Headers["X-File-Name"].ToString()))
        return Results.BadRequest("A portable file name is required.");
    // Count a streaming upload regardless of the accuracy of the Content-Length header.
    return await Guard.IsStreamSizeAsync(request.Body, uploadLimit, minBytes: 1, cancellationToken: token)
        ? Results.NoContent()
        : Results.BadRequest("Send between 1 byte and 1 MiB.");
});
app.Run();
