using HeroesVsMonster.Des;

namespace HeroesVsMonster.Personnages.Monstres;

// ❓ Pourquoi une classe static ? Et pourquoi pas une méthode dans Monstre ? → 📖 Documentations/Bestiaire.md, Q1
internal static class Bestiaire
{
    // ❓ Pourquoi le type de retour est Monstre, alors qu'on crée un Loup, un Orque ou un Dragonnet ? → 📖 Documentations/Bestiaire.md, Q2
    public static Monstre CreerMonstreAuHasard(int x, int y)
    {
        De de3 = De.Creer(1, 3);

        switch (de3.Lance())
        {
            case 1: return Loup.Creer(x, y);
            case 2: return Orque.Creer(x, y);
            default: return Dragonnet.Creer(x, y);
        }
    }
}
