// ===================================================================================
//  CORRECTION — EXO 06 — Lancer une exception avec throw
// ===================================================================================

namespace Exception06;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        string[] pseudos = ["Neo", "", "Trinity", "MorpheusLeGrand"];

        // consigne 2
        foreach (string pseudo in pseudos)
        {
            try
            {
                // nos règles à nous => C# les connait pas => c'est nous qui lançons l'exception
                if (string.IsNullOrWhiteSpace(pseudo))
                {
                    throw new ArgumentException("le pseudo est vide");
                }

                if (pseudo.Length > 10)
                {
                    throw new ArgumentException("le pseudo est trop long (10 max)");
                }

                // on arrive ici seulement si aucune règle a lancé d'exception
                Console.WriteLine($"Bienvenue {pseudo}");
            }
            // consigne 3
            // ex.Message => le texte qu'on a mis dans le new ArgumentException(...)
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Refusé : {ex.Message}");
            }
        }

        // consigne 4
        // quand on throw une exception
        // on exécute plus le reste du code => on saute direct dans le catch
        // donc le Console.WriteLine("Bienvenue...") est jamais atteint
    }
}
