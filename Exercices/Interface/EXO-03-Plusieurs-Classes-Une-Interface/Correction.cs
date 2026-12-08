// ===================================================================================
//  CORRECTION — EXO 03 — Plusieurs classes, une interface : chacun à sa façon
// ===================================================================================

namespace Interface03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        Francais francais = new Francais();
        Anglais anglais = new Anglais();
        Japonais japonais = new Japonais();

        francais.Saluer();
        anglais.Saluer();
        japonais.Saluer();

        // consigne 6
        // l'interface dit juste "tu DOIS savoir saluer"
        // elle dit pas comment => chaque classe écrit son propre code dans Saluer()
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface ISaluer
    {
        void Saluer();
    }

    // consigne 2
    internal class Francais : ISaluer
    {
        public void Saluer()
        {
            Console.WriteLine("Bonjour !");
        }
    }

    // consigne 3
    internal class Anglais : ISaluer
    {
        public void Saluer()
        {
            Console.WriteLine("Hello !");
        }
    }

    // consigne 4
    internal class Japonais : ISaluer
    {
        public void Saluer()
        {
            Console.WriteLine("Konnichiwa !");
        }
    }
}
