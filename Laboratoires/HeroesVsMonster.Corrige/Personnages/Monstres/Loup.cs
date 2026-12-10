using HeroesVsMonster.Des;

namespace HeroesVsMonster.Personnages.Monstres;

internal class Loup : Monstre, IDepecable
{
    private Loup(int x, int y) : base(x, y)
    {
        // ❓ Pourquoi le cuir est tiré dans le constructeur ? → 📖 Documentations/Loup.md, Q1
        Cuir = De.Creer(1, 4).Lance();
    }

    public override string Espece => "Loup";

    public override char Symbole => 'L';

    public int Cuir { get; }

    // ❓ Le loup n'a pas de bonus : on n'écrit rien ? → 📖 Documentations/Loup.md, Q2


    public static Loup Creer(int x, int y)
    {
        return new Loup(x, y);
    }
}
