using DDB.Entities;
using DDB.Persistence;
using DDB.Repositories.Interfaces;
using DDB.Services.Interfaces;

namespace DDB.Services;

public class EventService(
    IEventRepository eventRepository,
    ITicketInventoryRepository ticketInventoryRepository,
    AppDbContext dbContext) : IEventService
{
    public Task<Event?> GetByIdAsync(Guid id)
    {
        return eventRepository.GetByIdAsync(id);
    }

    public Task<IReadOnlyList<Event>> GetAllAsync()
    {
        return eventRepository.GetAllAsync();
    }

    public async Task<Event> CreateEventAsync(Event eventEntity, int totalQuantity)
    {
        if (totalQuantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalQuantity), "Total quantity must be greater than zero.");
        }

        eventEntity.Id = eventEntity.Id == Guid.Empty ? Guid.NewGuid() : eventEntity.Id;

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            await eventRepository.AddAsync(eventEntity);
            var inventory = new TicketInventory
            {
                EventId = eventEntity.Id,
                TotalQuantity = totalQuantity,
                ReservedQuantity = 0,
                SoldQuantity = 0
            };

            eventEntity.TicketInventory = inventory;
            await ticketInventoryRepository.AddAsync(inventory);

            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return eventEntity;
        }
        catch
        {
            await transaction.RollbackAsync();
            dbContext.ChangeTracker.Clear();
            throw;
        }
    }
}
