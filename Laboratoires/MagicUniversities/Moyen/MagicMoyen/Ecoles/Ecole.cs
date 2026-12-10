using MagicMoyen.Magies;
using MagicMoyen.Maisons;
using MagicMoyen.Personnes;
using MagicMoyen.Personnes.Eleves;
using MagicMoyen.Personnes.Professeurs;
using MagicMoyen.Sections;

namespace MagicMoyen.Ecoles;

internal class Ecole
{
    // ❓ Pourquoi les 5 listes sont private ? → 📖 Documentations/Ecole.md, Q1
    private List<Magie> _grimoire = new List<Magie>();
    private List<Maison> _maisons = new List<Maison>();
    private List<Section> _sections = new List<Section>();
    private List<Professeur> _professeurs = new List<Professeur>();
    private List<Eleve> _eleves = new List<Eleve>();

    // ❓ Il y a un Creer(), mais le constructeur peut encore lancer des exceptions ? → 📖 Documentations/Ecole.md, Q3
    private Ecole(string nom, int anneeFondation, List<Magie> grimoire, Directeur directeur)
    {
        Nom = nom;
        AnneeFondation = anneeFondation;

        // ❓ Pourquoi recopier le grimoire, au lieu de faire _grimoire = grimoire ? → 📖 Documentations/Ecole.md, Q4
        foreach (Magie magie in grimoire)
            AjouterMagie(magie);

        AjouterSection(directeur.Section);
        EngagerProfesseur(directeur);
        Directeur = directeur;
    }

    // ❓ Pourquoi la vérification est dans le set, avec field ? → 📖 Documentations/Ecole.md, Q2
    public string Nom
    {
        get;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(Nom), "le nom de l'école est obligatoire");

