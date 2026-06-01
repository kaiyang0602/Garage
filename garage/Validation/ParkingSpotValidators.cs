using Garage.Contracts;
using Garage.Domain;
using FluentValidation;

namespace Garage.Validation;

public sealed class CreateParkingSpotRequestValidator : AbstractValidator<CreateParkingSpotRequest>
{
    public CreateParkingSpotRequestValidator()
    {
        RuleFor(request => request.SpotId).NotEmpty().MaximumLength(20);
        RuleFor(request => request.Floor).NotEmpty().MaximumLength(20);
        RuleFor(request => request.Bay).NotEmpty().MaximumLength(20);
        RuleFor(request => request.SpotNumber).NotEmpty().MaximumLength(20);
        RuleFor(request => request.SpotSize)
            .Must(spotSize => Enum.TryParse<ParkingSpotSize>(spotSize, ignoreCase: true, out _))
            .WithMessage("Spot size must be compact, standard, or oversized.");
        RuleFor(request => request.HourlyRate)
            .GreaterThan(0m);
    }
}

public sealed class UpdateParkingSpotStatusRequestValidator : AbstractValidator<UpdateParkingSpotStatusRequest>
{
    public UpdateParkingSpotStatusRequestValidator()
    {
        RuleFor(request => request.Status)
            .Must(status => Enum.TryParse<ParkingSpotStatus>(status, ignoreCase: true, out _))
            .WithMessage("Status must be available or occupied.");
    }
}