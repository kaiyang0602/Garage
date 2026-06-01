using Garage.Data;
using Garage.Data.Entities;
using Garage.Domain;
using Microsoft.EntityFrameworkCore;

namespace Garage.Services;

public sealed class CarTrackingService : ICarTrackingService
{
    private readonly GarageDbContext dbContext;
    private readonly IClock clock;

    public CarTrackingService(GarageDbContext dbContext, IClock clock)
    {
        this.dbContext = dbContext;
        this.clock = clock;
    }

    public ParkingSession CheckInCar(string licensePlateNumber, VehicleSize carSize, bool requiresEvCharging)
    {
        var normalizedLicensePlateNumber = NormalizeLicensePlate(licensePlateNumber);

        if (dbContext.ParkingSessions.Any(session => session.LicensePlateNumber == normalizedLicensePlateNumber && session.CheckOutTimestamp == null))
        {
            throw new GarageOperationException(409, $"Car '{normalizedLicensePlateNumber}' is already checked in.");
        }

        var parkingSpot = dbContext.ParkingSpots
            .Include(candidate => candidate.Bay)
            .ThenInclude(bay => bay.Floor)
            .Where(candidate => candidate.Status == ParkingSpotStatus.Available)
            .Where(candidate => IsCompatible(candidate.SpotSize, carSize))
            .Where(candidate => !requiresEvCharging || candidate.HasEvCharger)
            .OrderBy(candidate => GetSpotSizeRank(candidate.SpotSize))
            .ThenBy(candidate => candidate.Bay.Floor.Name)
            .ThenBy(candidate => candidate.Bay.Name)
            .ThenBy(candidate => candidate.SpotNumber)
            .ThenBy(candidate => candidate.SpotId)
            .FirstOrDefault()
            ?? throw new GarageOperationException(409, "No compatible parking spots were found.");

        parkingSpot.Status = ParkingSpotStatus.Occupied;

        var parkingSession = new ParkingSessionEntity
        {
            LicensePlateNumber = normalizedLicensePlateNumber,
            CheckInTimestamp = clock.UtcNow,
            CarSize = carSize,
            RequiresEvCharging = requiresEvCharging,
            ParkingSpotEntityId = parkingSpot.Id,
        };

        dbContext.ParkingSessions.Add(parkingSession);
        dbContext.SaveChanges();

        return MapParkingSession(parkingSession, parkingSpot.SpotId);
    }

    public ParkingSession CheckOutCar(string licensePlateNumber)
    {
        var normalizedLicensePlateNumber = NormalizeLicensePlate(licensePlateNumber);
        var parkingSession = dbContext.ParkingSessions
            .Include(candidate => candidate.ParkingSpot)
            .SingleOrDefault(candidate => candidate.LicensePlateNumber == normalizedLicensePlateNumber && candidate.CheckOutTimestamp == null)
            ?? throw new GarageOperationException(404, $"Car '{normalizedLicensePlateNumber}' was not found.");

        parkingSession.ParkingSpot.Status = ParkingSpotStatus.Available;
        parkingSession.CheckOutTimestamp = clock.UtcNow;
        parkingSession.TotalFee = CalculateParkingFee(parkingSession.CheckInTimestamp, parkingSession.CheckOutTimestamp.Value, parkingSession.ParkingSpot.HourlyRate);
        dbContext.SaveChanges();

        return MapParkingSession(parkingSession, parkingSession.ParkingSpot.SpotId);
    }

    public ParkingSession FindCarByLicensePlate(string licensePlateNumber)
    {
        var normalizedLicensePlateNumber = NormalizeLicensePlate(licensePlateNumber);
        var parkingSession = dbContext.ParkingSessions
            .AsNoTracking()
            .Include(candidate => candidate.ParkingSpot)
            .Where(candidate => candidate.LicensePlateNumber == normalizedLicensePlateNumber)
            .OrderByDescending(candidate => candidate.CheckInTimestamp)
            .FirstOrDefault()
            ?? throw new GarageOperationException(404, $"Car '{normalizedLicensePlateNumber}' was not found.");

        return MapParkingSession(parkingSession, parkingSession.ParkingSpot.SpotId);
    }

    private static ParkingSession MapParkingSession(ParkingSessionEntity parkingSession, string assignedSpotId) =>
        new(
            parkingSession.LicensePlateNumber,
            assignedSpotId,
            parkingSession.CheckInTimestamp,
            parkingSession.CheckOutTimestamp,
            parkingSession.CarSize,
            parkingSession.RequiresEvCharging,
            parkingSession.TotalFee);

    private static bool IsCompatible(ParkingSpotSize spotSize, VehicleSize vehicleSize) => GetSpotSizeRank(spotSize) >= GetVehicleSizeRank(vehicleSize);

    private static int GetSpotSizeRank(ParkingSpotSize spotSize) => spotSize switch
    {
        ParkingSpotSize.Compact => 0,
        ParkingSpotSize.Standard => 1,
        ParkingSpotSize.Oversized => 2,
        _ => throw new GarageOperationException(400, $"Unsupported spot size '{spotSize}'."),
    };

    private static int GetVehicleSizeRank(VehicleSize vehicleSize) => vehicleSize switch
    {
        VehicleSize.Compact => 0,
        VehicleSize.Standard => 1,
        VehicleSize.Oversized => 2,
        _ => throw new GarageOperationException(400, $"Unsupported vehicle size '{vehicleSize}'."),
    };

    private static decimal CalculateParkingFee(DateTimeOffset checkInTimestamp, DateTimeOffset checkOutTimestamp, decimal hourlyRate)
    {
        var duration = checkOutTimestamp - checkInTimestamp;
        var billableHours = Math.Max(1m, (decimal)Math.Ceiling(duration.TotalHours));
        return decimal.Round(billableHours * hourlyRate, 2, MidpointRounding.AwayFromZero);
    }

    private static string NormalizeLicensePlate(string licensePlateNumber)
    {
        if (!string.IsNullOrWhiteSpace(licensePlateNumber))
        {
            return licensePlateNumber.Trim().ToUpperInvariant();
        }

        throw new GarageOperationException(400, "License plate number is required.");
    }
}