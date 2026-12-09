using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class LeProbleme
{
    // allez voir dans OiseauSansInterface et PingouinSansInterface
    // j'ai mis Voler() dans le parent => tous les oiseaux volent

    // problème 1 : le pingouin est un oiseau... mais il vole pas !
    // C# vous dira rien, mais c'est une erreur de conception (une erreur logique)

    // problème 2 : un avion vole aussi, mais c'est pas un oiseau
    // je vais pas faire Avion : Oiseau => un avion qui pond des oeufs ?

    // et un avion c'est déjà un véhicule
    // l'héritage multiple est interdit en C# (voir démo 05)
    //internal class Avion : Vehicule, Oiseau => erreur

    // la solution => l'interface (étape suivante)

    public static void Executer()
    {
        Console.WriteLine("Le problème");
        Console.WriteLine();

        OiseauSansInterface pigeon = new OiseauSansInterface
        {
            Nom = "Le pigeon"
        };

        pigeon.Voler();

        PingouinSansInterface pingouin = new PingouinSansInterface
        {
            Nom = "Le pingouin"
        };

        // aucune erreur... mais un pingouin qui vole ?
        pingouin.Voler();
    }
}
