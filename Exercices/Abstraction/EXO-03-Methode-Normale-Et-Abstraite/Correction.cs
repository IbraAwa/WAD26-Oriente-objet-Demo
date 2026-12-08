// ===================================================================================
//  CORRECTION — EXO 03 — Une méthode normale qui appelle une méthode abstraite
// ===================================================================================

namespace Abstraction03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        List<Plat> menu = [
            new Pizza { Nom = "Margherita" },
            new Soupe { Nom = "Soupe aux tomates" },
            new Salade { Nom = "Salade César" }
        ];

        // consigne 5
        foreach (Plat plat in menu)
        {
            plat.Servir();
            Console.WriteLine();
        }

        // consigne 6
        // Servir() appelle Preparer()
        // et Preparer() c'est celle de l'OBJET (la pizza, la soupe ou la salade)
        // => même principe que l'override dans une liste (exo 03 du polymorphisme)

        // consigne 7
        // non ! une classe abstraite peut avoir des propriétés normales (Nom)
        // et des méthodes normales (Servir)
        // les méthodes abstraites c'est juste "le morceau qui manque", que chaque enfant complète
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal abstract class Plat
    {
        // propriété normale
        public string Nom { get; set; }

        // abstraite => chaque plat se prépare à sa façon
        public abstract void Preparer();

        // consigne 2
        // méthode normale => écrite une seule fois, pour tous les plats
        public void Servir()
        {
            Console.WriteLine($"Commande : {Nom}");
            Preparer();
            Console.WriteLine("Bon appétit !");
        }
    }

    // consigne 3
    internal class Pizza : Plat
    {
        public override void Preparer()
        {
            Console.WriteLine("On met la pizza au four");
        }
    }

    internal class Soupe : Plat
    {
        public override void Preparer()
        {
            Console.WriteLine("On fait chauffer la soupe");
        }
    }

    internal class Salade : Plat
    {
        public override void Preparer()
        {
            Console.WriteLine("On mélange la salade");
        }
    }
}
