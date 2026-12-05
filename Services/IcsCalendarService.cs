using System.Globalization;
using System.Text;
using WeddingInvitation.Models;

namespace WeddingInvitation.Services;

/// <summary>
/// Generates RFC 5545 .ics calendar invitations driven directly from appsettings.json.
/// </summary>
public static class IcsCalendarService
{
    public static string BuildCalendarFile(WeddingInvitationSettings settings)
    {
        var scroll = settings.WeddingDateScroll;
        if (!DateTimeOffset.TryParse(
                scroll.WeddingIsoDateTime,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var startOffset))
        {
            startOffset = new DateTimeOffset(2027, 11, 11, 19, 30, 0, TimeSpan.FromHours(5.5));
        }

        var durationHours = Math.Clamp(scroll.CalendarDurationHours, 1, 24);
        var startUtc = startOffset.ToUniversalTime();
        var endUtc = startUtc.AddHours(durationHours);
        var stampUtc = DateTimeOffset.UtcNow;

        var summary = EscapeIcsText(scroll.CalendarSummary);
        var description = EscapeIcsText(scroll.CalendarDescription);
        var location = EscapeIcsText(scroll.CalendarLocation);
        var uid = $"wedding-{startUtc:yyyyMMddTHHmmssZ}@marriage-invitation";

        var sb = new StringBuilder();
        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("VERSION:2.0");
        sb.AppendLine("PRODID:-//EasyInvitation//Wedding Invitation//EN");
        sb.AppendLine("CALSCALE:GREGORIAN");
        sb.AppendLine("METHOD:PUBLISH");
        sb.AppendLine("BEGIN:VEVENT");
        sb.AppendLine($"UID:{uid}");
        sb.AppendLine($"DTSTAMP:{stampUtc:yyyyMMdd'T'HHmmss'Z'}");
        sb.AppendLine($"DTSTART:{startUtc:yyyyMMdd'T'HHmmss'Z'}");
        sb.AppendLine($"DTEND:{endUtc:yyyyMMdd'T'HHmmss'Z'}");
        sb.AppendLine($"SUMMARY:{summary}");
        sb.AppendLine($"DESCRIPTION:{description}");
        sb.AppendLine($"LOCATION:{location}");
        sb.AppendLine("END:VEVENT");
        sb.AppendLine("END:VCALENDAR");

        return sb.ToString();
    }

    private static string EscapeIcsText(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        return input
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace(";", "\\;", StringComparison.Ordinal)
            .Replace(",", "\\,", StringComparison.Ordinal)
            .Replace("\r\n", "\\n", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
    }
}
