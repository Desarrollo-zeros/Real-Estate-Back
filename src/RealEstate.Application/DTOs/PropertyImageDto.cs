namespace RealEstate.Application.DTOs;

public record PropertyImageDto
{
    public string IdPropertyImage { get; init; } = string.Empty;
    public string IdProperty { get; init; } = string.Empty;
    public string File { get; init; } = string.Empty;
    public bool Enabled { get; init; }
}
