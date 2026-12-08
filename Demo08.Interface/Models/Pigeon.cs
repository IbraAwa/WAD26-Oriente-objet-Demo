using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Models;


// Pigeon : Oiseau, IVolant
// Oiseau => la classe parent, "est un"
// IVolant => l'interface, "sait faire"
// un pigeon EST UN oiseau et il SAIT voler
internal class Pigeon : Oiseau, IVolant
{
    // j'ai signé le contrat IVolant
    // donc je suis OBLIGÉ d'écrire AltitudeMax et Voler()
    public int AltitudeMax { get; set; }

    public void Voler()
    {
        Console.WriteLine($"{Nom} vole jusqu'à {AltitudeMax} m");
    }
}
