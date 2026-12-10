namespace MagicMoyen.Ecoles;

// ❓ Pourquoi créer nos propres exceptions ? → 📖 Documentations/EcoleException.md, Q1
// ❓ À quoi sert une exception « maman » ? → 📖 Documentations/EcoleException.md, Q2
internal class EcoleException : Exception
{
    // ❓ Pourquoi un constructeur public, et pas de Creer() ? → 📖 Documentations/EcoleException.md, Q3
    public EcoleException(string message) : base(message)
    {
    }
}
