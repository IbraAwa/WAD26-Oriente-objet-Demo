using MagicFacile.Interfaces;

namespace MagicFacile.Entities.Potions;

// ❓ Fiole ressemble beaucoup à Elixir : on ne pourrait pas mettre ce code en commun ? → 📖 Documentations/Fiole.md, Q1
internal class Fiole : Potion, IJetable, IMalfaisante
{
    private Fiole(string nom, string description, string recette, string malus) : base(nom, description, recette)
    {
        Malus = malus;
    }

    public string Malus { get; }

    protected override string Libelle => "la fiole";


    public static Fiole Creer(string nom, string description, string recette, string malus)
    {
        if (string.IsNullOrWhiteSpace(malus))
            throw new ArgumentNullException(nameof(malus), "la fiole doit retirer quelque chose");

        return new Fiole(nom, description, recette, malus.Trim());
    }

    // Tu lances Fiole explosive : -6 points de vie pour ta cible !
    public string Lancer()
    {
        return $"Tu lances {Nom} : {Malus} pour ta cible !";
    }
}
