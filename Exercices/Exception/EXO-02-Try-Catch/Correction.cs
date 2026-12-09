// ===================================================================================
//  CORRECTION — EXO 02 — Try catch : rattraper l'exception
// ===================================================================================

namespace Exception02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        string[] fruits = ["pomme", "poire", "kiwi"];

        // consigne 2
        // le try essaie le code
        try
        {
            Console.WriteLine(fruits[0]);
            Console.WriteLine(fruits[3]);
            Console.WriteLine("Fin du try");
        }
        // consigne 3
        // si une exception arrive dans le try => on saute ici
        // les infos de l'exception sont rangées dans ex
        catch (Exception ex)
        {
            Console.WriteLine($"Oups : {ex.Message}");
        }

        // consigne 4
        // l'exception a été rattrapée => le programme continue normalement
        Console.WriteLine("Le programme continue");

        // consigne 5
        // fruits[3] lance l'exception => on saute DIRECT dans le catch
        // tout ce qui est après dans le try est ignoré
    }
}
