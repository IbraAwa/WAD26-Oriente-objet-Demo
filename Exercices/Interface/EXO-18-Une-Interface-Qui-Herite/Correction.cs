// ===================================================================================
//  CORRECTION — EXO 18 — Une interface qui hérite d'une autre : un contrat qui en reprend un autre
// ===================================================================================

namespace Interface18;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        List<IAppareil> appareils = new List<IAppareil>();

        appareils.Add(new GrillePain());

        // IAppareilConnecte hérite de IAppareil
        // => un appareil connecté EST un appareil => il rentre dans la liste
        appareils.Add(new TeleConnectee());

        // consigne 6
        foreach (IAppareil appareil in appareils)
        {
            appareil.Allumer();

            if (appareil is IAppareilConnecte connecte)
            {
                Console.Write("   -> ");
                connecte.SeConnecter();
            }
        }
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IAppareil
    {
        void Allumer();
    }

    // consigne 2
    // IAppareilConnecte reprend tout le contrat de IAppareil + SeConnecter()
    internal interface IAppareilConnecte : IAppareil
    {
        void SeConnecter();
    }

    // consigne 3
    internal class GrillePain : IAppareil
    {
        public void Allumer()
        {
            Console.WriteLine("Le grille-pain s'allume");
        }
    }

    // consigne 4
    // avec seulement SeConnecter() => erreur CS0535 : TeleConnectee n'implémente pas IAppareil.Allumer()
    // IAppareilConnecte hérite de IAppareil => Allumer() fait partie du contrat
    internal class TeleConnectee : IAppareilConnecte
    {
        // vient de IAppareil (en passant par IAppareilConnecte)
        public void Allumer()
        {
            Console.WriteLine("La télé connectée s'allume");
        }

        // vient de IAppareilConnecte
        public void SeConnecter()
        {
            Console.WriteLine("La télé connectée se connecte au wifi");
        }
    }
}
