using HeroesVsMonster.Des;

namespace HeroesVsMonster.Personnages.Monstres;

// ❓ Une classe peut signer deux interfaces ? → 📖 Documentations/Dragonnet.md, Q1
internal class Dragonnet : Monstre, IPorteurDOr, IDepecable
{
    private Dragonnet(int x, int y) : base(x, y)
    {
        Or = De.Creer(1, 6).Lance();
        Cuir = De.Creer(1, 4).Lance();
    }

    public override string Espece => "Dragonnet";

    public override char Symbole => 'D';

    public int Or { get; }

    public int Cuir { get; }

    protected override int BonusEndurance => 1;


    public static Dragonnet Creer(int x, int y)
    {
        return new Dragonnet(x, y);
    }
}
