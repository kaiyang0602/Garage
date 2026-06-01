using Garage.Data.Entities;
using Garage.Domain;

namespace Garage.Data;

public static class GarageDbSeeder
{
    public static void Seed(GarageDbContext dbContext)
    {
        if (dbContext.Floors.Any())
        {
            return;
        }

        var floor = new FloorEntity { Name = "F1" };
        var bay = new BayEntity { Name = "A", Floor = floor };

        dbContext.ParkingSpots.AddRange(
            new ParkingSpotEntity
            {
                SpotId = "S1",
                SpotNumber = "001",
                Status = ParkingSpotStatus.Available,
                SpotSize = ParkingSpotSize.Standard,
                HasEvCharger = false,
                HourlyRate = 5.0m,
                Bay = bay,
            },
            new ParkingSpotEntity
            {
                SpotId = "S2",
                SpotNumber = "002",
                Status = ParkingSpotStatus.Available,
                SpotSize = ParkingSpotSize.Oversized,
                HasEvCharger = true,
                HourlyRate = 10.0m,
                Bay = bay,
            });

        dbContext.SaveChanges();
    }
}