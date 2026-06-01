namespace Garage.Services;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}