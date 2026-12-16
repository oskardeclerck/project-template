using System.ComponentModel.DataAnnotations;

namespace Application.Shared.Pagination;

public sealed record Pagination
{
    public const int MinPageNumber = 1;
    public const int FirstPageNumber = 1;
    public const int MinPageSize = 1;
    public const int MaxPageSize = 20;
    public const int DefaultPageSize = 20;
    
    public int PageNumber { get; }
    public int PageSize { get; }
    public int Offset { get; }

    public Pagination(int? pageNumber, int? pageSize)
    {
        int effectivePageNumber = pageNumber ?? FirstPageNumber;
        int effectivePageSize = pageSize ?? DefaultPageSize;

        if (effectivePageNumber < MinPageNumber)
        {
            throw new ValidationException($"{nameof(PageNumber)} must be at least {MinPageNumber}.");
        }

        if (effectivePageSize is < MinPageSize or > MaxPageSize)
        {
            throw new ValidationException($"{nameof(PageSize)} must be between {MinPageSize} and {MaxPageSize}.");
        }

        long offset = (long)(effectivePageNumber - 1) * effectivePageSize;

        PageNumber = effectivePageNumber;
        PageSize = effectivePageSize;
        Offset = (int)Math.Min(offset, int.MaxValue);
    }
}
