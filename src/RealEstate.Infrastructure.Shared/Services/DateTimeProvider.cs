using RealEstate.Application.Common.Interfaces.Services;

namespace RealEstate.Infrastructure.Shared.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime Now => DateTime.Now;
}
