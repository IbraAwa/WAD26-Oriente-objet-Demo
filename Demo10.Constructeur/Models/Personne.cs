namespace Demo10.Constructeur.Models;

internal class Personne
{
    public string Prenom { get; set; }

    public string Nom { get; set; }

    public int Age { get; set; }


    // le constructeur
    // c'est la méthode appelée au moment du new
    // même nom que la classe et pas de type de retour (même pas void)
    // ce qu'on met entre parenthèses => ce qu'on OBLIGE à donner au new

    // attention : dès que vous écrivez votre propre constructeur
    // C# vous retire le constructeur par défaut (le vide)
    // => new Personne() ne marche plus
    public Personne(string prenom, string nom)
    {
        Prenom = prenom;
        Nom = nom;

        // le Console.WriteLine c'est juste pour la démo
        // pour voir QUAND le constructeur est appelé
        Console.WriteLine($"constructeur de Personne (prénom, nom) : {Prenom} {Nom}");
    }


    // une classe peut avoir plusieurs constructeurs
    // même nom, mais pas les mêmes paramètres
    // C# choisit lequel appeler en regardant ce que vous donnez au new
    public Personne(string prenom, string nom, int age)
    {
        Prenom = prenom;
        Nom = nom;
        Age = age;

        Console.WriteLine($"constructeur de Personne (prénom, nom, âge) : {Prenom} {Nom} {Age} ans");
    }
}
