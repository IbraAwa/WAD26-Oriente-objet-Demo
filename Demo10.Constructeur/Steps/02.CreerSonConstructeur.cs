using Demo10.Constructeur.Models;

namespace Demo10.Constructeur.Steps;

public static class CreerSonConstructeur
{
    // allez voir Models/Personne.cs
    // on a écrit notre propre constructeur
    // public Personne(string prenom, string nom)

    // => maintenant le prénom et le nom sont OBLIGATOIRES au new
    // impossible d'oublier, C# vous bloque avant même de lancer

    public static void Executer()
    {
        Console.WriteLine("Créer son constructeur");
        Console.WriteLine();

        Console.WriteLine("avant le new");

        // regardez la console : le message du constructeur s'affiche ICI
        // => le constructeur est appelé au moment du new
        Personne personne = new Personne("Jean", "Doe");

        Console.WriteLine("après le new");
        Console.WriteLine();

        // version courte
        // C# sait déjà que c'est une Personne grâce à la gauche
        Personne personne2 = new("Marie", "Curie");

        Console.WriteLine();
        Console.WriteLine($"{personne.Prenom} {personne.Nom}");
        Console.WriteLine($"{personne2.Prenom} {personne2.Nom}");

        // le constructeur par défaut a disparu
        // dès qu'on écrit son propre constructeur, C# retire le vide
        //Personne vide = new Personne(); => erreur CS1729

        // oublier le nom => impossible
        //Personne oubli = new Personne("Marie"); => erreur CS1729

        // les accolades non plus => le new a besoin de ses parenthèses
        //Personne accolades = new Personne { Prenom = "Marie", Nom = "Curie" }; => erreur CS1729
    }
}
