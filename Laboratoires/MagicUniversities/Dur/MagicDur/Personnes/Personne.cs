using MagicDur.Magies;

namespace MagicDur.Personnes;

// ❓ Pourquoi Personne est abstraite ? → 📖 Documentations/Personne.md, Q1
internal abstract class Personne
{
    // ❓ Pourquoi la liste est private, et Magies retourne un tableau avec ToArray() ? → 📖 Documentations/Personne.md, Q4
    private List<Magie> _magies = new List<Magie>();

    protected Personne(string matricule, string nom, string prenom, DateTime dateNaissance)
    {
        Matricule = InsererMatricule(matricule);
        InsererNom(nom);
        InsererPrenom(prenom);
        DateNaissance = InsererDateNaissance(dateNaissance);
    }

    // ❓ Pourquoi Matricule est rempli par un return, et Nom par un private set ? → 📖 Documentations/Personne.md, Q2
    public string Matricule { get; }

    public string Nom { get; private set; }

    public string Prenom { get; private set; }

    public DateTime DateNaissance { get; }

    // ❓ Pourquoi l'âge n'est pas stocké ? → 📖 Documentations/Personne.md, Q5
    public int Age => CalculerAnneesEntre(DateNaissance, DateTime.Today);

    // ❓ Role et PourcentageMagieMinimum sont abstract : à quoi ça sert ? → 📖 Documentations/Personne.md, Q7
    public abstract string Role { get; }

    public abstract int PourcentageMagieMinimum { get; }

    public int NombreDeMagies => _magies.Count;

    public Magie[] Magies => _magies.ToArray();


    // ❓ Pourquoi le matricule passe en majuscules ? → 📖 Documentations/Personne.md, Q3
    private string InsererMatricule(string matricule)
    {
        if (string.IsNullOrWhiteSpace(matricule))
            throw new ArgumentNullException(nameof(matricule), "le matricule est obligatoire");

        return matricule.Trim().ToUpper();
    }

    private void InsererNom(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentNullException(nameof(nom), "le nom est obligatoire");

        Nom = nom.Trim();
    }

    private void InsererPrenom(string prenom)
    {
        if (string.IsNullOrWhiteSpace(prenom))
            throw new ArgumentNullException(nameof(prenom), "le prénom est obligatoire");

        Prenom = prenom.Trim();
    }

    private DateTime InsererDateNaissance(DateTime dateNaissance)
    {
        if (dateNaissance > DateTime.Today)
            throw new ArgumentOutOfRangeException(nameof(dateNaissance), "la date de naissance ne peut pas être dans le futur");

        return dateNaissance;
    }


    public bool Connait(Magie magie)
    {
        return _magies.Contains(magie);
    }

    // ❓ Pourquoi InvalidOperationException, et pas ArgumentException ? → 📖 Documentations/Personne.md, Q8
    public void Apprendre(Magie magie)
    {
        if (magie == null)
            throw new ArgumentNullException(nameof(magie), "la magie à apprendre est obligatoire");

        if (Connait(magie))
            throw new InvalidOperationException($"{Prenom} {Nom} connaît déjà {magie.Nom}.");

        _magies.Add(magie);
    }


    // ❓ Pourquoi protected ? → 📖 Documentations/Personne.md, Q6
    protected int CalculerAnneesEntre(DateTime debut, DateTime fin)
    {
        int annees = fin.Year - debut.Year;

        // l'anniversaire n'est pas encore passé cette année
        if (fin < debut.AddYears(annees))
            annees--;

        return annees;
    }

    // [E-001] Lina Corbin, 13 ans - élève de 2e année, maison Braise
    public override string ToString()
    {
        return $"[{Matricule}] {Prenom} {Nom}, {Age} ans - {Role}";
    }
}
