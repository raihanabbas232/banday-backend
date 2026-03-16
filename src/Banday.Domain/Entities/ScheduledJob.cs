using Banday.Domain.Enums;

namespace Banday.Domain.Entities;

public class ScheduledJob
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployerId { get; set; }
    public WorkerCategory Category { get; set; }
    public List<string> SubCategories { get; set; } = new();
    public DateTime ScheduledAt { get; set; }       // exact UTC datetime of job start
    public int DurationHours { get; set; } = 4;
    public int CountNeeded { get; set; }
    public int CountConfirmed { get; set; } = 0;
    public double RatePerWorker { get; set; }
    public string PurposeNote { get; set; } = string.Empty;
    public double LocationLatitude { get; set; }
    public double LocationLongitude { get; set; }
    public string LocationAddress { get; set; } = string.Empty;
    public ScheduledJobStatus Status { get; set; } = ScheduledJobStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User Employer { get; set; } = null!;
    public ICollection<ScheduledJobWorker> ScheduledJobWorkers { get; set; } = new List<ScheduledJobWorker>();
}

// Join table: workers who accepted a scheduled job
public class ScheduledJobWorker
{
    public Guid ScheduledJobId { get; set; }
    public Guid WorkerId { get; set; }
    public DateTime AcceptedAt { get; set; } = DateTime.UtcNow;

    public ScheduledJob ScheduledJob { get; set; } = null!;
    public Worker Worker { get; set; } = null!;
}