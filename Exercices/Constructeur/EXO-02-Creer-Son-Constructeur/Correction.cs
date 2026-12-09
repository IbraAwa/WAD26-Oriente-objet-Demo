// ===================================================================================
//  CORRECTION — EXO 02 — Créer son constructeur
// ===================================================================================

namespace Constructeur02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Console.WriteLine("Avant le new");

        // le message du constructeur s'affiche entre "Avant" et "Après"
        // => le constructeur est appelé au moment du new
        Chien rex = new Chien("Rex");

        Console.WriteLine("Après le new");

        // consigne 4
        // version courte => C# sait que c'est un Chien grâce à la gauche
        Chien medor = new("Médor");

        // consigne 5
        // erreur CS7036 => il manque le paramètre nom
        //Chien vide = new Chien();

        // consigne 6
        // Lampe avait aucun constructeur écrit => C# lui donnait le vide en cachette
        // Chien a SON constructeur => C# retire le vide
        // maintenant le seul moyen de créer un chien c'est de donner un nom
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe

    // consigne 1
    internal class Chien
    {
        public string Nom { get; set; }

        // consigne 2
        // même nom que la classe, pas de type de retour
        public Chien(string nom)
        {
            Nom = nom;

            Console.WriteLine($"Un chien est né : {Nom}");
        }
    }
}
