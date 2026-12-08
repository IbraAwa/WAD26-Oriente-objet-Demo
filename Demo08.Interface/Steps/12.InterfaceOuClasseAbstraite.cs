using Demo08.Interface.Interfaces;
using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class InterfaceOuClasseAbstraite
{
    // les deux => pas de new, et un contrat que les enfants doivent respecter
    // alors je prends quoi ?

    // classe abstraite => "est un"
    // un pigeon EST UN oiseau
    // elle peut avoir du code (Pondre()), des propriétés avec des valeurs, un constructeur
    // => le tronc commun d'une même famille
    // on hérite d'UNE seule classe

    // interface => "sait faire"
    // un pigeon SAIT voler, un avion aussi
    // juste le contrat, pas de code
    // => un comportement, peu importe la famille
    // on implémente autant d'interfaces qu'on veut

    // la question à se poser :
    // "est-ce que c'est ce qu'il EST ?" => classe (abstraite ou pas)
    // "est-ce que c'est ce qu'il SAIT FAIRE ?" => interface

    // et souvent on utilise les deux en même temps => Canard : Oiseau, IVolant, IPlonger

    public static void Executer()
    {
        Console.WriteLine("Interface ou classe abstraite ?");
        Console.WriteLine();

        Canard canard = new Canard
        {
            Nom = "Le canard",
            AltitudeMax = 300
        };

        // ce qu'il EST
        Console.WriteLine($"Le canard est un Oiseau : {canard is Oiseau}");

        // ce qu'il SAIT FAIRE
        Console.WriteLine($"Le canard sait voler : {canard is IVolant}");
        Console.WriteLine($"Le canard sait plonger : {canard is IPlonger}");
        Console.WriteLine($"Le canard sait glisser : {canard is IGlisser}");
    }
}
