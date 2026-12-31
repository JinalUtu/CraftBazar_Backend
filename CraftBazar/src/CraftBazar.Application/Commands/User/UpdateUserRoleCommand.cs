using System.Text.Json.Serialization;

public sealed class UpdateUserRoleCommand : ICommand<bool>
{
    [JsonIgnore]
    public int UserId { get; set; }

    public int RoleId { get; set; }
}
