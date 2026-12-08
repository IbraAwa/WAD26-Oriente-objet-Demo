// ===================================================================================
//  CORRECTION — EXO 15 — Une interface en paramètre : une méthode qui accepte tout le monde
// ===================================================================================

namespace Interface15;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Telecommande telecommande = new Telecommande();

        telecommande.AllumerAppareil(new Tele());
        telecommande.AllumerAppareil(new Radio());
        telecommande.AllumerAppareil(new Lampe());

        // consigne 5
        // erreur CS1503 => conversion impossible de Chaussure en IAllumable
        // la chaussure a pas signé le contrat => elle rentre pas dans la méthode
        //telecommande.AllumerAppareil(new Chaussure());

        // consigne 6
        // non ! on crée une classe Ventilateur : IAllumable et c'est tout
        // la télécommande marche direct avec, sans toucher une ligne de Telecommande
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IAllumable
    {
        void Allumer();
    }

    // consigne 2
    internal class Tele : IAllumable
    {
        public void Allumer()
        {
            Console.WriteLine("La télé s'allume");
        }
    }

    internal class Radio : IAllumable
    {
        public void Allumer()
        {
            Console.WriteLine("La radio s'allume");
        }
    }

    internal class Lampe : IAllumable
    {
        public void Allumer()
        {
            Console.WriteLine("La lampe s'allume");
        }
    }

    // consigne 3
    internal class Telecommande
    {
        // le paramètre est de type IAllumable
        // => accepte tout ce qui a signé le contrat
        public void AllumerAppareil(IAllumable appareil)
        {
            Console.WriteLine("Clic !");
            appareil.Allumer();
        }
    }

    // consigne 5
    internal class Chaussure
    {
    }
}
