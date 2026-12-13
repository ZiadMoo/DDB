using DDB.Entities;

namespace DDB.Services.Interfaces;

public interface IReservationService
{
    Task<Reservation?> GetByIdAsync(Guid id);

    Task<Reservation?> GetByIdempotencyKeyAsync(Guid idempotencyKey);

    Task<Reservation> CreateReservationAsync(Guid userId, Guid eventId, int quantity, Guid idempotencyKey);

    Task<Reservation> ConfirmReservationAsync(Guid reservationId);

    Task<Reservation> CancelReservationAsync(Guid reservationId);
}
