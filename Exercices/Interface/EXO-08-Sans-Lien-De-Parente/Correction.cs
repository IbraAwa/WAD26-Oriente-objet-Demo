// ===================================================================================
//  CORRECTION — EXO 08 — Sans lien de parenté : l'interface s'en fiche de la famille
// ===================================================================================

namespace Interface08;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        Canard canard = new Canard { Nom = "Le canard" };
        Bateau bateau = new Bateau();
        Bouchon bouchon = new Bouchon();

        canard.Flotter();
        bateau.Flotter();
        bouchon.Flotter();

        // consigne 7
        // C# dit rien => ça compile
        // mais un bateau c'est pas un animal => erreur de conception (une erreur logique)
        // ce qu'ils ont en commun c'est pas leur famille, c'est ce qu'ils SAVENT FAIRE
        // => c'est le travail d'une interface
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IFlotter
    {
        void Flotter();
    }

    // consigne 2
    internal class Animal
    {
        public string Nom { get; set; }
    }

    // consigne 3
    internal class Canard : Animal, IFlotter
    {
        public void Flotter()
        {
            Console.WriteLine($"{Nom} flotte sur la mare");
        }
    }

    // consigne 4
    // pas de parent, juste une interface => c'est permis
    internal class Bateau : IFlotter
    {
        public void Flotter()
        {
            Console.WriteLine("Le bateau flotte sur la mer");
        }
    }

    // consigne 5
    internal class Bouchon : IFlotter
    {
        public void Flotter()
        {
            Console.WriteLine("Le bouchon flotte dans la bassine");
        }
    }
}
