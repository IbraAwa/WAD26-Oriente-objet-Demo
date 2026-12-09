using Demo05.Heritage.Models;

namespace Demo05.Heritage.Steps;

public static class HeritageEnCascade
{
    // allez voir dans Chat et FelixCastus
    // Chat : FelixCastus
    // FelixCastus : Animal
    // donc un chat est un felix castus, et un felix castus est un animal

    // par contre une classe a UN SEUL parent
    // l'héritage multiple est interdit en C#
    // internal class Chat : FelixCastus, PoissonRouge => erreur

    public static void Executer()
    {
        Console.WriteLine("Héritage en cascade");
        Console.WriteLine();

        Chat chat = new Chat
        {
            // J'ai accédé aux propriété du chat
            TaillePoile = 5,
            TailleQueu = 10,


            // J'ai accédé aux propriété de l'animal
            // en passant par FelixCastus
            Taille = 50,
            Poids = 5,
            Espece = "Feliscatus", // Nom latin de l'espèce du chat
            Age = 7
        };

        Console.WriteLine($"Espèce : {chat.Espece}");
        Console.WriteLine($"Poids : {chat.Poids} kg");
        Console.WriteLine($"Taille de la queue : {chat.TailleQueu} cm");
    }
}
