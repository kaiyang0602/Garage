using Garage.Domain;

namespace Garage.Contracts;

public sealed record CarCheckInRequest(
    string LicensePlateNumber,
    string CarSize = "standard",
    bool RequiresEvCharging = false);

public sealed record CarCheckOutRequest(string LicensePlateNumber);

public sealed record CarCheckInResponse(
    string LicensePlateNumber,
    string AssignedSpotId,
    DateTimeOffset CheckInTimestamp,
    string CarSize,
    bool RequiresEvCharging)
{
    public static CarCheckInResponse FromDomain(ParkingSession session) =>
        new(
            session.LicensePlateNumber,
            session.AssignedSpotId,
            session.CheckInTimestamp,
            session.CarSize.ToString().ToLowerInvariant(),
            session.RequiresEvCharging);
}

public sealed record CarCheckOutResponse(
    string LicensePlateNumber,
    string AssignedSpotId,
    DateTimeOffset CheckInTimestamp,
    DateTimeOffset CheckOutTimestamp,
    decimal TotalFee)
{
    public static CarCheckOutResponse FromDomain(ParkingSession session) =>
        new(
            session.LicensePlateNumber,
            session.AssignedSpotId,
            session.CheckInTimestamp,
            session.CheckOutTimestamp ?? session.CheckInTimestamp,
            session.TotalFee ?? 0m);
}

public sealed record CarLookupResponse(
    string LicensePlateNumber,
    string AssignedSpotId,
    string CarSize,
    bool RequiresEvCharging,
    string ParkingStatus,
    DateTimeOffset CheckInTimestamp,
    DateTimeOffset? CheckOutTimestamp,
    decimal? TotalFee)
{
    public static CarLookupResponse FromDomain(ParkingSession session) =>
        new(
            session.LicensePlateNumber,
            session.AssignedSpotId,
            session.CarSize.ToString().ToLowerInvariant(),
            session.RequiresEvCharging,
            session.CheckOutTimestamp is null ? "checked-in" : "checked-out",
            session.CheckInTimestamp,
            session.CheckOutTimestamp,
            session.TotalFee);
}