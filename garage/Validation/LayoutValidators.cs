using Garage.Contracts;
using FluentValidation;

namespace Garage.Validation;

public sealed class CreateFloorRequestValidator : AbstractValidator<CreateFloorRequest>
{
    public CreateFloorRequestValidator()
    {
        RuleFor(request => request.Floor)
            .NotEmpty()
            .MaximumLength(20);
    }
}

public sealed class UpdateFloorRequestValidator : AbstractValidator<UpdateFloorRequest>
{
    public UpdateFloorRequestValidator()
    {
        RuleFor(request => request.Floor)
            .NotEmpty()
            .MaximumLength(20);
    }
}

public sealed class CreateBayRequestValidator : AbstractValidator<CreateBayRequest>
{
    public CreateBayRequestValidator()
    {
        RuleFor(request => request.Bay)
            .NotEmpty()
            .MaximumLength(20);
    }
}

public sealed class UpdateBayRequestValidator : AbstractValidator<UpdateBayRequest>
{
    public UpdateBayRequestValidator()
    {
        RuleFor(request => request.Bay)
            .NotEmpty()
            .MaximumLength(20);
    }
}