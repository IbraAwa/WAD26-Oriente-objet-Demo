// ===================================================================================
//  CORRECTION — EXO 07 — Les raccourcis ThrowIf
// ===================================================================================

namespace Exception07;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        string[] pseudos = ["Neo", "", "Trinity", "MorpheusLeGrand"];

        foreach (string pseudo in pseudos)
        {
            try
            {
                // avant
                //if (string.IsNullOrWhiteSpace(pseudo))
                //{
                //    throw new ArgumentException("le pseudo est vide");
                //}

                // maintenant => une ligne
                ArgumentException.ThrowIfNullOrWhiteSpace(pseudo);

                // pas de raccourci pour la longueur d'un string => on garde notre if
                if (pseudo.Length > 10)
                {
                    throw new ArgumentException("le pseudo est trop long (10 max)");
                }

                Console.WriteLine($"Bienvenue {pseudo}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Refusé : {ex.Message}");
            }
        }

        // consigne 2
        int[] ages = [25, -3, 130];

        // consigne 3
        foreach (int age in ages)
        {
            try
            {
                // si age < 0 => exception
                ArgumentOutOfRangeException.ThrowIfLessThan(age, 0);

                // si age > 120 => exception
                ArgumentOutOfRangeException.ThrowIfGreaterThan(age, 120);

                Console.WriteLine($"Âge accepté : {age}");
            }
            // consigne 4
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Refusé : {ex.Message}");
            }
        }

        // consigne 5
        // c'est C# qui écrit le message, en anglais
        // et il met tout seul le nom de la variable => (Parameter 'age')
        // pratique pour savoir QUELLE variable pose problème
    }
}
