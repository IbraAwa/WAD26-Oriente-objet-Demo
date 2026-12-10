using MagicMoyen.Ecoles;

namespace MagicMoyen.Personnes.Eleves;

internal class PassageRefuseException : EcoleException
{
    // ❓ Pourquoi le message est construit dans : base(...) ? → 📖 Documentations/PassageRefuseException.md, Q2
    public PassageRefuseException(string matricule, double moyenne)
        : base($"Passage refusé pour {matricule} : {moyenne:N1}/20 de moyenne, il faut au moins 10/20.")
    {
        Matricule = matricule;
        Moyenne = moyenne;
    }

    // ❓ Pourquoi des propriétés, si le message dit déjà tout ? → 📖 Documentations/PassageRefuseException.md, Q1
    public string Matricule { get; }

    public double Moyenne { get; }
}
