using CraftBazar.Infrastructure.Enums;

public sealed class UpdateUserApprovalCommand : ICommand<bool>
{
    public int UserId { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; }

}