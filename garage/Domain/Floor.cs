namespace Garage.Domain;

public sealed class Floor
{
    public Floor(string name)
    {
        Name = name;
    }

    public string Name { get; private set; }

    public List<Bay> Bays { get; } = [];

    public void Rename(string name)
    {
        Name = name;
    }
}