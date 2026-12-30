using System.Text.Json.Serialization;

namespace CraftBazar.Application.Commands.Categories.UpdateCategory;

public sealed class UpdateCategoryCommand : ICommand<bool>
{
    [JsonIgnore]
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; } = string.Empty;
}
