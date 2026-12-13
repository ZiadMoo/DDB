using DDB.Entities;

namespace DDB.Services.Interfaces;

public interface ITicketInventoryService
{
    Task<TicketInventory?> GetByEventIdAsync(Guid eventId);
}
