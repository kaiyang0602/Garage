using Carter;
using Garage.Contracts;
using Garage.Services;
using Garage.Validation;
using FluentValidation;

namespace Garage.Modules;

public sealed class GarageLayoutModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var garageLayout = app.MapGroup("/floors")
            .WithTags("Garage Layout");

        garageLayout.MapPost("", async (CreateFloorRequest request, IValidator<CreateFloorRequest> validator, IGarageLayoutService garageLayoutService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var floor = garageLayoutService.CreateFloor(request.Floor);
            return Results.Created($"/floors/{floor.Name}", FloorResponse.FromDomain(floor));
        })))
        .WithName("CreateFloor")
        .WithSummary("Create a floor")
        .WithDescription("Creates a new garage floor identified by name.")
        .Produces<FloorResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict);

        garageLayout.MapPut("/{floorName}", async (string floorName, UpdateFloorRequest request, IValidator<UpdateFloorRequest> validator, IGarageLayoutService garageLayoutService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var floor = garageLayoutService.UpdateFloor(floorName, request.Floor);
            return Results.Ok(FloorResponse.FromDomain(floor));
        })))
        .WithName("UpdateFloor")
        .WithSummary("Update a floor")
        .WithDescription("Renames an existing garage floor.")
        .Produces<FloorResponse>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        garageLayout.MapPost("/{floorName}/bays", async (string floorName, CreateBayRequest request, IValidator<CreateBayRequest> validator, IGarageLayoutService garageLayoutService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var bay = garageLayoutService.CreateBay(floorName, request.Bay);
            return Results.Created($"/floors/{floorName}/bays/{bay.Name}", BayResponse.FromDomain(floorName, bay));
        })))
        .WithName("CreateBay")
        .WithSummary("Create a bay")
        .WithDescription("Creates a bay within an existing garage floor.")
        .Produces<BayResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        garageLayout.MapPut("/{floorName}/bays/{bayName}", async (string floorName, string bayName, UpdateBayRequest request, IValidator<UpdateBayRequest> validator, IGarageLayoutService garageLayoutService) => await ValidationExecution.ValidateRequestAsync(request, validator, () => GarageModuleExecution.HandleGarageOperation(() =>
        {
            var bay = garageLayoutService.UpdateBay(floorName, bayName, request.Bay);
            return Results.Ok(BayResponse.FromDomain(floorName, bay));
        })))
        .WithName("UpdateBay")
        .WithSummary("Update a bay")
        .WithDescription("Renames an existing bay on a garage floor.")
        .Produces<BayResponse>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}