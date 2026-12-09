// ===================================================================================
//  CORRECTION — EXO 05 — L'effet escalier avec deux classes
// ===================================================================================

namespace Constructeur05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Voiture voiture = new Voiture("Peugeot", 5);

        // Marque vient de Vehicule, NombrePortes vient de Voiture
        Console.WriteLine($"{voiture.Marque} avec {voiture.NombrePortes} portes");

        // consigne 4
        // constructeur de Vehicule en premier
        // une voiture c'est un véhicule + des portes
        // C# construit d'abord la partie Vehicule (le parent)
        // et ENSUITE la partie Voiture (l'enfant)
        // comme une maison : le rez-de-chaussée avant l'étage

        // consigne 5
        // c'est Vehicule
        // Voiture donne la marque à son parent avec : base(marque)
        // et c'est le constructeur de Vehicule qui remplit Marque
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Vehicule
    {
        public string Marque { get; set; }

        public Vehicule(string marque)
        {
            Marque = marque;

            Console.WriteLine($"constructeur de Vehicule : {Marque}");
        }
    }

    // consigne 2
    // la marque c'est pas mon problème => je la donne à Vehicule
    // les portes c'est mon problème => je les garde
    internal class Voiture : Vehicule
    {
        public int NombrePortes { get; set; }

        public Voiture(string marque, int nombrePortes) : base(marque)
        {
            // quand on arrive ici, la partie Vehicule est DÉJÀ construite
            NombrePortes = nombrePortes;

            Console.WriteLine($"constructeur de Voiture : {NombrePortes} portes");
        }
    }
}
