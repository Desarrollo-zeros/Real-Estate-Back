namespace RealEstate.Application.DTOs;

public record PropertyListDto
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Year { get; init; }
    public string IdOwner { get; init; } = string.Empty;
    public List<PropertyImageDto>? Images { get; init; }
}
