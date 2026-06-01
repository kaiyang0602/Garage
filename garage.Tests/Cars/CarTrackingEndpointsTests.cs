using System.Net;
using System.Net.Http.Json;
using Garage.Tests.Fixtures;
using Xunit;

namespace Garage.Tests.Cars;

public class CarTrackingEndpointsTests
{
    [Fact]
    public async Task CheckInAssignsFirstAvailableSpotAndReturnsTimestamp()
    {
        var clock = new MutableClock(new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero));
        using var factory = new GarageApiFactory(clock);
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S2", "F1", "A", "002"));

        var response = await client.PostAsJsonAsync("/cars/check-in", new CarCheckInRequest("ABC123"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var checkIn = await response.Content.ReadFromJsonAsync<CarCheckInResponse>();
        var availableSpotsResponse = await client.GetAsync("/parking-spots/available");
        var availableSpots = await availableSpotsResponse.Content.ReadFromJsonAsync<List<ParkingSpotResponse>>();

        Assert.NotNull(checkIn);
        Assert.Equal("ABC123", checkIn.LicensePlateNumber);
        Assert.Equal("S1", checkIn.AssignedSpotId);
        Assert.Equal(clock.UtcNow, checkIn.CheckInTimestamp);
        Assert.NotNull(availableSpots);
        Assert.Single(availableSpots);
        Assert.Equal("S2", availableSpots[0].SpotId);
    }

    [Fact]
    public async Task CheckOutReleasesSpotAndReturnsCheckoutTimestamp()
    {
        var clock = new MutableClock(new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero));
        using var factory = new GarageApiFactory(clock);
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001"));
        await client.PostAsJsonAsync("/cars/check-in", new CarCheckInRequest("ABC123"));

        clock.UtcNow = new DateTimeOffset(2026, 6, 1, 12, 30, 0, TimeSpan.Zero);

        var response = await client.PostAsJsonAsync("/cars/check-out", new CarCheckOutRequest("ABC123"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var checkOut = await response.Content.ReadFromJsonAsync<CarCheckOutResponse>();
        var availableSpotsResponse = await client.GetAsync("/parking-spots/available");
        var availableSpots = await availableSpotsResponse.Content.ReadFromJsonAsync<List<ParkingSpotResponse>>();

        Assert.NotNull(checkOut);
        Assert.Equal("ABC123", checkOut.LicensePlateNumber);
        Assert.Equal("S1", checkOut.AssignedSpotId);
        Assert.Equal(clock.UtcNow, checkOut.CheckOutTimestamp);
        Assert.NotNull(availableSpots);
        Assert.Single(availableSpots);
        Assert.Equal("S1", availableSpots[0].SpotId);
    }

    [Fact]
    public async Task CheckInReturnsConflictWhenNoAvailableSpotExists()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001"));
        await client.PutAsJsonAsync("/parking-spots/S1/status", new UpdateParkingSpotStatusRequest("occupied"));

        var response = await client.PostAsJsonAsync("/cars/check-in", new CarCheckInRequest("ABC123"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CheckOutReturnsNotFoundWhenLicensePlateIsUnknown()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/cars/check-out", new CarCheckOutRequest("MISSING1"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CheckInAssignsCompatibleEvSpotForOversizedElectricCar()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001", "compact", false, 5.0m));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S2", "F1", "A", "002", "standard", true, 8.0m));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S3", "F1", "A", "003", "oversized", true, 10.0m));

        var response = await client.PostAsJsonAsync("/cars/check-in", new CarCheckInRequest("EV9999", "oversized", true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var checkIn = await response.Content.ReadFromJsonAsync<CarCheckInResponse>();

        Assert.NotNull(checkIn);
        Assert.Equal("S3", checkIn.AssignedSpotId);
    }

    [Fact]
    public async Task CheckInReturnsConflictWhenNoCompatibleSpotExists()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001", "compact", false, 5.0m));

        var response = await client.PostAsJsonAsync("/cars/check-in", new CarCheckInRequest("BIG999", "oversized", false));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CheckOutCalculatesRoundedHourlyFeeUsingSpotRate()
    {
        var clock = new MutableClock(new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero));
        using var factory = new GarageApiFactory(clock);
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001", "standard", false, 7.5m));
        await client.PostAsJsonAsync("/cars/check-in", new CarCheckInRequest("ABC123", "standard", false));

        clock.UtcNow = new DateTimeOffset(2026, 6, 1, 12, 1, 0, TimeSpan.Zero);

        var response = await client.PostAsJsonAsync("/cars/check-out", new CarCheckOutRequest("ABC123"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var checkOut = await response.Content.ReadFromJsonAsync<CarCheckOutResponse>();

        Assert.NotNull(checkOut);
        Assert.Equal(22.5m, checkOut.TotalFee);
    }

    [Fact]
    public async Task SearchCarReturnsLatestSessionAndBillingInformation()
    {
        var clock = new MutableClock(new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero));
        using var factory = new GarageApiFactory(clock);
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001", "standard", true, 6.0m));
        await client.PostAsJsonAsync("/cars/check-in", new CarCheckInRequest("ABC123", "standard", true));

        clock.UtcNow = new DateTimeOffset(2026, 6, 1, 11, 15, 0, TimeSpan.Zero);
        await client.PostAsJsonAsync("/cars/check-out", new CarCheckOutRequest("ABC123"));

        var response = await client.GetAsync("/cars/ABC123");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var lookup = await response.Content.ReadFromJsonAsync<CarLookupResponse>();

        Assert.NotNull(lookup);
        Assert.Equal("ABC123", lookup.LicensePlateNumber);
        Assert.Equal("checked-out", lookup.ParkingStatus);
        Assert.Equal("S1", lookup.AssignedSpotId);
        Assert.True(lookup.RequiresEvCharging);
        Assert.Equal(12.0m, lookup.TotalFee);
    }
}