namespace RealEstate.Application.DTOs;

public record PropertyDetailDto
{
    public string IdProperty { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string CodeInternal { get; init; } = string.Empty;
    public int Year { get; init; }
    public string IdOwner { get; init; } = string.Empty;
    public List<PropertyImageDto>? Images { get; init; }
    public OwnerDto? Owner { get; init; }
    public IReadOnlyList<PropertyTraceDto> Traces { get; init; } = Array.Empty<PropertyTraceDto>();
}
