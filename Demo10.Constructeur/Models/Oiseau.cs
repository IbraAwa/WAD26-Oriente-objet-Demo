namespace Demo10.Constructeur.Models;

// Oiseau : Animal
// la marche du milieu
// un oiseau a un nom (hérité d'Animal) + un plumage
internal class Oiseau : Animal
{
    public string Plumage { get; set; }

    // le nom c'est pas mon problème => je le donne à Animal avec base(nom)
    // le plumage c'est mon problème => je le garde
    public Oiseau(string nom, string plumage) : base(nom)
    {
        Plumage = plumage;

        Console.WriteLine($"constructeur d'Oiseau : plumage {Plumage}");
    }
}
