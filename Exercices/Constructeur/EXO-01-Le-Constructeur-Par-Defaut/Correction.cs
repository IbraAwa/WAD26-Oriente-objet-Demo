// ===================================================================================
//  CORRECTION — EXO 01 — Le constructeur par défaut
// ===================================================================================

namespace Constructeur01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        // new Lampe => appelle le constructeur vide caché
        // ensuite les accolades remplissent les propriétés
        Lampe lampe = new Lampe
        {
            Couleur = "Bleue",
            Puissance = 60
        };
        Console.WriteLine($"Lampe {lampe.Couleur} de {lampe.Puissance} watts");

        // consigne 3
        Lampe lampe2 = new Lampe();
        Console.WriteLine($"Lampe {lampe2.Couleur} de {lampe2.Puissance} watts");

        // consigne 4
        // C# donne en cachette un constructeur vide à toute classe qui en a pas
        // => le constructeur par défaut
        // il ressemble à ça : public Lampe() { }
        // c'est lui qui est appelé avec new Lampe()

        // consigne 5
        // le constructeur par défaut est vide => il remplit rien
        // et on a pas mis d'accolades
        // donc les propriétés gardent leur valeur par défaut
        // string => null (rien à afficher), int => 0
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe

    // consigne 1
    // aucun constructeur écrit
    internal class Lampe
    {
        public string Couleur { get; set; }

        public int Puissance { get; set; }
    }
}
