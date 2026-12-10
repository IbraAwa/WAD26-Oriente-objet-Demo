using HeroesVsMonster.Combats;
using HeroesVsMonster.Des;
using HeroesVsMonster.Personnages.Heros;
using HeroesVsMonster.Personnages.Monstres;

namespace HeroesVsMonster.Forets;

internal class Foret
{
    // ❓ Pourquoi const ? → 📖 Documentations/Foret.md, Q1
    public const int Taille = 15;

    private List<Monstre> _monstres = new List<Monstre>();

    private Foret(Heros heros)
    {
        Heros = heros;
    }

    public Heros Heros { get; }

    public Monstre[] Monstres => _monstres.ToArray();

    public int NombreMonstresVivants
    {
        get
        {
            int nombre = 0;
            foreach (Monstre monstre in _monstres)
            {
                if (monstre.EstVivant)
                    nombre++;
            }

            return nombre;
        }
    }

    public bool EstTerminee => !Heros.EstVivant || NombreMonstresVivants == 0;


    public static Foret Creer(Heros heros, int nombreMonstres)
    {
        if (heros == null)
            throw new ArgumentNullException(nameof(heros), "la forêt a besoin d'un héros");

        if (!heros.EstVivant)
            throw new InvalidOperationException($"{heros.Nom} est mort : il ne peut plus entrer dans la forêt. Crée un nouveau héros !");

        if (!EstDansLaForet(heros.X, heros.Y))
            throw new ArgumentOutOfRangeException(nameof(heros), $"le héros doit être dans la forêt (de 0 à {Taille - 1})");

        if (nombreMonstres < 1)
            throw new ArgumentOutOfRangeException(nameof(nombreMonstres), "il faut au moins un monstre dans la forêt");

        Foret foret = new Foret(heros);
        foret.PlacerMonstresAuHasard(nombreMonstres);

        return foret;
    }

    private static bool EstDansLaForet(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Taille && y < Taille;
    }


    // ❓ « Espacés d'au moins 2 cases » : comment on le vérifie ? → 📖 Documentations/Foret.md, Q2
    private bool EstLibre(int x, int y)
    {
        if (Math.Abs(Heros.X - x) <= 2 && Math.Abs(Heros.Y - y) <= 2)
            return false;

        foreach (Monstre monstre in _monstres)
        {
            if (Math.Abs(monstre.X - x) <= 2 && Math.Abs(monstre.Y - y) <= 2)
                return false;
        }

        return true;
    }

    // ❓ Pourquoi un nombre maximum d'essais ? → 📖 Documentations/Foret.md, Q3
    private void PlacerMonstresAuHasard(int nombreMonstres)
    {
        De dePosition = De.Creer(1, Taille);
        int essais = 0;

        while (_monstres.Count < nombreMonstres)
        {
            essais++;
            if (essais > 10000)
                throw new InvalidOperationException($"Impossible de placer {nombreMonstres} monstres espacés de 2 cases dans la forêt.");

            int x = dePosition.Lance() - 1;
            int y = dePosition.Lance() - 1;

            if (EstLibre(x, y))
                _monstres.Add(Bestiaire.CreerMonstreAuHasard(x, y));
        }
    }


    // ❓ Pourquoi CalculerX() et CalculerY() ? → 📖 Documentations/Foret.md, Q4
    private int CalculerX(Direction direction)
    {
        if (direction == Direction.Gauche)
            return Heros.X - 1;

        if (direction == Direction.Droite)
            return Heros.X + 1;

        return Heros.X;
    }

    private int CalculerY(Direction direction)
    {
        if (direction == Direction.Haut)
            return Heros.Y - 1;

        if (direction == Direction.Bas)
            return Heros.Y + 1;

        return Heros.Y;
    }

    // ❓ Pourquoi PeutDeplacerHeros(), alors que DeplacerHeros() vérifie déjà ? → 📖 Documentations/Foret.md, Q5
    public bool PeutDeplacerHeros(Direction direction)
    {
        return EstDansLaForet(CalculerX(direction), CalculerY(direction));
    }

    // ❓ Pourquoi DeplacerHeros() retourne un Combat (ou null) ? → 📖 Documentations/Foret.md, Q6
    public Combat DeplacerHeros(Direction direction)
    {
        if (EstTerminee)
            throw new InvalidOperationException("La partie est terminée.");

        if (!PeutDeplacerHeros(direction))
            throw new InvalidOperationException("Tu ne peux pas sortir de la forêt !");

        Heros.Deplacer(CalculerX(direction), CalculerY(direction));

        foreach (Monstre monstre in _monstres)
        {
            int distance = Math.Abs(monstre.X - Heros.X) + Math.Abs(monstre.Y - Heros.Y);

            if (monstre.EstVivant && distance == 1)
                return Combat.Creer(Heros, monstre);
        }

        return null;
    }

    // ❓ Pourquoi la forêt ne dessine pas la carte elle-même ? → 📖 Documentations/Foret.md, Q7
    public char LireCase(int x, int y)
    {
        if (Heros.X == x && Heros.Y == y)
            return Heros.Symbole;

        foreach (Monstre monstre in _monstres)
        {
            if (monstre.X == x && monstre.Y == y && monstre.EstVivant && monstre.EstVisible)
                return monstre.Symbole;
        }

        return '.';
    }
}
