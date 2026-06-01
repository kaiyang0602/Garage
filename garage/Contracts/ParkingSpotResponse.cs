using Garage.Domain;

namespace Garage.Contracts;

public sealed record ParkingSpotResponse(
    string SpotId,
    string Floor,
    string Bay,
    string SpotNumber,
    string Status,
    string SpotSize,
    bool HasEvCharger,
    decimal HourlyRate)
{
    public static ParkingSpotResponse FromDomain(ParkingSpot parkingSpot) =>
        new(
            parkingSpot.SpotId,
            parkingSpot.Floor,
            parkingSpot.Bay,
            parkingSpot.SpotNumber,
            parkingSpot.Status.ToString().ToLowerInvariant(),
            parkingSpot.SpotSize.ToString().ToLowerInvariant(),
            parkingSpot.HasEvCharger,
            parkingSpot.HourlyRate);
}