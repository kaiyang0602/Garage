using Garage.Data;
using Garage.Data.Entities;
using Garage.Domain;
using Microsoft.EntityFrameworkCore;

namespace Garage.Services;

public sealed class GarageLayoutService : IGarageLayoutService
{
    private readonly GarageDbContext dbContext;

    public GarageLayoutService(GarageDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Floor CreateFloor(string floorName)
    {
        var normalizedFloorName = NormalizeValue(floorName, "Floor");

        if (dbContext.Floors.Any(floor => floor.Name == normalizedFloorName))
        {
            throw new GarageOperationException(409, $"Floor '{normalizedFloorName}' already exists.");
        }

        var floor = new FloorEntity { Name = normalizedFloorName };
        dbContext.Floors.Add(floor);
        dbContext.SaveChanges();

        return new Floor(floor.Name);
    }

    public Floor UpdateFloor(string currentFloorName, string newFloorName)
    {
        var existingFloorName = NormalizeValue(currentFloorName, "Floor");
        var replacementFloorName = NormalizeValue(newFloorName, "Floor");
        var floor = dbContext.Floors.SingleOrDefault(candidate => candidate.Name == existingFloorName)
            ?? throw new GarageOperationException(404, $"Floor '{existingFloorName}' was not found.");

        if (!existingFloorName.Equals(replacementFloorName, StringComparison.OrdinalIgnoreCase)
            && dbContext.Floors.Any(candidate => candidate.Name == replacementFloorName))
        {
            throw new GarageOperationException(409, $"Floor '{replacementFloorName}' already exists.");
        }

        floor.Name = replacementFloorName;
        dbContext.SaveChanges();

        return new Floor(floor.Name);
    }

    public Bay CreateBay(string floorName, string bayName)
    {
        var normalizedFloorName = NormalizeValue(floorName, "Floor");
        var normalizedBayName = NormalizeValue(bayName, "Bay");
        var floor = dbContext.Floors.Include(candidate => candidate.Bays).SingleOrDefault(candidate => candidate.Name == normalizedFloorName)
            ?? throw new GarageOperationException(404, $"Floor '{normalizedFloorName}' was not found.");

        if (floor.Bays.Any(candidate => candidate.Name == normalizedBayName))
        {
            throw new GarageOperationException(409, $"Bay '{normalizedBayName}' already exists on floor '{normalizedFloorName}'.");
        }

        var bay = new BayEntity { Name = normalizedBayName, FloorEntityId = floor.Id };
        dbContext.Bays.Add(bay);
        dbContext.SaveChanges();

        return new Bay(bay.Name);
    }

    public Bay UpdateBay(string floorName, string currentBayName, string newBayName)
    {
        var normalizedFloorName = NormalizeValue(floorName, "Floor");
        var normalizedCurrentBayName = NormalizeValue(currentBayName, "Bay");
        var normalizedNewBayName = NormalizeValue(newBayName, "Bay");
        var bay = dbContext.Bays.Include(candidate => candidate.Floor)
            .SingleOrDefault(candidate => candidate.Name == normalizedCurrentBayName && candidate.Floor.Name == normalizedFloorName)
            ?? throw new GarageOperationException(404, $"Bay '{normalizedCurrentBayName}' was not found on floor '{normalizedFloorName}'.");

        if (!normalizedCurrentBayName.Equals(normalizedNewBayName, StringComparison.OrdinalIgnoreCase)
            && dbContext.Bays.Include(candidate => candidate.Floor).Any(candidate => candidate.Name == normalizedNewBayName && candidate.Floor.Name == normalizedFloorName))
        {
            throw new GarageOperationException(409, $"Bay '{normalizedNewBayName}' already exists on floor '{normalizedFloorName}'.");
        }

        bay.Name = normalizedNewBayName;
        dbContext.SaveChanges();

        return new Bay(bay.Name);
    }

    private static string NormalizeValue(string value, string fieldName)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value.Trim();
        }

        throw new GarageOperationException(400, $"{fieldName} is required.");
    }
}