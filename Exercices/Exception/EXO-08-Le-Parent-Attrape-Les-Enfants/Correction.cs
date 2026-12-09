// ===================================================================================
//  CORRECTION — EXO 08 — Le parent attrape les enfants
// ===================================================================================

namespace Exception08;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // null => ArgumentNullException
        Tester(null, 25);

        // vide => ArgumentException
        Tester("", 25);

        // âge négatif => ArgumentOutOfRangeException
        Tester("Neo", -5);

        // tout est bon => pas d'exception
        Tester("Neo", 25);

        // consigne 4
        // les exceptions sont des classes qui héritent les unes des autres
        //       ENFANT                :     PARENT
        // ArgumentNullException       : ArgumentException
        // ArgumentOutOfRangeException : ArgumentException
        // polymorphisme => un enfant peut être rangé dans le parent
        // donc catch (ArgumentException) attrape aussi ses enfants

        // consigne 5
        // ArgumentException : SystemException : Exception
        // Exception => la mère de toutes les exceptions
        // c'est pour ça que catch (Exception) attrape tout
    }

    // consigne 1
    private static void Tester(string pseudo, int age)
    {
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(pseudo);
            ArgumentOutOfRangeException.ThrowIfLessThan(age, 0);

            Console.WriteLine($"{pseudo} {age} ans => ok");
        }
        // consigne 2
        // un seul catch... et pourtant il attrape les trois
        catch (ArgumentException ex)
        {
            // GetType() vient de object => le VRAI type de l'exception
            Console.WriteLine($"{ex.GetType().Name} attrapée");
        }
    }
}
