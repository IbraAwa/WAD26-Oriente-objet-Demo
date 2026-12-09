namespace Demo10.Constructeur.Models;

// Teacher : Personne
// un professeur EST UNE personne
// il a un prénom, un nom, un âge (hérités de Personne) + un matricule
internal class Teacher : Personne
{
    public int Matricule { get; set; }


    // : base(prenom, nom, age)
    // base => le parent (Personne)
    // je donne au constructeur de Personne ce dont il a besoin
    // et le matricule je le garde pour moi

    // base(prenom, nom, age) => 3 valeurs
    // donc C# prend le constructeur de Personne avec 3 paramètres

    // pourquoi le : base(...) est obligatoire ici ?
    // Personne n'a plus de constructeur vide (on a écrit les nôtres)
    // donc C# sait pas comment construire la partie Personne tout seul
    // sans le : base(...) => erreur CS1729 (pas de constructeur vide dans Personne)

    // et si le parent avait un constructeur vide ?
    // là C# appelle base() tout seul, en cachette
    // pas besoin de l'écrire
    public Teacher(string prenom, string nom, int age, int matricule) : base(prenom, nom, age)
    {
        // quand on arrive ici, la partie Personne est DÉJÀ construite
        // Prenom, Nom et Age sont déjà remplis
        Matricule = matricule;

        Console.WriteLine($"constructeur de Teacher : matricule {Matricule}");
    }
}
