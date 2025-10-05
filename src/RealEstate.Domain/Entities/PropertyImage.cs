using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities;

public class PropertyImage : BaseEntity<string>
{
    public string IdProperty { get; private set; }
    public string File { get; private set; }
    public bool Enabled { get; private set; }

    private Property? _property = null!;
    public Property? Property => _property;

    private PropertyImage() : base()
    {
        IdProperty = string.Empty;
        File = string.Empty;
    }

    public PropertyImage(string id, string idProperty, string file, bool enabled = false)
        : base(id)
    {
        IdProperty = idProperty ?? throw new ArgumentNullException(nameof(idProperty));
        File = file ?? throw new ArgumentNullException(nameof(file));
        Enabled = enabled;
    }

    public void Enable()
    {
        Enabled = true;
        MarkAsUpdated();
    }

    public void Disable()
    {
        Enabled = false;
        MarkAsUpdated();
    }

    public void UpdateFile(string file)
    {
        File = file ?? throw new ArgumentNullException(nameof(file));
        MarkAsUpdated();
    }
}
