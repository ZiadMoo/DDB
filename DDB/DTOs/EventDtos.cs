using System.ComponentModel.DataAnnotations;

namespace DDB.DTOs;

public class CreateEventRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Location { get; set; } = string.Empty;

    public DateTimeOffset EventDate { get; set; }

    [Range(1, int.MaxValue)]
    public int TotalQuantity { get; set; }
}

public class EventResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTimeOffset EventDate { get; set; }

    public TicketInventoryResponse? TicketInventory { get; set; }
}

public class TicketInventoryResponse
{
    public int TotalQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public int SoldQuantity { get; set; }
}
