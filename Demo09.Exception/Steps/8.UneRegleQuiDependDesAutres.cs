using Demo09.Exceptions.Models;

namespace Demo09.Exceptions.Steps;

public static class UneRegleQuiDependDesAutres
{
    // l'email doit être unique
    // Personne peut pas le savoir => elle connait pas les autres
    // allez voir Models/Agence.cs => c'est Inscrire() qui vérifie

    public static void Executer()
    {
        Console.WriteLine("Une règle qui dépend des autres");
        Console.WriteLine();

        Agence agence = new Agence();

        try
        {
            agence.Inscrire(new Personne("Jean", 25, "jean@mail.be"));
            agence.Inscrire(new Personne("Marie", 30, "marie@mail.be"));

            // la personne est valide toute seule => le new passe
            // mais l'email existe déjà dans l'agence => c'est Inscrire() qui refuse
            agence.Inscrire(new Personne("Jeannot", 40, "JEAN@mail.be"));

            // jamais affiché
            Console.WriteLine("Jeannot est inscrit");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"refusé : {ex.Message}");
        }

        // la liste est private
        //agence.Personnes.Add(...); => erreur CS0122
        // le seul moyen d'ajouter quelqu'un c'est Inscrire()

        Console.WriteLine();
        agence.Afficher();
    }
}
