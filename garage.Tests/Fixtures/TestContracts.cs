namespace Garage.Tests.Fixtures;

public sealed record CreateFloorRequest(string Floor);

public sealed record UpdateFloorRequest(string Floor);

public sealed record CreateBayRequest(string Bay);

public sealed record UpdateBayRequest(string Bay);

public sealed record CreateParkingSpotRequest(
    string SpotId,
    string Floor,
    string Bay,
    string SpotNumber,
    string SpotSize = "standard",
    bool HasEvCharger = false,
    decimal HourlyRate = 5.0m);

public sealed record UpdateParkingSpotStatusRequest(string Status);

public sealed record ParkingSpotResponse(
    string SpotId,
    string Floor,
    string Bay,
    string SpotNumber,
    string Status,
    string SpotSize,
    bool HasEvCharger,
    decimal HourlyRate);

public sealed record CarCheckInRequest(
    string LicensePlateNumber,
    string CarSize = "standard",
    bool RequiresEvCharging = false);

public sealed record CarCheckInResponse(
    string LicensePlateNumber,
    string AssignedSpotId,
    DateTimeOffset CheckInTimestamp,
    string CarSize,
    bool RequiresEvCharging);

public sealed record CarCheckOutRequest(string LicensePlateNumber);

public sealed record CarCheckOutResponse(
    string LicensePlateNumber,
    string AssignedSpotId,
    DateTimeOffset CheckInTimestamp,
    DateTimeOffset CheckOutTimestamp,
    decimal TotalFee);

public sealed record CarLookupResponse(
    string LicensePlateNumber,
    string AssignedSpotId,
    string CarSize,
    bool RequiresEvCharging,
    string ParkingStatus,
    DateTimeOffset CheckInTimestamp,
    DateTimeOffset? CheckOutTimestamp,
    decimal? TotalFee);