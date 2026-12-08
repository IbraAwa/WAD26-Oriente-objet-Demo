using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class SansLienDeParente
{
    // allez voir dans Avion
    // internal class Avion : IVolant
    // pas de parent du tout, juste une interface => c'est permis

    // un pigeon et un avion => aucun lien de famille
    // pourtant les deux savent voler
    // avec l'héritage impossible de les regrouper (problème 2 de l'étape 1)
    // avec une interface => aucun souci

    // c'est LA grosse différence avec une classe abstraite :
    // la classe abstraite => la même famille
    // l'interface => n'importe qui, du moment qu'il sait le faire

    public static void Executer()
    {
        Console.WriteLine("Sans lien de parenté");
        Console.WriteLine();

        Pigeon pigeon = new Pigeon
        {
            Nom = "Le pigeon",
            AltitudeMax = 1500
        };

        Avion avion = new Avion
        {
            Nom = "L'avion",
            AltitudeMax = 11000
        };

        pigeon.Voler();
        avion.Voler();

        // l'avion a signé IVolant, pas Oiseau
        // donc pas de Pondre() pour lui
        //avion.Pondre(); => erreur
    }
}
