using CraftBazar.Infrastructure.Entities.Scaffolded;
using CraftBazar.Infrastructure.Enums;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }

    public int SellerId { get; set; }

    public ApprovalStatus ApprovalStatus { get; set; }
        = ApprovalStatus.Pending;

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Category Category { get; set; } = null!;
}