namespace MagicFacile.Entities;

// ❓ Pourquoi Animal n'est pas abstraite, alors que Magie l'est ? → 📖 Documentations/Animal.md, Q1
// ❓ Pourquoi un constructeur private et une méthode Creer() ? → 📖 Documentations/Section.md, Q1
internal class Animal
{
    private Animal(string nom, string description)
    {
        Nom = nom;
        Description = description;
    }

    public string Nom { get; }

    public string Description { get; }


    public static Animal Creer(string nom, string description)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentNullException(nameof(nom), "le nom de l'animal est obligatoire");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException(nameof(description), "la description de l'animal est obligatoire");

        return new Animal(nom.Trim(), description.Trim());
    }

    // Phénix, l'oiseau de feu qui renaît de ses cendres
    public override string ToString()
    {
        return $"{Nom}, {Description}";
    }
}
