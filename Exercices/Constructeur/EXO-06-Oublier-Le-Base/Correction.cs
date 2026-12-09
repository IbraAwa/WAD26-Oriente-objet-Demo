// ===================================================================================
//  CORRECTION — EXO 06 — Oublier le base (et le base invisible)
// ===================================================================================

namespace Constructeur06;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Pomme pomme = new Pomme("Golden");

        // consigne 6
        Carotte carotte = new Carotte();

        // consigne 7
        // Fruit a UN SEUL constructeur, et il veut un nom
        // C# peut pas l'inventer => c'est à Pomme de le donner avec : base(...)
        // Legume a un constructeur VIDE
        // C# a besoin de rien => il peut l'appeler tout seul

        // consigne 8
        // C# a écrit : base() en cachette
        // au new d'un enfant, le parent est TOUJOURS construit d'abord
        // si on écrit rien, C# appelle le constructeur vide du parent
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Fruit
    {
        public string Nom { get; set; }

        public Fruit(string nom)
        {
            Nom = nom;

            Console.WriteLine($"constructeur de Fruit : {Nom}");
        }
    }

    // consigne 2
    // sans : base(...) => erreur CS7036
    // il manque le paramètre nom du constructeur de Fruit
    // C# cherche un constructeur vide dans Fruit... y en a pas
    //internal class Pomme : Fruit
    //{
    //    public string Variete { get; set; }
    //
    //    public Pomme(string variete)
    //    {
    //        Variete = variete;
    //    }
    //}

    // consigne 3
    // une pomme c'est toujours le fruit "Pomme"
    // => je donne une valeur fixe à mon parent
    internal class Pomme : Fruit
    {
        public string Variete { get; set; }

        public Pomme(string variete) : base("Pomme")
        {
            Variete = variete;

            Console.WriteLine($"constructeur de Pomme : {Variete}");
        }
    }

    // consigne 5
    internal class Legume
    {
        public Legume()
        {
            Console.WriteLine("constructeur de Legume");
        }
    }

    // consigne 6
    // pas de : base() écrit
    // C# le fait pour nous => public Carotte() : base()
    internal class Carotte : Legume
    {
        public Carotte()
        {
            Console.WriteLine("constructeur de Carotte");
        }
    }
}
