// ===================================================================================
//  CORRECTION — EXO 20 — Synthèse : le zoo
// ===================================================================================

namespace Interface20;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        List<Animal> zoo = new List<Animal>();

        zoo.Add(new Perroquet { Nom = "Coco" });
        zoo.Add(new Dauphin { Nom = "Bulle" });
        zoo.Add(new Cygne { Nom = "Blanche" });
        zoo.Add(new Lion { Nom = "Léo" });

        // consigne 5
        List<IVoler> voliere = new List<IVoler>();

        // consigne 6
        foreach (Animal animal in zoo)
        {
            // tous les animaux mangent => pas besoin de tester
            animal.Manger();

            // 2 if séparés => le cygne passe dans les deux
            if (animal is IVoler volant)
            {
                Console.Write("   -> ");
                volant.Voler();

                voliere.Add(volant);
            }

            if (animal is INager nageur)
            {
                Console.Write("   -> ");
                nageur.Nager();
            }
        }

        // consigne 7
        Console.WriteLine($"Dans la volière : {voliere.Count} animaux");
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    // ce que TOUS les animaux ont => dans le parent
    internal abstract class Animal
    {
        public string Nom { get; set; }

        public void Manger()
        {
            Console.WriteLine($"{Nom} mange");
        }
    }

    // consigne 2
    // ce que SEULEMENT certains savent faire => interfaces
    internal interface IVoler
    {
        void Voler();
    }

    internal interface INager
    {
        void Nager();
    }

    // consigne 3
    internal class Perroquet : Animal, IVoler
    {
        public void Voler()
        {
            Console.WriteLine($"{Nom} vole dans la volière");
        }
    }

    internal class Dauphin : Animal, INager
    {
        public void Nager()
        {
            Console.WriteLine($"{Nom} nage dans le bassin");
        }
    }

    internal class Cygne : Animal, IVoler, INager
    {
        public void Voler()
        {
            Console.WriteLine($"{Nom} vole dans la volière");
        }

        public void Nager()
        {
            Console.WriteLine($"{Nom} nage dans le bassin");
        }
    }

    internal class Lion : Animal
    {
    }
}
