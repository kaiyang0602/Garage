using Garage.Domain;

namespace Garage.Services;

public interface ICarTrackingService
{
    ParkingSession CheckInCar(string licensePlateNumber, VehicleSize carSize, bool requiresEvCharging);
    ParkingSession CheckOutCar(string licensePlateNumber);
    ParkingSession FindCarByLicensePlate(string licensePlateNumber);
}