using DDB.Entities;
using DDB.Persistence;
using DDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DDB.Repositories;

public class ReservationRepository(AppDbContext dbContext) : IReservationRepository
{
    public Task<Reservation?> GetByIdAsync(Guid id)
    {
        return dbContext.Reservations
            .AsNoTracking()
            .FirstOrDefaultAsync(reservation => reservation.Id == id);
    }

    public Task<Reservation?> GetByIdForUpdateAsync(Guid id)
    {
        return dbContext.Reservations
            .AsTracking()
            .FirstOrDefaultAsync(reservation => reservation.Id == id);
    }

    public Task<Reservation?> GetByIdempotencyKeyAsync(Guid idempotencyKey)
    {
        return dbContext.Reservations
            .AsNoTracking()
            .FirstOrDefaultAsync(reservation => reservation.IdempotencyKey == idempotencyKey);
    }

    public async Task AddAsync(Reservation reservation)
    {
        await dbContext.Reservations.AddAsync(reservation);
    }
}
