using Demo02.ClassesEtProprietes.Models;

namespace Demo02.ClassesEtProprietes.Steps;

public static class GetSetNouvelleMethode
{
    // Marque dans VoiturePrivate
    // nouvelle méthode : plus besoin de la variable _marque
    // on utilise field
    // le set vérifie que la marque est pas vide

    public static void Executer()
    {
        Console.WriteLine("Get et Set nouvelle méthode");
        Console.WriteLine();

        VoiturePrivate voiture = new VoiturePrivate("1-ABC-123") { Marque = "Audi" };
        Console.WriteLine($"Marque : {voiture.Marque}");

        try
        {
            // le set refuse
            VoiturePrivate voitureErreur = new VoiturePrivate("1-ABC-123") { Marque = "" };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }
}
