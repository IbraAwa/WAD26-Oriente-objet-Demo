using Demo04.SurchargeOperateur.Models;

namespace Demo04.SurchargeOperateur.Steps;

public static class AjouterUneMonnaie
{
    // allez voir dans PorteFeuille
    // public static PorteFeuille operator +(PorteFeuille pf, Monnaie monnaieAAjouter)
    // pas obligé d'avoir deux fois le même type des deux côtés du +

    public static void Executer()
    {
        Console.WriteLine("Ajouter une monnaie dans un portefeuille");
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

        // PorteFeuille + Monnaie
        porteFeuille = porteFeuille + monnaie1;

        // le += on l'a pas écrit
        // pourtant ça marche
        // pourquoi ? car C# le transforme en porteFeuille = porteFeuille + monnaie2
        porteFeuille += monnaie2;

        foreach (Monnaie monnaie in porteFeuille.Monnaies)
        {
            Console.WriteLine($"{monnaie.Valeur} {monnaie.Devise}");
        }

        // dans l'autre sens => impossible
        // on a écrit PorteFeuille + Monnaie, pas Monnaie + PorteFeuille
        //porteFeuille = monnaie1 + porteFeuille;
    }
}
