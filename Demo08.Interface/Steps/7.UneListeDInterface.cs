using Demo08.Interface.Interfaces;
using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class UneListeDInterface
{
    // ma liste va accepter toutes les classes qui implémentent le contrat IVolant
    // oiseau, avion... peu importe la famille

    public static void Executer()
    {
        Console.WriteLine("Une liste d'interface");
        Console.WriteLine();

        List<IVolant> volants = new List<IVolant>();

        volants.Add(new Pigeon { Nom = "Le pigeon", AltitudeMax = 1500 });
        volants.Add(new Canard { Nom = "Le canard", AltitudeMax = 300 });

        // l'aigle a pas écrit IVolant mais IRapace
        // IRapace hérite de IVolant => donc ça passe (voir étape 11)
        volants.Add(new Aigle { Nom = "L'aigle", AltitudeMax = 4000 });

        // pas un oiseau => ça passe quand même
        volants.Add(new Avion { Nom = "L'avion", AltitudeMax = 11000 });

        // le pingouin a pas signé IVolant
        //volants.Add(new Pingouin { Nom = "Le pingouin" }); => erreur

        // chacun vole avec SA méthode Voler()
        foreach (IVolant volant in volants)
        {
            volant.Voler();
        }
    }
}
