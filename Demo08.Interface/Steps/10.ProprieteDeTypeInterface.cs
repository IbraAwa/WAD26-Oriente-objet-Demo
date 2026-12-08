using Demo08.Interface.Models;

namespace Demo08.Interface.Steps;

public static class ProprieteDeTypeInterface
{
    // allez voir dans Voiture et Moteurs
    // public IMoteur Moteur { get; set; }

    // la voiture A UN moteur
    // elle s'en fiche de QUEL moteur, elle veut juste qu'il sache démarrer
    // => le type de la propriété c'est l'interface

    // comme une prise électrique :
    // la prise s'en fiche que vous branchiez un grille-pain ou une lampe
    // tant que la fiche respecte le format (le contrat)

    public static void Executer()
    {
        Console.WriteLine("Une propriété de type interface");
        Console.WriteLine();

        Voiture golf = new Voiture
        {
            Marque = "La Golf",
            Moteur = new Diesel()
        };

        Voiture tesla = new Voiture
        {
            Marque = "La Tesla",
            Moteur = new Electrique()
        };

        // même méthode Demarrer() dans Voiture
        // mais pas le même moteur => pas le même résultat
        golf.Demarrer();
        tesla.Demarrer();

        Console.WriteLine();

        // la Golf passe à l'électrique
        // j'ai rien changé dans la classe Voiture
        golf.ChangerMoteur(new Electrique());
        golf.Demarrer();
    }
}
