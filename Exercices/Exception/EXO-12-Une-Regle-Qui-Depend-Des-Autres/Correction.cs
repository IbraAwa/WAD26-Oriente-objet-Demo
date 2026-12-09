// ===================================================================================
//  CORRECTION — EXO 12 — Une règle qui dépend des autres
// ===================================================================================

namespace Exception12;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        Bibliotheque biblio = new Bibliotheque();

        try
        {
            biblio.Ajouter(new Livre("Dune", 412));
            biblio.Ajouter(new Livre("Fondation", 255));

            // le livre est valide tout seul => le new passe
            // mais le titre existe déjà => c'est Ajouter() qui refuse
            biblio.Ajouter(new Livre("DUNE", 500));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Refusé : {ex.Message}");
        }

        biblio.Afficher();

        // consigne 6
        // erreur CS0122 => Livres est inaccessible en raison de son niveau de protection
        //biblio.Livres.Add(new Livre("Dune", 412));

        // consigne 7
        // un livre se connait lui-même, il connait pas les autres livres
        // celui qui connait tous les livres c'est la bibliothèque => c'est elle qui vérifie

        // consigne 8
        // si elle était public => biblio.Livres.Add(...) => on contourne Ajouter() et sa vérif
        // private => le seul moyen d'ajouter un livre c'est Ajouter()

        // consigne 9
        // C# est sensible à la casse => "Dune" et "DUNE" c'est pas pareil pour lui
        // on met les deux en minuscules avant de comparer
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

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

    // consigne 2
    internal class Bibliotheque
    {
        private List<Livre> Livres { get; set; } = new List<Livre>();

        // consigne 3
        public void Ajouter(Livre livre)
        {
            foreach (Livre l in Livres)
            {
                if (l.Titre.ToLower() == livre.Titre.ToLower())
                {
                    // throw => on sort de la méthode => le Livres.Add() en dessous est jamais atteint
                    throw new ArgumentException($"le livre {l.Titre} est déjà dans la bibliothèque");
                }
            }

            Livres.Add(livre);
        }

        // consigne 4
        public void Afficher()
        {
            foreach (Livre l in Livres)
            {
                Console.WriteLine($"{l.Titre} ({l.Pages} pages)");
            }
        }
    }
}
