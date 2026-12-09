using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

public static class DangerDeLaDissimulation
{
    // un chat est un animal
    // un poisson rouge est un animal
    // donc je peux les mettre dans une variable de type Animal

    // avec override => c'est la méthode de l'enfant qui est appelée
    // avec new => c'est la méthode du parent qui est appelée !

    // donc toujours préférer override
    // new seulement si on a pas le choix
    // ex : la classe parent a été écrite par quelqu'un d'autre et on peut pas la modifier

    public static void Executer()
    {
        Console.WriteLine("Danger de la dissimulation");
        Console.WriteLine();

        // la variable est de type Animal
        // mais l'objet dedans c'est un Chat
        Animal animalChat = new Chat
        {
            Espece = "Feliscatus",
            Age = 7
        };

        // override => on passe dans le Crier() du Chat
        Console.WriteLine("Chat rangé dans une variable Animal :");
        animalChat.Crier();

        Console.WriteLine();

        // la variable est de type Animal
        // mais l'objet dedans c'est un PoissonRouge
        Animal animalPoisson = new PoissonRouge
        {
            Espece = "Carassius auratus",
            Age = 2
        };

        // new => on passe dans le Crier() d'Animal, pas celui du poisson
        // donc "Crie" et pas "Blub blub"
        Console.WriteLine("Poisson rouge rangé dans une variable Animal :");
        animalPoisson.Crier();

        // ranger un enfant dans une variable du parent
        // ça s'appelle le polymorphisme => chapitre suivant
    }
}
