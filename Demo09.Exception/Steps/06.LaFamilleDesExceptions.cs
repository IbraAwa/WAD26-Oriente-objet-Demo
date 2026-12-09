namespace Demo09.Exceptions.Steps;

public static class LaFamilleDesExceptions
{
    // les exceptions c'est des classes comme les autres
    // et elles héritent les unes des autres (démo 05)

    //       ENFANT                :     PARENT
    // ArgumentNullException       : ArgumentException : Exception
    // ArgumentOutOfRangeException : ArgumentException : Exception
    // ArgumentException           : Exception

    // et tout en haut => Exception, la mère de toutes les exceptions

    // polymorphisme (démo 06) : un enfant peut être rangé dans le parent
    // => catch (ArgumentException) attrape aussi ses enfants
    // => catch (Exception) attrape tout le monde

    public static void Executer()
    {
        Console.WriteLine("La famille des exceptions");
        Console.WriteLine();

        // prénom null => ArgumentNullException
        Tester(null, 20);

        // prénom vide => ArgumentException
        Tester(" ", 20);

        // âge trop petit => ArgumentOutOfRangeException
        Tester("Jean", 15);

        // tout est bon => pas d'exception
        Tester("Jean", 20);
    }

    private static void Tester(string prenom, int age)
    {
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(prenom);
            ArgumentOutOfRangeException.ThrowIfLessThan(age, 18);

            Console.WriteLine($"{prenom} {age} ans => ok");
        }
        // un seul catch... et pourtant il attrape les trois
        catch (ArgumentException ex)
        {
            // GetType() vient de object (démo 05) => le vrai type de l'exception
            Console.WriteLine($"{ex.GetType().Name} attrapée par catch (ArgumentException)");
        }
    }
}
