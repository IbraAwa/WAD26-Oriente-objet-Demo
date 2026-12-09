// ===================================================================================
//  CORRECTION — EXO 04 — Le try dans la boucle : une erreur n'arrête pas tout
// ===================================================================================

namespace Exception04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        string[] saisies = ["12", "douze", "7"];

        // consigne 2
        foreach (string saisie in saisies)
        {
            // le try est DANS le foreach => chaque saisie a son propre try
            try
            {
                int nombre = int.Parse(saisie);
                Console.WriteLine($"Nombre : {nombre}");
            }
            // consigne 3
            catch (FormatException ex)
            {
                Console.WriteLine($"{saisie} n'est pas un nombre");
            }

            // après le catch => on revient dans le foreach => saisie suivante
        }

        // consigne 4
        Console.WriteLine("Fin");

        // consigne 5
        // try AUTOUR du foreach => "douze" lance l'exception => on saute au catch
        // et après le catch on est SORTI de la boucle => "7" est jamais traité
        // on voit : Nombre : 12 / douze n'est pas un nombre / Fin

        // consigne 6
        // une saisie ratée doit pas empêcher de traiter les autres
        // dans la boucle => une erreur on l'affiche et on passe à la suivante
    }
}
