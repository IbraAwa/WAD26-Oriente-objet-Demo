using MagicFacile.Interfaces;

namespace MagicFacile.Entities.Potions;

// ❓ Pourquoi Potion d'abord, puis les interfaces ? Et on peut en signer plusieurs ? → 📖 Documentations/Elixir.md, Q1
internal class Elixir : Potion, IBuvable, IBienfaisante
{
    private Elixir(string nom, string description, string recette, string bonus) : base(nom, description, recette)
    {
        Bonus = bonus;
    }

    // ❓ Pourquoi Bonus et Boire() sont public, alors que dans l'interface il n'y a pas de public ? → 📖 Documentations/Elixir.md, Q2
    // ❓ Visual Studio avait écrit => throw new NotImplementedException(); c'est quoi ? → 📖 Documentations/Elixir.md, Q3
    public string Bonus { get; }

    protected override string Libelle => "l'élixir";


    // ❓ Pourquoi le message est écrit en dur, et n'utilise pas Libelle ? → 📖 Documentations/Elixir.md, Q4
    public static Elixir Creer(string nom, string description, string recette, string bonus)
    {
        if (string.IsNullOrWhiteSpace(bonus))
            throw new ArgumentNullException(nameof(bonus), "l'élixir doit donner quelque chose");

        return new Elixir(nom, description, recette, bonus.Trim());
    }

    // Tu bois Élixir de soin : +4 points de vie !
    public string Boire()
    {
        return $"Tu bois {Nom} : {Bonus} !";
    }
}
