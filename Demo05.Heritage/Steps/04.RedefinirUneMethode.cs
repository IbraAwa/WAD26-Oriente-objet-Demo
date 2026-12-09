using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

public static class RedefinirUneMethode
{
    // allez voir dans Animal et Chat
    // Animal => public virtual void Crier()
    // Chat => public override void Crier()

    // virtual => j'autorise les enfants à redéfinir la méthode
    // override => dans l'enfant, je la redéfinis

    // virtual c'est pas obligatoire
    // c'est un choix => est-ce que je veux que mes enfants puissent changer ce comportement ?

    public static void Executer()
    {
        Console.WriteLine("Redéfinir une méthode");
        Console.WriteLine();

        Animal animal = new()
        {
            Taille = 5,
            Age = 10,
            Espece = "Marin",
            Poids = 15
        };

        // la méthode d'animal
        animal.Crier();

        Console.WriteLine();

        Chat chat = new Chat
        {
            Espece = "Feliscatus",
            Age = 7
        };

        // la méthode redéfinie dans Chat
        chat.Crier();

        // pourquoi il affiche aussi "Crie" ?
        // à cause de base.Crier() dans Chat => étape 7
    }
}
