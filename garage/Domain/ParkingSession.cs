namespace Garage.Domain;

public sealed record ParkingSession(
    string LicensePlateNumber,
    string AssignedSpotId,
    DateTimeOffset CheckInTimestamp,
    DateTimeOffset? CheckOutTimestamp,
    VehicleSize CarSize,
    bool RequiresEvCharging,
    decimal? TotalFee);