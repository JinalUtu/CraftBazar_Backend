using CraftBazar.Infrastructure.Enums;
namespace CraftBazar.Infrastructure.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; }
        = string.Empty;

    public string LastName { get; set; }
        = string.Empty;

    public string Email { get; set; }
        = string.Empty;

    public string PasswordHash { get; set; }
        = string.Empty;

    public int RoleId { get; set; }

    public Role? Role { get; set; }

    public ApprovalStatus ApprovalStatus { get; set; }
}