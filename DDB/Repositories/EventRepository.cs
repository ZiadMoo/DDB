using DDB.Entities;
using DDB.Persistence;
using DDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DDB.Repositories;

public class EventRepository(AppDbContext dbContext) : IEventRepository
{
    public Task<Event?> GetByIdAsync(Guid id)
    {
        return dbContext.Events
            .Include(eventEntity => eventEntity.TicketInventory)
            .AsNoTracking()
            .FirstOrDefaultAsync(eventEntity => eventEntity.Id == id);
    }

    public async Task<IReadOnlyList<Event>> GetAllAsync()
    {
        return await dbContext.Events
            .Include(eventEntity => eventEntity.TicketInventory)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(Event eventEntity)
    {
        await dbContext.Events.AddAsync(eventEntity);
    }
}
