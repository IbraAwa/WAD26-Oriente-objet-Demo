using HeroesVsMonster.Personnages.Heros;
using HeroesVsMonster.Personnages.Monstres;

namespace HeroesVsMonster.Combats;

internal class Combat
{
    private Combat(Heros heros, Monstre monstre)
    {
        Heros = heros;
        Monstre = monstre;
    }

    // ❓ Pourquoi un Combat a un Heros et un Monstre, et n'hérite de rien ? → 📖 Documentations/Combat.md, Q1
    public Heros Heros { get; }

    public Monstre Monstre { get; }

    public int NumeroTour { get; private set; }

    public bool EstTermine => !Heros.EstVivant || !Monstre.EstVivant;


    public static Combat Creer(Heros heros, Monstre monstre)
    {
        if (heros == null)
            throw new ArgumentNullException(nameof(heros), "un combat a besoin d'un héros");

        if (monstre == null)
            throw new ArgumentNullException(nameof(monstre), "un combat a besoin d'un monstre");

        if (!heros.EstVivant)
            throw new InvalidOperationException($"{heros.Nom} est mort : il ne peut plus combattre. Crée un nouveau héros !");

        if (!monstre.EstVivant)
            throw new InvalidOperationException($"Le monstre ({monstre.Nom}) est déjà mort.");

        monstre.Apparaitre();

        return new Combat(heros, monstre);
    }

    // ❓ Pourquoi JouerTour() retourne un texte, au lieu de faire Console.WriteLine() ? → 📖 Documentations/Combat.md, Q2
    // ❓ Pourquoi le héros frappe en premier ? → 📖 Documentations/Combat.md, Q3
    public string JouerTour()
    {
        if (EstTermine)
            throw new InvalidOperationException("Le combat est déjà terminé.");

        NumeroTour++;
        string recit = $"--- Tour {NumeroTour} ---";

        int degats = Heros.Frapper(Monstre);
        recit += $"{Environment.NewLine}{Heros.Nom} frappe {Monstre.Nom} : {degats} dégât(s), il lui reste {Monstre.PointsDeVie} PV.";

        if (!Monstre.EstVivant)
            return recit + Environment.NewLine + Terminer();

        degats = Monstre.Frapper(Heros);
        recit += $"{Environment.NewLine}{Monstre.Nom} frappe {Heros.Nom} : {degats} dégât(s), il lui reste {Heros.PointsDeVie} PV.";

        if (!Heros.EstVivant)
            recit += $"{Environment.NewLine}{Heros.Nom} est mort... Fin de l'aventure.";

        return recit;
    }

    // ❓ Pourquoi le butin et le repos sont ici, et pas dans Program.cs ? → 📖 Documentations/Combat.md, Q4
    private string Terminer()
    {
        int orAvant = Heros.Or;
        int cuirAvant = Heros.Cuir;

        Heros.Depouiller(Monstre);
        Heros.SeReposer();

        return $"{Monstre.Nom} est vaincu ! Butin : +{Heros.Or - orAvant} or, +{Heros.Cuir - cuirAvant} cuir.{Environment.NewLine}"
             + $"{Heros.Nom} se repose et retrouve ses {Heros.PointsDeVie} PV.";
    }
}
