namespace TimeWindow;

public enum ClockPolicy { SkipOrEarlier, AdvanceOrLater }

public record Occurrence(DateTime Scheduled, DateTimeOffset? Actual, string Resolution);

public static class Recurrence
{
    public static IEnumerable<Occurrence> Weekly(DateOnly first, TimeOnly time, int count,
        TimeZoneInfo zone, ClockPolicy policy)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, 52);
        for (int i = 0; i < count; i++)
        {
            var scheduled = first.AddDays(7*i).ToDateTime(time, DateTimeKind.Unspecified);
            yield return Resolve(scheduled, zone, policy);
        }
    }

    private static Occurrence Resolve(DateTime scheduled, TimeZoneInfo zone, ClockPolicy policy)
    {
        var resolved = scheduled;
        var resolution = "On schedule";
        if (zone.IsInvalidTime(scheduled))
        {
            if (policy == ClockPolicy.SkipOrEarlier) return new(scheduled, null, "Skipped gap");
            int advanced = 0;
            while (zone.IsInvalidTime(resolved) && advanced < 1440)
            {
                resolved = resolved.AddMinutes(1);
                advanced++;
            }
            if (zone.IsInvalidTime(resolved)) return new(scheduled, null, "Gap exceeds one day");
            resolution = $"Advanced {advanced} min";
        }
        var offset = zone.GetUtcOffset(resolved);
        if (zone.IsAmbiguousTime(resolved))
        {
            var offsets = zone.GetAmbiguousTimeOffsets(resolved);
            bool earliest = policy == ClockPolicy.SkipOrEarlier;
            offset = earliest ? offsets.Max() : offsets.Min();
            resolution = earliest ? "Earlier UTC instant" : "Later UTC instant";
        }
        return new(scheduled, new DateTimeOffset(resolved, offset), resolution);
    }
}
