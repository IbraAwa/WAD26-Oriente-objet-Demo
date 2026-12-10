using MagicDur.Ecoles;

namespace MagicDur.Personnes.Professeurs;

// ❓ Pourquoi pas une simple ArgumentException ? → 📖 Documentations/ExperienceInsuffisanteException.md, Q1
internal class ExperienceInsuffisanteException : BusinessValidationException
{
    public ExperienceInsuffisanteException(int annees, int minimum)
        : base($"Il faut au moins {minimum} ans de professorat pour devenir directeur ({annees} an(s) seulement).")
    {
        Annees = annees;
        Minimum = minimum;
    }

    public int Annees { get; }

    public int Minimum { get; }
}
