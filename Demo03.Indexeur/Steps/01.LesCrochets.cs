using Demo03.Indexeur.Models;

namespace Demo03.Indexeur.Steps;

public static class LesCrochets
{
    // les crochets [ ] vous les connaissez déjà
    // avec les tableaux et les listes

    public static void Executer()
    {
        Console.WriteLine("Les crochets");
        Console.WriteLine();

        // un tableau => on va chercher avec la position
        string[] jours = ["Lun", "Mar", "Mer", "Jeu", "Ven", "Sam", "Dim"];
        Console.WriteLine($"Premier jour : {jours[0]}");

        // pareil avec une liste
        List<string> marques = new List<string> { "Audi", "Tesla", "Peugeot" };
        Console.WriteLine($"Deuxième marque : {marques[1]}");

        // maintenant notre garage
        // regardez Models/Garage.cs
        Garage garage = new Garage();
        garage.Ajouter(new Voiture { Plaque = "1-ABC-123", Marque = "Audi" });

        // les voitures sont dans une liste private
        // donc impossible
        //Console.WriteLine(garage._voitures[0].Marque);

        // comment je récupère la voiture alors ?
        // et si on pouvait écrire garage[0] directement ?
        // c'est ça un indexeur => étape suivante
    }
}
