using MagicFacile.Interfaces;

namespace MagicFacile.Entities.Potions;

// ❓ Une classe peut vraiment signer 3 interfaces ? → 📖 Documentations/Philtre.md, Q1
internal class Philtre : Potion, IBuvable, IJetable, IMalfaisante
{
    private Philtre(string nom, string description, string recette, string malus) : base(nom, description, recette)
    {
        Malus = malus;
    }

    // ❓ Un seul Malus pour IMalfaisante, alors que le philtre se boit ET se lance ? → 📖 Documentations/Philtre.md, Q2
    public string Malus { get; }

    protected override string Libelle => "le philtre";


    public static Philtre Creer(string nom, string description, string recette, string malus)
    {
        if (string.IsNullOrWhiteSpace(malus))
            throw new ArgumentNullException(nameof(malus), "le philtre doit retirer quelque chose");

        return new Philtre(nom, description, recette, malus.Trim());
    }

    // Tu bois Philtre de sommeil... endormi pendant une heure pour toi !
    public string Boire()
    {
        return $"Tu bois {Nom}... {Malus} pour toi !";
    }

    // Tu lances Philtre de sommeil : endormi pendant une heure pour ta cible !
    public string Lancer()
    {
        return $"Tu lances {Nom} : {Malus} pour ta cible !";
    }
}
