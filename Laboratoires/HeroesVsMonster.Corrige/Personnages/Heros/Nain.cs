namespace HeroesVsMonster.Personnages.Heros;

internal class Nain : Heros
{
    private Nain(string nom, int x, int y) : base(nom, x, y)
    {
    }

    public override string Espece => "Nain";

    // ❓ Pourquoi on ne redéfinit pas BonusForce ? → 📖 Documentations/Nain.md, Q1
    protected override int BonusEndurance => 2;


    public static Nain Creer(string nom, int x, int y)
    {
        return new Nain(nom, x, y);
    }
}
