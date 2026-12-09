namespace Demo09.Exceptions.Steps;

public static class LeCrash
{
    // une exception c'est une erreur qui arrive PENDANT que le programme tourne
    // le compilateur voit rien, tout est vert... et pourtant ça plante

    // ici le tableau a 4 cases => de 0 à 3
    // et je demande d'aller jusqu'à 10
    // à la case 4 => IndexOutOfRangeException

    // sans try catch => le programme s'arrête net
    // la ligne "Je continue tranquille" ne s'affiche jamais

    public static void Executer()
    {
        Console.WriteLine("Le crash");
        Console.WriteLine();

        int[] moyennes = [12, 9, 15, 8];

        int step = 0;
        while (step < 10)
        {
            Console.WriteLine(moyennes[step]);
            step++;
        }

        // jamais affiché => le programme est déjà mort
        Console.WriteLine("Je continue tranquille");
    }
}
