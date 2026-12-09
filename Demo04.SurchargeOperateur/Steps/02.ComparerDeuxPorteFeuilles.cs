using Demo04.SurchargeOperateur.Models;

namespace Demo04.SurchargeOperateur.Steps;

public static class ComparerDeuxPorteFeuilles
{
    // allez voir dans PorteFeuille
    // operator == et operator !=
    // on compare le montant total des deux portefeuilles

    public static void Executer()
    {
        Console.WriteLine("Comparer deux portefeuilles");
        Console.WriteLine();

        PorteFeuille porteFeuilleA = new();

        Monnaie monnaieA1 = new()
        {
            Devise = "EUR",
            Valeur = 2
        };

        Monnaie monnaieA2 = new()
        {
            Devise = "EUR",
            Valeur = 1
        };

        porteFeuilleA.Monnaies.Add(monnaieA1);
        porteFeuilleA.Monnaies.Add(monnaieA2);

        PorteFeuille porteFeuilleB = new();

        Monnaie monnaieB1 = new()
        {
            Devise = "EUR",
            Valeur = 0.50m
        };

        Monnaie monnaieB2 = new()
        {
            Devise = "EUR",
            Valeur = 0.10m
        };

        Monnaie monnaieB3 = new()
        {
            Devise = "EUR",
            Valeur = 0.40m
        };

        Monnaie monnaieB4 = new()
        {
            Devise = "EUR",
            Valeur = 2
        };

        porteFeuilleB.Monnaies.Add(monnaieB1);
        porteFeuilleB.Monnaies.Add(monnaieB2);
        porteFeuilleB.Monnaies.Add(monnaieB3);
        porteFeuilleB.Monnaies.Add(monnaieB4);


        if(porteFeuilleA == porteFeuilleB)
        {
            Console.WriteLine("J'ai le même montant dans les deux portefeuilles");
        }

        if(porteFeuilleA != porteFeuilleB)
        {
            Console.WriteLine("Je n'ai pas le même montant dans les deux portefeuilles");
        }
    }
}
