namespace Garage.Domain;

public sealed class Bay
{
    public Bay(string name)
    {
        Name = name;
    }

    public string Name { get; private set; }

    public void Rename(string name)
    {
        Name = name;
    }
}