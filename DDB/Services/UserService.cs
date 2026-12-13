using DDB.Entities;
using DDB.Persistence;
using DDB.Repositories.Interfaces;
using DDB.Services.Interfaces;

namespace DDB.Services;

public class UserService(IUserRepository userRepository, AppDbContext dbContext) : IUserService
{
    public Task<User?> GetByIdAsync(Guid id)
    {
        return userRepository.GetByIdAsync(id);
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return userRepository.GetByEmailAsync(email);
    }

    public async Task AddAsync(User user)
    {
        await userRepository.AddAsync(user);
        await dbContext.SaveChangesAsync();
    }
}
