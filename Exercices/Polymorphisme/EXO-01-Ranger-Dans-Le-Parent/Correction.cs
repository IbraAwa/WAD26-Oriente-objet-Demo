// ===================================================================================
//  CORRECTION — EXO 01 — Ranger un enfant dans une variable du parent (cast implicite)
// ===================================================================================

namespace Polymorphisme01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Pomme pomme = new Pomme
        {
            Nom = "Pomme",
            Couleur = "rouge",
            Variete = "Jonagold"
        };

        Console.WriteLine($"Dans une variable Pomme : {pomme.Nom} {pomme.Couleur}, variété {pomme.Variete}");

        // consigne 4
        // une pomme est un fruit => on a le droit
        // pas de parenthèses => cast implicite
        Fruit fruit = pomme;

        Console.WriteLine($"Dans une variable Fruit : {fruit.Nom} {fruit.Couleur}");

        // consigne 5
        // erreur CS1061 => Fruit ne contient pas de définition pour Variete
        // la variable est de type Fruit => on voit seulement ce qu'a un Fruit
        //Console.WriteLine(fruit.Variete);

        // consigne 6
        Console.WriteLine($"Le vrai type de l'objet : {fruit.GetType().Name}");

        // consigne 7
        // l'objet c'est toujours une Pomme
        // on a rien perdu, on a juste changé de "lunettes"
        // la variété est toujours là dans l'objet, mais avec une variable Fruit on la voit plus
        // => c'est ça le polymorphisme : un même objet qu'on peut voir de plusieurs façons
        // (Pomme, Fruit, et même object car tout hérite d'object)
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Fruit
    {
        public string Nom { get; set; }

        public string Couleur { get; set; }
    }

    // consigne 2
    internal class Pomme : Fruit
    {
        public string Variete { get; set; }
    }
}
