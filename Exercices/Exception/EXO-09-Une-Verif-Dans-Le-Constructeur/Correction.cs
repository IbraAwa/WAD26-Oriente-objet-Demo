// ===================================================================================
//  CORRECTION — EXO 09 — Une vérif dans le constructeur + private set
// ===================================================================================

namespace Exception09;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        CreerLivre("Dune");
        CreerLivre("");
        CreerLivre("Fondation");

        // consigne 5
        // erreur CS0272 => le set est inaccessible (il est private)
        //Livre test = new Livre("Dune");
        //test.Titre = "";

        // consigne 6
        // si le set était public, n'importe qui pourrait faire livre.Titre = ""
        // => on contourne la vérif du constructeur
        // avec private set => tout le monde peut LIRE le titre
        // mais seule la classe peut le MODIFIER

        // consigne 7
        // non => l'exception est lancée PENDANT le new
        // le new échoue => l'objet est jamais créé
        // donc un Livre qui existe a FORCÉMENT un titre valide
    }

    // consigne 3
    private static void CreerLivre(string titre)
    {
        try
        {
            Livre livre = new Livre(titre);

            // on arrive ici seulement si le new a réussi
            Console.WriteLine($"Livre créé : {livre.Titre}");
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

        // consigne 2
        // la règle est DANS la classe => c'est le livre qui sait ce qu'est un titre valide
        public Livre(string titre)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(titre);

            Titre = titre;
        }
    }
}
