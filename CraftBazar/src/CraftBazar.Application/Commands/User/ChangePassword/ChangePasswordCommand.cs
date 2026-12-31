using System.Text.Json.Serialization;

public sealed class ChangePasswordCommand : ICommand<bool>
{
    [JsonIgnore]
    public int UserId { get; set; }

    public string CurrentPassword { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;
}
