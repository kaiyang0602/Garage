namespace Garage.Data.Entities;

public sealed class BayEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int FloorEntityId { get; set; }

    public FloorEntity Floor { get; set; } = null!;

    public List<ParkingSpotEntity> ParkingSpots { get; set; } = [];
}