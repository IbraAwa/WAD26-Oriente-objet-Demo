// ===================================================================================
//  CORRECTION — EXO 01 — Le crash : c'est quoi une exception ?
// ===================================================================================

namespace Exception01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        string[] fruits = ["pomme", "poire", "kiwi"];

        // consigne 2
        Console.WriteLine(fruits[0]);

        // consigne 3
        // IndexOutOfRangeException => on demande une case qui existe pas
        // le programme s'arrête net => la suite s'exécute jamais
        //Console.WriteLine(fruits[3]);

        // consigne 4
        // les cases commencent à 0
        // 3 fruits => cases 0, 1 et 2 => la case 3 existe pas

        // consigne 5
        // le compilateur vérifie que le code est bien écrit (la syntaxe, les types...)
        // il regarde pas ce qu'il y a dans le tableau pendant que ça tourne
        // une exception ça arrive PENDANT que le programme tourne, pas avant

        // consigne 6
        Console.WriteLine("Le programme continue");
    }
}
