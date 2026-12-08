// ===================================================================================
//  CORRECTION — EXO 09 — Pourquoi pas dans le parent ? Un comportement que seuls certains enfants ont
// ===================================================================================

namespace Interface09;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // avec LancerSort() dans Personnage, ça affichait :
        //    Merlin lance une boule de feu
        //    Arthur lance une boule de feu
        // C# dit rien, mais un guerrier qui lance des sorts => erreur de conception
        // tout ce qu'on met dans le parent, TOUS les enfants l'ont

        // consigne 6
        Magicien merlin = new Magicien { Nom = "Merlin" };
        Guerrier arthur = new Guerrier { Nom = "Arthur" };

        merlin.SePresenter();
        merlin.LancerSort();

        arthur.SePresenter();

        // consigne 5
        // erreur CS1061 => Guerrier ne contient pas de définition pour LancerSort
        // c'est une BONNE nouvelle => C# nous empêche maintenant de faire une bêtise
        //arthur.LancerSort();
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1 et 4
    // dans le parent => seulement ce que TOUS les personnages font
    internal class Personnage
    {
        public string Nom { get; set; }

        public void SePresenter()
        {
            Console.WriteLine($"Je suis {Nom}");
        }
    }

    // consigne 4
    internal interface ILancerSort
    {
        void LancerSort();
    }

    // consigne 3 et 4
    // le magicien EST UN personnage et il SAIT lancer des sorts
    internal class Magicien : Personnage, ILancerSort
    {
        public void LancerSort()
        {
            Console.WriteLine($"{Nom} lance une boule de feu");
        }
    }

    // consigne 3
    internal class Guerrier : Personnage
    {
    }
}
