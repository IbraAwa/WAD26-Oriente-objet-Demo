// ===================================================================================
//  CORRECTION — EXO 04 — Une propriété dans l'interface : { get; set; } dans le contrat
// ===================================================================================

namespace Interface04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        Chien rex = new Chien { Surnom = "Rex" };
        Chat felix = new Chat { Surnom = "Felix" };

        rex.Venir();
        felix.Venir();
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    // une propriété dans une interface => juste { get; set; }, pas de valeur
    internal interface IAnimalDeCompagnie
    {
        string Surnom { get; set; }

        void Venir();
    }

    // consigne 2
    internal class Chien : IAnimalDeCompagnie
    {
        // consigne 3
        // sans la propriété => erreur CS0535 : Chien n'implémente pas IAnimalDeCompagnie.Surnom
        // le contrat c'est TOUT, la propriété aussi
        public string Surnom { get; set; }

        // consigne 4
        // sans public => erreur CS0737 : Venir() ne peut pas implémenter le membre d'interface car il n'est pas public
        // dans l'interface tout est public => dans la classe aussi
        public void Venir()
        {
            Console.WriteLine($"{Surnom} arrive en courant");
        }
    }

    // consigne 5
    internal class Chat : IAnimalDeCompagnie
    {
        public string Surnom { get; set; }

        public void Venir()
        {
            Console.WriteLine($"{Surnom} arrive... quand il en a envie");
        }
    }
}
