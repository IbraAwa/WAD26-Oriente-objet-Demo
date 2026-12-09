using Demo04.SurchargeOperateur.Models;

namespace Demo04.SurchargeOperateur.Steps;

public static class ComparerDeuxMonnaies
{
    // allez voir dans Monnaie
    // operator == et operator !=
    // cette fois on compare la valeur et la devise, plus l'adresse

    public static void Executer()
    {
        Console.WriteLine("Comparer deux monnaies");
        Console.WriteLine();

        Monnaie monnaieA = new()
        {
            Devise = "EUR",
            Valeur = 2
        };

        Monnaie monnaieB = new()
        {
            Devise = "EUR",
            Valeur = 2
        };

        // même code que l'étape d'avant
        // mais maintenant ça passe dans notre operator ==
        if (monnaieA == monnaieB)
        {
            Console.WriteLine("monnaieA et monnaieB c'est pareil");
        }
        else
        {
            Console.WriteLine("monnaieA et monnaieB c'est pas pareil");
        }

        Monnaie monnaieC = new()
        {
            Devise = "USD",
            Valeur = 2
        };

        // même valeur mais pas la même devise
        // ça passe dans notre operator !=
        if (monnaieA != monnaieC)
        {
            Console.WriteLine("monnaieA et monnaieC c'est pas pareil");
        }
    }
}
