using Banday.Domain.Enums;

namespace Banday.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public BookingType BookingType { get; set; }
    public WorkerCategory Category { get; set; }
    public int TotalWorkers { get; set; } = 1;
    public double RatePerPerson { get; set; }
    public double TotalAmount { get; set; }
    public double LocationLatitude { get; set; }
    public double LocationLongitude { get; set; }
    public string LocationAddress { get; set; } = string.Empty;
    public string PurposeNote { get; set; } = string.Empty;
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User Client { get; set; } = null!;
    public ICollection<BookingWorker> BookingWorkers { get; set; } = new List<BookingWorker>();
    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}

// Join table: which workers are on which booking
public class BookingWorker
{
    public Guid BookingId { get; set; }
    public Guid WorkerId { get; set; }
    public bool HasArrived { get; set; } = false;
    public DateTime? ArrivedAt { get; set; }

    public Booking Booking { get; set; } = null!;
    public Worker Worker { get; set; } = null!;
}