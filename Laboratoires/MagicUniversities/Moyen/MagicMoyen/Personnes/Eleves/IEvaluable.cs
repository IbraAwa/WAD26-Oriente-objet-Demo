using MagicMoyen.Sections;

namespace MagicMoyen.Personnes.Eleves;

// ❓ Pourquoi c'est Eleve qui signe ce contrat, et pas Personne ? → 📖 Documentations/IEvaluable.md, Q2
internal interface IEvaluable
{
    void AjouterNote(Note note);

    // ❓ Deux méthodes CalculerMoyenne() avec le même nom ? → 📖 Documentations/IEvaluable.md, Q1
    double CalculerMoyenne();

    double CalculerMoyenne(Section section);
}
