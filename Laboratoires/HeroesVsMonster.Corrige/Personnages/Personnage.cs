using HeroesVsMonster.Des;

namespace HeroesVsMonster.Personnages;

// ❓ Pourquoi Personnage est abstraite ? → 📖 Documentations/Personnage.md, Q1
internal abstract class Personnage
{
    protected Personnage(int x, int y)
    {
        // ❓ Pourquoi la force et l'endurance ne sont pas reçues en paramètre ? → 📖 Documentations/Personnage.md, Q2
        EnduranceDeBase = LancerCaracteristique();
        ForceDeBase = LancerCaracteristique();
        ChangerPosition(x, y);

        // ❓ ⚠️ On lit Endurance (et donc un bonus redéfini par l'enfant) dans le constructeur : c'est dangereux ? → 📖 Documentations/Personnage.md, Q6
        PointsDeVie = PointsDeVieMax;
    }

    // ❓ Pourquoi une caractéristique « de base » ET une caractéristique calculée ? → 📖 Documentations/Personnage.md, Q3
    public int EnduranceDeBase { get; }

    public int ForceDeBase { get; }

    public int Endurance => EnduranceDeBase + BonusEndurance;

    public int Force => ForceDeBase + BonusForce;

    // ❓ Pourquoi virtual, et pas abstract comme Espece ? → 📖 Documentations/Personnage.md, Q4
    protected virtual int BonusEndurance => 0;

    protected virtual int BonusForce => 0;

    public int PointsDeVieMax => Endurance + CalculerModificateur(Endurance);

    // ❓ Pourquoi PointsDeVie a un private set ? → 📖 Documentations/Personnage.md, Q5
    public int PointsDeVie { get; private set; }

    public bool EstVivant => PointsDeVie > 0;

    public int X { get; private set; }

    public int Y { get; private set; }

    public abstract string Espece { get; }

    public abstract char Symbole { get; }

    // ❓ Nom est virtual et retourne Espece : pourquoi ? → 📖 Documentations/Personnage.md, Q7
    public virtual string Nom => Espece;


    // ❓ Garder les 3 meilleurs dés sur 4 : comment ? → 📖 Documentations/Personnage.md, Q8
    private static int LancerCaracteristique()
    {
        De de6 = De.Creer(1, 6);
        int total = 0;
        int plusPetit = de6.Maximum;

        for (int i = 0; i < 4; i++)
        {
            int lancer = de6.Lance();
            total += lancer;

            if (lancer < plusPetit)
                plusPetit = lancer;
        }

        return total - plusPetit;
    }

    private static int CalculerModificateur(int valeur)
    {
        if (valeur < 5)
            return -1;

        if (valeur < 10)
            return 0;

        if (valeur < 15)
            return 1;

        return 2;
    }

    // ❓ Pourquoi protected ? → 📖 Documentations/Personnage.md, Q9
    protected void ChangerPosition(int x, int y)
    {
        if (x < 0 || y < 0)
            throw new ArgumentOutOfRangeException(nameof(x), "la position d'un personnage ne peut pas être négative");

        X = x;
        Y = y;
    }

    protected void RestaurerPointsDeVie()
    {
        PointsDeVie = PointsDeVieMax;
    }


    public int Frapper(Personnage cible)
    {
        if (cible == null)
            throw new ArgumentNullException(nameof(cible), "il faut une cible à frapper");

        if (cible == this)
            throw new ArgumentException("un personnage ne peut pas se frapper lui-même", nameof(cible));

        if (!EstVivant)
            throw new InvalidOperationException($"{Nom} est mort : il ne peut plus frapper.");

        if (!cible.EstVivant)
            throw new InvalidOperationException($"{cible.Nom} est déjà mort.");

        De de4 = De.Creer(1, 4);
        int degats = de4.Lance() + CalculerModificateur(Force);

        // ❓ PerdrePointsDeVie() est private : comment je peux l'appeler sur un AUTRE personnage ? → 📖 Documentations/Personnage.md, Q10
        cible.PerdrePointsDeVie(degats);

        return degats;
    }

    private void PerdrePointsDeVie(int degats)
    {
        PointsDeVie -= degats;

        // un personnage meurt à 0 PV ou moins : on n'affiche pas de PV négatifs
        if (PointsDeVie < 0)
            PointsDeVie = 0;
    }

    // Loup | End 12 | For 9 | PV 13/13
    public override string ToString()
    {
        return $"{Espece} | End {Endurance} | For {Force} | PV {PointsDeVie}/{PointsDeVieMax}";
    }
}
