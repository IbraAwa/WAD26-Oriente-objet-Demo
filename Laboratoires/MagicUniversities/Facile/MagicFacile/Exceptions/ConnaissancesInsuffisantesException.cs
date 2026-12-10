using MagicFacile.Entities.Personnes;

namespace MagicFacile.Exceptions;

internal class ConnaissancesInsuffisantesException : BusinessValidationException
{
    // ❓ Pourquoi le constructeur reçoit la personne entière ? → 📖 Documentations/ConnaissancesInsuffisantesException.md, Q1
    // ❓ C'est quoi :N0 ? → 📖 Documentations/ConnaissancesInsuffisantesException.md, Q2
    public ConnaissancesInsuffisantesException(Personne personne, double pourcentage, int minimum)
        : base($"{personne.Prenom} {personne.Nom} connaît {pourcentage:N0} % des sorts et potions de l'école, il en faut au moins {minimum} %.")
    {
        Matricule = personne.Matricule;
        Pourcentage = pourcentage;
        Minimum = minimum;
    }

    public string Matricule { get; }

    public double Pourcentage { get; }

    public int Minimum { get; }
}
