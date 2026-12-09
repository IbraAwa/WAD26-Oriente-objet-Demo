using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class ImplementerUneInterface
{
    // allez voir dans Pigeon
    // internal class Pigeon : Oiseau, IVolant

    // une classe => on HÉRITE
    // une interface => on IMPLÉMENTE (on signe le contrat)
    // le ':' pour une interface vous pouvez le traduire "sait faire"
    // un pigeon EST UN oiseau et il SAIT voler

    // signer le contrat => obligé d'écrire TOUT ce qu'il y a dedans
    // enlevez Voler() dans Pigeon => erreur, Pigeon n'implémente pas IVolant.Voler()
    // pareil si vous enlevez AltitudeMax

    // astuce Visual Studio :
    // Ctrl + . sur le IVolant souligné en rouge => "Implémenter l'interface"
    // il vous écrit tout avec throw new NotImplementedException()
    // à vous de remplacer par votre code

    public static void Executer()
    {
        Console.WriteLine("Implémenter une interface");
        Console.WriteLine();

        Pigeon pigeon = new Pigeon
        {
            // vient d'Oiseau (héritage)
            Nom = "Le pigeon",

            // vient de IVolant (interface)
            AltitudeMax = 1500
        };

        // vient de IVolant
        pigeon.Voler();

        // vient d'Oiseau
        pigeon.Pondre();
    }
}
