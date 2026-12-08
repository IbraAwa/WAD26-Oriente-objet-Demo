// ===================================================================================
//  CORRECTION — EXO 10 — Une variable de type interface : on voit QUE le contrat
// ===================================================================================

namespace Interface10;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // la variable est de type IImprimer
        // mais l'objet dedans c'est une vraie Imprimante
        IImprimer machine = new Imprimante();

        machine.Imprimer();

        // consigne 4
        // erreur CS1061 => IImprimer ne contient pas de définition pour Scanner
        // c'est le type de la VARIABLE qui décide ce qu'on voit
        // IImprimer connait seulement Imprimer()
        //machine.Scanner();

        // consigne 5
        // variable de type Imprimante => on voit tout ce qu'il y a dans la classe
        Imprimante imprimante = new Imprimante();

        imprimante.Scanner();
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IImprimer
    {
        void Imprimer();
    }

    // consigne 2
    internal class Imprimante : IImprimer
    {
        // contrat IImprimer
        public void Imprimer()
        {
            Console.WriteLine("L'imprimante imprime une page");
        }

        // pas dans le contrat => juste à la classe
        public void Scanner()
        {
            Console.WriteLine("L'imprimante scanne une page");
        }
    }
}
