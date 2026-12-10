namespace HeroesVsMonster.Personnages.Monstres;

// ❓ Pourquoi Monstre est abstraite, alors qu'elle n'ajoute presque rien ? → 📖 Documentations/Monstre.md, Q1
internal abstract class Monstre : Personnage
{
    protected Monstre(int x, int y) : base(x, y)
    {
    }

    public bool EstDepouille { get; private set; }

    public bool EstVisible { get; private set; }


    // ❓ Pourquoi c'est le monstre qui vérifie, et pas le héros ? → 📖 Documentations/Monstre.md, Q2
    public void EtreDepouille()
    {
        if (EstVivant)
            throw new InvalidOperationException($"Le monstre ({Nom}) est encore vivant : impossible de le dépouiller.");

        if (EstDepouille)
            throw new InvalidOperationException($"Le monstre ({Nom}) a déjà été dépouillé.");

        EstDepouille = true;
    }

    // ❓ Pourquoi une méthode Apparaitre(), et pas un set public sur EstVisible ? → 📖 Documentations/Monstre.md, Q3
    public void Apparaitre()
    {
        EstVisible = true;
    }
}
