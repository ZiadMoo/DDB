namespace DDB.Entities;

public class Event
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTimeOffset EventDate { get; set; }

    public TicketInventory? TicketInventory { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
