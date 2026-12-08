// ===================================================================================
//  CORRECTION — EXO 13 — Tester avec is : est-ce qu'il a signé le contrat ?
// ===================================================================================

namespace Interface13;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        List<Fruit> corbeille = new List<Fruit>();

        corbeille.Add(new Banane { Nom = "Banane" });
        corbeille.Add(new Pomme { Nom = "Pomme" });
        corbeille.Add(new Orange { Nom = "Orange" });

        // consigne 5
        foreach (Fruit fruit in corbeille)
        {
            // fruit is IEplucher => "est-ce que ce fruit a signé le contrat IEplucher ?"
            if (fruit is IEplucher)
            {
                // je sais qu'il a signé => je peux caster sans risque
                IEplucher fruitAEplucher = (IEplucher)fruit;
                fruitAEplucher.Eplucher();
            }
            else
            {
                Console.WriteLine($"{fruit.Nom} : on la mange avec la peau");
            }

            // consigne 6
            // erreur CS1061 => Fruit ne contient pas de définition pour Eplucher
            // la variable fruit est de type Fruit, et Fruit connait pas Eplucher()
            // => il faut d'abord le caster en IEplucher
            //fruit.Eplucher();
        }
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Fruit
    {
        public string Nom { get; set; }
    }

    // consigne 2
    internal interface IEplucher
    {
        void Eplucher();
    }

    // consigne 3
    internal class Banane : Fruit, IEplucher
    {
        public void Eplucher()
        {
            Console.WriteLine($"{Nom} : on l'épluche");
        }
    }

    internal class Orange : Fruit, IEplucher
    {
        public void Eplucher()
        {
            Console.WriteLine($"{Nom} : on l'épluche");
        }
    }

    internal class Pomme : Fruit
    {
    }
}
