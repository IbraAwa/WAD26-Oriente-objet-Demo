using MagicMoyen.Personnes.Eleves;
using MagicMoyen.Sections;

namespace MagicMoyen.Personnes.Professeurs;

// ❓ La propriété Section remplit le contrat IExaminateur sans rien écrire ? → 📖 Documentations/Enseignant.md, Q2
internal class Enseignant : Professeur, IExaminateur
{
    private Enseignant(string matricule, string nom, string prenom, DateTime dateNaissance, DateTime dateDebutCarriere, Section section)
        : base(matricule, nom, prenom, dateNaissance, dateDebutCarriere, section)
    {
    }

    // ❓ Creer() ne vérifie rien : à quoi il sert ? → 📖 Documentations/Enseignant.md, Q1
    public static Enseignant Creer(string matricule, string nom, string prenom, DateTime dateNaissance, DateTime dateDebutCarriere, Section section)
    {
        return new Enseignant(matricule, nom, prenom, dateNaissance, dateDebutCarriere, section);
    }

    // ❓ Pourquoi le paramètre est un IEvaluable, et pas un Eleve ? → 📖 Documentations/IExaminateur.md, Q2
    public Note Evaluer(IEvaluable evalue, DateTime dateExamen, string sujet, double valeur, double sur)
    {
        if (evalue == null)
            throw new ArgumentNullException(nameof(evalue), "il faut quelqu'un à évaluer");

        // ❓ Pourquoi la note est créée avec la section de l'enseignant ? → 📖 Documentations/Enseignant.md, Q3
        Note note = Note.Creer(Section, dateExamen, sujet, valeur, sur);
        evalue.AjouterNote(note);

        return note;
    }
}
