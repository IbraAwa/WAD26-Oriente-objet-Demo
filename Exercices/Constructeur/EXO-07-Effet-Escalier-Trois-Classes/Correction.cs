// ===================================================================================
//  CORRECTION — EXO 07 — L'effet escalier avec trois classes
// ===================================================================================

namespace Constructeur07;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Cafe cafe = new Cafe("Expresso", 70, 2);

        // consigne 5
        // Boisson => BoissonChaude => Cafe
        // au new, C# MONTE l'escalier :
        // Cafe appelle base => BoissonChaude, BoissonChaude appelle base => Boisson
        // puis il CONSTRUIT en redescendant, marche par marche
        // du parent le plus éloigné jusqu'à l'enfant

        // consigne 6
        // Boisson est construite AVANT Cafe
        // quand on arrive dans les accolades de Cafe, Nom est déjà rempli

        // consigne 7
        // oui : object (démo 05, étape 3)
        // toutes les classes héritent de object
        // lui aussi est construit en tout premier, il affiche juste rien
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    // tout en haut de l'escalier
    internal class Boisson
    {
        public string Nom { get; set; }

        public Boisson(string nom)
        {
            Nom = nom;

            Console.WriteLine($"constructeur de Boisson : {Nom}");
        }
    }

    // consigne 2
    // la marche du milieu
    internal class BoissonChaude : Boisson
    {
        public int Temperature { get; set; }

        public BoissonChaude(string nom, int temperature) : base(nom)
        {
            Temperature = temperature;

            Console.WriteLine($"constructeur de BoissonChaude : {Temperature} degrés");
        }
    }

    // consigne 3
    // tout en bas => l'enfant
    // je donne le nom ET la température à BoissonChaude
    // (c'est elle qui donnera le nom à Boisson)
    internal class Cafe : BoissonChaude
    {
        public int Sucres { get; set; }

        public Cafe(string nom, int temperature, int sucres) : base(nom, temperature)
        {
            Sucres = sucres;

            // Nom vient de Boisson => déjà rempli
            Console.WriteLine($"constructeur de Cafe : {Nom} avec {Sucres} sucres");
        }
    }
}
