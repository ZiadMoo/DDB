using DDB.Entities;

namespace DDB.Repositories.Interfaces;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<Event>> GetAllAsync();

    Task AddAsync(Event eventEntity);
}
