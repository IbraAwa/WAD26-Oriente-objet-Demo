using HeroesVsMonster.Des;

namespace HeroesVsMonster.Personnages.Monstres;

internal class Orque : Monstre, IPorteurDOr
{
    private Orque(int x, int y) : base(x, y)
    {
        // ❓ L'orque et le dragonnet tirent leur or de la même façon : on ne pourrait pas le mettre en commun ? → 📖 Documentations/Orque.md, Q1
        Or = De.Creer(1, 6).Lance();
    }

    public override string Espece => "Orque";

    public override char Symbole => 'O';

    public int Or { get; }

    protected override int BonusForce => 1;


    public static Orque Creer(int x, int y)
    {
        return new Orque(x, y);
    }
}
