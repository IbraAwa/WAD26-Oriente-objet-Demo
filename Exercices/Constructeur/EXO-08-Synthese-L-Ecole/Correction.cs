// ===================================================================================
//  CORRECTION — EXO 08 — Synthèse : l'école
// ===================================================================================

namespace Constructeur08;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        Delegue delegue = new Delegue("Lucas", "Martin", "3A", 2026);

        Console.WriteLine();
        delegue.Presenter();
        Console.WriteLine();

        // 2 valeurs => le constructeur d'Eleve (prenom, nom)
        Eleve nouvelle = new Eleve("Emma", "Petit");
        Console.WriteLine($"{nouvelle.Prenom} {nouvelle.Nom} : {nouvelle.Classe}");

        // consigne 7
        // délégué => 3 constructeurs : Personne, puis Eleve, puis Delegue
        // Emma => 2 constructeurs : Personne, puis Eleve
        // l'escalier part TOUJOURS du parent le plus éloigné
        // mais il s'arrête à la classe qu'on crée
        // un Eleve connait son parent, mais PAS ses enfants

        // consigne 8
        // 3 valeurs => le constructeur d'Eleve (prenom, nom, classe)
        // base(...) choisit comme un new : en regardant ce qu'on lui donne
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    // tout en haut de l'escalier
    internal class Personne
    {
        public string Prenom { get; set; }

        public string Nom { get; set; }

        public Personne(string prenom, string nom)
        {
            Prenom = prenom;
            Nom = nom;

            Console.WriteLine($"constructeur de Personne : {Prenom} {Nom}");
        }
    }

    // la marche du milieu
    internal class Eleve : Personne
    {
        public string Classe { get; set; }

        // consigne 2
        public Eleve(string prenom, string nom, string classe) : base(prenom, nom)
        {
            Classe = classe;

            Console.WriteLine($"constructeur d'Eleve : {Classe}");
        }

        // consigne 3
        // même nom, pas les mêmes paramètres
        // un nouvel élève qui a pas encore de classe
        public Eleve(string prenom, string nom) : base(prenom, nom)
        {
            Classe = "pas encore de classe";

            Console.WriteLine($"constructeur d'Eleve : {Classe}");
        }
    }

    // consigne 4
    // tout en bas => l'enfant
    internal class Delegue : Eleve
    {
        public int Annee { get; set; }

        public Delegue(string prenom, string nom, string classe, int annee) : base(prenom, nom, classe)
        {
            Annee = annee;

            Console.WriteLine($"constructeur de Delegue : année {Annee}");
        }

        // consigne 5
        // Prenom et Nom viennent de Personne, Classe vient d'Eleve
        public void Presenter()
        {
            Console.WriteLine($"{Prenom} {Nom}, délégué de la {Classe} pour l'année {Annee}");
        }
    }
}
