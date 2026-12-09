using Demo10.Constructeur.Models;

namespace Demo10.Constructeur.Steps;

public static class EffetEscalierDeuxClasses
{
    // allez voir Models/Teacher.cs
    // Teacher : Personne
    // public Teacher(...) : base(prenom, nom, age)

    // l'effet escalier
    // quand je fais new Teacher(...)
    // C# construit d'abord la partie Personne (le parent)
    // et ENSUITE la partie Teacher (l'enfant)

    // pourquoi ?
    // un professeur c'est une personne + un matricule
    // on peut pas ajouter un matricule à une personne qui existe pas encore
    // comme une maison : d'abord le rez-de-chaussée, ensuite l'étage

    // attention au piège
    // on LIT : Teacher(...) puis : base(...)
    // mais c'est le base(...) qui s'EXÉCUTE en premier
    // avant ce qu'il y a entre les accolades de Teacher

    public static void Executer()
    {
        Console.WriteLine("Effet escalier avec deux classes");
        Console.WriteLine();

        // regardez l'ordre dans la console
        // 1er => constructeur de Personne
        // 2ème => constructeur de Teacher
        Teacher professeur = new("Aurélien", "Strimelle", 30, 15669);

        Console.WriteLine();

        // le prénom, le nom et l'âge viennent de Personne
        // le matricule vient de Teacher
        Console.WriteLine($"{professeur.Prenom} {professeur.Nom}, {professeur.Age} ans, matricule {professeur.Matricule}");
    }
}
