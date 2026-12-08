using Demo08.Interface.Interfaces;
using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class InterfaceQuiHerite
{
    // allez voir dans IRapace et Aigle
    // internal interface IRapace : IVolant
    // internal class Aigle : Oiseau, IRapace

    // une interface peut hériter d'une autre interface
    // un rapace c'est quelqu'un qui vole ET qui chasse
    // donc IRapace = tout le contrat de IVolant + Chasser()

    // l'aigle a signé IRapace
    // => il doit écrire Chasser() ET AltitudeMax ET Voler()
    // enlevez Voler() dans Aigle => erreur

    // et une interface peut hériter de PLUSIEURS interfaces
    // internal interface IRapace : IVolant, IPlonger => permis
    // (les classes, toujours un seul parent)

    public static void Executer()
    {
        Console.WriteLine("Une interface qui hérite d'une autre");
        Console.WriteLine();

        Aigle aigle = new Aigle
        {
            Nom = "L'aigle",
            AltitudeMax = 4000
        };

        aigle.Voler();
        aigle.Chasser();

        Console.WriteLine();

        // un rapace est un volant
        // donc l'aigle rentre dans une variable IVolant
        IVolant volant = aigle;
        volant.Voler();

        Console.WriteLine($"L'aigle est un IRapace : {aigle is IRapace}");
        Console.WriteLine($"L'aigle est un IVolant : {aigle is IVolant}");
    }
}
