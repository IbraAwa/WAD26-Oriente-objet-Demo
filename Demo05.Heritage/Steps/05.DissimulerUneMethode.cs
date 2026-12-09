using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

public static class DissimulerUneMethode
{
    // allez voir dans PoissonRouge
    // public new void Crier()

    // ici pas d'override
    // le mot new => je cache (je dissimule) la méthode Crier() d'animal
    // le new on le met seulement dans l'enfant

    // sans le new ça marche aussi
    // mais Visual Studio met un avertissement => il veut qu'on dise clairement qu'on cache la méthode

    public static void Executer()
    {
        Console.WriteLine("Dissimuler une méthode");
        Console.WriteLine();

        PoissonRouge poissonRouge = new PoissonRouge
        {
            Espece = "Carassius auratus",
            Age = 2
        };

        // la méthode cachée par new dans PoissonRouge
        poissonRouge.Crier();

        // ça a l'air de faire pareil qu'override...
        // mais pas du tout => étape suivante
    }
}
