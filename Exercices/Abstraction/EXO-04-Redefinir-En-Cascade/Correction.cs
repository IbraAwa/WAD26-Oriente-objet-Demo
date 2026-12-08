// ===================================================================================
//  CORRECTION — EXO 04 — Redéfinir en cascade : l'enfant de l'enfant
// ===================================================================================

namespace Abstraction04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        List<Porte> portes = [
            new PorteBattante { Nom = "Porte d'entrée" },
            new PorteCoulissante { Nom = "Porte du jardin" },
            new PorteAutomatique { Nom = "Porte du magasin" },
            new PorteDePlacard { Nom = "Porte du placard" }
        ];

        foreach (Porte porte in portes)
        {
            porte.Ouvrir();
        }
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal abstract class Porte
    {
        public string Nom { get; set; }

        public abstract void Ouvrir();
    }

    // consigne 2
    internal class PorteBattante : Porte
    {
        public override void Ouvrir()
        {
            Console.WriteLine($"{Nom} tourne sur ses charnières");
        }
    }

    // consigne 3
    // premier enfant pas abstrait => il DOIT écrire Ouvrir()
    internal class PorteCoulissante : Porte
    {
        public override void Ouvrir()
        {
            Console.WriteLine($"{Nom} glisse sur le côté");
        }
    }

    // consigne 4
    // une méthode override reste redéfinissable par les enfants
    // pas besoin de remettre virtual => c'est pour ça que ça compile
    // (si on veut bloquer ça => sealed override, vu dans l'héritage)
    internal class PorteAutomatique : PorteCoulissante
    {
        public override void Ouvrir()
        {
            Console.WriteLine($"{Nom} s'ouvre toute seule quand on approche");
        }
    }

    // consigne 5
    // pas d'erreur CS0534 => PorteCoulissante a déjà écrit Ouvrir()
    // l'obligation c'est seulement pour le premier enfant pas abstrait
    // le placard garde le Ouvrir() de PorteCoulissante
    internal class PorteDePlacard : PorteCoulissante
    {
    }
}
