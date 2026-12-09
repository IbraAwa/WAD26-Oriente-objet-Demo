using Demo02.ClassesEtProprietes.Models;

namespace Demo02.ClassesEtProprietes.Steps;

public static class PourquoiEncapsuler
{
    // l'encapsulation des propriétés ça sert à quoi ?

    // dans Voiture tout est public et rien est vérifié
    // donc on peut mettre n'importe quoi
    // et le compilateur dit rien

    public static void Executer()
    {
        Console.WriteLine("Pourquoi encapsuler ?");
        Console.WriteLine();

        // une marque vide et un kilometrage négatif
        Voiture voiture = new Voiture
        {
            Marque = "",
            Kilometrage = -500
        };

        Console.WriteLine($"Marque : {voiture.Marque}");
        Console.WriteLine($"Kilometrage : {voiture.Kilometrage}");

        // ça n'a aucun sens mais ça passe
        // avec l'encapsulation c'est la classe qui vérifie
        // et la voiture reste toujours correcte
        // c'est ce qu'on fait dans VoiturePrivate
    }
}
