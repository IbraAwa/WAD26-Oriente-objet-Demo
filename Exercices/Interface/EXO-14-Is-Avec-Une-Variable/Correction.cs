// ===================================================================================
//  CORRECTION — EXO 14 — is avec une variable : tester et caster en une fois
// ===================================================================================

namespace Interface14;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        List<Employe> equipe = new List<Employe>();

        equipe.Add(new Livreur { Prenom = "Karim" });
        equipe.Add(new Comptable { Prenom = "Sophie" });
        equipe.Add(new Chauffeur { Prenom = "Marc" });

        // consigne 5
        // une liste qui accepte QUE ceux qui savent conduire
        List<IConduire> conducteurs = new List<IConduire>();

        // consigne 6
        foreach (Employe employe in equipe)
        {
            Console.WriteLine($"{employe.Prenom} arrive au travail");

            // is IConduire conducteur => s'il a signé IConduire, on crée direct la variable conducteur
            if (employe is IConduire conducteur)
            {
                Console.Write("   -> ");
                conducteur.Conduire();

                conducteurs.Add(conducteur);
            }
        }

        // consigne 7
        Console.WriteLine($"Nombre de conducteurs : {conducteurs.Count}");

        // consigne 8
        // employe est de type Employe => Employe a pas signé IConduire => il rentre pas
        // conducteur est de type IConduire => il rentre dans List<IConduire>
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Employe
    {
        public string Prenom { get; set; }
    }

    // consigne 2
    internal interface IConduire
    {
        void Conduire();
    }

    // consigne 3
    internal class Livreur : Employe, IConduire
    {
        public void Conduire()
        {
            Console.WriteLine($"{Prenom} conduit la camionnette");
        }
    }

    internal class Chauffeur : Employe, IConduire
    {
        public void Conduire()
        {
            Console.WriteLine($"{Prenom} conduit le bus");
        }
    }

    internal class Comptable : Employe
    {
    }
}
