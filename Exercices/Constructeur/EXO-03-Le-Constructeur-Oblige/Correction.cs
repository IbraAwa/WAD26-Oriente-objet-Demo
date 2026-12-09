// ===================================================================================
//  CORRECTION — EXO 03 — Le constructeur oblige
// ===================================================================================

namespace Constructeur03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // j'ai oublié le pseudo... et C# a rien dit
        Joueur joueur1 = new Joueur { Niveau = 5 };
        Console.WriteLine($"Joueur : {joueur1.Pseudo} niveau {joueur1.Niveau}");

        // consigne 4
        JoueurAvecConstructeur joueur2 = new JoueurAvecConstructeur("Shadow", 12);
        Console.WriteLine($"Joueur : {joueur2.Pseudo} niveau {joueur2.Niveau}");

        // consigne 5
        // erreur CS7036 => il manque le paramètre pseudo (et niveau)
        // les accolades remplacent pas les parenthèses du constructeur
        //JoueurAvecConstructeur oubli = new JoueurAvecConstructeur { Niveau = 5 };

        // consigne 6
        // JoueurAvecConstructeur
        // l'oubli est bloqué AVANT même de lancer le programme
        // avec Joueur on découvre le problème plus tard... à l'affichage (pseudo vide)
        // un joueur sans pseudo dans mon programme => c'est un bug qui attend
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Joueur
    {
        public string Pseudo { get; set; }

        public int Niveau { get; set; }
    }

    // consigne 2
    internal class JoueurAvecConstructeur
    {
        public string Pseudo { get; set; }

        public int Niveau { get; set; }

        public JoueurAvecConstructeur(string pseudo, int niveau)
        {
            Pseudo = pseudo;
            Niveau = niveau;
        }
    }
}
