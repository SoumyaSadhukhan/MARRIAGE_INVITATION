using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.WebEncoders;
using WeddingInvitation.Models;
using WeddingInvitation.Services;

var builder = WebApplication.CreateBuilder(args);

var renderPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(renderPort) &&
    string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{renderPort}");
}

builder.Services.Configure<WeddingInvitationSettings>(
    builder.Configuration.GetSection("WeddingInvitation"));

builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddSingleton<RsvpStoreService>();
builder.Services.AddRazorPages();

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "WeddingInvitation",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapGet("/api/settings", (IOptionsSnapshot<WeddingInvitationSettings> options) =>
    Results.Ok(options.Value));

app.MapGet("/api/calendar.ics", (IOptionsSnapshot<WeddingInvitationSettings> options) =>
{
    var ics = IcsCalendarService.BuildCalendarFile(options.Value);
    return Results.File(Encoding.UTF8.GetBytes(ics), "text/calendar; charset=utf-8", "wedding-invitation.ics");
});

app.MapGet("/api/wishes", async (RsvpStoreService store, IOptionsSnapshot<WeddingInvitationSettings> options, CancellationToken ct) =>
{
    if (!options.Value.Rsvp.ShowRecentWishes)
    {
        return Results.Ok(Array.Empty<object>());
    }

    var wishes = await store.GetPublicWishesAsync(12, ct);
    return Results.Ok(wishes);
});

app.MapPost("/api/rsvp", async (
    RsvpSubmissionRequest request,
    RsvpStoreService store,
    IOptionsSnapshot<WeddingInvitationSettings> options,
    CancellationToken ct) =>
{
    var settings = options.Value.Rsvp;
    if (!settings.Enabled)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.GuestName) || request.GuestName.Trim().Length < 2)
    {
        return Results.BadRequest(new { error = settings.ValidationErrorText });
    }

    var saved = await store.SaveAsync(request, ct);
    return Results.Ok(new
    {
        success = true,
        title = settings.SuccessTitle,
        message = settings.SuccessMessage,
        record = new
        {
            saved.Id,
            saved.GuestName,
            saved.Attending,
            saved.GuestCount,
            saved.SelectedEvents,
            saved.BlessingMessage,
            saved.SubmittedAtUtc
        }
    });
});

app.MapRazorPages();

app.Run();

public partial class Program;
