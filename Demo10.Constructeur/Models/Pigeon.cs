namespace Demo10.Constructeur.Models;

// Pigeon : Oiseau
// Oiseau : Animal
// tout en bas de l'escalier => l'enfant
// un pigeon a un nom (Animal) + un plumage (Oiseau) + une ville
internal class Pigeon : Oiseau
{
    public string Ville { get; set; }

    // Pigeon donne le nom et le plumage à son parent Oiseau
    // Oiseau donne le nom à son parent Animal
    // chacun passe à son parent ce qui le concerne pas
    public Pigeon(string nom, string plumage, string ville) : base(nom, plumage)
    {
        Ville = ville;

        // j'utilise Nom ici alors que c'est Animal qui le remplit
        // ça marche car Animal est construit AVANT Pigeon
        // donc quand on arrive ici, Nom est déjà rempli
        Console.WriteLine($"constructeur de Pigeon : {Nom} vit à {Ville}");
    }
}
