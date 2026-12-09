using Demo01.Encapsulation.Models;

namespace Demo01.Encapsulation.Steps;

public static class Private
{
    public static void Executer()
    {
        Console.WriteLine("private");
        Console.WriteLine();

        // impossible de donner la marque avec les accolades
        // car Marque est private
        // donc uniquement accessible dans VoiturePrivate
        //VoiturePrivate voitureErreur = new VoiturePrivate { Marque = "Peugeot" };

        VoiturePrivate voiture = new VoiturePrivate();

        // on est obligé de passer par la méthode de la classe
        voiture.ChangerMarque("Peugeot");

        // impossible de lire la marque non plus
        //Console.WriteLine(voiture.Marque);

        // par contre Klaxonner est dans la classe
        // donc elle, elle a accès à la marque
        voiture.Klaxonner();
    }
}
