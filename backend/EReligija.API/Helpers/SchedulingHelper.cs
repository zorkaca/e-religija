using System.Globalization;
using System.Text.RegularExpressions;

namespace EReligija.API.Helpers;

public static class SchedulingHelper
{
    private static readonly string[] DefaultSlots =
    {
        "08:00", "09:00", "10:00", "11:00", "12:00",
        "13:00", "14:00", "15:00", "16:00", "17:00"
    };

    public static bool TryParseTime(string time, out TimeSpan parsed)
    {
        parsed = default;
        if (string.IsNullOrWhiteSpace(time))
        {
            return false;
        }

        return TimeSpan.TryParseExact(time.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out parsed)
            || TimeSpan.TryParseExact(time.Trim(), @"h\:mm", CultureInfo.InvariantCulture, out parsed);
    }

    public static bool TryParseWorkingHours(string workingHours, out TimeSpan open, out TimeSpan close)
    {
        open = default;
        close = default;

        if (string.IsNullOrWhiteSpace(workingHours))
        {
            return false;
        }

        var match = Regex.Match(workingHours, @"(\d{1,2}:\d{2})\s*-\s*(\d{1,2}:\d{2})");
        if (!match.Success)
        {
            return false;
        }

        return TryParseTime(match.Groups[1].Value, out open)
            && TryParseTime(match.Groups[2].Value, out close)
            && close > open;
    }

    public static IReadOnlyList<string> GenerateTimeSlots(TimeSpan open, TimeSpan close, int slotMinutes = 60)
    {
        var slots = new List<string>();
        var current = open;

        while (current.Add(TimeSpan.FromMinutes(slotMinutes)) <= close)
        {
            slots.Add(current.ToString(@"hh\:mm", CultureInfo.InvariantCulture));
            current = current.Add(TimeSpan.FromMinutes(slotMinutes));
        }

        return slots;
    }

    public static IReadOnlyList<string> GetDefaultTimeSlots() => DefaultSlots;

    public static IReadOnlyList<string> ResolveTimeSlots(string? workingHours)
    {
        if (TryParseWorkingHours(workingHours ?? string.Empty, out var open, out var close))
        {
            var slots = GenerateTimeSlots(open, close);
            return slots.Count > 0 ? slots : DefaultSlots;
        }

        return DefaultSlots;
    }

    public static bool IsWithinWorkingHours(string time, string? workingHours)
    {
        if (!TryParseWorkingHours(workingHours ?? string.Empty, out var open, out var close))
        {
            return true;
        }

        if (!TryParseTime(time, out var requested))
        {
            return false;
        }

        return requested >= open && requested < close;
    }

    public static bool HasOverlap(TimeSpan startA, int durationA, TimeSpan startB, int durationB)
    {
        var endA = startA.Add(TimeSpan.FromMinutes(durationA));
        var endB = startB.Add(TimeSpan.FromMinutes(durationB));
        return startA < endB && startB < endA;
    }
}
