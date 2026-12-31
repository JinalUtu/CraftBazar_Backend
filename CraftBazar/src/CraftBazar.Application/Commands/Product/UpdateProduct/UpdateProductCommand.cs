using System.Text.Json.Serialization;

public sealed class UpdateProductCommand : ICommand<bool>
{
    [JsonIgnore]
    public int ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }

    [JsonIgnore]
    public int SellerId { get; set; }
}