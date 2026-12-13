using DDB.DTOs;
using DDB.Entities;
using DDB.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DDB.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService userService, ILogger<UsersController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest request)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email
        };

        try
        {
            await userService.AddAsync(user);
        }
        catch (DbUpdateException)
        {
            return Conflict("A user with the supplied email already exists.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to create user.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to create user.");
        }

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ToResponse(user));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(Guid id)
    {
        try
        {
            var user = await userService.GetByIdAsync(id);
            return user is null ? NotFound() : Ok(ToResponse(user));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to retrieve user {UserId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unable to retrieve user.");
        }
    }

    private static UserResponse ToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }
}
