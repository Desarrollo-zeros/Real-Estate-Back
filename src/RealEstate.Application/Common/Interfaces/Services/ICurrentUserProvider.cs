namespace RealEstate.Application.Common.Interfaces.Services;

public interface ICurrentUserProvider
{
    string? UserId { get; }
    string? UserName { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsInRole(string role);
}
