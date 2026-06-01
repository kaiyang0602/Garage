using Garage.Domain;

namespace Garage.Services;

public interface IParkingSpotManagementService
{
    ParkingSpot CreateParkingSpot(string spotId, string floorName, string bayName, string spotNumber, ParkingSpotSize spotSize, bool hasEvCharger, decimal hourlyRate);
    IReadOnlyList<ParkingSpot> GetParkingSpots();
    IReadOnlyList<ParkingSpot> GetAvailableParkingSpots();
    ParkingSpot UpdateParkingSpotStatus(string spotId, ParkingSpotStatus status);
}