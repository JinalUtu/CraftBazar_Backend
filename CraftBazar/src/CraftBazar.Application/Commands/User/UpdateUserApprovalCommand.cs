using System.Text.Json.Serialization;
using CraftBazar.Infrastructure.Enums;

public sealed class UpdateUserApprovalCommand : ICommand<bool>
{
    [JsonIgnore]
    public int UserId { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; }

}