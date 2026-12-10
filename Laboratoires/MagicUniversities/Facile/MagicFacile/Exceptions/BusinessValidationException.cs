namespace MagicFacile.Exceptions;

// ❓ Pourquoi créer nos propres exceptions ? → 📖 Documentations/BusinessValidationException.md, Q1
// ❓ À quoi sert une exception « maman » ? → 📖 Documentations/BusinessValidationException.md, Q2
internal class BusinessValidationException : Exception
{
    // ❓ Pourquoi un constructeur public, et pas de Creer() ? → 📖 Documentations/BusinessValidationException.md, Q3
    public BusinessValidationException(string message) : base(message)
    {
    }
}
