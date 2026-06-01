using Carter;
using Garage.Contracts;
using Garage.Services;
using Garage.Validation;
using FluentValidation;

namespace Garage.Modules;

public sealed class CarTrackingModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var carTracking = app.MapGroup("/cars")
            .WithTags("Car Tracking");

        carTracking.MapGet("/{licensePlateNumber}", (string licensePlateNumber, ICarTrackingService carTrackingService) => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var session = carTrackingService.FindCarByLicensePlate(licensePlateNumber);
            return Results.Ok(CarLookupResponse.FromDomain(session));
        }))
        .WithName("FindCarByLicensePlate")
        .WithSummary("Find a car by license plate")
        .WithDescription("Returns the latest parking session for a license plate, including billing and parking status.")
        .Produces<CarLookupResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        carTracking.MapPost("/check-in", async (CarCheckInRequest request, IValidator<CarCheckInRequest> validator, ICarTrackingService carTrackingService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var session = carTrackingService.CheckInCar(
                request.LicensePlateNumber,
                GarageModuleExecution.ParseVehicleSize(request.CarSize),
                request.RequiresEvCharging);
            return Results.Ok(CarCheckInResponse.FromDomain(session));
        })))
        .WithName("CheckInCar")
        .WithSummary("Check a car in")
        .WithDescription("Assigns a compatible available parking spot to a car and records the check-in timestamp.")
        .Produces<CarCheckInResponse>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict);

        carTracking.MapPost("/check-out", async (CarCheckOutRequest request, IValidator<CarCheckOutRequest> validator, ICarTrackingService carTrackingService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var session = carTrackingService.CheckOutCar(request.LicensePlateNumber);
            return Results.Ok(CarCheckOutResponse.FromDomain(session));
        })))
        .WithName("CheckOutCar")
        .WithSummary("Check a car out")
        .WithDescription("Completes an active parking session, frees the spot, and calculates the parking fee.")
        .Produces<CarCheckOutResponse>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}