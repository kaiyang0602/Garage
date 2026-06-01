using FluentValidation;

namespace Garage.Validation;

public static class ValidationExecution
{
    public static async Task<IResult> ValidateRequestAsync<TRequest>(
        TRequest request,
        IValidator<TRequest> validator,
        Func<IResult> onValid)
    {
        var validationResult = await validator.ValidateAsync(request);

        if (validationResult.IsValid)
        {
            return onValid();
        }

        return Results.ValidationProblem(validationResult.ToDictionary());
    }

    private static IDictionary<string, string[]> ToDictionary(this FluentValidation.Results.ValidationResult validationResult) =>
        validationResult.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
}