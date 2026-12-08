// ===================================================================================
//  CORRECTION — EXO 16 — Une propriété de type interface : le robot A UN outil
// ===================================================================================

namespace Interface16;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Robot bob = new Robot { Nom = "Bob", Outil = new Marteau() };
        Robot max = new Robot { Nom = "Max", Outil = new Tournevis() };

        bob.Travailler();
        max.Travailler();

        // consigne 5
        Robot zoe = new Robot { Nom = "Zoé", Outil = new Perceuse() };

        zoe.Travailler();

        // consigne 6
        // non ! Robot connait seulement IOutil
        // n'importe quel nouvel outil qui signe IOutil marche direct
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IOutil
    {
        void Utiliser();
    }

    // consigne 2
    internal class Marteau : IOutil
    {
        public void Utiliser()
        {
            Console.WriteLine("BANG BANG avec le marteau");
        }
    }

    internal class Tournevis : IOutil
    {
        public void Utiliser()
        {
            Console.WriteLine("ça tourne avec le tournevis");
        }
    }

    // consigne 5
    internal class Perceuse : IOutil
    {
        public void Utiliser()
        {
            Console.WriteLine("VRRRR avec la perceuse");
        }
    }

    // consigne 3
    // le robot A UN outil => une propriété
    internal class Robot
    {
        public string Nom { get; set; }

        // le type c'est l'interface => marteau, tournevis, perceuse... peu importe
        public IOutil Outil { get; set; }

        public void Travailler()
        {
            Console.Write($"{Nom} travaille : ");

            // le robot sait pas quel outil il a
            // il sait juste qu'il a une méthode Utiliser()
            Outil.Utiliser();
        }
    }
}
