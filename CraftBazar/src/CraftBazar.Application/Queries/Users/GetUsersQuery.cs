using CraftBazar.Infrastructure.Enums;

public sealed class GetUsersQuery : IQuery<List<UserResponseDto>>
{
    public int? RoleId { get; set; }
    public ApprovalStatus? ApprovalStatus { get; set; }
}