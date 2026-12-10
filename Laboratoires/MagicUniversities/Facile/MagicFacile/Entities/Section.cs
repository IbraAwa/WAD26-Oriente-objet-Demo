namespace MagicFacile.Entities;

// ❓ Pourquoi un constructeur private et une méthode Creer(), alors qu'en démo le constructeur est public ? → 📖 Documentations/Section.md, Q1
// ❓ Quels sont les avantages et les inconvénients de Creer() ? → 📖 Documentations/Section.md, Q2
// ❓ Lequel on voit le plus en entreprise ? → 📖 Documentations/Section.md, Q3
internal class Section
{
    private Section(string nom, string description)
    {
        Nom = nom;
        Description = description;
    }

    public string Nom { get; }

    public string Description { get; }


    // ❓ Pourquoi static ? → 📖 Documentations/Section.md, Q4
    public static Section Creer(string nom, string description)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentNullException(nameof(nom), "le nom de la section est obligatoire");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException(nameof(description), "la description de la section est obligatoire");

        // tout est bon => maintenant seulement on appelle le constructeur private
        return new Section(nom.Trim(), description.TrimStart().TrimEnd());
    }

    // ❓ Pourquoi override ? Et c'est quoi $"..." ? → 📖 Documentations/Section.md, Q5
    public override string ToString()
    {
        return $"Section : {Nom}{Environment.NewLine}" +
               $"   -> {Description}";
    }


}
