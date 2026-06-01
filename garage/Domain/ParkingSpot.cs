namespace Garage.Domain;

public sealed record ParkingSpot(
    string SpotId,
    string Floor,
    string Bay,
    string SpotNumber,
    ParkingSpotStatus Status,
    ParkingSpotSize SpotSize,
    bool HasEvCharger,
    decimal HourlyRate);