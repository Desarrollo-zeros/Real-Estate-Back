using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities;

public class User : BaseEntity<string>
{
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Name { get; private set; }
    public List<string> Roles { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    private User() : base()
    {
        Username = string.Empty;
        Email = string.Empty;
        PasswordHash = string.Empty;
        Name = string.Empty;
        Roles = new List<string>();
    }

    public User(
        string id,
        string username,
        string email,
        string passwordHash,
        string name,
        List<string> roles)
        : base(id)
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Roles = roles ?? new List<string>();
        IsActive = true;
    }

    public void UpdatePassword(string passwordHash)
    {
        PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
        MarkAsUpdated();
    }

    public void UpdateProfile(string name, string email)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        MarkAsUpdated();
    }

    public void UpdateRoles(List<string> roles)
    {
        Roles = roles ?? new List<string>();
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        MarkAsUpdated();
    }

    public bool HasRole(string role)
    {
        return Roles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    public bool HasAnyRole(params string[] roles)
    {
        return roles.Any(role => HasRole(role));
    }
}
