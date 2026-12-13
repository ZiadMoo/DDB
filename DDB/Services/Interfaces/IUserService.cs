using DDB.Entities;

namespace DDB.Services.Interfaces;

public interface IUserService
{
    Task<User?> GetByIdAsync(Guid id);

    Task<User?> GetByEmailAsync(string email);

    Task AddAsync(User user);
}
