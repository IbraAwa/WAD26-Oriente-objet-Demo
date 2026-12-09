// ===================================================================================
//  CORRECTION — EXO 13 — Synthèse : le Program orchestre
// ===================================================================================

namespace Exception13;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        Bibliotheque biblio = new Bibliotheque();
        bool continuer = true;

        // consigne 3
        while (continuer)
        {
            try
            {
                Console.Write("Titre ? ");
                string titre = Console.ReadLine();

                Console.Write("Nombre de pages ? ");
                // si on tape "beaucoup" => int.Parse lance une FormatException
                int pages = int.Parse(Console.ReadLine());

                // le Program vérifie rien
                // le Livre vérifie le titre et les pages
                Livre livre = new Livre(titre, pages);

                // la Bibliotheque vérifie que le titre existe pas déjà
                biblio.Ajouter(livre);

                biblio.Afficher();
            }
            // consigne 4
            // une règle métier pas respectée => on sait ce qui va pas => on l'explique
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Refusé : {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Le nombre de pages doit être un nombre");
            }
            // le filet de sécurité => tout ce qu'on a pas prévu
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur inconnue : {ex.Message}");
            }

            // consigne 5
            Console.Write("Un autre livre ? (o/n) ");
            continuer = Console.ReadLine() == "o";
        }

        // consigne 6
        // si le try était autour du while
        // la première erreur nous ferait sortir de la boucle => fin du programme
        // dans le while => une erreur on l'affiche et on redemande

        // consigne 7
        // seul le Program change => c'est lui qui parle avec l'utilisateur
        // Livre et Bibliotheque changent pas d'une ligne => les règles sont toujours là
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

    internal class Bibliotheque
    {
        private List<Livre> Livres { get; set; } = new List<Livre>();

        public void Ajouter(Livre livre)
        {
            foreach (Livre l in Livres)
            {
                if (l.Titre.ToLower() == livre.Titre.ToLower())
                {
                    throw new ArgumentException($"le livre {l.Titre} est déjà dans la bibliothèque");
                }
            }

            Livres.Add(livre);
        }

        public void Afficher()
        {
            foreach (Livre l in Livres)
            {
                Console.WriteLine($"{l.Titre} ({l.Pages} pages)");
            }
        }
    }
}
