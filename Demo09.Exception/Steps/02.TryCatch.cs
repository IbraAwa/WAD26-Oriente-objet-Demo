namespace Demo09.Exceptions.Steps;

public static class TryCatch
{
    // le même code que l'étape 1, mais dans un try

    // le try essaie votre logique
    // si il trouve une exception il la passe au catch
    // le catch la rattrape et met les infos de l'exception dans le "ex"

    // dès qu'une exception arrive dans le try
    // on saute direct dans le catch => le reste du try est ignoré

    public static void Executer()
    {
        Console.WriteLine("Try catch");
        Console.WriteLine();

        int[] moyennes = [12, 9, 15, 8];

        try
        {
            int step = 0;
            while (step < 10)
            {
                Console.WriteLine(moyennes[step]);
                step++;
            }

            // jamais affiché => on a sauté dans le catch avant
            Console.WriteLine("Fin de la boucle");
        }
        catch (Exception ex)
        {
            // ex.Message => le message de l'exception (en anglais, c'est C# qui l'écrit)
            Console.WriteLine($"Erreur : {ex.Message}");
        }

        // cette fois le programme plante pas => il continue
        Console.WriteLine("Je continue tranquille");
    }
}
