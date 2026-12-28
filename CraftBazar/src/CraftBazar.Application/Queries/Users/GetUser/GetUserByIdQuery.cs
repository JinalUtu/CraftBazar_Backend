using System.Text.Json.Serialization;
using CraftBazar.Application.Users.DTOs;

public sealed class GetUserByIdQuery : IQuery<UserResponseDto>
{
    [JsonIgnore]
    public int UserId { get; set; }
}