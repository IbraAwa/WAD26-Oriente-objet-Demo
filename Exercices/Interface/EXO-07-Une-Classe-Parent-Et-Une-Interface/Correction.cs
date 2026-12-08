// ===================================================================================
//  CORRECTION — EXO 07 — Une classe parent ET une interface : le parent d'abord
// ===================================================================================

namespace Interface07;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        Guitare guitare = new Guitare { Nom = "La guitare" };
        Tambour tambour = new Tambour { Nom = "Le tambour" };

        guitare.Jouer();
        guitare.Accorder();

        tambour.Jouer();

        // erreur CS1061 => Tambour ne contient pas de définition pour Accorder
        // il a pas signé IAccorder
        //tambour.Accorder();

        // consigne 7
        // Nom et Jouer() => viennent d'Instrument (héritage)
        // Accorder() => vient de IAccorder (interface), écrit dans Guitare
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Instrument
    {
        public string Nom { get; set; }

        public void Jouer()
        {
            Console.WriteLine($"{Nom} joue une note");
        }
    }

    // consigne 2
    internal interface IAccorder
    {
        void Accorder();
    }

    // consigne 3
    // consigne 5 => Guitare : IAccorder, Instrument
    // erreur CS1722 => la classe de base Instrument doit précéder les interfaces
    internal class Guitare : Instrument, IAccorder
    {
        public void Accorder()
        {
            Console.WriteLine($"{Nom} est accordée");
        }
    }

    // consigne 4
    internal class Tambour : Instrument
    {
    }
}
