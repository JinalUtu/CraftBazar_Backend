using CraftBazar.Application.Common.Models.Responses;

public sealed class GetCategoriesQuery : CategoryRequestDto, IQuery<PagedResponse<CategoryResponseDto>>
{
}
