using Demo01.Encapsulation.Models;

namespace Demo01.Encapsulation.Steps;

public static class Protected
{
    public static void Executer()
    {
        Console.WriteLine("protected");
        Console.WriteLine();

        // Marque est protected
        // ici on est pas dans VoitureProtected et on est pas un enfant
        // donc impossible
        //VoitureProtected voitureErreur = new VoitureProtected { Marque = "Peugeot" };

        // Taxi est un enfant de VoitureProtected
        // c'est lui qui a le droit de changer la marque
        Taxi taxi = new Taxi();
        taxi.ChangerMarque("Toyota");

        // Klaxonner vient de VoitureProtected
        // Taxi l'a récupérée car c'est un enfant
        taxi.Klaxonner();

        // il existe aussi protected internal et private protected
        // c'est un mélange des deux, on les verra plus tard
    }
}
