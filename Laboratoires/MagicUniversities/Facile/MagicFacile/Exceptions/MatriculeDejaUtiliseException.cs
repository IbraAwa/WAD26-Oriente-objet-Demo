namespace MagicFacile.Exceptions;

// ❓ Pourquoi c'est l'école qui lance cette exception, et pas l'élève ? → 📖 Documentations/MatriculeDejaUtiliseException.md, Q1
internal class MatriculeDejaUtiliseException : BusinessValidationException
{
    public MatriculeDejaUtiliseException(string matricule)
        : base($"Le matricule {matricule} est déjà utilisé dans l'école.")
    {
        Matricule = matricule;
    }

    public string Matricule { get; }
}
