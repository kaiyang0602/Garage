using Garage.Domain;

namespace Garage.Services;

public interface IGarageLayoutService
{
    Floor CreateFloor(string floorName);
    Floor UpdateFloor(string currentFloorName, string newFloorName);
    Bay CreateBay(string floorName, string bayName);
    Bay UpdateBay(string floorName, string currentBayName, string newBayName);
}