namespace Demo09.Exceptions.Steps;

public static class LesRaccourcisThrowIf
{
    // le if + throw ça marche, mais on l'écrit tout le temps
    // C# a des raccourcis tout prêts => une ligne au lieu de quatre

    // ArgumentException.ThrowIfNullOrWhiteSpace(prenom)
    // => si prenom est null, vide ou que des espaces => exception

    // ArgumentNullException.ThrowIfNull(x)
    // => si x est null => exception

    // ArgumentOutOfRangeException.ThrowIfLessThan(age, 18)
    // => si age < 18 => exception
    // il y a aussi ThrowIfLessThanOrEqual, ThrowIfGreaterThan, ThrowIfGreaterThanOrEqual...

    // le message c'est C# qui l'écrit (en anglais)
    // et il met tout seul le nom de la variable dedans

    public static void Executer()
    {
        Console.WriteLine("Les raccourcis ThrowIf");
        Console.WriteLine();

        try
        {
            string prenom = " ";

            // avant
            //if (string.IsNullOrWhiteSpace(prenom))
            //{
            //    throw new ArgumentException("un prénom ne peut pas être vide");
            //}

            // maintenant
            ArgumentException.ThrowIfNullOrWhiteSpace(prenom);

            Console.WriteLine($"Bonjour {prenom}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine();

        try
        {
            int age = 15;

            // avant
            //if (age < 18)
            //{
            //    throw new ArgumentOutOfRangeException("age", "il faut avoir au moins 18 ans");
            //}

            // maintenant
            ArgumentOutOfRangeException.ThrowIfLessThan(age, 18);

            Console.WriteLine($"Vous avez {age} ans, bienvenue");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
