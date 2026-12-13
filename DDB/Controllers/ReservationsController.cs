using DDB.DTOs;
using DDB.Entities;
using DDB.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DDB.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationsController(
    IReservationService reservationService,
    ILogger<ReservationsController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReservationResponse>> Create(CreateReservationRequest request)
    {
        if (request.UserId == Guid.Empty || request.EventId == Guid.Empty || request.IdempotencyKey == Guid.Empty)
        {
            return BadRequest("UserId, EventId, and IdempotencyKey are required.");
        }

        try
        {
            var reservation = await reservationService.CreateReservationAsync(
                request.UserId,
                request.EventId,
                request.Quantity,
                request.IdempotencyKey);

            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, ToResponse(reservation));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict("The reservation could not be created.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to create reservation.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to create reservation.");
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReservationResponse>> GetById(Guid id)
    {
        try
        {
            var reservation = await reservationService.GetByIdAsync(id);
            return reservation is null ? NotFound() : Ok(ToResponse(reservation));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to retrieve reservation {ReservationId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to retrieve reservation.");
        }
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<ActionResult<ReservationResponse>> Confirm(Guid id)
    {
        try
        {
            var reservation = await reservationService.ConfirmReservationAsync(id);
            return Ok(ToResponse(reservation));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict("The reservation could not be confirmed.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to confirm reservation {ReservationId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to confirm reservation.");
        }
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<ReservationResponse>> Cancel(Guid id)
    {
        try
        {
            var reservation = await reservationService.CancelReservationAsync(id);
            return Ok(ToResponse(reservation));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict("The reservation could not be cancelled.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to cancel reservation {ReservationId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to cancel reservation.");
        }
    }

    private static ReservationResponse ToResponse(Reservation reservation)
    {
        return new ReservationResponse
        {
            Id = reservation.Id,
            UserId = reservation.UserId,
            EventId = reservation.EventId,
            Quantity = reservation.Quantity,
            Status = reservation.Status,
            IdempotencyKey = reservation.IdempotencyKey,
            CreatedAt = reservation.CreatedAt
        };
    }
}
