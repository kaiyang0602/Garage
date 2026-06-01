using Garage.Data;
using Garage.Data.Entities;
using Garage.Domain;
using Microsoft.EntityFrameworkCore;

namespace Garage.Services;

public sealed class ParkingSpotManagementService : IParkingSpotManagementService
{
    private readonly GarageDbContext dbContext;

    public ParkingSpotManagementService(GarageDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public ParkingSpot CreateParkingSpot(string spotId, string floorName, string bayName, string spotNumber, ParkingSpotSize spotSize, bool hasEvCharger, decimal hourlyRate)
    {
        var normalizedSpotId = NormalizeValue(spotId, "Spot ID");
        var normalizedFloorName = NormalizeValue(floorName, "Floor");
        var normalizedBayName = NormalizeValue(bayName, "Bay");
        var normalizedSpotNumber = NormalizeValue(spotNumber, "Spot number");
        var bay = dbContext.Bays.Include(candidate => candidate.Floor)
            .SingleOrDefault(candidate => candidate.Name == normalizedBayName && candidate.Floor.Name == normalizedFloorName)
            ?? throw new GarageOperationException(404, $"Bay '{normalizedBayName}' was not found on floor '{normalizedFloorName}'.");

        if (dbContext.ParkingSpots.Any(candidate => candidate.SpotId == normalizedSpotId))
        {
            throw new GarageOperationException(409, $"Parking spot '{normalizedSpotId}' already exists.");
        }

        var parkingSpot = new ParkingSpotEntity
        {
            SpotId = normalizedSpotId,
            SpotNumber = normalizedSpotNumber,
            Status = ParkingSpotStatus.Available,
            SpotSize = spotSize,
            HasEvCharger = hasEvCharger,
            HourlyRate = hourlyRate,
            BayEntityId = bay.Id,
        };

        dbContext.ParkingSpots.Add(parkingSpot);
        dbContext.SaveChanges();

        return MapParkingSpot(parkingSpot, bay.Name, bay.Floor.Name);
    }

    public IReadOnlyList<ParkingSpot> GetParkingSpots() => dbContext.ParkingSpots
        .AsNoTracking()
        .Include(parkingSpot => parkingSpot.Bay)
        .ThenInclude(bay => bay.Floor)
        .OrderBy(parkingSpot => parkingSpot.Bay.Floor.Name)
        .ThenBy(parkingSpot => parkingSpot.Bay.Name)
        .ThenBy(parkingSpot => parkingSpot.SpotNumber)
        .ThenBy(parkingSpot => parkingSpot.SpotId)
        .Select(parkingSpot => MapParkingSpot(parkingSpot, parkingSpot.Bay.Name, parkingSpot.Bay.Floor.Name))
        .ToList();

    public IReadOnlyList<ParkingSpot> GetAvailableParkingSpots() => dbContext.ParkingSpots
        .AsNoTracking()
        .Include(parkingSpot => parkingSpot.Bay)
        .ThenInclude(bay => bay.Floor)
        .Where(parkingSpot => parkingSpot.Status == ParkingSpotStatus.Available)
        .OrderBy(parkingSpot => parkingSpot.Bay.Floor.Name)
        .ThenBy(parkingSpot => parkingSpot.Bay.Name)
        .ThenBy(parkingSpot => parkingSpot.SpotNumber)
        .ThenBy(parkingSpot => parkingSpot.SpotId)
        .Select(parkingSpot => MapParkingSpot(parkingSpot, parkingSpot.Bay.Name, parkingSpot.Bay.Floor.Name))
        .ToList();

    public ParkingSpot UpdateParkingSpotStatus(string spotId, ParkingSpotStatus status)
    {
        var normalizedSpotId = NormalizeValue(spotId, "Spot ID");
        var parkingSpot = dbContext.ParkingSpots.Include(candidate => candidate.Bay)
            .ThenInclude(bay => bay.Floor)
            .SingleOrDefault(candidate => candidate.SpotId == normalizedSpotId)
            ?? throw new GarageOperationException(404, $"Parking spot '{normalizedSpotId}' was not found.");

        if (status == ParkingSpotStatus.Available && dbContext.ParkingSessions.Any(session => session.ParkingSpotEntityId == parkingSpot.Id && session.CheckOutTimestamp == null))
        {
            throw new GarageOperationException(409, $"Parking spot '{normalizedSpotId}' is assigned to an active car and cannot be freed manually.");
        }

        parkingSpot.Status = status;
        dbContext.SaveChanges();

        return MapParkingSpot(parkingSpot, parkingSpot.Bay.Name, parkingSpot.Bay.Floor.Name);
    }

    private static ParkingSpot MapParkingSpot(ParkingSpotEntity parkingSpot, string bayName, string floorName) =>
        new(
            parkingSpot.SpotId,
            floorName,
            bayName,
            parkingSpot.SpotNumber,
            parkingSpot.Status,
            parkingSpot.SpotSize,
            parkingSpot.HasEvCharger,
            parkingSpot.HourlyRate);

    private static string NormalizeValue(string value, string fieldName)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value.Trim();
        }

        throw new GarageOperationException(400, $"{fieldName} is required.");
    }
}