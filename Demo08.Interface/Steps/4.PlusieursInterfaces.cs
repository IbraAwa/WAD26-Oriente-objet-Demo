using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class PlusieursInterfaces
{
    // allez voir dans Pingouin et Canard
    // internal class Pingouin : Oiseau, IPlonger, IGlisser
    // internal class Canard : Oiseau, IVolant, IPlonger

    // une classe => UN SEUL parent
    // mais autant d'interfaces qu'on veut, séparées par des virgules
    // => c'est ça qui remplace l'héritage multiple en C#

    // la classe parent toujours en PREMIER, après les interfaces
    //internal class Pingouin : IPlonger, Oiseau => erreur

    // pourquoi des petites interfaces ?
    // si j'avais fait une grosse interface IOiseau avec Voler(), Plonger() et Glisser()
    // le pigeon serait obligé de savoir plonger et glisser...
    // une interface = un comportement

    public static void Executer()
    {
        Console.WriteLine("Plusieurs interfaces");
        Console.WriteLine();

        Pingouin pingouin = new Pingouin
        {
            Nom = "Le pingouin"
        };

        // IPlonger
        pingouin.Plonger();

        // IGlisser
        pingouin.Glisser();

        // et plus de Voler() pour lui
        //pingouin.Voler(); => erreur, c'est ce qu'on voulait

        Console.WriteLine();

        Canard canard = new Canard
        {
            Nom = "Le canard",
            AltitudeMax = 300
        };

        // IVolant
        canard.Voler();

        // IPlonger
        canard.Plonger();
    }
}
