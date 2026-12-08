using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Models;


// pas de parent, juste une interface => c'est permis
// un avion c'est pas un oiseau... mais il sait voler
// l'interface s'en fiche de la famille, elle regarde ce que vous savez faire
internal class Avion : IVolant
{
    // Nom vient pas d'Oiseau ici => je l'écris moi-même
    public string Nom { get; set; }

    public int AltitudeMax { get; set; }

    public void Voler()
    {
        Console.WriteLine($"{Nom} vole jusqu'à {AltitudeMax} m");
    }
}
