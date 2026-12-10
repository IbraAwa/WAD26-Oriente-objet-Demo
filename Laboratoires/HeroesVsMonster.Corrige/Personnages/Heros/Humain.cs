namespace HeroesVsMonster.Personnages.Heros;

internal class Humain : Heros
{
    private Humain(string nom, int x, int y) : base(nom, x, y)
    {
    }

    public override string Espece => "Humain";

    // ❓ Le bonus ne touche pas à EnduranceDeBase : comment il s'ajoute ? → 📖 Documentations/Humain.md, Q1
    protected override int BonusEndurance => 1;

    protected override int BonusForce => 1;


    // ❓ Creer() ne vérifie rien : à quoi il sert ? → 📖 Documentations/Humain.md, Q2
    public static Humain Creer(string nom, int x, int y)
    {
        return new Humain(nom, x, y);
    }
}
