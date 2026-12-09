using Demo10.Constructeur.Models;

namespace Demo10.Constructeur.Steps;

public static class PlusieursConstructeurs
{
    // allez voir Models/Personne.cs
    // il y a DEUX constructeurs
    // un avec prénom + nom
    // un avec prénom + nom + âge

    // une classe peut avoir plusieurs constructeurs
    // si elle en a aucun => elle a le constructeur vide par défaut (étape 1)

    public static void Executer()
    {
        Console.WriteLine("Plusieurs constructeurs");
        Console.WriteLine();

        // comment C# sait lequel appeler ?
        // il regarde ce que vous donnez entre les parenthèses

        // 2 valeurs => le constructeur (prenom, nom)
        Personne personne = new("Jean", "Baptiste");

        // 3 valeurs => le constructeur (prenom, nom, age)
        Personne personne1 = new("Jean", "Baptiste", 35);

        Console.WriteLine();
        Console.WriteLine($"{personne.Prenom} {personne.Nom} {personne.Age} ans");
        Console.WriteLine($"{personne1.Prenom} {personne1.Nom} {personne1.Age} ans");

        // pourquoi 0 ans pour le premier ?
        // on a pas donné l'âge => Age garde la valeur par défaut d'un int => 0
    }
}
