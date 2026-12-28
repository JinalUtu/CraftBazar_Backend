using CraftBazar.Infrastructure.Entities;

namespace CraftBazar.Application.Repositories;

public interface IUserRepository
{
    // Generic CRUD operations
    // Dapper - Queries
    Task<IEnumerable<User>> GetAllAsync(
    CancellationToken cancellationToken = default);

    Task<User?> GetByIdAsync(
        object id,
        CancellationToken cancellationToken = default);

    // EF Core - Commands
    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default);

    void Update(User user);

    void Delete(User user);

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);

    // User-specific operations
    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default);

}
