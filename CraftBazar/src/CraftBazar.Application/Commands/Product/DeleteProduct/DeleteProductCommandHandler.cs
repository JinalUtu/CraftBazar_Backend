using CraftBazar.Application.Common.Exceptions;

namespace CraftBazar.Application.Commands.Products.DeleteProduct;

public sealed class DeleteProductCommandHandler
    : ICommandHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _productRepository;

    public DeleteProductCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(
        DeleteProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(
            command.ProductId, cancellationToken);

        if (product is null || product.IsDeleted)
        {
            throw new NotFoundException("Product not found.");
        }

        if (!command.IsAdmin && product.SellerId != command.SellerId)
        {
            throw new ForbiddenException(
                "You don't have permission to delete this product.");
        }

        product.IsDeleted = true;
        product.UpdatedDate = DateTime.UtcNow;

        _productRepository.Update(product);

        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}