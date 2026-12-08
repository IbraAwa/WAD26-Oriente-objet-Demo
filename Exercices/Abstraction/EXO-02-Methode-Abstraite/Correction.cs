// ===================================================================================
//  CORRECTION — EXO 02 — Une méthode abstraite : l'enfant DOIT la redéfinir
// ===================================================================================

namespace Abstraction02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        Guerrier conan = new Guerrier { Nom = "Conan" };
        Mage merlin = new Mage { Nom = "Merlin" };

        conan.Attaquer();
        merlin.Attaquer();

        // consigne 8
        // virtual  => le parent a déjà un code, l'enfant PEUT le changer (ou pas)
        // abstract => le parent a pas de code, l'enfant DOIT l'écrire
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    // consigne 7
    // sans abstract sur la classe => erreur CS0513
    // Personnage.Attaquer() est abstrait mais il est contenu dans la classe non abstraite Personnage
    // pourquoi ? sinon on pourrait faire new Personnage().Attaquer()
    // et là... y a aucun code à exécuter !
    internal abstract class Personnage
    {
        public string Nom { get; set; }

        // pas d'accolades => pas de code, juste la "promesse" que la méthode existera
        // consigne 2
        // avec { } => erreur CS0500 => une méthode abstraite ne peut pas avoir de corps
        public abstract void Attaquer();
    }

    // consigne 3
    // vide => erreur CS0534
    // Guerrier n'implémente pas le membre abstrait hérité Personnage.Attaquer()
    // le parent a dit "il y aura un Attaquer()" => l'enfant est obligé de l'écrire
    internal class Guerrier : Personnage
    {
        // consigne 4
        public override void Attaquer()
        {
            Console.WriteLine($"{Nom} frappe avec son épée");
        }
    }

    // consigne 5
    internal class Mage : Personnage
    {
        public override void Attaquer()
        {
            Console.WriteLine($"{Nom} lance une boule de feu");
        }
    }
}
