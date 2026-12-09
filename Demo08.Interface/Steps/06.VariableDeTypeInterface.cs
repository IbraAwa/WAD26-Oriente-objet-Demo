using Demo08.Interface.Interfaces;
using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class VariableDeTypeInterface
{
    // pas de new IVolant()... mais une VARIABLE de type IVolant, oui
    // un pigeon sait voler => je peux le ranger dans une variable IVolant
    // c'est le polymorphisme (démo 06), mais avec une interface

    // par la variable IVolant on voit QUE ce qu'il y a dans le contrat
    // comme une étiquette collée sur l'objet

    public static void Executer()
    {
        Console.WriteLine("Une variable de type interface");
        Console.WriteLine();

        // la variable est de type IVolant
        // mais l'objet dedans c'est un vrai Pigeon
        IVolant volant = new Pigeon
        {
            Nom = "Le pigeon",
            AltitudeMax = 1500
        };

        volant.Voler();

        // Pondre() existe dans le pigeon
        // mais IVolant connait pas Pondre() => erreur
        //volant.Pondre();

        Console.WriteLine();

        // un seul canard
        Canard canard = new Canard
        {
            Nom = "Le canard",
            AltitudeMax = 300
        };

        // rangé dans 2 variables différentes
        // une seule new => c'est le MÊME objet, juste 2 étiquettes différentes
        IVolant canardQuiVole = canard;
        IPlonger canardQuiPlonge = canard;

        canardQuiVole.Voler();
        canardQuiPlonge.Plonger();

        // par l'étiquette IPlonger on voit pas Voler()
        //canardQuiPlonge.Voler(); => erreur
    }
}
