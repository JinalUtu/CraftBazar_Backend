using System.ComponentModel.DataAnnotations;

public class BaseQueryPagination
{
    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    [Range(1, int.MaxValue,
        ErrorMessage = "Page number must be greater than or equal to 1.")]
    public int PageNumber { get; set; } = DefaultPageNumber;

    [Range(1, MaxPageSize,
        ErrorMessage = "Page size must be between 1 and 50.")]
    public int PageSize { get; set; } = DefaultPageSize;

}