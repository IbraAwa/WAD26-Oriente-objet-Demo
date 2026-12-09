using Demo01.Encapsulation.Models;

namespace Demo01.Encapsulation.Steps;

public static class Internal
{
    public static void Executer()
    {
        Console.WriteLine("internal");
        Console.WriteLine();

        // Marque est internal
        // on est dans le même projet (Demo01.Encapsulation)
        // donc ici ça marche comme public
        VoitureInternal voiture = new VoitureInternal { Marque = "Peugeot" };

        Console.WriteLine($"Marque : {voiture.Marque}");
        voiture.Klaxonner();

        // mais si un autre projet utilisait VoitureInternal
        // il aurait pas accès à Marque
        // pourquoi ? car internal
    }
}
