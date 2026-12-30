using System.Text.Json.Serialization;

namespace CraftBazar.Application.Queries.Categories.GetCategoryById;

public sealed class GetCategoryByIdQuery : IQuery<CategoryResponseDto>
{
    [JsonIgnore]
    public int CategoryId { get; set; }
}
