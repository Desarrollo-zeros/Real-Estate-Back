namespace RealEstate.Application.DTOs;

public record OwnerDto
{
    public string IdOwner { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string? Photo { get; init; }
    public DateTime Birthday { get; init; }

    public List<PropertyListDto> Properties { get; set; } = new List<PropertyListDto>();
}
