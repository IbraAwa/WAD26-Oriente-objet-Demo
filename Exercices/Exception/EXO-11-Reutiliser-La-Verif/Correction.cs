// ===================================================================================
//  CORRECTION — EXO 11 — Réutiliser la vérif dans une méthode publique
// ===================================================================================

namespace Exception11;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Livre livre = new Livre("Dune", 412);
        Console.WriteLine($"Titre : {livre.Titre}");

        // consigne 4
        try
        {
            livre.ChangerTitre("");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Refusé : {ex.Message}");
        }

        Console.WriteLine($"Titre : {livre.Titre}");

        // consigne 5
        try
        {
            livre.ChangerTitre("Le Messie de Dune");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Refusé : {ex.Message}");
        }

        Console.WriteLine($"Titre : {livre.Titre}");

        // consigne 6
        // dans InsertTitre la vérif est AVANT Titre = titre
        // l'exception est lancée => on exécute plus le reste => Titre = titre est jamais atteint
        // le livre garde son ancien titre => il reste valide

        // consigne 7
        // un seul => InsertTitre
        // le constructeur ET ChangerTitre passent par elle => la nouvelle règle marche partout
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe

    // consigne 1
    internal class Livre
    {
        public string Titre { get; private set; }

        public int Pages { get; private set; }

        public Livre(string titre, int pages)
        {
            InsertTitre(titre);
            InsertPages(pages);
        }

        // consigne 2
        // public => on peut l'appeler de l'extérieur
        // mais elle repasse par la vérif => impossible de mettre un titre invalide
        // c'est pour ça que le set est private : le seul chemin c'est par ici
        public void ChangerTitre(string titre)
        {
            InsertTitre(titre);
        }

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
