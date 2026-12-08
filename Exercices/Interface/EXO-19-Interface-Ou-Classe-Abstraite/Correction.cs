// ===================================================================================
//  CORRECTION — EXO 19 — Interface ou classe abstraite ? « est un » ou « sait faire »
// ===================================================================================

namespace Interface19;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        // a. EST UNE boisson => classe (héritage)   => Cafe : Boisson
        // b. EST UNE boisson => classe (héritage)   => Jus : Boisson
        // c. PEUT être chauffé => interface          => Cafe : ..., IChauffer
        // d. PEUT être chauffée => interface         => Soupe : IChauffer (pas de lien avec Boisson)
        // e. non, "une boisson" tout court ça veut rien dire => abstract

        // consigne 5
        Cafe cafe = new Cafe { Nom = "le café" };
        Jus jus = new Jus { Nom = "le jus d'orange" };
        Soupe soupe = new Soupe();

        // consigne 6
        // le café et la soupe => aucun lien de famille, mais les deux savent chauffer
        List<IChauffer> microOndes = new List<IChauffer>();

        microOndes.Add(cafe);
        microOndes.Add(soupe);

        foreach (IChauffer aChauffer in microOndes)
        {
            aChauffer.Chauffer();
        }

        // consigne 7
        cafe.Boire();
        jus.Boire();

        // consigne 8
        // si Chauffer() était dans Boisson :
        // le jus d'orange devrait savoir chauffer => erreur de conception
        // et la soupe pourrait pas chauffer, car c'est pas une boisson
        // => "est un" dans la classe, "sait faire" dans l'interface
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 2
    // ce qu'il EST => classe
    // abstract => une boisson tout court ça existe pas
    // une classe abstraite peut avoir du code normal => Boire()
    internal abstract class Boisson
    {
        public string Nom { get; set; }

        public void Boire()
        {
            Console.WriteLine($"On boit {Nom}");
        }
    }

    // consigne 3
    // ce qu'il SAIT FAIRE => interface
    internal interface IChauffer
    {
        void Chauffer();
    }

    // consigne 4
    internal class Cafe : Boisson, IChauffer
    {
        public void Chauffer()
        {
            Console.WriteLine("Le café chauffe 1 minute");
        }
    }

    internal class Jus : Boisson
    {
    }

    internal class Soupe : IChauffer
    {
        public void Chauffer()
        {
            Console.WriteLine("La soupe chauffe 3 minutes");
        }
    }
}
