namespace MagicFacile.Entities.Potions;

// ❓ Pourquoi Potion est abstraite, alors qu'elle est déjà l'enfant d'une classe abstraite ? → 📖 Documentations/Potion.md, Q1
// ❓ Pourquoi Potion n'écrit pas Libelle, et compile quand même ? → 📖 Documentations/Potion.md, Q3
internal abstract class Potion : Magie
{
    // ❓ Pourquoi pas de Creer(), et un constructeur protected ? → 📖 Documentations/Potion.md, Q2
    protected Potion(string nom, string description, string recette) : base(nom, description)
    {
        Recette = InsererRecette(recette);
    }

    // "Racine de mandragore, eau de source, plume de phénix"
    public string Recette { get; }


    // ❓ Pourquoi InsererRecette() retourne la recette ? → 📖 Documentations/Potion.md, Q4
    private string InsererRecette(string recette)
    {
        if (string.IsNullOrWhiteSpace(recette))
            throw new ArgumentNullException(nameof(recette), $"{Libelle} doit avoir une recette");

        return recette.Trim();
    }

    public override string ToString()
    {
        return $"Potion : {base.ToString()}{Environment.NewLine}" +
               $"   -> recette : {Recette}";
    }
}
