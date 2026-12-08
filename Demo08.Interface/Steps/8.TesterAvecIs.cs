using Demo08.Interface.Interfaces;
using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class TesterAvecIs
{
    // j'ai une liste d'oiseaux => certains volent, d'autres plongent, d'autres les deux
    // comment savoir ce qu'un oiseau sait faire ?
    // le mot : is (démo 06) => ça marche aussi avec une interface
    // oiseau is IVolant => "est-ce que cet oiseau a signé le contrat IVolant ?"

    public static void Executer()
    {
        Console.WriteLine("Tester avec is");
        Console.WriteLine();

        List<Oiseau> oiseaux = new List<Oiseau>();

        oiseaux.Add(new Pigeon { Nom = "Le pigeon", AltitudeMax = 1500 });
        oiseaux.Add(new Pingouin { Nom = "Le pingouin" });
        oiseaux.Add(new Canard { Nom = "Le canard", AltitudeMax = 300 });

        foreach (Oiseau oiseau in oiseaux)
        {
            // tous les oiseaux pondent => pas besoin de tester
            oiseau.Pondre();

            // 1ère façon : je teste, puis je cast
            if (oiseau is IPlonger)
            {
                IPlonger plongeur = (IPlonger)oiseau;
                plongeur.Plonger();
            }

            // 2ème façon : je teste et je range dans une variable en une fois
            if (oiseau is IVolant volant)
            {
                volant.Voler();
            }
            else
            {
                Console.WriteLine($"{oiseau.Nom} ne vole pas");
            }

            Console.WriteLine();
        }
    }
}
