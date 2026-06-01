namespace Garage.Services;

public sealed class GarageOperationException : Exception
{
    public GarageOperationException(int statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}