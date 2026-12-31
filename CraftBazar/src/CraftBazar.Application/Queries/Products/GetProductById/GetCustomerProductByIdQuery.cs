
namespace CraftBazar.Application.Queries.Products.GetCustomerProductById;

public sealed class GetCustomerProductByIdQuery : IQuery<CustomerProductResponseDto>
{
    public int ProductId { get; set; }
}