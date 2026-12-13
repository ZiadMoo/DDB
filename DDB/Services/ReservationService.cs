using DDB.Entities;
using System.Data;
using DDB.Persistence;
using DDB.Repositories.Interfaces;
using DDB.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace DDB.Services;

public class ReservationService(
    IReservationRepository reservationRepository,
    IUserRepository userRepository,
    IEventRepository eventRepository,
    ITicketInventoryRepository ticketInventoryRepository,
    AppDbContext dbContext) : IReservationService
{
    private const string PendingStatus = "Pending";
    private const string ConfirmedStatus = "Confirmed";
    private const string CancelledStatus = "Cancelled";
    private const int MaxTransactionAttempts = 3;

    public Task<Reservation?> GetByIdAsync(Guid id)
    {
        return reservationRepository.GetByIdAsync(id);
    }

    public Task<Reservation?> GetByIdempotencyKeyAsync(Guid idempotencyKey)
    {
        return reservationRepository.GetByIdempotencyKeyAsync(idempotencyKey);
    }

    public async Task<Reservation> CreateReservationAsync(
        Guid userId,
        Guid eventId,
        int quantity,
        Guid idempotencyKey)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        for (var attempt = 1; attempt <= MaxTransactionAttempts; attempt++)
        {
            dbContext.ChangeTracker.Clear();
            await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var existingReservation = await reservationRepository.GetByIdempotencyKeyAsync(idempotencyKey);
                if (existingReservation is not null)
                {
                    await transaction.CommitAsync();
                    return existingReservation;
                }

                if (await userRepository.GetByIdAsync(userId) is null)
                {
                    throw new KeyNotFoundException($"User '{userId}' was not found.");
                }

                if (await eventRepository.GetByIdAsync(eventId) is null)
                {
                    throw new KeyNotFoundException($"Event '{eventId}' was not found.");
                }

                var inventory = await ticketInventoryRepository.GetByEventIdForUpdateAsync(eventId)
                    ?? throw new InvalidOperationException($"Ticket inventory for event '{eventId}' was not found.");

                EnsureInventoryInvariant(inventory);

                var availableQuantity = (long)inventory.TotalQuantity
                    - inventory.ReservedQuantity
                    - inventory.SoldQuantity;

                if (availableQuantity < quantity)
                {
                    throw new InvalidOperationException("Insufficient tickets are available.");
                }

                inventory.ReservedQuantity += quantity;

                var reservation = new Reservation
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    EventId = eventId,
                    Quantity = quantity,
                    Status = PendingStatus,
                    IdempotencyKey = idempotencyKey,
                    CreatedAt = DateTimeOffset.UtcNow
                };

                await reservationRepository.AddAsync(reservation);
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return reservation;
            }
            catch (Exception exception) when (IsSerializationFailure(exception))
            {
                await RollbackAndClearAsync(transaction, exception);

                if (attempt == MaxTransactionAttempts)
                {
                    throw;
                }

                await Task.Delay(TimeSpan.FromMilliseconds(50 * attempt));
            }
            catch (Exception exception) when (IsUniqueViolation(exception))
            {
                await RollbackAndClearAsync(transaction, exception);
                await transaction.DisposeAsync();

                var existingReservation = await reservationRepository.GetByIdempotencyKeyAsync(idempotencyKey);
                if (existingReservation is not null)
                {
                    return existingReservation;
                }

                throw;
            }
            catch
            {
                await RollbackAndClearAsync(transaction, originalException: null);
                throw;
            }
        }

        throw new InvalidOperationException("The reservation transaction could not be completed.");
    }

    public Task<Reservation> ConfirmReservationAsync(Guid reservationId)
    {
        return UpdateReservationStatusAsync(reservationId, ConfirmedStatus);
    }

    public Task<Reservation> CancelReservationAsync(Guid reservationId)
    {
        return UpdateReservationStatusAsync(reservationId, CancelledStatus);
    }

    private Task<Reservation> UpdateReservationStatusAsync(Guid reservationId, string targetStatus)
    {
        return ExecuteSerializableTransactionAsync(async () =>
        {
            var reservation = await reservationRepository.GetByIdForUpdateAsync(reservationId)
                ?? throw new KeyNotFoundException($"Reservation '{reservationId}' was not found.");

            if (reservation.Status != PendingStatus)
            {
                throw new InvalidOperationException("Only pending reservations can be confirmed or cancelled.");
            }

            var inventory = await ticketInventoryRepository.GetByEventIdForUpdateAsync(reservation.EventId)
                ?? throw new InvalidOperationException($"Ticket inventory for event '{reservation.EventId}' was not found.");

            EnsureInventoryInvariant(inventory);

            if (inventory.ReservedQuantity < reservation.Quantity)
            {
                throw new InvalidOperationException("Reserved inventory is lower than the reservation quantity.");
            }

            inventory.ReservedQuantity -= reservation.Quantity;

            if (targetStatus == ConfirmedStatus)
            {
                inventory.SoldQuantity += reservation.Quantity;
            }

            reservation.Status = targetStatus;
            return reservation;
        });
    }

    private async Task<T> ExecuteSerializableTransactionAsync<T>(Func<Task<T>> operation)
    {
        for (var attempt = 1; attempt <= MaxTransactionAttempts; attempt++)
        {
            dbContext.ChangeTracker.Clear();
            await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var result = await operation();
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return result;
            }
            catch (Exception exception) when (IsSerializationFailure(exception))
            {
                await RollbackAndClearAsync(transaction, exception);

                if (attempt == MaxTransactionAttempts)
                {
                    throw;
                }

                await Task.Delay(TimeSpan.FromMilliseconds(50 * attempt));
            }
            catch
            {
                await RollbackAndClearAsync(transaction, originalException: null);
                throw;
            }
        }

        throw new InvalidOperationException("The transaction could not be completed.");
    }

    private static bool IsSerializationFailure(Exception exception)
    {
        return HasPostgresState(exception, "40001");
    }

    private static bool IsUniqueViolation(Exception exception)
    {
        return HasPostgresState(exception, "23505");
    }

    private static void EnsureInventoryInvariant(TicketInventory inventory)
    {
        if (inventory.TotalQuantity < 0
            || inventory.ReservedQuantity < 0
            || inventory.SoldQuantity < 0
            || (long)inventory.ReservedQuantity + inventory.SoldQuantity > inventory.TotalQuantity)
        {
            throw new InvalidOperationException("Ticket inventory contains invalid quantities.");
        }
    }

    private async Task RollbackAndClearAsync(IDbContextTransaction transaction, Exception? originalException)
    {
        try
        {
            await transaction.RollbackAsync();
        }
        catch (Exception rollbackException) when (originalException is not null)
        {
            throw new AggregateException(
                "The transaction rollback failed after the original database error.",
                originalException,
                rollbackException);
        }
        finally
        {
            dbContext.ChangeTracker.Clear();
        }
    }

    private static bool HasPostgresState(Exception exception, string sqlState)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException postgresException && postgresException.SqlState == sqlState)
            {
                return true;
            }
        }

        return false;
    }
}
