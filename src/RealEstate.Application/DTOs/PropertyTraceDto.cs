namespace RealEstate.Application.DTOs;

public record PropertyTraceDto
{
    public string Id { get; init; } = string.Empty;
    public string IdPropertyTrace { get; init; } = string.Empty;
    public string IdProperty { get; init; } = string.Empty;
    public DateTime DateSale { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Value { get; init; }
    public decimal Tax { get; init; }
    public string? PropertyName { get; init; }
    public string? PropertyAddress { get; init; }

}
