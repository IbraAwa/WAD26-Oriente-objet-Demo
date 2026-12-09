using Demo04.SurchargeOperateur.Models;

namespace Demo04.SurchargeOperateur.Steps;

public static class ComparerLesReferences
{
    // et si on compare deux pièces sans surcharger == ?
    // une classe c'est un type référence
    // la variable contient pas la pièce, elle contient l'adresse de la pièce en mémoire
    // donc par défaut == compare les adresses, pas ce qu'il y a dedans

    public static void Executer()
    {
        Console.WriteLine("Comparer deux références");
        Console.WriteLine();

        MonnaieSansOperateur monnaieA = new()
        {
            Devise = "EUR",
            Valeur = 2
        };

        MonnaieSansOperateur monnaieB = new()
        {
            Devise = "EUR",
            Valeur = 2
        };

        // même devise, même valeur
        // mais 2 new => 2 objets différents en mémoire
        if (monnaieA == monnaieB)
        {
            Console.WriteLine("monnaieA et monnaieB c'est pareil");
        }
        else
        {
            Console.WriteLine("monnaieA et monnaieB c'est pas pareil");
        }

        // ici pas de new
        // monnaieC pointe sur le même objet que monnaieA
        MonnaieSansOperateur monnaieC = monnaieA;

        if (monnaieA == monnaieC)
        {
            Console.WriteLine("monnaieA et monnaieC c'est pareil");
        }

        // pourtant deux pièces de 2 EUR pour nous c'est la même chose
        // comment on dit à C# de comparer la valeur ? => étape suivante
    }
}
