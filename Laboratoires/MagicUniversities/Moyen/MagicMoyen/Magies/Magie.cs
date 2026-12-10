namespace MagicMoyen.Magies;

// ❓ Pourquoi Magie n'a pas de méthode Creer() comme Section et Note ? → 📖 Documentations/Magie.md, Q1
internal abstract class Magie
{
    // ❓ Pourquoi protected et pas private ? → 📖 Documentations/Magie.md, Q2
    // ❓ Pourquoi vérifier le nom ici, et pas dans Sort.Creer() ? → 📖 Documentations/Magie.md, Q3
    protected Magie(string nom, string description)
    {
        Nom = InsertNom(nom);
        Description = InsertDescription(description);
    }

    public string Nom { get; }

    public string Description { get; }


    // ❓ C'est quoi Libelle, et pourquoi abstract ? → 📖 Documentations/Magie.md, Q6
    // ❓ ⚠️ Le piège : lire Libelle dans le constructeur → 📖 Documentations/Magie.md, Q7
    protected abstract string Libelle { get; }


    // ❓ Pourquoi InsertNom() retourne quelque chose, alors que dans le cours InsertPrenom() ne retourne rien ? → 📖 Documentations/Magie.md, Q4
    // ❓ Pourquoi private ? → 📖 Documentations/Magie.md, Q5
    private string InsertNom(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentNullException(nameof(nom), $"{Libelle} doit avoir un nom");

        return nom;
    }

    private string InsertDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException(nameof(description), $"{Libelle} doit avoir une description");

        return description;
    }

    public override string ToString()
    {
        return $"{Nom}{Environment.NewLine}" +
               $"   -> {Description}";
    }
}
