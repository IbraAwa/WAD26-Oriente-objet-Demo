namespace Demo.Models;

internal class LivreIndisponibleException : BibliothequeException
{
    public string Isbn { get; }

    public DateTime? RetourPrevue { get; }

    public LivreIndisponibleException(string isbn, DateTime? retourPrevue = null)
        : base(Message(isbn, retourPrevue))
    {
        Isbn = isbn;
        RetourPrevue = retourPrevue;
    }

    private static string Message(string isbn, DateTime? retourPrevue)
    {
        return retourPrevue is not null
            ? $"Le livre {isbn} n'est pas disponible jusqu'au {retourPrevue}"
            : $"Le livre {isbn} n'est pas disponible";
    }
}
