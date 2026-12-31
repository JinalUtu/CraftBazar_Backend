using CraftBazar.Application.Common.Exceptions;

namespace CraftBazar.Application.Commands.Products.UpdateProduct;

public sealed class UpdateProductCommandHandler
    : ICommandHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(
            command.ProductId, cancellationToken);

        if (product is null || product.IsDeleted)
        {
            throw new NotFoundException("Product not found.");
        }

        if (product.SellerId != command.SellerId)
        {
            throw new ForbiddenException(
                "You don't have permission to update this product.");
        }

        product.Name = command.Name;
        product.Description = command.Description;
        product.Price = command.Price;
        product.StockQuantity = command.StockQuantity;
        product.ImageUrl = command.ImageUrl;
        product.CategoryId = command.CategoryId;
        product.UpdatedDate = DateTime.UtcNow;

        _productRepository.Update(product);

        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}