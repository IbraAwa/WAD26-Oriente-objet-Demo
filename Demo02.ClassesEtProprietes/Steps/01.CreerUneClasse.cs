using Demo02.ClassesEtProprietes.Models;

namespace Demo02.ClassesEtProprietes.Steps;

public static class CreerUneClasse
{
    // classe ? une structure à respecter quand vous voulez créer un objet
    // objet ? l'objet c'est juste sa création

    // je vous donne un plan pour construire une voiture c'est une classe
    // la voiture construite devant moi c'est un objet

    // regardez Models/Voiture.cs

    public static void Executer()
    {
        Console.WriteLine("Créer une classe");
        Console.WriteLine();

        // new => on construit une voiture à partir du plan
        // on dit qu'on instancie la classe
        Voiture voiture1 = new Voiture();
        Voiture voiture2 = new Voiture();


        // Instanciation moderne
        Voiture voiture3 = new();

        // deux voitures construites avec le même plan
        // les deux savent klaxonner
        voiture1.Klaxonner();
        voiture2.Klaxonner();
        voiture3.Klaxonner();
    }
}
