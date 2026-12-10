using MagicFacile.Enums;

namespace MagicFacile.Entities;

// ❓ Une maison a un animal : héritage ou composition ? → 📖 Documentations/Maison.md, Q1
internal class Maison
{
    private Maison(string nom, string embleme, Couleur couleur, Animal animal)
    {
        Nom = nom;
        Embleme = embleme;
        Couleur = couleur;
        Animal = animal;
    }

    public string Nom { get; }

    public string Embleme { get; }

    public Couleur Couleur { get; }

    public Animal Animal { get; }


    public static Maison Creer(string nom, string embleme, Couleur couleur, Animal animal)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentNullException(nameof(nom), "le nom de la maison est obligatoire");

        if (string.IsNullOrWhiteSpace(embleme))
            throw new ArgumentNullException(nameof(embleme), "l'emblème de la maison est obligatoire");

        // ❓ Une enum peut contenir une couleur qui n'existe pas ? → 📖 Documentations/Maison.md, Q2
        if (!Enum.IsDefined(couleur))
            throw new ArgumentOutOfRangeException(nameof(couleur), "cette couleur n'existe pas");

        // ❓ Pourquoi if + throw, et pas ArgumentNullException.ThrowIfNull(animal) ? → 📖 Documentations/Maison.md, Q3
        if (animal == null)
            throw new ArgumentNullException(nameof(animal), "la maison doit avoir un animal");

        return new Maison(nom.Trim(), embleme.Trim(), couleur, animal);
    }

    // Braise (Rouge) - emblème : Une plume de feu sur un bouclier - animal : Phénix, l'oiseau de feu qui renaît de ses cendres
    public override string ToString()
    {
        return $"{Nom} ({Couleur}) - emblème : {Embleme} - animal : {Animal}";
    }
}
