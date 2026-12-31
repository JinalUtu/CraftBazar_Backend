using System.Text.Json.Serialization;
using CraftBazar.Infrastructure.Enums;

public sealed class UpdateProductApprovalCommand : ICommand<bool>
{
    [JsonIgnore]
    public int ProductId { get; set; }

    public ApprovalStatus ApprovalStatus { get; set; }
}