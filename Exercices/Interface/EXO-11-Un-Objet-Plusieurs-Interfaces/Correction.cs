// ===================================================================================
//  CORRECTION — EXO 11 — Un objet, plusieurs interfaces : plusieurs étiquettes sur le même objet
// ===================================================================================

namespace Interface11;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        MontreConnectee montre = new MontreConnectee();

        // consigne 5
        // pas de new => on range la MÊME montre dans 2 variables
        IDonnerLHeure horloge = montre;
        ICompterLesPas podometre = montre;

        horloge.DonnerLHeure();
        podometre.CompterLesPas();

        // consigne 6
        // erreur CS1061 => IDonnerLHeure ne contient pas de définition pour CompterLesPas
        // l'étiquette "horloge" parle seulement de l'heure
        //horloge.CompterLesPas();

        // consigne 7
        // un seul new => UN seul objet en mémoire
        // 3 variables (montre, horloge, podometre) qui pointent toutes vers le même objet
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IDonnerLHeure
    {
        void DonnerLHeure();
    }

    // consigne 2
    internal interface ICompterLesPas
    {
        void CompterLesPas();
    }

    // consigne 3
    internal class MontreConnectee : IDonnerLHeure, ICompterLesPas
    {
        public void DonnerLHeure()
        {
            Console.WriteLine("Il est 10h30");
        }

        public void CompterLesPas()
        {
            Console.WriteLine("Tu as fait 5000 pas aujourd'hui");
        }
    }
}
