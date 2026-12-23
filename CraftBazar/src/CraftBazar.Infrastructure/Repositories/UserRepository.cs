
using CraftBazar.Infrastructure.Entities;
using CraftBazar.Application.Repositories;
using CraftBazar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CraftBazar.Infrastructure.Repositories;

public class UserRepository
    : GenericRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(user => user.Role)
            .FirstOrDefaultAsync(
                user => user.Email == email,
                cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            user => user.Email == email,
            cancellationToken);
    }
}
