namespace Demo09.Exceptions.Steps;

public static class PlusieursCatch
{
    // on peut mettre plusieurs catch
    // chaque catch attrape un type d'exception précis
    // => on réagit différemment selon l'erreur

    // C# lit les catch de haut en bas et prend le PREMIER qui correspond
    // donc le plus précis en haut, Exception (le plus général) tout en bas
    // si vous mettez catch (Exception) en premier => erreur CS0160
    // pourquoi ? Exception attrape déjà tout => les catch en dessous servent plus à rien

    public static void Executer()
    {
        Console.WriteLine("Plusieurs catch");
        Console.WriteLine();

        int[] moyennes = [12, 9, 15, 8];

        // 1er cas : la case 10 existe pas => IndexOutOfRangeException
        try
        {
            Console.WriteLine(moyennes[10]);
        }
        catch (IndexOutOfRangeException ex)
        {
            // on connait l'erreur => on sait quoi faire
            Console.WriteLine("Index out of range => envoyer des logs à la DB");
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            // on connait pas l'erreur => c'est grave
            Console.WriteLine("on ne connait pas l'erreur => envoyer un log critique directement à l'admin");
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine();

        // 2ème cas : "douze" c'est pas un nombre => FormatException
        // c'est pas une IndexOutOfRangeException => on passe le 1er catch
        // on descend jusqu'à Exception
        try
        {
            int moyenne = int.Parse("douze");
            Console.WriteLine(moyenne);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Index out of range => envoyer des logs à la DB");
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("on ne connait pas l'erreur => envoyer un log critique directement à l'admin");
            Console.WriteLine(ex.Message);
        }
    }
}
