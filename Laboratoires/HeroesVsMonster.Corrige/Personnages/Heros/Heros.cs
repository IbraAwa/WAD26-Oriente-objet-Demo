using HeroesVsMonster.Personnages.Monstres;

namespace HeroesVsMonster.Personnages.Heros;

// ❓ Le dossier s'appelle Heros, la classe aussi : pas de conflit ? → 📖 Documentations/ORGANISATION.md, Q9
internal abstract class Heros : Personnage
{
    protected Heros(string nom, int x, int y) : base(x, y)
    {
        Nom = InsererNom(nom);
    }

    // ❓ On peut redéfinir Nom avec une propriété qui a sa propre valeur ? → 📖 Documentations/Heros.md, Q1
    public override string Nom { get; }

    // ❓ Pourquoi Or et Cuir ont un private set ? → 📖 Documentations/Heros.md, Q2
    public int Or { get; private set; }

    public int Cuir { get; private set; }

    public override char Symbole => 'H';


    private string InsererNom(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentNullException(nameof(nom), "le héros doit avoir un nom");

        return nom.Trim();
    }

    // ❓ Comment le héros sait si le monstre a de l'or ou du cuir ? → 📖 Documentations/Heros.md, Q3
    public void Depouiller(Monstre monstre)
    {
        if (monstre == null)
            throw new ArgumentNullException(nameof(monstre), "il faut un monstre à dépouiller");

        if (!EstVivant)
            throw new InvalidOperationException($"{Nom} est mort : il ne peut plus dépouiller personne.");

        monstre.EtreDepouille();

        if (monstre is IPorteurDOr porteurDOr)
            Or += porteurDOr.Or;

        if (monstre is IDepecable depecable)
            Cuir += depecable.Cuir;
    }

    // ❓ PointsDeVie a un private set dans Personnage : comment le héros se soigne ? → 📖 Documentations/Heros.md, Q4
    public void SeReposer()
    {
        if (!EstVivant)
            throw new InvalidOperationException($"{Nom} est mort : il ne peut plus se reposer.");

        RestaurerPointsDeVie();
    }

    // ❓ Pourquoi le héros vérifie qu'il avance d'une seule case, mais pas les bords de la forêt ? → 📖 Documentations/Heros.md, Q5
    public void Deplacer(int x, int y)
    {
        if (!EstVivant)
            throw new InvalidOperationException($"{Nom} est mort : il ne peut plus bouger.");

        int distance = Math.Abs(x - X) + Math.Abs(y - Y);
        if (distance != 1)
            throw new ArgumentException("un héros avance d'une seule case à la fois (haut, bas, gauche ou droite)", nameof(x));

        ChangerPosition(x, y);
    }

    // Thorin, Nain | End 14 | For 11 | PV 15/15 | Or 4 | Cuir 2
    public override string ToString()
    {
        return $"{Nom}, {base.ToString()} | Or {Or} | Cuir {Cuir}";
    }
}
