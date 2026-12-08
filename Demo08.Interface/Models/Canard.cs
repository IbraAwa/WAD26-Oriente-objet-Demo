using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Models;


// le canard il vole ET il plonge
// => il signe les 2 contrats
internal class Canard : Oiseau, IVolant, IPlonger
{
    // contrat IVolant
    public int AltitudeMax { get; set; }

    public void Voler()
    {
        Console.WriteLine($"{Nom} vole jusqu'à {AltitudeMax} m");
    }

    // contrat IPlonger
    public void Plonger()
    {
        Console.WriteLine($"{Nom} plonge la tête sous l'eau");
    }
}
