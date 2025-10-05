using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities;

public class Owner : BaseEntity<string>
{
    public string Name { get; private set; }
    public string Address { get; private set; }
    public string? Photo { get; private set; }
    public DateTime Birthday { get; private set; }

    public List<Property> Properties { get; private set; } = new List<Property> { };

    private Owner() : base()
    {
        Name = string.Empty;
        Address = string.Empty;
    }

    public Owner(string id, string name, string address, DateTime birthday, string? photo = null)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Birthday = birthday;
        Photo = photo;
    }

    public void Update(string name, string address, DateTime birthday, string? photo)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Birthday = birthday;
        Photo = photo;
        MarkAsUpdated();
    }

    public void UpdateDetails(string name, string address, DateTime birthday, string? photo)
    {
        Update(name, address, birthday, photo);
    }

    public void UpdatePhoto(string? photo)
    {
        Photo = photo;
        MarkAsUpdated();
    }

    public void LoadProperties(IEnumerable<Property> properties)
    {
        Properties.Clear();
        Properties.AddRange(properties);
    }
}
