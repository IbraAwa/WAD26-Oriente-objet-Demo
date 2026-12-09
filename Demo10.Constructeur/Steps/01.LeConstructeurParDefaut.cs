using Demo10.Constructeur.Models;

namespace Demo10.Constructeur.Steps;

public static class LeConstructeurParDefaut
{
    // allez voir Models/PersonneSansConstructeur.cs
    // aucun constructeur écrit dedans... et pourtant le new marche

    // C# par défaut donne à votre classe un constructeur
    // qui est vide
    // pourquoi ?
    // pour vous permettre de faire new() ou new PersonneSansConstructeur()

    // le constructeur c'est comme l'usine
    // la classe c'est le plan de la voiture
    // le constructeur c'est l'usine qui sort la voiture du plan
    // sans usine => pas de voiture

    public static void Executer()
    {
        Console.WriteLine("Le constructeur par défaut");
        Console.WriteLine();

        // new PersonneSansConstructeur() => appelle le constructeur vide caché
        // ensuite les accolades remplissent les propriétés
        PersonneSansConstructeur personne = new PersonneSansConstructeur
        {
            Prenom = "Jean",
            Nom = "Doe"
        };
        Console.WriteLine($"{personne.Prenom} {personne.Nom}");

        // le problème des accolades
        // rien ne m'oblige à tout remplir
        // j'ai oublié le nom => C# me dit rien
        PersonneSansConstructeur oubli = new PersonneSansConstructeur
        {
            Prenom = "Marie"
        };
        Console.WriteLine($"{oubli.Prenom} {oubli.Nom}");
        Console.WriteLine("le nom est vide... et C# a rien dit");

        // et si je veux OBLIGER à donner le prénom et le nom ?
        // => on écrit notre propre constructeur (étape 2)
    }
}
