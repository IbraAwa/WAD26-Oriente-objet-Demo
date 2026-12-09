// ===================================================================================
//  CORRECTION — EXO 10 — Des méthodes privées pour vérifier
// ===================================================================================

namespace Exception10;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        CreerLivre("Dune", 412);
        CreerLivre("", 300);
        CreerLivre("Fondation", 0);
        CreerLivre("Hypérion", 600);

        // consigne 6
        // erreur CS0122 => InsertPages est inaccessible en raison de son niveau de protection
        //Livre test = new Livre("Dune", 412);
        //test.InsertPages(0);

        // consigne 7
        // c'est la cuisine interne de la classe
        // de l'extérieur on a rien à faire avec ces méthodes
        // le seul moyen de donner un titre et des pages => passer par le constructeur

        // consigne 8
        // une méthode = une règle => le constructeur reste lisible
        // et si un jour on ajoute une méthode qui change le titre
        // on rappelle InsertTitre() => pas de copier-coller des vérifs (exo suivant)
    }

    // consigne 4
    private static void CreerLivre(string titre, int pages)
    {
        try
        {
            Livre livre = new Livre(titre, pages);
            Console.WriteLine($"Livre créé : {livre.Titre} ({livre.Pages} pages)");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Refusé : {ex.Message}");
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe

    // consigne 1
    internal class Livre
    {
        public string Titre { get; private set; }

        public int Pages { get; private set; }

        // consigne 3
        // le constructeur fait rien lui-même => il appelle les vérifs
        public Livre(string titre, int pages)
        {
            InsertTitre(titre);
            InsertPages(pages);
        }

        // consigne 2
        private void InsertTitre(string titre)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(titre);

            Titre = titre;
        }

        private void InsertPages(int pages)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(pages, 1);

            Pages = pages;
        }
    }
}
