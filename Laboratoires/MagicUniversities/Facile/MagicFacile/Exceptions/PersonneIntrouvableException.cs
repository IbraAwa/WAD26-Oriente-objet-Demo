namespace MagicFacile.Exceptions;

// ❓ Pourquoi lancer une exception, plutôt que retourner null ? → 📖 Documentations/PersonneIntrouvableException.md, Q1
internal class PersonneIntrouvableException : BusinessValidationException
{
    public PersonneIntrouvableException(string matricule)
        : base($"Aucune personne avec le matricule {matricule} dans l'école.")
    {
        Matricule = matricule;
    }

    public string Matricule { get; }
}
