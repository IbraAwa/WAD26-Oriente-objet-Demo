using MagicMoyen.Personnes.Eleves;
using MagicMoyen.Sections;

namespace MagicMoyen.Personnes.Professeurs;

internal interface IExaminateur
{
    // ❓ Pourquoi une propriété Section dans le contrat ? → 📖 Documentations/IExaminateur.md, Q1
    Section Section { get; }

    // ❓ Pourquoi le paramètre est un IEvaluable, et pas un Eleve ? → 📖 Documentations/IExaminateur.md, Q2
    Note Evaluer(IEvaluable evalue, DateTime dateExamen, string sujet, double valeur, double sur);
}
