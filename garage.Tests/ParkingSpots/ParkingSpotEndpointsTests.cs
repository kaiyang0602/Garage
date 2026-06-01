using System.Net;
using System.Net.Http.Json;
using Garage.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Garage.Tests.ParkingSpots;

public class ParkingSpotEndpointsTests
{
    [Fact]
    public async Task GetParkingSpotsReturnsEmptyCollectionWhenNoSpotsExist()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/parking-spots");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var spots = await response.Content.ReadFromJsonAsync<List<ParkingSpotResponse>>();

        Assert.NotNull(spots);
        Assert.Empty(spots);
    }

    [Fact]
    public async Task GetAvailableParkingSpotsReturnsOnlyAvailableSpots()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S2", "F1", "A", "002"));
        await client.PutAsJsonAsync("/parking-spots/S2/status", new UpdateParkingSpotStatusRequest("occupied"));

        var response = await client.GetAsync("/parking-spots/available");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var spots = await response.Content.ReadFromJsonAsync<List<ParkingSpotResponse>>();

        Assert.NotNull(spots);
        Assert.Single(spots);
        Assert.Equal("S1", spots[0].SpotId);
        Assert.Equal("available", spots[0].Status);
    }

    [Fact]
    public async Task UpdateParkingSpotStatusReturnsUpdatedSpot()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001"));

        var response = await client.PutAsJsonAsync("/parking-spots/S1/status", new UpdateParkingSpotStatusRequest("occupied"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var spot = await response.Content.ReadFromJsonAsync<ParkingSpotResponse>();

        Assert.NotNull(spot);
        Assert.Equal("S1", spot.SpotId);
        Assert.Equal("occupied", spot.Status);
    }

    [Fact]
    public async Task UpdateFloorAndBayRenamesExistingParkingSpots()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));
        await client.PostAsJsonAsync("/parking-spots", new CreateParkingSpotRequest("S1", "F1", "A", "001"));

        var floorResponse = await client.PutAsJsonAsync("/floors/F1", new UpdateFloorRequest("G1"));
        var bayResponse = await client.PutAsJsonAsync("/floors/G1/bays/A", new UpdateBayRequest("B"));
        var spotsResponse = await client.GetAsync("/parking-spots");

        Assert.Equal(HttpStatusCode.OK, floorResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, bayResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, spotsResponse.StatusCode);

        var spots = await spotsResponse.Content.ReadFromJsonAsync<List<ParkingSpotResponse>>();

        Assert.NotNull(spots);
        Assert.Single(spots);
        Assert.Equal("G1", spots[0].Floor);
        Assert.Equal("B", spots[0].Bay);
    }

    [Fact]
    public async Task CreateParkingSpotReturnsSpotTypeFeatureAndHourlyRate()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/floors", new CreateFloorRequest("F1"));
        await client.PostAsJsonAsync("/floors/F1/bays", new CreateBayRequest("A"));

        var response = await client.PostAsJsonAsync(
            "/parking-spots",
            new CreateParkingSpotRequest("S1", "F1", "A", "001", "oversized", true, 12.5m));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var spot = await response.Content.ReadFromJsonAsync<ParkingSpotResponse>();

        Assert.NotNull(spot);
        Assert.Equal("oversized", spot.SpotSize);
        Assert.True(spot.HasEvCharger);
        Assert.Equal(12.5m, spot.HourlyRate);
    }

    [Fact]
    public async Task CreateFloorReturnsValidationErrorsWhenFloorIsBlank()
    {
        using var factory = new GarageApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/floors", new CreateFloorRequest(" "));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(problem);
        Assert.Contains("Floor", problem.Errors.Keys);
    }
}