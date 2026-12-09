using System.Globalization;
using Microsoft.Extensions.FileProviders;
using TimeWindow;

if (args is ["--check"])
{
    Checks.Run();
    return;
}

var builder = WebApplication.CreateBuilder(args);
if (string.IsNullOrEmpty(builder.Configuration["urls"]))
    builder.WebHost.UseUrls("http://127.0.0.1:8098");
var app = builder.Build();
var assets = new PhysicalFileProvider(Path.Combine(AppContext.BaseDirectory, "web"));
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = assets });
app.UseStaticFiles(new StaticFileOptions { FileProvider = assets });
app.MapGet("/api/run", (string? scenario, string? policy, string? wall) =>
{
    var setup = scenario switch
    {
        "spring" => (new DateOnly(2026,3,1), "America/New_York"),
        "fall" => (new DateOnly(2026,10,25), "America/New_York"),
        "europe" => (new DateOnly(2026,3,22), "Europe/Berlin"),
        _ => default
    };
    if (setup.Item2 is null || policy is not ("skip" or "advance") ||
        !TimeOnly.TryParseExact(wall, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
        return Results.BadRequest(new { error = "Choose a calendar, a clock policy, and a time in HH:mm format." });

    var rule = policy=="skip" ? ClockPolicy.SkipOrEarlier : ClockPolicy.AdvanceOrLater;
    var occurrences = Recurrence.Weekly(setup.Item1, time, 5, TimeZoneInfo.FindSystemTimeZoneById(setup.Item2), rule).ToArray();
    var points = new List<object>();
    var rows = new List<object?[]>();
    DateTimeOffset? previous = null;
    foreach (var item in occurrences)
    {
        var elapsed = item.Actual.HasValue && previous.HasValue ? (item.Actual.Value - previous.Value).TotalHours : (double?)null;
        string date = item.Scheduled.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        if (elapsed is double hours)
            points.Add(new { label=date, value=hours, detail=$"{date} · {hours} hours since the previous occurrence" });
        rows.Add([item.Scheduled.ToString("yyyy-MM-dd HH:mm"), item.Actual?.ToString("HH:mm zzz"),
                  item.Actual?.UtcDateTime.ToString("yyyy-MM-dd HH:mm"), elapsed, item.Resolution]);
        if (item.Actual.HasValue) previous = item.Actual;
    }
    return Results.Ok(new
    {
        summary = $"Weekly wall-clock schedule in {setup.Item2}. The UTC column represents the actual instant.",
        metrics = new object[][] { ["Occurrences", occurrences.Count(item=>item.Actual.HasValue)],
                                   ["Clock adjustments", occurrences.Count(item=>item.Resolution!="On schedule")],
                                   ["Scheduled weeks",occurrences.Length] },
        chart = new { title="Elapsed hours between delivered occurrences", points },
        table = new { title="Time-zone resolution", columns=new[] { "Scheduled local", "Resolved time", "UTC", "Elapsed hours", "Policy applied" }, rows }
    });
});
app.Run();
