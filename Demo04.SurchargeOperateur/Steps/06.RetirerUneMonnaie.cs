using Demo04.SurchargeOperateur.Models;

namespace Demo04.SurchargeOperateur.Steps;

public static class RetirerUneMonnaie
{
    // allez voir dans PorteFeuille
    // public static PorteFeuille operator -(PorteFeuille pf, Monnaie monnaieARetirer)
    // pour trouver la pièce on utilise le == de Monnaie (étape 4)

    public static void Executer()
    {
        Console.WriteLine("Retirer une monnaie d'un portefeuille");
        Console.WriteLine();

        PorteFeuille porteFeuille = new();

        Monnaie monnaie1 = new()
        {
            Devise = "EUR",
            Valeur = 2
        };

        Monnaie monnaie2 = new()
        {
            Devise = "EUR",
            Valeur = 1
        };

        Monnaie monnaie3 = new()
        {
            Devise = "EUR",
            Valeur = 0.50m
        };

        porteFeuille += monnaie1;
        porteFeuille += monnaie2;
        porteFeuille += monnaie3;

        Console.WriteLine("Avant");
        foreach (Monnaie monnaie in porteFeuille.Monnaies)
        {
            Console.WriteLine($"{monnaie.Valeur} {monnaie.Devise}");
        }

        // attention c'est un nouvel objet, c'est pas monnaie2
        // mais grâce au == de Monnaie => même valeur, même devise => c'est pareil
        Monnaie pieceDeUnEuro = new()
        {
            Devise = "EUR",
            Valeur = 1
        };

        // pareil que porteFeuille = porteFeuille - pieceDeUnEuro
        porteFeuille -= pieceDeUnEuro;

        Console.WriteLine();
        Console.WriteLine("Après avoir retiré 1 EUR");
        foreach (Monnaie monnaie in porteFeuille.Monnaies)
        {
            Console.WriteLine($"{monnaie.Valeur} {monnaie.Devise}");
        }
    }
}
