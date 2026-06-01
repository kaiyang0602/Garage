using Carter;
using Garage.Contracts;
using Garage.Services;
using Garage.Validation;
using FluentValidation;

namespace Garage.Modules;

public sealed class ParkingSpotManagementModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var parkingSpotManagement = app.MapGroup("/parking-spots")
            .WithTags("Parking Spot Management");

        parkingSpotManagement.MapGet("", (IParkingSpotManagementService parkingSpotManagementService) =>
        {
            var spots = parkingSpotManagementService.GetParkingSpots()
                .Select(ParkingSpotResponse.FromDomain);

            return Results.Ok(spots);
        })
        .WithName("GetParkingSpots")
        .WithSummary("List parking spots")
        .WithDescription("Returns all parking spots with availability, sizing, EV, and pricing details.")
        .Produces<IEnumerable<ParkingSpotResponse>>(StatusCodes.Status200OK);

        parkingSpotManagement.MapGet("/available", (IParkingSpotManagementService parkingSpotManagementService) =>
        {
            var spots = parkingSpotManagementService.GetAvailableParkingSpots()
                .Select(ParkingSpotResponse.FromDomain);

            return Results.Ok(spots);
        })
        .WithName("GetAvailableParkingSpots")
        .WithSummary("List available parking spots")
        .WithDescription("Returns only currently available parking spots.")
        .Produces<IEnumerable<ParkingSpotResponse>>(StatusCodes.Status200OK);

        parkingSpotManagement.MapPost("", async (CreateParkingSpotRequest request, IValidator<CreateParkingSpotRequest> validator, IParkingSpotManagementService parkingSpotManagementService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var spot = parkingSpotManagementService.CreateParkingSpot(
                request.SpotId,
                request.Floor,
                request.Bay,
                request.SpotNumber,
                GarageModuleExecution.ParseParkingSpotSize(request.SpotSize),
                request.HasEvCharger,
                request.HourlyRate);
            return Results.Created($"/parking-spots/{spot.SpotId}", ParkingSpotResponse.FromDomain(spot));
        })))
        .WithName("CreateParkingSpot")
        .WithSummary("Create a parking spot")
        .WithDescription("Creates a parking spot with size, EV charging, and hourly rate metadata.")
        .Produces<ParkingSpotResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        parkingSpotManagement.MapPut("/{spotId}/status", async (string spotId, UpdateParkingSpotStatusRequest request, IValidator<UpdateParkingSpotStatusRequest> validator, IParkingSpotManagementService parkingSpotManagementService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var status = GarageModuleExecution.ParseParkingSpotStatus(request.Status);
            var spot = parkingSpotManagementService.UpdateParkingSpotStatus(spotId, status);
            return Results.Ok(ParkingSpotResponse.FromDomain(spot));
        })))
        .WithName("UpdateParkingSpotStatus")
        .WithSummary("Update parking spot status")
        .WithDescription("Marks a parking spot as available or occupied.")
        .Produces<ParkingSpotResponse>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}