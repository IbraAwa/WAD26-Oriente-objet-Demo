using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

public static class HeritageSimple
{
    // allez voir dans Animal et PoissonRouge
    // internal class PoissonRouge : Animal
    // le ':' => "est un" => un poisson rouge est un animal

    // Animal = classe parent (ou classe de base)
    // PoissonRouge = classe enfant (ou classe dérivée)

    public static void Executer()
    {
        Console.WriteLine("Héritage simple");
        Console.WriteLine();

        PoissonRouge poissonRouge = new PoissonRouge
        {
            // les propriétés du poisson rouge
            TempsSousLeau = 24,
            PossedeNageoire = true,

            // les propriétés de l'animal
            // on les a pas écrites dans PoissonRouge
            // pourtant elles sont là => c'est l'héritage
            Taille = 8,
            Poids = 0.1,
            Espece = "Carassius auratus", // Nom latin du poisson rouge
            Age = 2
        };

        Console.WriteLine($"Espèce : {poissonRouge.Espece}");
        Console.WriteLine($"Age : {poissonRouge.Age} ans");
        Console.WriteLine($"Temps sous l'eau : {poissonRouge.TempsSousLeau} h");

        // dans l'autre sens => impossible
        // un animal c'est pas forcément un poisson
        // donc Animal n'a pas TempsSousLeau
        //Animal animal = new Animal { TempsSousLeau = 24 };
    }
}
