using Demo02.ClassesEtProprietes.Models;

namespace Demo02.ClassesEtProprietes.Steps;

public static class ConstructeurOuMethode
{
    // Plaque { get; private set; }
    // tout le monde peut lire la plaque
    // mais seulement la classe peut la modifier
    // regardez Models/VoiturePrivate.cs

    public static void Executer()
    {
        Console.WriteLine("Constructeur ou méthode");
        Console.WriteLine();

        // impossible de donner la plaque avec les accolades
        // car le set est private
        //VoiturePrivate voitureErreur = new VoiturePrivate("1-ABC-123") { Plaque = "2-DEF-456" };

        // 1er moyen : le constructeur
        // la plaque on la donne entre les parenthèses
        // la marque on la donne entre les accolades
        VoiturePrivate voiture = new VoiturePrivate("1-ABC-123") { Marque = "Audi" };
        Console.WriteLine($"Plaque : {voiture.Plaque}");

        // 2ème moyen : une méthode de la classe
        voiture.Immatriculer("2-DEF-456");
        Console.WriteLine($"Plaque après Immatriculer : {voiture.Plaque}");
    }
}
