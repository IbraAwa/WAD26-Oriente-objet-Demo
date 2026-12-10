using MagicFacile.Exceptions;

namespace MagicFacile.Entities.Personnes;

// ❓ Pourquoi Directeur hérite de Professeur, et pas d'Enseignant ? → 📖 Documentations/Directeur.md, Q1
// ❓ Pourquoi sealed ? → 📖 Documentations/Directeur.md, Q2
internal sealed class Directeur : Professeur
{
    // ❓ Pourquoi les 10 ans sont vérifiés ici, et la date de nomination dans Creer() ? → 📖 Documentations/Directeur.md, Q3
    private Directeur(string matricule, string nom, string prenom, DateTime dateNaissance, DateTime dateDebutCarriere, Section section, DateTime dateNomination)
        : base(matricule, nom, prenom, dateNaissance, dateDebutCarriere, section)
    {
        int experience = CalculerAnneesEntre(DateDebutCarriere, dateNomination);
        if (experience < 10)
            throw new ExperienceInsuffisanteException(experience, 10);

        DateNomination = dateNomination;
    }

    public DateTime DateNomination { get; }

    public int AnneesDeDirection => CalculerAnneesEntre(DateNomination, DateTime.Today);

    // ❓ Pourquoi base.Role ? → 📖 Documentations/Directeur.md, Q4
    public override string Role => $"directeur depuis {AnneesDeDirection} an(s), {base.Role}";

    // ❓ 70, alors que Professeur dit déjà 50 ? → 📖 Documentations/Directeur.md, Q5
    public override int PourcentageMagieMinimum => 70;


    public static Directeur Creer(string matricule, string nom, string prenom, DateTime dateNaissance, DateTime dateDebutCarriere, Section section, DateTime dateNomination)
    {
        if (dateNomination > DateTime.Today)
            throw new ArgumentOutOfRangeException(nameof(dateNomination), "la date de nomination ne peut pas être dans le futur");

        return new Directeur(matricule, nom, prenom, dateNaissance, dateDebutCarriere, section, dateNomination);
    }
}
