using Demo10.Constructeur.Models;

namespace Demo10.Constructeur.Steps;

public static class EffetEscalierTroisClasses
{
    // allez voir Models/Animal.cs, Models/Oiseau.cs et Models/Pigeon.cs
    // Pigeon : Oiseau
    // Oiseau : Animal

    // même chose qu'avant mais avec une marche en plus

    // quand je fais new Pigeon(...)
    // C# MONTE l'escalier
    // Pigeon appelle base(...) => Oiseau
    // Oiseau appelle base(...) => Animal
    // Animal => tout en haut

    // puis C# CONSTRUIT en redescendant, marche par marche
    // Animal d'abord, ensuite Oiseau, et Pigeon en dernier
    // => du parent le plus éloigné jusqu'à l'enfant

    // et tout en haut du tout en haut ?
    // object (démo 05, étape 3) => toutes les classes héritent de object
    // lui aussi est construit en premier, il affiche juste rien

    public static void Executer()
    {
        Console.WriteLine("Effet escalier avec trois classes");
        Console.WriteLine();

        // regardez l'ordre dans la console
        // Animal => Oiseau => Pigeon
        Pigeon pigeon = new("Robin", "Soyeux", "BubulleLand");

        Console.WriteLine();

        // le nom vient d'Animal
        // le plumage vient d'Oiseau
        // la ville vient de Pigeon
        Console.WriteLine($"{pigeon.Nom} a un plumage {pigeon.Plumage} et vit à {pigeon.Ville}");

        Console.WriteLine();

        // et si je crée juste un Oiseau ?
        // l'escalier est plus court => Animal puis Oiseau, c'est tout
        // un oiseau connait son parent, mais PAS ses enfants
        Oiseau oiseau = new("Titi", "Jaune");
    }
}
