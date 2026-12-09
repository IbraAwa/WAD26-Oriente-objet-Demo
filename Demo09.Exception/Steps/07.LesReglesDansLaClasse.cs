using Demo09.Exceptions.Models;

namespace Demo09.Exceptions.Steps;

public static class LesReglesDansLaClasse
{
    // allez voir Models/Personne.cs
    // les vérifs sont DANS la classe, plus dans Program.cs
    // private set + constructeur + méthodes private

    // ici on essaie de créer des personnes
    // si une règle est pas respectée => le new lance une exception => la personne existe pas

    public static void Executer()
    {
        Console.WriteLine("Les règles dans la classe");
        Console.WriteLine();

        Personne personne = new Personne("Jean", 25, "jean@mail.be");
        Console.WriteLine($"{personne.Prenom} {personne.Age} ans avec email : {personne.Email}");

        // impossible de tricher de l'extérieur => private set
        //personne.Prenom = ""; => erreur CS0272

        // impossible d'appeler une vérif toute seule => méthode private
        //personne.InsertAge(12); => erreur CS0122

        Console.WriteLine();

        Creer("", 25, "vide@mail.be");
        Creer("Marie", 15, "marie@mail.be");
        Creer("Paul", 30, "paul.mail.be");
        Creer("Lucie", 30, "lucie@@mail.be");
        Creer("Sophie", 22, "sophie@mail.be");
    }

    private static void Creer(string prenom, int age, string email)
    {
        try
        {
            Personne personne = new Personne(prenom, age, email);

            // on arrive ici seulement si le new a réussi
            Console.WriteLine($"{personne.Prenom} est créée");
        }
        catch (ArgumentException ex)
        {
            // le new a échoué => la personne existe pas
            Console.WriteLine($"refusé : {ex.Message}");
        }
    }
}
