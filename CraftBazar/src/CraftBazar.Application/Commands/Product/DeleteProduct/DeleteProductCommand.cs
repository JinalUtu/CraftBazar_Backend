public sealed class DeleteProductCommand : ICommand<bool>
{
    public int ProductId { get; set; }

    public int SellerId { get; set; }

    public bool IsAdmin { get; set; }
}