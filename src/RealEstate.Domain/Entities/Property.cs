using RealEstate.Domain.Common;
using RealEstate.Domain.Events;

namespace RealEstate.Domain.Entities;

public class Property : BaseEntity<string>
{
    public string Name { get; private set; }
    public string Address { get; private set; }
    public decimal Price { get; private set; }
    public string CodeInternal { get; private set; }
    public int Year { get; private set; }
    public string IdOwner { get; private set; }

    private Owner? _owner = null!;

    public Owner? Owner => _owner;

    private readonly List<PropertyImage> _images = new();
    public IReadOnlyCollection<PropertyImage> Images => _images.AsReadOnly();

    private readonly List<PropertyTrace> _traces = new();
    public IReadOnlyCollection<PropertyTrace> Traces => _traces.AsReadOnly();

    private Property() : base()
    {
        Name = string.Empty;
        Address = string.Empty;
        CodeInternal = string.Empty;
        IdOwner = string.Empty;
    }

    public Property(
        string id,
        string name,
        string address,
        decimal price,
        string codeInternal,
        int year,
        string idOwner)
        : base(id)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));

        if (year < 1800 || year > DateTime.UtcNow.Year + 5)
            throw new ArgumentException("Invalid year", nameof(year));

        Name = name ?? throw new ArgumentNullException(nameof(name));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Price = price;
        CodeInternal = codeInternal ?? throw new ArgumentNullException(nameof(codeInternal));
        Year = year;
        IdOwner = idOwner ?? throw new ArgumentNullException(nameof(idOwner));
    }

    public void UpdateDetails(string name, string address, decimal price, int year)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));

        if (year < 1800 || year > DateTime.UtcNow.Year + 5)
            throw new ArgumentException("Invalid year", nameof(year));

        Name = name ?? throw new ArgumentNullException(nameof(name));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Price = price;
        Year = year;
        MarkAsUpdated();
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException("Price cannot be negative", nameof(newPrice));

        Price = newPrice;
        MarkAsUpdated();
    }

    public PropertyImage AddImage(string idPropertyImage, string file, bool enabled = false)
    {
        // Enforce single enabled image rule
        if (enabled)
        {
            foreach (var img in _images.Where(i => i.Enabled))
            {
                img.Disable();
            }
        }

        var image = new PropertyImage(idPropertyImage, Id, file, enabled);
        _images.Add(image);
        MarkAsUpdated();
        return image;
    }

    public void RemoveImage(string imageId)
    {
        var image = _images.FirstOrDefault(i => i.Id == imageId);
        if (image != null)
        {
            _images.Remove(image);
            MarkAsUpdated();
        }
    }

    public void SetEnabledImage(string imageId)
    {
        var targetImage = _images.FirstOrDefault(i => i.Id == imageId);
        if (targetImage == null)
            throw new InvalidOperationException("Image not found");

        // Disable all others
        foreach (var img in _images.Where(i => i.Enabled && i.Id != imageId))
        {
            img.Disable();
        }

        targetImage.Enable();
        MarkAsUpdated();
    }

    public PropertyTrace AddTrace(string idPropertyTrace, DateTime dateSale, string name, decimal value, decimal tax)
    {
        var trace = new PropertyTrace(idPropertyTrace, Id, dateSale, name, value, tax);
        _traces.Add(trace);
        MarkAsUpdated();
        return trace;
    }

    public PropertyImage? GetEnabledImage()
    {
        return _images.FirstOrDefault(i => i.Enabled);
    }

    public void SetImagen(List<PropertyImage> propertyImage) {
        this._images.AddRange(propertyImage);
    }
}
