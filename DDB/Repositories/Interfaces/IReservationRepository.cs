using DDB.Entities;

namespace DDB.Repositories.Interfaces;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id);

    Task<Reservation?> GetByIdForUpdateAsync(Guid id);

    Task<Reservation?> GetByIdempotencyKeyAsync(Guid idempotencyKey);

    Task AddAsync(Reservation reservation);
}
