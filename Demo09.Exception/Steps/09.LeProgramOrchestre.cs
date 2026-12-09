using Demo09.Exceptions.Models;

namespace Demo09.Exceptions.Steps;

public static class LeProgramOrchestre
{
    // ici c'est le code qu'on aurait mis dans Program.cs

    // Program.cs c'est le chef d'orchestre
    // il fait PAS les vérifs lui-même
    // son boulot : demander les infos, créer les objets, attraper les exceptions, afficher
    // les règles => dans Personne et Agence
    // le dialogue avec l'utilisateur => ici
    // chacun son boulot

    // l'avantage ?
    // si demain on remplace la console par un site web
    // Personne et Agence changent pas d'une ligne => les règles sont toujours là
    // on réécrit juste l'orchestre

    // le try est DANS le while
    // pourquoi ?
    // si le try était autour du while
    // la première erreur nous ferait sortir de la boucle => fin du programme
    // ici une erreur => on affiche le message et on recommence

    public static void Executer()
    {
        Console.WriteLine("Le Program orchestre");
        Console.WriteLine();

        Agence agence = new Agence();
        bool continuer = true;

        while (continuer)
        {
            try
            {
                Console.WriteLine("Quel est votre prénom ?");
                string prenom = Console.ReadLine();

                Console.WriteLine("Quel est votre age ?");
                // si on tape "abc" => int.Parse lance une FormatException
                int age = int.Parse(Console.ReadLine());

                Console.WriteLine("Quel est votre email ?");
                string email = Console.ReadLine();

                // le Program vérifie rien
                // il donne les infos à Personne => c'est elle qui dit oui ou non
                Personne personne = new Personne(prenom, age, email);

                // et l'agence vérifie l'email unique
                agence.Inscrire(personne);

                Console.WriteLine();
                agence.Afficher();
            }
            // une règle métier pas respectée => on sait ce qui va pas => on l'explique
            catch (ArgumentException ex)
            {
                Console.WriteLine("Exception gérée");
                Console.WriteLine(ex.Message);
            }
            // l'âge tapé c'est pas un nombre
            catch (FormatException ex)
            {
                Console.WriteLine("L'âge doit être un nombre");
                Console.WriteLine(ex.Message);
            }
            // tout le reste => on connait pas l'erreur
            catch (Exception ex)
            {
                Console.WriteLine("Exception non gérée");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Voulez-vous inscrire une autre personne ? (o/n)");
            continuer = Console.ReadLine() == "o";
            Console.WriteLine();
        }
    }
}
