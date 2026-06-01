using Garage.Domain;

namespace Garage.Data.Entities;

public sealed class ParkingSessionEntity
{
    public int Id { get; set; }

    public string LicensePlateNumber { get; set; } = string.Empty;

    public DateTimeOffset CheckInTimestamp { get; set; }

    public DateTimeOffset? CheckOutTimestamp { get; set; }

    public VehicleSize CarSize { get; set; }

    public bool RequiresEvCharging { get; set; }

    public decimal? TotalFee { get; set; }

    public int ParkingSpotEntityId { get; set; }

    public ParkingSpotEntity ParkingSpot { get; set; } = null!;
}