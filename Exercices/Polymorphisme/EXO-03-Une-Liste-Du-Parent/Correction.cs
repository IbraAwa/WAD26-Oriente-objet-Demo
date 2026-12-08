// ===================================================================================
//  CORRECTION — EXO 03 — Une liste du parent, et le bon override qui s'exécute
// ===================================================================================

namespace Polymorphisme03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        // une liste de Boisson => on peut mettre dedans tous les enfants de Boisson
        List<Boisson> commande = [
            new Cafe { Nom = "Expresso" },
            new Jus { Nom = "Jus d'orange" },
            new Eau { Nom = "Eau" }
        ];

        // consigne 6
        commande.Add(new Cafe { Nom = "Cappuccino" });

        // consigne 7
        foreach (Boisson boisson in commande)
        {
            boisson.Servir();
        }

        // consigne 8
        // la variable est de type Boisson, mais l'objet dedans c'est un Cafe, un Jus ou une Eau
        // avec override, c'est toujours la méthode de l'OBJET qui est appelée
        // pas celle de la variable
        // l'eau a pas d'override => elle prend la version de Boisson

        // consigne 9
        // non ! on crée The : Boisson avec son override de Servir()
        // on l'ajoute à la liste et le foreach marche direct
        // pas de if, pas de "si c'est un café alors..." => c'est tout l'intérêt du polymorphisme
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Boisson
    {
        public string Nom { get; set; }

        // virtual => les enfants peuvent redéfinir
        public virtual void Servir()
        {
            Console.WriteLine($"{Nom} -> dans un verre");
        }
    }

    // consigne 2
    internal class Cafe : Boisson
    {
        public override void Servir()
        {
            Console.WriteLine($"{Nom} -> dans une tasse bien chaude");
        }
    }

    // consigne 3
    internal class Jus : Boisson
    {
        public override void Servir()
        {
            Console.WriteLine($"{Nom} -> avec des glaçons");
        }
    }

    // consigne 4
    // pas d'override => garde le Servir() de Boisson
    internal class Eau : Boisson
    {
    }
}
