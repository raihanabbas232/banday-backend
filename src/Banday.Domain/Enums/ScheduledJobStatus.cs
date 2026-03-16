namespace Banday.Domain.Enums;

public enum ScheduledJobStatus
{
    Open,        // Posted — workers can self-select
    Confirmed,   // All slots filled
    Upcoming,    // Job is today, workers locked in
    Active,      // In progress
    Completed,
    Cancelled
}