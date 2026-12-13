using DDB.Entities;

namespace DDB.Repositories.Interfaces;

public interface ITicketInventoryRepository
{
    Task<TicketInventory?> GetByEventIdAsync(Guid eventId);

    Task<TicketInventory?> GetByEventIdForUpdateAsync(Guid eventId);

    Task AddAsync(TicketInventory inventory);
}
