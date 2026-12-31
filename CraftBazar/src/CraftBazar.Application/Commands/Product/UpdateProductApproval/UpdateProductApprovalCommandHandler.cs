using System.ComponentModel.DataAnnotations;
using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Infrastructure.Enums;

namespace CraftBazar.Application.Commands.Products.UpdateProductApproval;

public sealed class UpdateProductApprovalCommandHandler
    : ICommandHandler<UpdateProductApprovalCommand, bool>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductApprovalCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(
        UpdateProductApprovalCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(
            command.ProductId, cancellationToken);

        if (product is null || product.IsDeleted)
        {
            throw new NotFoundException("Product not found.");
        }

        if (command.ApprovalStatus != ApprovalStatus.Approved &&
            command.ApprovalStatus != ApprovalStatus.Rejected)
        {
            throw new ValidationException(
                "Product approval status must be Approved or Rejected.");
        }

        product.ApprovalStatus = command.ApprovalStatus;
        product.UpdatedDate = DateTime.UtcNow;

        _productRepository.Update(product);

        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}