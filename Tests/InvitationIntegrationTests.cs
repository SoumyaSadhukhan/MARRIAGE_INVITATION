using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using WeddingInvitation.Models;
using Xunit;

namespace WeddingInvitation.Tests;

public sealed class InvitationIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public InvitationIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("healthy", json.GetProperty("status").GetString());
    }

    [Fact]
    public async Task HomePage_RendersAppSettingsContent_AndControls()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("বিশাল দত্ত", html);
        Assert.Contains("ঈশিতা রায়", html);
        Assert.Contains("id=\"curtain-stage\"", html);
        Assert.Contains("id=\"shubhodrishti-stage\"", html);
        Assert.Contains("id=\"rsvp-dialog\"", html);
        Assert.Contains("/images/couple-portrait.jpg", html);
    }

    [Fact]
    public async Task HomePage_ReflectsCustomAppSettingOverrides()
    {
        using var customFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["WeddingInvitation:Hero:GroomName"] = "অর্ক সেন",
                    ["WeddingInvitation:Hero:BrideName"] = "তানিয়া বোস",
                    ["WeddingInvitation:VenueMap:VenueName"] = "রয়েল বেঙ্গল প্যালেস"
                });
            });
        });

        using var client = customFactory.CreateClient();
        var html = await client.GetStringAsync("/");

        Assert.Contains("অর্ক সেন", html);
        Assert.Contains("তানিয়া বোস", html);
        Assert.Contains("রয়েল বেঙ্গল প্যালেস", html);
    }

    [Fact]
    public async Task CalendarIcsEndpoint_ReturnsValidVCalendarFromAppSettings()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/calendar.ics");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/calendar", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("BEGIN:VCALENDAR", body);
        Assert.Contains("BEGIN:VEVENT", body);
        Assert.Contains("SUMMARY:", body);
        Assert.Contains("END:VCALENDAR", body);
    }

    [Fact]
    public async Task RsvpEndpoint_ValidatesAndPersistsGuestWishesWithoutExposingContactPii()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"wedding-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempRoot);

        try
        {
            using var isolatedFactory = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["WeddingInvitation:Rsvp:ShowRecentWishes"] = "true",
                        ["RsvpStoragePath"] = tempRoot
                    });
                });
            });

            using var client = isolatedFactory.CreateClient();

            var badResponse = await client.PostAsJsonAsync("/api/rsvp", new RsvpSubmissionRequest
            {
                GuestName = "",
                Attending = true
            });
            Assert.Equal(HttpStatusCode.BadRequest, badResponse.StatusCode);

            var validResponse = await client.PostAsJsonAsync("/api/rsvp", new RsvpSubmissionRequest
            {
                GuestName = "সৌম্য সাধুখাঁ",
                Contact = "secret-phone-9999",
                Attending = true,
                GuestCount = 3,
                SelectedEvents = ["শুভ বিবাহ", "প্রীতিভোজ"],
                BlessingMessage = "নবদম্পতিকে আন্তরিক শুভেচ্ছা!"
            });
            Assert.Equal(HttpStatusCode.OK, validResponse.StatusCode);

            var wishesJson = await client.GetStringAsync("/api/wishes");
            Assert.Contains("সৌম্য সাধুখাঁ", wishesJson);
            Assert.Contains("নবদম্পতিকে আন্তরিক শুভেচ্ছা!", wishesJson);
            Assert.DoesNotContain("secret-phone-9999", wishesJson);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, recursive: true);
            }
        }
    }
}
