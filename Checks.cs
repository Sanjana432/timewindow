namespace TimeWindow;

internal static class Checks
{
    public static void Run()
    {
        var ny = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        var spring = new DateOnly(2026,3,1);
        var skipped = Recurrence.Weekly(spring,new(2,30),3,ny,ClockPolicy.SkipOrEarlier).ToArray();
        Require(skipped[1].Actual is null && skipped[1].Scheduled.Hour==2);
        var advanced = Recurrence.Weekly(spring,new(2,30),3,ny,ClockPolicy.AdvanceOrLater).ToArray();
        Require(advanced[1].Resolution=="Advanced 30 min" && advanced[1].Actual!.Value.Hour==3);
        Require(advanced[2].Actual!.Value.Hour==2);

        var fall = new DateOnly(2026,11,1);
        var earlier = Recurrence.Weekly(fall,new(1,30),1,ny,ClockPolicy.SkipOrEarlier).Single();
        var later = Recurrence.Weekly(fall,new(1,30),1,ny,ClockPolicy.AdvanceOrLater).Single();
        Require(later.Actual - earlier.Actual==TimeSpan.FromHours(1));

        var lordHowe = TimeZoneInfo.FindSystemTimeZoneById("Australia/Lord_Howe");
        var halfHour = Recurrence.Weekly(new(2026,10,4),new(2,10),1,lordHowe,ClockPolicy.AdvanceOrLater).Single();
        Require(halfHour.Resolution=="Advanced 20 min" && halfHour.Actual!.Value.Minute==30);
        Console.WriteLine("Spring gap, fall overlap, and 30-minute transition verified");
    }

    private static void Require(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Unexpected time-zone resolution.");
    }
}
