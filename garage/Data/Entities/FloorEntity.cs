namespace Garage.Data.Entities;

public sealed class FloorEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<BayEntity> Bays { get; set; } = [];
}