using CraftBazar.Infrastructure.Enums;
using CraftBazar.Application.Users.DTOs;

public sealed class GetUsersQuery : IQuery<List<UserResponseDto>>
{
    public int? RoleId { get; set; }
    public ApprovalStatus? ApprovalStatus { get; set; }
}