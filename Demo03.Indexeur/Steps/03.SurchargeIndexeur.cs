using Demo03.Indexeur.Models;

namespace Demo03.Indexeur.Steps;

public static class SurchargeIndexeur
{
    // dans Garage on a 2 indexeurs
    // this[int position] => par la place
    // this[string plaque] => par la plaque

    // comment C# sait lequel appeler ?
    // avec le type de ce qu'on met entre les crochets
    // un int => le premier, un string => le deuxième

    public static void Executer()
    {
        Console.WriteLine("Surcharge d'un indexeur");
        Console.WriteLine();

        Garage garage = new Garage();
        garage.Ajouter(new Voiture { Plaque = "1-ABC-123", Marque = "Audi" });
        garage.Ajouter(new Voiture { Plaque = "2-DEF-456", Marque = "Tesla" });

        // un int => par la place
        Voiture voiture1 = garage[0];
        Console.WriteLine($"Par la place : {voiture1.Marque}");

        // un string => par la plaque
        Voiture voiture2 = garage["2-DEF-456"];
        Console.WriteLine($"Par la plaque : {voiture2.Marque}");

        // l'indexeur par plaque a pas de set
        // donc impossible
        //garage["2-DEF-456"] = new Voiture { Plaque = "2-DEF-456", Marque = "BMW" };
    }
}
