namespace DDB.Entities;

public class TicketInventory
{
    public Guid EventId { get; set; }

    public int TotalQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public int SoldQuantity { get; set; }

    public Event Event { get; set; } = null!;
}
