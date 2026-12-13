using System.ComponentModel.DataAnnotations;

namespace DDB.DTOs;

public class CreateReservationRequest
{
    public Guid UserId { get; set; }

    public Guid EventId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    public Guid IdempotencyKey { get; set; }
}

public class ReservationResponse
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid EventId { get; set; }

    public int Quantity { get; set; }

    public string Status { get; set; } = string.Empty;

    public Guid IdempotencyKey { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
