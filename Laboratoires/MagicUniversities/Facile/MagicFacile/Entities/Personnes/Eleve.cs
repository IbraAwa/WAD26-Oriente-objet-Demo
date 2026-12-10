using MagicFacile.Exceptions;
using MagicFacile.Interfaces;

namespace MagicFacile.Entities.Personnes;

internal class Eleve : Personne, IEvaluable
{
    // ❓ Pourquoi la liste des notes est private ? → 📖 Documentations/Personne.md, Q4
    private List<Note> _notes = new List<Note>();

    // ❓ Pourquoi l'âge est vérifié ici, dans le constructeur, et pas dans Creer() ? → 📖 Documentations/Eleve.md, Q1
    private Eleve(string matricule, string nom, string prenom, DateTime dateNaissance, int annee, Maison maison)
        : base(matricule, nom, prenom, dateNaissance)
    {
        if (Age < 11)
            throw new ArgumentOutOfRangeException(nameof(dateNaissance), $"un élève doit avoir au moins 11 ans ({Age} an(s))");

        InsererAnnee(annee);
        Maison = maison;
    }

    // ❓ Pourquoi Annee a un private set, alors que Maison n'a pas de set ? → 📖 Documentations/Eleve.md, Q2
    public int Annee { get; private set; }

    public Maison Maison { get; }

    public int NombreDeNotes => _notes.Count;

    public Note[] Notes => _notes.ToArray();

    public override string Role
    {
        get
        {
            if (Annee == 1)
                return $"élève de 1re année, maison {Maison.Nom}";

            return $"élève de {Annee}e année, maison {Maison.Nom}";
        }
    }

    public override int PourcentageMagieMinimum => PourcentagePourLAnnee(Annee);


    public static Eleve Creer(string matricule, string nom, string prenom, DateTime dateNaissance, int annee, Maison maison)
    {
        if (maison == null)
            throw new ArgumentNullException(nameof(maison), "l'élève doit avoir une maison");

        return new Eleve(matricule, nom, prenom, dateNaissance, annee, maison);
    }

    // ❓ Pourquoi InsererAnnee() ne retourne rien, alors que InsererNom() de Magie retourne le nom ? → 📖 Documentations/Eleve.md, Q3
    private void InsererAnnee(int annee)
    {
        if (annee < 1 || annee > 7)
            throw new ArgumentOutOfRangeException(nameof(annee), "l'année doit être entre 1 et 7");

        Annee = annee;
    }

    // ❓ Pourquoi private static ? → 📖 Documentations/Eleve.md, Q4
    private static int PourcentagePourLAnnee(int annee)
    {
        switch (annee)
        {
            case 1: return 0;
            case 2: return 5;
            case 3: return 10;
            case 4: return 20;
            case 5: return 35;
            case 6: return 45;
            default: return 50;
        }
    }


    public void AjouterNote(Note note)
    {
        if (note == null)
            throw new ArgumentNullException(nameof(note), "la note est obligatoire");

        _notes.Add(note);
    }

    // ❓ Pourquoi la moyenne se calcule avec les Sur20 ? → 📖 Documentations/Eleve.md, Q5
    public double CalculerMoyenne()
    {
        if (_notes.Count == 0)
            return 0;

        double total = 0;
        foreach (Note note in _notes)
            total += note.Sur20;

        return total / _notes.Count;
    }

    public double CalculerMoyenne(Section section)
    {
        double total = 0;
        int nombre = 0;

        foreach (Note note in _notes)
        {
            if (note.Section == section)
            {
                total += note.Sur20;
                nombre++;
            }
        }

        if (nombre == 0)
            return 0;

        return total / nombre;
    }


    // ❓ Pourquoi l'élève reçoit son pourcentage, au lieu de le calculer lui-même ? → 📖 Documentations/Eleve.md, Q6
    // ❓ Pourquoi trois exceptions différentes ? → 📖 Documentations/Eleve.md, Q7
    public void PasserAnneeSuivante(double pourcentageConnu)
    {
        if (Annee == 7)
            throw new InvalidOperationException($"{Prenom} {Nom} est déjà en 7e année.");

        double moyenne = CalculerMoyenne();
        if (moyenne < 10)
            throw new PassageRefuseException(Matricule, moyenne);

        int minimum = PourcentagePourLAnnee(Annee + 1);
        if (pourcentageConnu < minimum)
            throw new ConnaissancesInsuffisantesException(this, pourcentageConnu, minimum);

        InsererAnnee(Annee + 1);
    }
}
