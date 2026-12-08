using Demo08.Interface.Interfaces;
using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class InterfaceEnParametre
{
    // regardez la méthode FaireDecoller en bas
    // le paramètre est de type IVolant
    // => elle accepte TOUT ce qui sait voler
    // pigeon, avion... et même une classe qui existe pas encore
    // tant qu'elle signe le contrat IVolant

    // c'est pour ça que les interfaces sont partout en C#
    // j'écris la méthode une fois, elle marche pour tout le monde

    public static void Executer()
    {
        Console.WriteLine("Une interface en paramètre");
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

        FaireDecoller(pigeon);
        FaireDecoller(avion);

        Pingouin pingouin = new Pingouin
        {
            Nom = "Le pingouin"
        };

        // le pingouin sait pas voler => il rentre pas dans la méthode
        //FaireDecoller(pingouin); => erreur
    }

    private static void FaireDecoller(IVolant volant)
    {
        Console.WriteLine("3... 2... 1... décollage !");

        // je sais pas si c'est un pigeon ou un avion
        // je sais juste qu'il a une méthode Voler()
        volant.Voler();
    }
}
