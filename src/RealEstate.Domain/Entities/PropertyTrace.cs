using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities;

public class PropertyTrace : BaseEntity<string>
{
    public string IdProperty { get; private set; }
    public DateTime DateSale { get; private set; }
    public string Name { get; private set; }
    public decimal Value { get; private set; }
    public decimal Tax { get; private set; }

    private Property? _property = null!;
    public Property? Property => _property;

    private PropertyTrace() : base()
    {
        IdProperty = string.Empty;
        Name = string.Empty;
    }

    public PropertyTrace(
        string id,
        string idProperty,
        DateTime dateSale,
        string name,
        decimal value,
        decimal tax)
        : base(id)
    {
        if (value < 0)
            throw new ArgumentException("Value cannot be negative", nameof(value));

        if (tax < 0)
            throw new ArgumentException("Tax cannot be negative", nameof(tax));

        IdProperty = idProperty ?? throw new ArgumentNullException(nameof(idProperty));
        DateSale = dateSale;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Value = value;
        Tax = tax;
    }

    public void UpdateDetails(DateTime dateSale, string name, decimal value, decimal tax)
    {
        if (value < 0)
            throw new ArgumentException("Value cannot be negative", nameof(value));

        if (tax < 0)
            throw new ArgumentException("Tax cannot be negative", nameof(tax));

        DateSale = dateSale;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Value = value;
        Tax = tax;
        MarkAsUpdated();
    }

    public void LoadProperty(Property? property)
    {
        _property = property;
    }
}
