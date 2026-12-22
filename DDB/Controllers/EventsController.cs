using DDB.DTOs;
using DDB.Entities;
using DDB.Services.Interfaces;
using DDB.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DDB.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IEventService eventService, ILogger<EventsController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EventResponse>> Create(CreateEventRequest request)
    {
        if (request.EventDate == default)
        {
            return BadRequest("EventDate is required.");
        }

        var eventEntity = new Event
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Location = request.Location,
            // Convert to UTC for CockroachDB compatibility
            EventDate = request.EventDate.ToUtcForDatabase()
        };

        try
        {
            var createdEvent = await eventService.CreateEventAsync(eventEntity, request.TotalQuantity);
            return CreatedAtAction(nameof(GetById), new { id = createdEvent.Id }, ToResponse(createdEvent));
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict("The event could not be created because it conflicts with existing data.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to create event.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to create event.");
        }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EventResponse>>> GetAll()
    {
        try
        {
            var events = await eventService.GetAllAsync();
            return Ok(events.Select(ToResponse).ToList());
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to retrieve events.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to retrieve events.");
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventResponse>> GetById(Guid id)
    {
        try
        {
            var eventEntity = await eventService.GetByIdAsync(id);
            return eventEntity is null ? NotFound() : Ok(ToResponse(eventEntity));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to retrieve event {EventId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to retrieve event.");
        }
    }

    private static EventResponse ToResponse(Event eventEntity)
    {
        return new EventResponse
        {
            Id = eventEntity.Id,
            Name = eventEntity.Name,
            Location = eventEntity.Location,
            EventDate = eventEntity.EventDate,
            TicketInventory = eventEntity.TicketInventory is null
                ? null
                : new TicketInventoryResponse
                {
                    TotalQuantity = eventEntity.TicketInventory.TotalQuantity,
                    ReservedQuantity = eventEntity.TicketInventory.ReservedQuantity,
                    SoldQuantity = eventEntity.TicketInventory.SoldQuantity
                }
        };
    }
}
