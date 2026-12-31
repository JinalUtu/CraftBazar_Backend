using CraftBazar.Infrastructure.Entities.Scaffolded;
using CraftBazar.Infrastructure.Enums;

namespace CraftBazar.Application.Commands.Products.AddProduct;

public sealed class AddProductCommandHandler
    : ICommandHandler<AddProductCommand, bool>
{
    private readonly IProductRepository _productRepository;

    public AddProductCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(
        AddProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = command.Name,
            Description = command.Description,
            Price = command.Price,
            StockQuantity = command.StockQuantity,
            ImageUrl = command.ImageUrl,
            CategoryId = command.CategoryId,
            SellerId = command.SellerId,
            ApprovalStatus = ApprovalStatus.Pending,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        };

        await _productRepository.AddAsync(
            product, cancellationToken);

        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}