using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

// allez voir dans Chat
// internal sealed class Chat : FelixCastus

// le mot sealed => scellé
// personne ne peut hériter de Chat
// donc impossible
//internal class ChatPersan : Chat
//{
//}

// mettez sealed devant Animal (comme en classe)
// => FelixCastus et PoissonRouge ne compilent plus

// sealed peut aussi se mettre sur une méthode override
// public sealed override void Crier()
// => les enfants peuvent hériter de la classe mais plus redéfinir Crier()

public static class InterdireLHeritage
{
    public static void Executer()
    {
        Console.WriteLine("Interdire l'héritage");
        Console.WriteLine();

        // sealed empêche d'hériter
        // mais on peut toujours créer des chats
        Chat chat = new Chat
        {
            Espece = "Feliscatus",
            Age = 7
        };

        Console.WriteLine($"Espèce : {chat.Espece}");
        chat.Crier();
    }
}
