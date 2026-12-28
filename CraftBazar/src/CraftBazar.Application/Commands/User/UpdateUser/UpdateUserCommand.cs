using System.Text.Json.Serialization;

public sealed class UpdateUserCommand : ICommand<bool>
{
    [JsonIgnore]
    public int UserId { get; set; }

    public string? FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string? Password { get; set; } = string.Empty;
    public int? RoleId { get; set; }
}