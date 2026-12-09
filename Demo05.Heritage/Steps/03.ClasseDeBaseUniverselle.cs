using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

public static class ClasseDeBaseUniverselle
{
    // Animal n'hérite de personne ?
    // faux => si on met rien, C# fait hériter de object (System.Object)
    // internal class Animal : object => c'est ce que C# fait tout seul

    // object c'est la mère de toutes les classes
    // donc toutes nos classes ont ses méthodes : ToString(), Equals(), GetHashCode(), GetType()

    public static void Executer()
    {
        Console.WriteLine("La classe de base universelle");
        Console.WriteLine();

        PoissonRouge poissonRouge = new PoissonRouge
        {
            Espece = "Carassius auratus",
            Age = 2
        };

        // ToString() on l'a jamais écrite
        // pourtant elle existe => elle vient de object
        // par défaut elle affiche le nom de la classe
        Console.WriteLine(poissonRouge.ToString());

        PoissonRouge autrePoissonRouge = new PoissonRouge
        {
            Espece = "Carassius auratus",
            Age = 2
        };

        // Equals() aussi vient de object
        // par défaut elle compare les références (comme == dans la démo 04)
        // 2 new => 2 objets différents => False
        Console.WriteLine($"Equals : {poissonRouge.Equals(autrePoissonRouge)}");

        // ces méthodes sont virtual dans object
        // donc on peut les redéfinir => étape suivante
    }
}
