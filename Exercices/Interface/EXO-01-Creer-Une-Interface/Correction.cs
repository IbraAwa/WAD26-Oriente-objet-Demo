// ===================================================================================
//  CORRECTION — EXO 01 — Créer une interface : le mot interface
// ===================================================================================

namespace Interface01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        // convention Csharp => une interface commence toujours par un I majuscule
        // comme ça quand on lit IChanter on sait direct que c'est une interface et pas une classe

        // consigne 3
        // erreur CS0144 => impossible de créer une instance de l'interface
        // une interface c'est pas une classe => pas de new
        //IChanter chanteur = new IChanter();

        // consigne 4
        // erreur CS0525 => une interface peut pas contenir de champs
        // une interface c'est juste un contrat, elle stocke rien

        // consigne 5
        Console.WriteLine("L'interface IChanter est prête !");

        // consigne 6
        // toute seule => à rien
        // c'est un contrat, il faut une classe qui le signe et qui écrit le code de Chanter()
    }


    // rangée DANS Correction pour pas entrer en conflit avec ton interface

    // consigne 1
    // le mot interface à la place de class
    // pas d'accolades, pas de code => juste la signature et un ;
    internal interface IChanter
    {
        void Chanter();
    }
}
