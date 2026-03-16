using Banday.Domain.Enums;

namespace Banday.Domain.Entities;

public class Worker
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public List<WorkerCategory> Categories { get; set; } = new();
    public List<string> SubCategories { get; set; } = new();
    public Dictionary<WorkerCategory, double> CategoryRates { get; set; } = new();
    public string Bio { get; set; } = string.Empty;
    public int ExperienceYears { get; set; } = 0;
    public List<string> Certifications { get; set; } = new();
    public List<string> Skills { get; set; } = new();
    public bool IsAvailable { get; set; } = true;
    public double? CurrentLatitude { get; set; }
    public double? CurrentLongitude { get; set; }
    public DateTime? LocationUpdatedAt { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<BookingWorker> BookingWorkers { get; set; } = new List<BookingWorker>();
    public ICollection<ScheduledJobWorker> ScheduledJobWorkers { get; set; } = new List<ScheduledJobWorker>();
}