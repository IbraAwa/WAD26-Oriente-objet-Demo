using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Models;


// la voiture A UN moteur
// c'est pas "est un" (héritage), c'est pas "sait faire" (interface)
// c'est une propriété => "a un"
internal class Voiture
{
    public string Marque { get; set; }

    // le type de la propriété c'est l'interface
    // diesel, électrique... la voiture s'en fiche
    // tant que le moteur a signé le contrat IMoteur
    public IMoteur Moteur { get; set; }

    public void Demarrer()
    {
        Console.Write($"{Marque} démarre : ");

        // la voiture sait pas quel moteur elle a
        // elle sait juste qu'il a une méthode Demarrer()
        Moteur.Demarrer();
    }

    // je peux changer de moteur => n'importe quoi qui respecte IMoteur
    public void ChangerMoteur(IMoteur nouveauMoteur)
    {
        Moteur = nouveauMoteur;
    }
}
