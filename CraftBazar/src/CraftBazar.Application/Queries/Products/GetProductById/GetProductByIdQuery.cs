public sealed class GetProductByIdQuery
    : IQuery<ProductResponseDto>
{
    public int ProductId { get; set; }
    public int? SellerId { get; set; }
}