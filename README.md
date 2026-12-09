# TimeWindow

TimeWindow previews a weekly wall-clock schedule before it is sent across time zones. Its .NET engine records both the requested time and the actual instant so a gap or overlap is visible to the operator.

~~~sh
dotnet run -- --check
dotnet run
~~~

Open http://127.0.0.1:8098. In the New York spring fixture, 02:30 on March 8, 2026 resolves to 03:00 under the advance policy. Under skip, export the same schedule and observe the absent UTC instant. In the autumn fixture, enter 01:30 and compare the two offset choices.

Weekly events advance by calendar dates in the selected zone. In a gap, one policy skips and the other selects the first valid minute instead of shifting the whole series. In an overlap, the earlier and later instants use distinct UTC offsets. The tests include Lord Howe Island's half-hour clock shift to detect implementations that assume an hour.

The app uses system time-zone rules in .NET and implements a small, explicit weekly recurrence model over synthetic schedules. Its gap and overlap options are user-defined policies. See [RFC 5545](https://datatracker.ietf.org/doc/html/rfc5545) for the iCalendar format and recurrence semantics.
