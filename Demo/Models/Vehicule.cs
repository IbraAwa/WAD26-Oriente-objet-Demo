using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Models;

public interface IDemarer
{
    public void Demarrer();
}

internal class Vehicule
{

}

internal class Yacht : Vehicule, IDemarer
{
    public void Demarrer()
    {
        Console.WriteLine("Navigue");
    }
}

internal class Camion : Vehicule, IDemarer
{
    public void Demarrer()
    {
        Console.WriteLine("VROUM VROUM");
    }
}

internal interface IMoteur
{
}

internal class Diesel : IDemarer, IMoteur
{
    public void Demarrer()
    {
        Console.WriteLine("VROUM VROUM");
    }
}

internal class Electrique : IDemarer, IMoteur
{
    public void Demarrer()
    {
        Console.WriteLine("...");
    }
}

internal class Voiture : Vehicule, IDemarer
{
    public IMoteur TypeMoteur { get; set; }
    public void Demarrer()
    {
        switch (TypeMoteur)
        {
            default:
                break;
        }
    }
}
