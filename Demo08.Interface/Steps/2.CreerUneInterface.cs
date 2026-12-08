using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Steps;

public static class CreerUneInterface
{
    // allez voir dans Interfaces/IVolant
    // pour en créer une : clic droit sur le projet > Ajouter > Nouvel élément > Interface
    // le mot : interface à la place de class

    // une interface c'est un contrat
    // comme un contrat de travail => il dit ce que vous devez faire, pas comment le faire
    // IVolant dit : "si tu signes, tu DOIS avoir AltitudeMax et Voler()"

    // dans une interface :
    // pas de code dans les méthodes, juste la signature
    // pas de champs => private string _nom; => erreur
    // pas de constructeur
    // tout est public, le mot public est pas obligatoire

    // depuis C# 8 on peut mettre du code dans une interface
    // on le fera pas, pour nous une interface = un contrat, point

    public static void Executer()
    {
        Console.WriteLine("Créer une interface");
        Console.WriteLine();

        // une interface c'est pas une classe => pas de new
        // pourquoi ? un contrat tout seul ça fait rien, il faut quelqu'un qui le signe
        //IVolant volant = new IVolant(); => erreur

        // c'est pareil qu'une classe abstraite (démo 07) => on peut pas créer d'objet avec

        Console.WriteLine("Une interface toute seule ça fait rien");
        Console.WriteLine("il faut une classe qui la signe => étape suivante");
    }
}
