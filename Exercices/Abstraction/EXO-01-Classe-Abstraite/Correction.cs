// ===================================================================================
//  CORRECTION — EXO 01 — Une classe abstraite : abstract class
// ===================================================================================

namespace Abstraction01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // tant que Meuble est une classe normale => ça marche
        // mais "un meuble" tout court, on sait pas à quoi ça ressemble => ça veut rien dire

        // consigne 4
        // erreur CS0144 => impossible de créer une instance du type abstrait Meuble
        //Meuble meuble = new Meuble { Nom = "Un meuble" };

        // consigne 5
        // Chaise n'est pas abstraite => on a le droit de faire new
        Chaise chaise = new Chaise { Nom = "Chaise de cuisine", NombrePieds = 4 };

        Console.WriteLine($"{chaise.Nom} avec {chaise.NombrePieds} pieds");

        // consigne 6
        // une chaise est un meuble => polymorphisme, comme d'hab
        Meuble meuble2 = chaise;

        Console.WriteLine($"Dans une variable Meuble : {meuble2.Nom}");

        // consigne 7
        // abstract interdit seulement de CRÉER un objet Meuble (le new)
        // la variable Meuble, elle, contient une chaise => un vrai objet
        // c'est comme dans la démo : Form form01 = new Cercle()
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1 et 4
    // abstract => cette classe sert seulement à être héritée, jamais à faire un new
    internal abstract class Meuble
    {
        public string Nom { get; set; }
    }

    // consigne 2
    internal class Chaise : Meuble
    {
        public int NombrePieds { get; set; }
    }
}
