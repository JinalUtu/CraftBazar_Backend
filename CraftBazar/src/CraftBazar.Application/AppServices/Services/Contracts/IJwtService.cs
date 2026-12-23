using CraftBazar.Infrastructure.Entities;

namespace CraftBazar.Application.AppServices.Contracts;

public interface IJwtService
{
    string GenerateToken(
        User user);
}