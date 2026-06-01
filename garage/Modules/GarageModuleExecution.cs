using Garage.Domain;
using Garage.Services;

namespace Garage.Modules;

public static class GarageModuleExecution
{
    public static ParkingSpotStatus ParseParkingSpotStatus(string status)
    {
        if (Enum.TryParse<ParkingSpotStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            return parsedStatus;
        }

        throw new GarageOperationException(400, $"Unknown parking spot status '{status}'.");
    }

    public static ParkingSpotSize ParseParkingSpotSize(string spotSize)
    {
        if (Enum.TryParse<ParkingSpotSize>(spotSize, ignoreCase: true, out var parsedSpotSize))
        {
            return parsedSpotSize;
        }

        throw new GarageOperationException(400, $"Unknown parking spot size '{spotSize}'.");
    }

    public static VehicleSize ParseVehicleSize(string vehicleSize)
    {
        if (Enum.TryParse<VehicleSize>(vehicleSize, ignoreCase: true, out var parsedVehicleSize))
        {
            return parsedVehicleSize;
        }

        throw new GarageOperationException(400, $"Unknown vehicle size '{vehicleSize}'.");
    }

    public static IResult HandleGarageOperation(Func<IResult> action)
    {
        try
        {
            return action();
        }
        catch (GarageOperationException exception)
        {
            return Results.Problem(statusCode: exception.StatusCode, title: exception.Message);
        }
    }
}