using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Models;


// 2 moteurs qui signent le même contrat IMoteur
// chacun démarre à sa façon
internal class Diesel : IMoteur
{
    public void Demarrer()
    {
        Console.WriteLine("VROUM VROUM");
    }
}

internal class Electrique : IMoteur
{
    public void Demarrer()
    {
        Console.WriteLine("... (aucun bruit)");
    }
}
