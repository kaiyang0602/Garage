using Garage.Contracts;
using Garage.Domain;
using FluentValidation;

namespace Garage.Validation;

public sealed class CarCheckInRequestValidator : AbstractValidator<CarCheckInRequest>
{
    public CarCheckInRequestValidator()
    {
        RuleFor(request => request.LicensePlateNumber)
            .NotEmpty()
            .MaximumLength(20);
        RuleFor(request => request.CarSize)
            .Must(carSize => Enum.TryParse<VehicleSize>(carSize, ignoreCase: true, out _))
            .WithMessage("Car size must be compact, standard, or oversized.");
    }
}

public sealed class CarCheckOutRequestValidator : AbstractValidator<CarCheckOutRequest>
{
    public CarCheckOutRequestValidator()
    {
        RuleFor(request => request.LicensePlateNumber)
            .NotEmpty()
            .MaximumLength(20);
    }
}