using Demo02.ClassesEtProprietes.Models;

namespace Demo02.ClassesEtProprietes.Steps;

public static class ProprietesEtAccolades
{
    // une propriété c'est ce que la voiture a : une marque, un kilometrage
    // public string Marque { get; set; }

    // get => pour lire la valeur
    // set => pour donner une valeur

    public static void Executer()
    {
        Console.WriteLine("Les propriétés et les accolades");
        Console.WriteLine();

        // avec les accolades on donne les valeurs
        // directement quand on crée la voiture
        // ça passe dans le set de chaque propriété
        Voiture voiture1 = new Voiture
        {
            Marque = "Peugeot",
            Kilometrage = 15000
        };

        // la même chose en plus court avec new()
        Voiture voiture2 = new() { Marque = "Tesla", Kilometrage = 300 };

        // quand on lit ça passe dans le get
        Console.WriteLine($"Voiture 1 : {voiture1.Marque} {voiture1.Kilometrage} km");
        Console.WriteLine($"Voiture 2 : {voiture2.Marque} {voiture2.Kilometrage} km");
    }
}
