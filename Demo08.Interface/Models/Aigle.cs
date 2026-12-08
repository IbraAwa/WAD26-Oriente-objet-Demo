using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Models;


// Aigle : Oiseau, IRapace
// et IRapace : IVolant (voir étape 11)
// donc l'aigle doit écrire Chasser() ET tout ce qu'il y a dans IVolant
internal class Aigle : Oiseau, IRapace
{
    // vient de IVolant (en passant par IRapace)
    public int AltitudeMax { get; set; }

    public void Voler()
    {
        Console.WriteLine($"{Nom} vole jusqu'à {AltitudeMax} m");
    }

    // vient de IRapace
    public void Chasser()
    {
        Console.WriteLine($"{Nom} fonce sur un lapin");
    }
}
