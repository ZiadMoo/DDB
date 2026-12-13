using DDB.Entities;
using DDB.Persistence;
using DDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DDB.Repositories;

public class TicketInventoryRepository(AppDbContext dbContext) : ITicketInventoryRepository
{
    public Task<TicketInventory?> GetByEventIdAsync(Guid eventId)
    {
        return dbContext.TicketInventories
            .AsNoTracking()
            .FirstOrDefaultAsync(inventory => inventory.EventId == eventId);
    }

    public Task<TicketInventory?> GetByEventIdForUpdateAsync(Guid eventId)
    {
        return dbContext.TicketInventories
            .AsTracking()
            .FirstOrDefaultAsync(inventory => inventory.EventId == eventId);
    }

    public async Task AddAsync(TicketInventory inventory)
    {
        await dbContext.TicketInventories.AddAsync(inventory);
    }
}
