using Garage.Domain;

namespace Garage.Data.Entities;

public sealed class ParkingSpotEntity
{
    public int Id { get; set; }

    public string SpotId { get; set; } = string.Empty;

    public string SpotNumber { get; set; } = string.Empty;

    public ParkingSpotStatus Status { get; set; }

    public ParkingSpotSize SpotSize { get; set; }

    public bool HasEvCharger { get; set; }

    public decimal HourlyRate { get; set; }

    public int BayEntityId { get; set; }

    public BayEntity Bay { get; set; } = null!;

    public List<ParkingSessionEntity> ParkingSessions { get; set; } = [];
}