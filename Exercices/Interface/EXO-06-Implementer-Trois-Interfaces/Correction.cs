// ===================================================================================
//  CORRECTION — EXO 06 — Implémenter trois interfaces : autant qu'on veut
// ===================================================================================

namespace Interface06;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Triathlete lea = new Triathlete { Prenom = "Léa" };

        lea.Nager();
        lea.Pedaler();
        lea.Courir();

        // consigne 4
        // classe parent => UNE seule (l'héritage multiple est interdit en C#)
        // interfaces => autant qu'on veut
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface INager
    {
        void Nager();
    }

    internal interface IPedaler
    {
        void Pedaler();
    }

    internal interface ICourir
    {
        void Courir();
    }

    // consigne 2
    internal class Triathlete : INager, IPedaler, ICourir
    {
        // pas dans une interface => c'est juste une propriété de la classe
        public string Prenom { get; set; }

        // contrat INager
        public void Nager()
        {
            Console.WriteLine($"{Prenom} nage le crawl");
        }

        // contrat IPedaler
        public void Pedaler()
        {
            Console.WriteLine($"{Prenom} pédale sur son vélo");
        }

        // contrat ICourir
        public void Courir()
        {
            Console.WriteLine($"{Prenom} court jusqu'à l'arrivée");
        }
    }
}
