using Demo.Interfaces;
namespace Demo.Models;

internal class Animal
{
}

internal class Oiseau : Animal
{
    public void Voler() { }
}

internal class Pigeon : Oiseau, IVolant
{
    public string name => "Pigeon";
    public bool Plane { get; set; }

    public void Voler()
    {
        Console.WriteLine($"le {name} vol !!!!");
    }
}

internal class Aigle : Oiseau, IVolant
{
    public string Name => "Aigle";
    public bool Plane { get; set; }

    public void Voler()
    {
        Console.WriteLine($"L'{Name} vol !!!");
    }
}

internal class Pingouin : Oiseau, IPlonger, IGlisser
{
    public void Glisser()
    {
        throw new NotImplementedException();
    }

    public void Plonge()
    {
        throw new NotImplementedException();
    }
}