            field = value.Trim();
        }
    }

    public int AnneeFondation { get; }

    public Directeur Directeur { get; }

    public int Anciennete => DateTime.Today.Year - AnneeFondation;

    public int NombreEleves => _eleves.Count;

    public int NombreProfesseurs => _professeurs.Count;

    public Magie[] Grimoire => _grimoire.ToArray();

    public Maison[] Maisons => _maisons.ToArray();

    public Section[] Sections => _sections.ToArray();

    public Professeur[] Professeurs => _professeurs.ToArray();

    public Eleve[] Eleves => _eleves.ToArray();


    public static Ecole Creer(string nom, int anneeFondation, List<Magie> grimoire, Directeur directeur)
    {
        if (grimoire == null)
            throw new ArgumentNullException(nameof(grimoire), "l'école doit ouvrir avec son grimoire");

        if (directeur == null)
            throw new ArgumentNullException(nameof(directeur), "l'école doit ouvrir avec son directeur");

        if (anneeFondation > DateTime.Today.Year)
            throw new ArgumentOutOfRangeException(nameof(anneeFondation), "l'année de fondation ne peut pas être dans le futur");

        return new Ecole(nom, anneeFondation, grimoire, directeur);
    }

    public void Renommer(string nouveauNom)
    {
        Nom = nouveauNom;
    }


    public void AjouterMagie(Magie magie)
    {
        if (magie == null)
            throw new ArgumentNullException(nameof(magie), "la magie est obligatoire");

        foreach (Magie m in _grimoire)
        {
            if (m.Nom.ToLower() == magie.Nom.ToLower())
                throw new ArgumentException($"{magie.Nom} est déjà dans le grimoire", nameof(magie));
        }

        _grimoire.Add(magie);
    }

    public void AjouterMaison(Maison maison)
    {
        if (maison == null)
            throw new ArgumentNullException(nameof(maison), "la maison est obligatoire");

        foreach (Maison m in _maisons)
        {
            if (m.Nom.ToLower() == maison.Nom.ToLower())
                throw new ArgumentException($"la maison {maison.Nom} existe déjà", nameof(maison));
        }

        _maisons.Add(maison);
    }

    public void AjouterSection(Section section)
    {
        if (section == null)
            throw new ArgumentNullException(nameof(section), "la section est obligatoire");

        foreach (Section s in _sections)
        {
            if (s.Nom.ToLower() == section.Nom.ToLower())
                throw new ArgumentException($"la section {section.Nom} existe déjà", nameof(section));
        }

        _sections.Add(section);
    }

    // ❓ Pourquoi c'est l'école qui vérifie le matricule et les connaissances ? → 📖 Documentations/Ecole.md, Q5
    public void EngagerProfesseur(Professeur professeur)
    {
        if (professeur == null)
            throw new ArgumentNullException(nameof(professeur), "le professeur est obligatoire");

        if (!_sections.Contains(professeur.Section))
            throw new InvalidOperationException($"La section {professeur.Section.Nom} n'existe pas dans l'école.");

        VerifierMatriculeLibre(professeur.Matricule);
        VerifierConnaissances(professeur);

        _professeurs.Add(professeur);
    }

    public void InscrireEleve(Eleve eleve)
    {
        if (eleve == null)
            throw new ArgumentNullException(nameof(eleve), "l'élève est obligatoire");

        if (!_maisons.Contains(eleve.Maison))
            throw new InvalidOperationException($"La maison {eleve.Maison.Nom} n'existe pas dans l'école.");

        VerifierMatriculeLibre(eleve.Matricule);
        VerifierConnaissances(eleve);

        _eleves.Add(eleve);
    }

    private void VerifierMatriculeLibre(string matricule)
    {
        foreach (Professeur professeur in _professeurs)
        {
            if (professeur.Matricule == matricule)
                throw new MatriculeDejaUtiliseException(matricule);
        }

        foreach (Eleve eleve in _eleves)
        {
            if (eleve.Matricule == matricule)
                throw new MatriculeDejaUtiliseException(matricule);
        }
    }


    // ❓ Pourquoi 100.0, et pas 100 ? → 📖 Documentations/Ecole.md, Q6
    public double CalculerPourcentageConnu(Personne personne)
    {
        if (personne == null)
            throw new ArgumentNullException(nameof(personne), "la personne est obligatoire");

        if (_grimoire.Count == 0)
            return 100;

        int connues = 0;
        foreach (Magie magie in _grimoire)
        {
            if (personne.Connait(magie))
                connues++;
        }

        return connues * 100.0 / _grimoire.Count;
    }

    private void VerifierConnaissances(Personne personne)
    {
        double pourcentage = CalculerPourcentageConnu(personne);

        if (pourcentage < personne.PourcentageMagieMinimum)
            throw new ConnaissancesInsuffisantesException(personne, pourcentage, personne.PourcentageMagieMinimum);
    }

    public int CompterEleves(Maison maison)
    {
        int nombre = 0;
        foreach (Eleve eleve in _eleves)
        {
            if (eleve.Maison == maison)
                nombre++;
        }

        return nombre;
    }


    // ❓ C'est quoi this[string matricule] ? → 📖 Documentations/Ecole.md, Q7
    public Personne this[string matricule]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(matricule))
                throw new ArgumentNullException(nameof(matricule), "le matricule est obligatoire");

            string cherche = matricule.Trim().ToUpper();

            foreach (Professeur professeur in _professeurs)
            {
                if (professeur.Matricule == cherche)
                    return professeur;
            }

            foreach (Eleve eleve in _eleves)
            {
                if (eleve.Matricule == cherche)
                    return eleve;
            }

            throw new PersonneIntrouvableException(cherche);
        }
    }

    // ❓ C'est quoi is not ... avec une variable ? → 📖 Documentations/Ecole.md, Q8
    public Note EncoderNote(string matriculeProfesseur, string matriculeEleve, DateTime dateExamen, string sujet, double valeur, double sur)
    {
        Personne personne = this[matriculeProfesseur];
        if (personne is not IExaminateur examinateur)
            throw new InvalidOperationException($"{personne.Prenom} {personne.Nom} ne fait pas passer d'examens : impossible de donner une note.");

        Personne evalue = this[matriculeEleve];
        if (evalue is not Eleve eleve)
            throw new InvalidOperationException($"{evalue.Prenom} {evalue.Nom} n'est pas un élève : impossible de lui donner une note.");

        return examinateur.Evaluer(eleve, dateExamen, sujet, valeur, sur);
    }

    public Eleve FairePasserAnneeSuivante(string matricule)
    {
        Personne personne = this[matricule];
        if (personne is not Eleve eleve)
            throw new InvalidOperationException($"{personne.Prenom} {personne.Nom} n'est pas un élève.");

        eleve.PasserAnneeSuivante(CalculerPourcentageConnu(eleve));

        return eleve;
    }


    public Eleve TrouverMeilleurEleve()
    {
        Eleve meilleur = null;

        foreach (Eleve eleve in _eleves)
        {
            if (eleve.NombreDeNotes > 0)
            {
                if (meilleur == null || eleve.CalculerMoyenne() > meilleur.CalculerMoyenne())
                    meilleur = eleve;
            }
        }

        return meilleur;
    }

    public Professeur TrouverProfesseurLePlusExperimente()
    {
        // il y a toujours au moins le directeur
        Professeur plusExperimente = _professeurs[0];

        foreach (Professeur professeur in _professeurs)
        {
            if (professeur.AnneesDeProfessorat > plusExperimente.AnneesDeProfessorat)
                plusExperimente = professeur;
        }

        return plusExperimente;
    }

    public double CalculerMoyenne(Section section)
    {
        double total = 0;
        int nombre = 0;

        foreach (Eleve eleve in _eleves)
        {
            foreach (Note note in eleve.Notes)
            {
                if (note.Section == section)
                {
                    total += note.Sur20;
                    nombre++;
                }
            }
        }

        if (nombre == 0)
            return 0;

        return total / nombre;
    }
}
