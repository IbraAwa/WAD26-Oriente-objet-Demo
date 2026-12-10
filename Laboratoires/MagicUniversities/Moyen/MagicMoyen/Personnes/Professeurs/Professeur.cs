using MagicMoyen.Sections;

namespace MagicMoyen.Personnes.Professeurs;

// ❓ Pourquoi Professeur est abstraite ? → 📖 Documentations/Professeur.md, Q1
// ❓ Pourquoi Professeur ne signe pas IExaminateur ? → 📖 Documentations/Professeur.md, Q2
internal abstract class Professeur : Personne
{
    protected Professeur(string matricule, string nom, string prenom, DateTime dateNaissance, DateTime dateDebutCarriere, Section section)
        : base(matricule, nom, prenom, dateNaissance)
    {
        Section = InsertSection(section);
        DateDebutCarriere = InsertDateDebutCarriere(dateDebutCarriere);
    }

    public DateTime DateDebutCarriere { get; }

    public Section Section { get; }

    public int AnneesDeProfessorat => CalculerAnneesEntre(DateDebutCarriere, DateTime.Today);

    // ❓ Pourquoi Role et PourcentageMagieMinimum sont redéfinis ici, et pas dans Enseignant ? → 📖 Documentations/Professeur.md, Q4
    public override string Role => $"professeur ({Section.Nom}) depuis {AnneesDeProfessorat} an(s)";

    public override int PourcentageMagieMinimum => 50;


    private Section InsertSection(Section section)
    {
        if (section == null)
            throw new ArgumentNullException(nameof(section), "le professeur doit avoir une section");

        return section;
    }

    // ❓ Comment on peut vérifier la règle des 18 ans, qui dépend de la date de naissance ? → 📖 Documentations/Professeur.md, Q3
    private DateTime InsertDateDebutCarriere(DateTime dateDebutCarriere)
    {
        if (dateDebutCarriere > DateTime.Today)
            throw new ArgumentOutOfRangeException(nameof(dateDebutCarriere), "la date de début de carrière ne peut pas être dans le futur");

        if (dateDebutCarriere < DateNaissance.AddYears(18))
            throw new ArgumentOutOfRangeException(nameof(dateDebutCarriere), "un professeur doit avoir au moins 18 ans au début de sa carrière");

        return dateDebutCarriere;
    }
}
