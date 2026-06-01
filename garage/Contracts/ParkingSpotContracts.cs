namespace Garage.Contracts;

public sealed record CreateParkingSpotRequest(
	string SpotId,
	string Floor,
	string Bay,
	string SpotNumber,
	string SpotSize = "standard",
	bool HasEvCharger = false,
	decimal HourlyRate = 5.0m);

public sealed record UpdateParkingSpotStatusRequest(string Status);