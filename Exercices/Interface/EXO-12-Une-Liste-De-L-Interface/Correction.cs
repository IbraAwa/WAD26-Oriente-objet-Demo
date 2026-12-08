// ===================================================================================
//  CORRECTION — EXO 12 — Une liste de l'interface : List<IFaireDuBruit>
// ===================================================================================

namespace Interface12;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // ma liste accepte toutes les classes qui ont signé IFaireDuBruit
        List<IFaireDuBruit> bruyants = new List<IFaireDuBruit>();

        bruyants.Add(new Tambour());
        bruyants.Add(new Chien());
        bruyants.Add(new Klaxon());

        // consigne 5
        // erreur CS1503 => conversion impossible de Livre en IFaireDuBruit
        // le livre a pas signé le contrat => il rentre pas dans la liste
        //bruyants.Add(new Livre());

        // consigne 4
        // chacun fait du bruit avec SA méthode
        foreach (IFaireDuBruit bruyant in bruyants)
        {
            bruyant.FaireDuBruit();
        }
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IFaireDuBruit
    {
        void FaireDuBruit();
    }

    // consigne 2
    internal class Tambour : IFaireDuBruit
    {
        public void FaireDuBruit()
        {
            Console.WriteLine("Le tambour fait BOUM BOUM");
        }
    }

    internal class Chien : IFaireDuBruit
    {
        public void FaireDuBruit()
        {
            Console.WriteLine("Le chien fait Wouf wouf");
        }
    }

    internal class Klaxon : IFaireDuBruit
    {
        public void FaireDuBruit()
        {
            Console.WriteLine("Le klaxon fait Pouet pouet");
        }
    }

    // consigne 5
    internal class Livre
    {
    }
}
