using DDB.Entities;
using DDB.Repositories.Interfaces;
using DDB.Services.Interfaces;

namespace DDB.Services;

public class TicketInventoryService(ITicketInventoryRepository inventoryRepository) : ITicketInventoryService
{
    public Task<TicketInventory?> GetByEventIdAsync(Guid eventId)
    {
        return inventoryRepository.GetByEventIdAsync(eventId);
    }
}
