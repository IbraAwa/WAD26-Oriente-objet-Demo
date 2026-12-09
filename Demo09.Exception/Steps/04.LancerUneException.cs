namespace Demo09.Exceptions.Steps;

public static class LancerUneException
{
    // jusqu'ici c'est C# qui lançait les exceptions tout seul
    // mais C# connait pas VOS règles
    // un prénom vide ? pour C# c'est un string comme un autre
    // pour nous c'est une erreur => on la lance nous-même avec throw

    // quand on throw une exception
    // on exécute plus le reste du code
    // on saute direct dans le catch

    public static void Executer()
    {
        Console.WriteLine("Lancer une exception");
        Console.WriteLine();

        try
        {
            string prenom = " ";

            if (string.IsNullOrWhiteSpace(prenom))
            {
                throw new ArgumentException("un prénom ne peut pas être vide");
            }

            // jamais affiché => le throw nous a fait sortir avant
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

            // attention avec ArgumentOutOfRangeException
            // si vous donnez UN seul texte => C# le prend pour le NOM de la variable, pas pour le message
            //throw new ArgumentOutOfRangeException("il faut au moins 18 ans"); => message bizarre
            // donc on donne les deux : le nom de la variable, puis le message
            if (age < 18)
            {
                throw new ArgumentOutOfRangeException("age", "il faut avoir au moins 18 ans");
            }

            Console.WriteLine($"Vous avez {age} ans, bienvenue");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
