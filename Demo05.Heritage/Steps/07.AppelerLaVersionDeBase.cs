using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

public static class AppelerLaVersionDeBase
{
    // allez voir dans Chat
    // public override void Crier()
    // {
    //     base.Crier();
    //     Console.WriteLine("Miaouuuu");
    // }

    // le mot base => c'est le parent
    // base.Crier() => j'appelle le Crier() d'animal

    // à quoi ça sert ?
    // je garde ce que fait le parent et je rajoute mon truc en plus
    // pas besoin de tout réécrire

    public static void Executer()
    {
        Console.WriteLine("Appeler la version de base");
        Console.WriteLine();

        Chat chat = new Chat
        {
            Espece = "Feliscatus",
            Age = 7
        };

        // "Crie" => vient de base.Crier()
        // "Miaouuuu" => vient du Chat
        chat.Crier();

        // essayez d'enlever base.Crier() dans Chat
        // => plus que "Miaouuuu"
    }
}
