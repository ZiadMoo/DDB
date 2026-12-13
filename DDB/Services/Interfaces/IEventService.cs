using DDB.Entities;

namespace DDB.Services.Interfaces;

public interface IEventService
{
    Task<Event?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<Event>> GetAllAsync();

    Task<Event> CreateEventAsync(Event eventEntity, int totalQuantity);
}
