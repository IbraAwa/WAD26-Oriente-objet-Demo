namespace MagicFacile.Entities;

// ❓ Pourquoi Sort a une méthode Creer(), alors que Magie n'en a pas ? → 📖 Documentations/Sort.md, Q1
internal class Sort : Magie
{
    // ❓ Que fait : base(nom, description) ? → 📖 Documentations/Sort.md, Q3
    private Sort(string nom, string description, string incantation) : base(nom, description)
    {
        Incantation = incantation;
    }

    // les mots magiques à prononcer : "Aerolevis"
    public string Incantation { get; }

    // ❓ Pourquoi Libelle => "le sort" ? → 📖 Documentations/Sort.md, Q4
    protected override string Libelle => "le sort";


    // ❓ Pourquoi Creer() ne vérifie pas le nom et la description ? → 📖 Documentations/Sort.md, Q2
    public static Sort Creer(string nom, string description, string incantation)
    {
        if (string.IsNullOrWhiteSpace(incantation))
            throw new ArgumentNullException(nameof(incantation), "l'incantation du sort est obligatoire");

        return new Sort(nom, description, incantation.Trim());
    }

    // ❓ Pourquoi base.ToString() ? Et c'est quoi \" ? → 📖 Documentations/Sort.md, Q5
    public override string ToString()
    {
        return $"Sort : {base.ToString()}{Environment.NewLine}" +
               $"   -> incantation : \"{Incantation}\"";
    }
}
