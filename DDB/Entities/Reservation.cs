namespace DDB.Entities;

public class Reservation
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid EventId { get; set; }

    public int Quantity { get; set; }

    public string Status { get; set; } = string.Empty;

    public Guid IdempotencyKey { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public User User { get; set; } = null!;

    public Event Event { get; set; } = null!;
}
