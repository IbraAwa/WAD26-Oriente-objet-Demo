// ===================================================================================
//  CORRECTION — EXO 17 — Changer de comportement : on remplace l'objet derrière l'interface
// ===================================================================================

namespace Interface17;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        LecteurMusique lecteur = new LecteurMusique { Source = new CD() };

        lecteur.Jouer();

        // consigne 5
        lecteur.ChangerSource(new Radio());
        lecteur.Jouer();

        lecteur.ChangerSource(new Streaming());
        lecteur.Jouer();

        // consigne 6
        // UN seul lecteur, et zéro modification de la classe LecteurMusique
        // c'est juste l'objet derrière Source qui a changé
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface ISourceMusique
    {
        void Jouer();
    }

    // consigne 2
    internal class CD : ISourceMusique
    {
        public void Jouer()
        {
            Console.WriteLine("le CD joue la piste 1");
        }
    }

    internal class Radio : ISourceMusique
    {
        public void Jouer()
        {
            Console.WriteLine("la radio joue le hit du moment");
        }
    }

    internal class Streaming : ISourceMusique
    {
        public void Jouer()
        {
            Console.WriteLine("le streaming joue ta playlist");
        }
    }

    // consigne 3
    internal class LecteurMusique
    {
        public ISourceMusique Source { get; set; }

        public void Jouer()
        {
            Console.Write("Lecture : ");
            Source.Jouer();
        }

        // n'importe quelle source qui respecte ISourceMusique
        public void ChangerSource(ISourceMusique nouvelleSource)
        {
            Source = nouvelleSource;
        }
    }
}
