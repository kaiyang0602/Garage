using Garage.Domain;

namespace Garage.Contracts;

public sealed record CreateFloorRequest(string Floor);

public sealed record UpdateFloorRequest(string Floor);

public sealed record FloorResponse(string Floor)
{
    public static FloorResponse FromDomain(Floor floor) => new(floor.Name);
}

public sealed record CreateBayRequest(string Bay);

public sealed record UpdateBayRequest(string Bay);

public sealed record BayResponse(string Floor, string Bay)
{
    public static BayResponse FromDomain(string floorName, Bay bay) => new(floorName, bay.Name);
}