using Demo01.Encapsulation.Models;

namespace Demo01.Encapsulation.Steps;

public static class Public
{
    // l'encapsulation c'est quoi ?
    // c'est décider qui a le droit de toucher aux données de notre classe
    // pour ça on met un mot devant : public, private, internal, protected

    // exemple
    // le volant de la voiture tout le monde peut le toucher => public
    // le moteur seul le garagiste peut le toucher => private

    public static void Executer()
    {
        Console.WriteLine("public");
        Console.WriteLine();

        // Marque est public
        // donc je peux lui donner une valeur avec les accolades
        VoiturePublic voiture = new VoiturePublic { Marque = "Peugeot" };

        // et je peux la lire
        Console.WriteLine($"Marque : {voiture.Marque}");

        voiture.Klaxonner();
    }
}
