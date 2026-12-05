using System.Text.Json;
using WeddingInvitation.Models;

namespace WeddingInvitation.Services;

/// <summary>
/// Thread-safe local JSON storage for RSVP responses and guest blessings.
/// </summary>
public sealed class RsvpStoreService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _dataFilePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public RsvpStoreService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var overrideDir = configuration["RsvpStoragePath"];
        var dataDir = string.IsNullOrWhiteSpace(overrideDir)
            ? Path.Combine(environment.ContentRootPath, "App_Data")
            : overrideDir;
        Directory.CreateDirectory(dataDir);
        _dataFilePath = Path.Combine(dataDir, "rsvps.json");
    }

    public async Task<RsvpRecord> SaveAsync(RsvpSubmissionRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var record = new RsvpRecord
        {
            Id = Guid.NewGuid().ToString("N")[..12],
            GuestName = request.GuestName.Trim(),
            Contact = request.Contact.Trim(),
            Attending = request.Attending,
            GuestCount = Math.Clamp(request.GuestCount, 1, 20),
            SelectedEvents = request.SelectedEvents
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .Select(e => e.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList(),
            BlessingMessage = request.BlessingMessage.Trim(),
            SubmittedAtUtc = DateTimeOffset.UtcNow
        };

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var records = await ReadUnsafeAsync(cancellationToken);
            records.Insert(0, record);

            var tempPath = $"{_dataFilePath}.{Guid.NewGuid():N}.tmp";
            var json = JsonSerializer.Serialize(records, JsonOptions);
            await File.WriteAllTextAsync(tempPath, json, cancellationToken);
            File.Move(tempPath, _dataFilePath, overwrite: true);
        }
        finally
        {
            _gate.Release();
        }

        return record;
    }

    public async Task<IReadOnlyList<PublicWishDto>> GetPublicWishesAsync(int limit = 12, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var records = await ReadUnsafeAsync(cancellationToken);
            return records
                .Where(r => !string.IsNullOrWhiteSpace(r.BlessingMessage) || r.Attending)
                .Take(Math.Clamp(limit, 1, 50))
                .Select(r => new PublicWishDto(
                    r.Id,
                    r.GuestName,
                    r.Attending,
                    r.GuestCount,
                    r.SelectedEvents,
                    r.BlessingMessage,
                    r.SubmittedAtUtc))
                .ToList();
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<RsvpRecord>> ReadUnsafeAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_dataFilePath))
        {
            return [];
        }

        try
        {
            var content = await File.ReadAllTextAsync(_dataFilePath, cancellationToken);
            if (string.IsNullOrWhiteSpace(content))
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<RsvpRecord>>(content, JsonOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
