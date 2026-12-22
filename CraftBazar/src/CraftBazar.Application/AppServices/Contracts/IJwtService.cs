namespace CraftBazar.Application.AppServices.Contracts;

public interface IJwtService
{
    string GenerateToken(
        int userId,
        string email,
        string role);
}