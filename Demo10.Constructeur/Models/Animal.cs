namespace Demo10.Constructeur.Models;

// tout en haut de l'escalier
// Animal => le parent le plus éloigné du pigeon (son grand-parent)
// tous les animaux ont un nom
internal class Animal
{
    public string Nom { get; set; }

    public Animal(string nom)
    {
        Nom = nom;

        Console.WriteLine($"constructeur d'Animal : {Nom}");
    }
}
