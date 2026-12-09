namespace Demo10.Constructeur.Models;

// le suffixe SansConstructeur c'est juste pour la démo
// c'est la même personne que Personne
// mais ici on a écrit AUCUN constructeur
internal class PersonneSansConstructeur
{
    public string Prenom { get; set; }

    public string Nom { get; set; }


    // aucun constructeur écrit ici...
    // et pourtant on peut faire new PersonneSansConstructeur()
    // pourquoi ?
    // C# vous en donne un en cachette => le constructeur par défaut
    // il est vide, il ressemble à ça :

    //public PersonneSansConstructeur()
    //{
    //}
}
