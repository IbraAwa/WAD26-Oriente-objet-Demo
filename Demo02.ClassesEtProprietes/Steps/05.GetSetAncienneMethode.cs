using Demo02.ClassesEtProprietes.Models;

namespace Demo02.ClassesEtProprietes.Steps;

public static class GetSetAncienneMethode
{
    // Kilometrage dans VoiturePrivate
    // ancienne méthode : une variable private _kilometrage
    // + un get et un set écrits à la main
    // le set vérifie que le kilometrage est pas négatif

    public static void Executer()
    {
        Console.WriteLine("Get et Set ancienne méthode");
        Console.WriteLine();

        VoiturePrivate voiture = new VoiturePrivate("1-ABC-123") { Marque = "Audi", Kilometrage = 1000 };
        Console.WriteLine($"Kilometrage : {voiture.Kilometrage}");

        try
        {
            // le set refuse
            VoiturePrivate voitureErreur = new VoiturePrivate("1-ABC-123") { Marque = "Audi", Kilometrage = -500 };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }
}
