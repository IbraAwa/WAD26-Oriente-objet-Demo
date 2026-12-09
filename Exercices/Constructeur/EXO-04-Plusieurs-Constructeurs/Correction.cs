// ===================================================================================
//  CORRECTION — EXO 04 — Plusieurs constructeurs
// ===================================================================================

namespace Constructeur04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        // 2 valeurs => le constructeur (nom, taille)
        Pizza margherita = new Pizza("Margherita", "Grande");

        // 1 valeur => le constructeur (nom)
        Pizza reine = new Pizza("Reine");

        margherita.Afficher();
        reine.Afficher();

        // consigne 6
        // il regarde ce qu'on donne entre les parenthèses
        // 2 string => Pizza(string nom, string taille)
        // 1 string => Pizza(string nom)

        // consigne 7
        // erreur CS1729 => aucun constructeur de Pizza accepte 0 argument
        // on a écrit nos constructeurs => le vide par défaut a disparu
        //Pizza vide = new Pizza();
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe

    // consigne 1
    internal class Pizza
    {
        public string Nom { get; set; }

        public string Taille { get; set; }

        // consigne 2
        public Pizza(string nom, string taille)
        {
            Nom = nom;
            Taille = taille;
        }

        // consigne 3
        // même nom, mais pas les mêmes paramètres
        // si on donne pas de taille => une moyenne
        public Pizza(string nom)
        {
            Nom = nom;
            Taille = "Moyenne";
        }

        // consigne 4
        public void Afficher()
        {
            Console.WriteLine($"Pizza {Nom} ({Taille})");
        }
    }
}
