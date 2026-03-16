using Banday.Domain.Enums;

namespace Banday.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Phone { get; set; } = string.Empty;
    public string Cnic { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public UserType UserType { get; set; }
    public bool IsVerified { get; set; } = false;
    public float Rating { get; set; } = 0f;
    public int TotalReviews { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Navigation
    public Worker? WorkerProfile { get; set; }
    public ICollection<Booking> ClientBookings { get; set; } = new List<Booking>();
    public ICollection<Rating> ReviewsGiven { get; set; } = new List<Rating>();
    public ICollection<Rating> ReviewsReceived { get; set; } = new List<Rating>();
}