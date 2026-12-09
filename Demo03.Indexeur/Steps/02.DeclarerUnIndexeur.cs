using Demo03.Indexeur.Models;

namespace Demo03.Indexeur.Steps;

public static class DeclarerUnIndexeur
{
    // allez voir dans Garage
    // public Voiture this[int position]
    // l'objet garage s'utilise comme un tableau

    public static void Executer()
    {
        Console.WriteLine("Déclarer un indexeur");
        Console.WriteLine();

        Garage garage = new Garage();
        garage.Ajouter(new Voiture { Plaque = "1-ABC-123", Marque = "Audi" });
        garage.Ajouter(new Voiture { Plaque = "2-DEF-456", Marque = "Tesla" });

        // on lit => ça passe dans le get de l'indexeur
        Console.WriteLine($"Place 0 : {garage[0].Marque}");
        Console.WriteLine($"Place 1 : {garage[1].Marque}");

        // on écrit => ça passe dans le set de l'indexeur
        // on remplace la Tesla par une Peugeot
        garage[1] = new Voiture { Plaque = "3-GHI-789", Marque = "Peugeot" };

        Console.WriteLine();
        Console.WriteLine("Après le remplacement");
        Console.WriteLine($"Place 1 : {garage[1].Marque}");
    }
}
